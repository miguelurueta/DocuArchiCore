# Prompt FE transversal — Diagnóstico de errores aditivo y compatible

## Rol y objetivo

Actúa como arquitecto y desarrollador senior React/TypeScript. Amplía el manejo compartido de errores de `D:/imagenesda/React/DocuArchiCore.react` para consumir diagnóstico backend opcional, conservando los mensajes y comportamientos funcionales de los módulos implementados.

Regla de aceptación principal: **agregar o quitar `meta.Metadata` de una respuesta no cambia su mensaje visible, clasificación funcional, notificación, autenticación ni reintentos; únicamente enriquece el diagnóstico seguro**.

No crear un manejador exclusivo para Workflow ni reemplazar los errores específicos de los módulos. Este cambio transversal debe estar disponible antes de integrar el nuevo diagnóstico en terminación; su construcción no requiere que ese backend ya publique metadata.

## Aplicabilidad y repositorio

Este repositorio es coordinador documental; el código React se implementa en el repositorio indicado. Leer sus AGENTS.md y convenciones, revisar estado de trabajo y preservar cambios de otros agentes. Las instrucciones del coordinador no se heredan automáticamente en el repo React. No implementar código de producto dentro de este repositorio documental.

## Evidencia inicial que debe revalidarse

- `appResponseError.ts` ya extrae mensaje funcional, Code y RequestId, con compatibilidad de casing y varios formatos anteriores.
- Su selección de mensajes permite `UserMessage`, `Message`, errores por campo y mensaje general. Hay pruebas que exigen esos fallbacks; no retirarlos en este corte.
- `logAppResponseErrorDiagnostic` imprime payload, firstError y error originales con debug activo. El interceptor le entrega Axios completo.
- `Clienteaxios.ts` rechaza con el error original. Su llamada de diagnóstico está dentro de la condición de entorno distinto de Production.
- `useAxiosErrorNotifier` tiene reglas propias para validaciones 400, negocio, 401 y 403; no todas pasan por la misma selección de mensajes.
- `ApiMeta` contiene propiedades de paginación requeridas. No volverlas opcionales globalmente como efecto colateral.
- `isGestionExpedientesError` usa una lista estricta de propiedades permitidas. Añadir automáticamente `diagnostic` a ese objeto rompe su reconocimiento.
- Almacenamiento utiliza `AlmacenamientoDocumentalUploadError`, códigos locales por fase y `details/cause`. Su conversión de fallos HTTP no asigna explícitamente el RequestId del servidor, a diferencia de la rama `success:false`.
- Almacenamiento también usa `documentalDiagnostics`, que filtra campos; no sustituirlo por logs sin filtro ni crear una tercera infraestructura.

Registrar commits inspeccionados y actualizar este inventario ante diferencias. No considerar estos hallazgos evidencia de pruebas ya ejecutadas.

## Inspección obligatoria

Revisar código y consumidores reales, como mínimo:

```text
src/shared/api/appResponseError.ts
src/shared/api/appResponseError.test.ts
src/api/ApiMeta.ts
src/api/ApiResponse.ts
src/api/Clienteaxios.ts
src/api/Clienteaxios.test.ts
src/shared/hooks/useAxiosErrorNotifier.ts
src/shared/hooks/useAxiosErrorNotifier.test.tsx
src/shared/errors/normalizeUnknownError.ts
src/shared/errors/normalizeUnknownError.test.ts
src/shared/diagnostics/documentalDiagnostics.ts
src/shared/diagnostics/documentalDiagnostics.test.ts
src/modules/gestionExpedientes/utils/gestionExpedientesError.ts
src/modules/gestionExpedientes/utils/gestionExpedientesError.test.ts
src/modules/gestionExpedientes/services/gestionExpedientes.service.ts
src/modules/gestionExpedientes/services/gestionExpedientes.service.test.ts
src/modules/almacenamientoDocumental/types/almacenamientoDocumental.types.ts
src/modules/almacenamientoDocumental/services/almacenamientoDocumentalUpload.service.ts
src/modules/almacenamientoDocumental/services/almacenamientoDocumentalUpload.service.test.ts
src/modules/almacenamientoDocumental/components/AppUploadDocumental/hooks/useAppUploadDocumentalActions.ts
src/modules/almacenamientoDocumental/components/AppUploadDocumental/hooks/useAppUploadDocumentalActions.test.ts
src/modules/gestionCorrespondencia/utils/gestionRespuestaAppResponseError.ts
```

Buscar todos los consumidores de los helpers, normalizadores y logger. Identificar retornos, validadores estrictos, comparaciones de `message`, errores por campo, interceptores, políticas de reintento y pruebas existentes. Incluir Radicación, Gestión de Respuesta y visor documental en el inventario; ejecutar sus regresiones afectadas según dependencias comprobadas.

## Contrato de entrada y salida

Aceptar como ampliación opcional del envelope actual:

```json
{
  "success": false,
  "message": "EXPEDIENTE_CREATE_FAILED",
  "errors": [{
    "Code": "EXPEDIENTE_CREATE_FAILED",
    "UserMessage": "No fue posible crear el expediente."
  }],
  "meta": {
    "RequestId": "request-demo",
    "Metadata": {
      "Stage": "transaction",
      "Operation": "CreateExpediente",
      "TechnicalCode": "EXPEDIENTE_INSERT_FAILED",
      "TechnicalDetail": "No fue posible completar la inserción."
    }
  }
}
```

El ejemplo es una fixture de contrato, no prueba de que una API lo publique. No modificar `message` ni los errores originales. No exigir metadata para reconocer un error.

Agregar un extractor compartido puro, por ejemplo `getAppResponseDiagnostic(payload: unknown)`, con resultado normalizado opcional equivalente a:

```ts
type AppResponseDiagnostic = Readonly<{
  stage?: string;
  operation?: string;
  technicalCode?: string;
  technicalDetail?: string;
}>;
```

El nombre definitivo se ajusta a las convenciones comprobadas. Retornar `undefined` si no quedan campos válidos. No mezclar estos campos con el mensaje funcional, Code o RequestId, para los cuales ya existen extractores.

## Implementación requerida

### 1. Parser compartido y tipos compatibles

- Mantener las firmas y precedencia de `getUserVisibleAppResponseMessage`, `getAppResponseErrorCode` y `getAppResponseRequestId`. No agregar una regla global que sustituya todos los códigos presentes en `message` por un fallback.
- Leer metadata exclusivamente desde el envelope, con soporte explícito de `meta/Meta`, `Metadata/metadata` y campos PascalCase/camelCase. Definir precedencia determinista, probar colisiones y no combinar contradictoriamente dos variantes del mismo campo.
- Validar en runtime: objeto no array, campos propios conocidos y strings no vacíos. Rechazar tipos incorrectos sin lanzar errores ni convertir objetos a texto. Ignorar campos desconocidos; no recorrer recursivamente metadata arbitraria ni usar spreads del payload para producir diagnóstico.
- Mantener inmutables entrada, errors y meta. El diagnóstico no debe cambiar si luego se muta una referencia interna del payload; copiar únicamente strings validados.
- Extender los tipos compartidos con diagnóstico/correlación opcionales conservando contratos anteriores. Si se necesita representar envelopes sin paginación, usar un tipo base o composición compatible sin cambiar el significado requerido de `ApiMeta.total/page/pageSize` para sus consumidores actuales. No usar casts para simular validación ni `any` para ocultar incompatibilidades.
- No insertar el resultado en todos los errores de dominio ni ampliar automáticamente listas de propiedades permitidas de Expedientes.

### 2. Sanitización y logger existente

- Mantener la interfaz de `logAppResponseErrorDiagnostic`, incluidos parámetros usados por módulos anteriores, pero no imprimirlos completos.
- Reutilizar mecanismos de sanitización existentes cuando sean adecuados. Permitir sólo scope controlado, Code, RequestId y los campos diagnósticos validados; conservar visibleMessage sólo si su salida ha sido sanitizada. Revisar cada string, no sólo el nombre del campo.
- Eliminar de la salida objetos Axios, error/cause completos, firstError crudo, payload, config, headers, request, cuerpos y URLs con parámetros sensibles. No usar `JSON.stringify(error)` como sustituto.
- Sanitizar antes de truncar; definir límites verificables por campo. No confiar en el nombre `TechnicalDetail` como garantía de seguridad. Ante datos inseguros o imposibilidad de limpiarlos, omitir el campo y conservar los códigos/correlación seguros disponibles.
- No registrar JWT, Idempotency-Key completa, contraseñas, SQL, connection strings, rutas físicas, stack traces, texto documental ni datos personales. No prometer que expresiones regulares detectan cualquier secreto: backend sigue siendo responsable de publicar diagnóstico seguro.
- Conservar controles actuales de debug y entorno; no habilitar diagnósticos globalmente ni persistir preferencias nuevas. En este corte no mover la llamada del interceptor fuera de su condición de Production. Documentar que Network depende de la respuesta backend y no del logger; consola en Production no queda garantizada automáticamente.
- Si el logger recibe entradas inválidas, no debe impedir el manejo del error original. No agregar toasts ni efectos de negocio. El cambio intencional permitido es la reducción y estructuración de la salida de consola.

### 3. Interceptor y notificaciones

- `Clienteaxios` debe continuar rechazando con el mismo objeto recibido, incluidos status, response, code, config y comportamiento de cancelación. No mutarlo, envolverlo o reemplazarlo para agregar diagnóstico.
- Conservar autenticación, expiración, cookies y notificaciones existentes. No cambiar el tratamiento de 400/401/403 ni añadir retry automático.
- No centralizar reglas funcionales como “todo 409 debe recargar” o “todo 503 debe reintentar”. Esas decisiones siguen siendo del consumidor y del contrato de la operación.
- Inspeccionar duplicación entre logger global y diagnósticos por módulo. Reutilizar el extractor sin agregar otro emisor automático ni multiplicar notificaciones/logs por la nueva metadata.

### 4. Integración focal de almacenamiento

- Mantener `AlmacenamientoDocumentalUploadError`, sus códigos `storage_*`, fase, clase/instanceof, causa y política de mensajes actuales. El código backend no reemplaza el código local por fase.
- Completar `requestId` en la conversión de error HTTP desde la respuesta del servidor mediante el extractor compartido. No sustituirlo por el identificador de la intención de subida; no inventar correlación si falta.
- Mantener la precedencia existente donde ya se resuelve RequestId, salvo un defecto documentado con pruebas. Preservar errores tipados que ya llegan construidos.
- Extraer diagnóstico desde el envelope original antes de perderlo en una conversión. Si se requiere utilizarlo para logs documentales, pasar sólo el resultado seguro por el canal existente y adaptar su allowlist de manera focal; no enviar el envelope completo ni agregar propiedades obligatorias al error.
- Probar por separado HTTP rechazado y HTTP exitoso con `success:false`. No cambiar lectura de validaciones por campo, fallback funcional, cancelación ni mensajes por fase.
- Conservar reintentos de chunks ante red sin respuesta y la regla actual frente a respuestas HTTP. No repetir almacenamiento final para obtener diagnóstico.

### 5. Consumo por Workflow y demás módulos

Los consumidores nuevos usan los mismos extractores compartidos; no crean parsers locales de Metadata. Los módulos anteriores pueden seguir ignorando el diagnóstico sin cambios. Su error específico no necesita adoptar una nueva forma.

En Workflow, distinguir configuración, concurrencia y rechazo por Code/status corresponde a sus prompts de ejecución. La corrección backend de 503 a 409/422 requiere pruebas específicas y no se declara compatible por añadir metadata.

## Pruebas obligatorias

Antes de modificar, ejecutar o registrar el estado de las suites focales existentes. Añadir casos de compatibilidad observables, no pruebas que sólo reproduzcan la implementación.

| Grupo | Evidencia requerida |
|---|---|
| Respuestas anteriores | Mismo mensaje y Code/RequestId sin metadata; conservar `Message`, `UserMessage`, title/fallback y errores por campo existentes. |
| Invariancia aditiva | Para las mismas fixtures de cada consumidor, agregar/quitar Metadata no modifica mensaje, error de dominio, toast, severidad ni decisión funcional. |
| Diagnóstico | PascalCase/camelCase, campos parciales, metadata ausente/null/array, strings vacíos, valores erróneos, campos extra y colisiones; sin excepciones ni coerciones. |
| Inmutabilidad | Payload congelado y snapshots anteriores/posteriores iguales; Axios rechazado por identidad (`toBe`), no sólo forma. |
| Seguridad | Debug activo con JWT, Idempotency-Key, SQL, rutas, datos documentales y texto largo; consola no contiene valores prohibidos ni objetos originales. Comprobar sanitización antes de truncado. |
| Debug/entorno | Debug apagado conserva política actual; activar debug produce sólo resumen seguro. Production mantiene su política existente y no activa logging por recibir metadata. |
| Expedientes | Su validador estricto reconoce los mismos errores; sin nuevas propiedades automáticas; se mantienen errores por campo y mensajes. |
| Almacenamiento | HTTP rechazado y `success:false`; mensaje UserMessage intacto, RequestId conservado, `storage_*` y fase sin cambios; metadata no obliga a reintentos. |
| Upload | Cancelación conserva error primario incluso si falla limpieza; reintentos de chunks y error de almacenamiento final sin cambios. |
| Notificador global | Validaciones Required/Business, 400/401/403 y fallos de red conservan mensajes/severidad/número de notificaciones. |
| Consumidores compartidos | Regresión focal de Radicación, Gestión de Respuesta y visor según los usos afectados, sin depender sólo de mocks del helper modificado. |

Las pruebas actuales que exigen imprimir payload/Axios completos deben reemplazarse por aserciones de diagnóstico seguro. No eliminar las pruebas de compatibilidad funcional para conseguir verde.

Ejecutar las suites reales indicadas en la inspección con el runner del repo, typecheck/build y lint según sus scripts. Registrar comandos exactos, resultados y fallos previos distinguibles. No inventar scripts ni declarar E2E si sólo se probaron helpers. Cualquier verificación con backend real usa entorno/datos autorizados; la ausencia de ese entorno se documenta, no se oculta con fixtures.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. Este corte consume un contrato opcional y corrige su diagnóstico local; no modifica APIs ni sus estados HTTP. Aplicar como referencia [ERR-01 a ERR-08](../REGLA-DIAGNOSTICO-ERRORES-API.md): separar diagnóstico y mensaje, conservar Code/RequestId, sanitizar y probar compatibilidad. No atribuir cumplimiento backend a pruebas React.

Si se publica revisión arquitectónica, declarar `apiErrorReview.scope=not_applicable` con justificación de alcance frontend. Registrar por separado evidencia de pruebas de cliente. Si aparece una necesidad de modificar backend, trasladarla a un trabajo explícito con la norma, contratos, consumidores, evidencia y commits; no ampliarlo silenciosamente dentro de este corte.

## Exclusiones

- No migrar todos los errores de dominio a una clase universal ni eliminar adaptadores funcionales existentes.
- No modificar contratos backend, mensajes/códigos históricos, estados HTTP ni reglas de terminación.
- No crear paneles de diagnóstico visibles al usuario, telemetría remota, almacenamiento de payloads ni dependencias nuevas sin necesidad demostrada.
- No certificar como seguro todo texto técnico mediante el filtro heurístico anterior.
- No crear tickets Jira, desplegar ni habilitar flags productivos como efecto de este prompt.

## Entregable y aceptación

Entregar inventario de consumidores, archivos modificados y motivo, contrato del extractor, decisiones de casing/precedencia/límites, matriz de compatibilidad, pruebas ejecutadas y riesgos residuales. Actualizar documentación existente del manejo compartido y enlazar su uso desde Workflow sin copiar la implementación.

Se acepta cuando los consumidores anteriores conservan su comportamiento probado, almacenamiento mantiene sus errores y recupera correlación HTTP, el diagnóstico opcional es reutilizable y ninguna salida de consola de los caminos afectados imprime objetos o secretos prohibidos. Diferenciar expresamente compatibilidad funcional de la modificación intencional del formato de logs. No declarar cumplimiento sólo por compilar.
