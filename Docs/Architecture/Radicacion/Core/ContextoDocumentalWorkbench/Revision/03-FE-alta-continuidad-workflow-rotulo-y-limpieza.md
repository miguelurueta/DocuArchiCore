# FE-02 — Cierre del alta con continuidad en Workflow, impresión y limpieza

Fecha: 2026-11-05. Estado: prompt de implementación independiente, sin ticket asignado. Captura la decisión del usuario; no acredita implementación ni pruebas ejecutadas. No amplía automáticamente SCRUM-490, SCRUM-487 ni SCRUM-485.

## ROL ESPERADO

Actúa como arquitecto frontend y desarrollador senior React/TypeScript. Implementa en `D:/imagenesda/React/DocuArchiCore.react`. El repositorio coordinador es `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore`. Inspecciona primero instrucciones locales, código, pruebas, scripts y documentación vigente; contrasta los nombres y contratos de este prompt con el checkout antes de editar.

Se transportan explícitamente [AGENTS del coordinador](../../../../../../AGENTS.md), [ERR-01 a ERR-08](../../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01 a DOC-08](../../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [LEG-01 a LEG-08](../../../../Core/REGLA-LEGIBILIDAD-METODOS.md) según aplicabilidad. Estas instrucciones no se heredan automáticamente en React ni en los repositorios hermanos. LEG regula C# de producción: este alcance es exclusivamente React; usar nombres descriptivos en español y documentación JSDoc útil para funciones nuevas o modificadas conforme a las convenciones locales, conservando nombres impuestos por React, librerías o contratos. No renombrar código histórico ajeno.

## OBJETIVO

Cuando el backend confirme una radicación cuya continuidad corresponde al módulo Workflow, mostrar un mensaje de éxito que lo informe, imprimir el rótulo del radicado confirmado, limpiar los datos de la radicación y permanecer en el formulario listo para el siguiente registro.

Decisión expresa del usuario: no navegar al módulo Workflow y no abrir el workbench documental de Radicación. Tampoco construir una bandeja Workflow como parte de esta entrega.

Mensaje funcional esperado, con el consecutivo real:

> Radicado {consecutivo} registrado correctamente. Las operaciones siguientes deben realizarse desde el módulo Workflow.

## ALCANCE

Tipo: frontend.

Modificar únicamente el cierre del alta, normalización necesaria, estado React, impresión y limpieza relacionados con este resultado. Consumir los endpoints existentes sin alterar contratos servidor, códigos de error, estados HTTP, SQL ni reglas de persistencia. El backend y el legado son fuentes de lectura para verificar el contrato.

Este trabajo es independiente de [BE-01 — Contexto canónico de tres entradas](../01-BE-contexto-canonico-tres-entradas.md), publicado como SCRUM-490, y de [FE-01 — Consumo del contexto canónico](../02-FE-consumo-contexto-canonico.md). Coordinar cambios si comparten archivos; no exigir completar sus correcciones para reconocer un traspaso Workflow ya confirmado. Preservar su contrato y evitar sobrescribir trabajo existente.

Quedan fuera: carga documental desde Workflow, implementación de la bandeja Workflow, política de documentos obligatorios, terminación de tareas, asignaciones, relaciones Nuevo/Anexo/Relacionado, cálculo de fechas, actualización de marcadores y migración de datos históricos. No confundir continuidad operativa con `WorkflowManagedDestination` de la política de terminación: corresponden a momentos y contratos diferentes.

## ANTECEDENTES VERIFICADOS Y FUENTES

Rutas relativas al repositorio React:

| Archivo | Comportamiento observado y revisión requerida |
|---|---|
| `src/modules/radicacion/services/radicacionRegistro.service.ts` | POST del alta y parámetro `tipoModuloRadicacion=1`. Conservar su significado actual. |
| `src/modules/radicacion/hooks/useRegistrarRadicacion.ts` | `buildPostRegistroState` conserva metadata e identifica tarea/ruta, pero no clasifica explícitamente el traspaso confirmado. El `onSuccess` intenta recuperar estado activo incluso con `IdEstadoRadicado=0` si hay radicado o consecutivo. |
| `src/modules/radicacion/components/RadicacionForm.tsx` | El callback de éxito trata la ausencia de captura documental activa como advertencia. Tiene un wrapper de limpieza con invalidación de validaciones dinámicas. |
| `src/modules/radicacion/hooks/useRadicacionFormReset.ts` | Restablece campos, trámite, flujo y selecciones; revisar los valores iniciales y estados externos que no cubre. |
| `src/modules/radicacion/context/RadicacionDocumentalContext.tsx` | Permite limpiar contexto documental e intención de impresión. No perder la impresión del alta al limpiar. |
| `src/modules/radicacion/postRegistrationIntent/postRegistrationIntentPolicy.ts` | Genera impresión automática únicamente para destino documental activo en estado cero. |
| `src/modules/radicacion/components/CapDocument.tsx` | Consume la intención de impresión automática dentro del workbench. Este consumidor no se monta para la nueva salida. |
| `src/modules/radicacion/hooks/useRotuloRadicacion.ts` | La carga principal usa ID de estado; existe consulta por consecutivo para completar fecha. `canPrint` y `canDownload` todavía exigen ID de estado positivo. |
| `src/modules/radicacion/components/RotuloRadicacionModal.tsx` | Reutiliza el hook de impresión; su clave de ejecución actual usa ID de estado y acción. Revisarla para distinguir radicados sucesivos sin estado. |
| `src/modules/radicacion/services/rotuloRadicacion.service.ts` | Ya permite obtener PDF por estado y por consecutivo. |
| `src/modules/radicacion/print/` y `src/modules/shared/adapters/PrintAdapter.ts` | Plantilla, perfil, renderizado y proveedores existentes que deben reutilizarse. |

Rutas de lectura relativas a cada repositorio backend:

- MiApp.Services: `Service/Radicacion/Tramite/TraspasoAutomaticoWorkflowService.cs`, método `ConfirmarContinuidadModalidadWorkflowAsync`; y `Service/Radicacion/Tramite/RotuloRadicacionService.cs`, método `GeneraPdfPorConsecutivo`.
- MiApp.Repository: `Repositorio/Radicador/Tramite/RotuloRadicacionRepository.cs`, métodos `SolicitaDatosRotuloPorConsecutivo` y `SolicitaRegistroGeneralPorConsecutivo`.
- DocuArchi.Api: `Controllers/Radicacion/Tramite/RotuloRadicacionController.cs`, método `ObtenerPdfPorRadicado`.

El repositorio de rótulos intenta primero resolver el estado por consecutivo y contempla recuperar `ra_registro_general_radicacion` cuando no dispone de ese estado. Esta posibilidad está implementada; debe comprobarse además con HTTP real sobre el fixture elegido. No declarar que se imprimió un rótulo solo por inspeccionar ese código.

Antecedente técnico del traspaso: `Docs/Radicacion/Tramite/Core/SCRUM-485-correccion-propietario-inicial-workflow/29-Implementacion-Traspaso-Automatico-Workflow.md`, dentro del coordinador. Enlazarlo en la documentación de la implementación nueva sin acumular cambios allí.

## CONTRATO EXISTENTE QUE SE DEBE CONSUMIR

Alta:

```text
POST /api/radicacion/registrar-entrante?tipoModuloRadicacion=1
```

La modalidad operativa la determina el backend desde `tipo_doc_entrante.util_tipo_modulo_envio`. El parámetro anterior no es un selector cliente para forzar esa configuración. No cambiarlo para intentar obtener continuidad Workflow.

Forma relevante de una respuesta exitosa, ilustrativa; verificar casing y envoltura realmente serializados antes de implementar:

```json
{
  "success": true,
  "data": {
    "ReturnRegistraRadicacion": {
      "ConsecutivoRadicado": "CONSECUTIVO_REAL",
      "IdRadicado": 123,
      "IdEstadoRadicado": 0
    },
    "EstadoAsignacion": "Registrado",
    "Alertas": [],
    "MetadataOperativa": {
      "idTareaWorkflow": 456,
      "idRutaWorkflow": 9,
      "traspasoWorkflowConfirmado": true
    }
  }
}
```

Los números ilustran tipos; no son fixtures ni constantes productivas. Usar el normalizador de frontera y mantener compatibilidad con el casing que el cliente ya soporta. No transformar Axios globalmente.

Reconocer la continuidad confirmada a partir de éxito funcional, `traspasoWorkflowConfirmado` booleano verdadero e identidades de radicado, tarea y ruta válidas conforme al contrato observado. En esta modalidad el estado de Radicación es cero porque no se crea la fila correspondiente: no considerarlo un error ni inventar un ID positivo. Tampoco tratar cualquier `IdEstadoRadicado=0` como prueba suficiente de continuidad Workflow.

No usar coerción de truthiness que convierta la cadena `"false"` en verdadero. Metadata ausente, falsa o incoherente no autoriza el mensaje de traspaso confirmado. Preservar el tratamiento compatible de otras respuestas y distinguir resultado incompleto de fallo del alta; no reintentar el POST para completar metadata.

Impresión:

```text
GET /api/radicacion/rotulos/por-radicado/{consecutivoRadicado}/pdf
GET /api/radicacion/rotulos/{idEstadoRadicado}/pdf
```

Usar la primera variante para un alta confirmada sin estado. Conservar la segunda para consumidores que ya la utilizan. Validar el PDF y sus errores con el servicio existente, incluyendo su tratamiento de respuestas JSON recibidas como blob.

## COMPORTAMIENTO A IMPLEMENTAR

### 1. Clasificar el resultado una sola vez

Añadir una representación interna explícita de continuidad Workflow confirmada en la frontera de normalización, reutilizando tipos y patrones existentes. No introducir un nuevo modo backend ni mezclarlo con el selector de modalidad de terminación.

Resolver este caso antes de la recuperación documental genérica. No consultar `pendientes/estado-activo` para buscar un estado que esta modalidad no debe crear. No reutilizar un estado previo del usuario como contexto del radicado recién creado, ni montar `CapDocument` para provocar la impresión.

Una respuesta desconocida o contradictoria debe conservar su identidad para diagnóstico y recuperación controlada. No fabricar éxito de traspaso, asignaciones ni contexto documental desde los campos del formulario.

### 2. Mostrar el éxito y permanecer en Radicación

Reemplazar la advertencia de captura documental ausente únicamente en la rama de continuidad confirmada. Mostrar el mensaje definido con el consecutivo confirmado. Mantener la ruta/pestaña de Radicación; no navegar a Workflow, Gestión de Respuesta ni al workbench.

Mantener el comportamiento existente de altas que sí requieren trabajo documental en Radicación, con y sin Workflow. Una actualización general de caché/listados puede conservarse si tiene un propósito verificado; no convertirla en una recuperación de contexto o navegación implícita para este resultado.

### 3. Capturar la identidad y los datos antes de limpiar

Crear una copia independiente de la operación confirmada para impresión y reimpresión: consecutivo, identidades necesarias y datos del rótulo acreditados. No basar el rótulo en campos que se leerán después de limpiar el formulario.

Usar el PDF/datos persistidos y los mecanismos existentes para obtener fecha y hora reales de radicación. No sustituirlas por la fecha documental ni presentar la hora del navegador como si fuera el dato persistido.

El ciclo debe ser: alta y traspaso confirmados, conservación de los datos del rótulo, mensaje funcional, inicio de impresión y limpieza del contexto de trabajo. La lectura asíncrona para imprimir debe poder continuar con su copia aunque el formulario ya esté limpio.

### 4. Imprimir fuera del workbench

Disponer el consumidor de impresión en el formulario o contenedor estable de Radicación, reutilizando hook, modal, servicio, perfil, plantilla y proveedor existentes. No crear un motor de impresión paralelo ni activar banderas documentales falsas.

Adaptar de forma compatible la resolución del recurso para que use un estado positivo cuando corresponda o el consecutivo confirmado cuando no exista estado. No basta con retirar la condición de `canPrint`: revisar también carga principal, preparación, errores, disponibilidad de acciones y clave de ejecución del modal. Preservar descarga/reimpresión de consumidores actuales.

Identificar cada intención por la operación/radicado confirmado, no únicamente por `IdEstadoRadicado=0` o `null`. Dos radicaciones consecutivas deben imprimir cada una su rótulo. Re-renderizados, actualizaciones de caché, StrictMode y doble clic no deben producir impresiones adicionales ni otro POST de alta.

Mantener separadas preparación y llamada al proveedor: un fallo del proveedor no debe caer en un respaldo que vuelva a imprimir automáticamente el mismo rótulo. Aplicar una única ejecución automática por alta; los reintentos posteriores deben ser explícitos y corresponder al mismo consecutivo.

Si falla la impresión o el usuario cancela, conservar el éxito del registro y ofrecer reimpresión accesible desde Radicación con la identidad conservada. No volver a radicar, revertir el traspaso ni restaurar el formulario como si el documento no existiera. No afirmar impresión física comprobada cuando solo se haya observado la solicitud al navegador/proveedor.

### 5. Limpiar la operación actual completamente

Reutilizar `useRadicacionFormReset` y el wrapper con validación dinámica. Inventariar campos y estados que sobreviven a `form.resetFields()`: valores iniciales, remitente, destinatario, trámite, flujo, expediente, radicados relacionados, anexos, asunto, folios, fechas, campos dinámicos, restricciones, selecciones y paneles temporales.

Restablecerlos según la política existente de formulario nuevo: conservar sesión, permisos, plantilla y preferencias del usuario cuando corresponda; retirar datos propios del radicado anterior. No confundir limpiar el formulario con borrar documentos o relaciones persistidos.

Limpiar el contexto documental activo obsoleto y el resultado que pueda seguir interpretándose como operación en curso. Mantener la última identidad confirmada solo en el estado independiente necesario para el mensaje/reimpresión; no eliminarla antes de que el consumidor de impresión la capture.

Invalidar/cancelar consultas de la operación anterior con los patrones actuales. Una respuesta tardía de trámite, fechas, destinatarios o validación dinámica no puede repoblar el formulario nuevo ni cambiar los datos de un rótulo pendiente. Probar también una segunda radicación iniciada antes de terminar la preparación de impresión de la primera.

### 6. Tratar el fallo parcial sin duplicar el alta

El backend puede responder `RADICACION_TRASPASO_WORKFLOW_FALLIDO` después de registrar el documento. Ese fallo conserva la identidad en `data`; la metadata de diagnóstico puede indicar `AltaRadicacionConfirmada=true`. Un resultado incierto de commit se distingue mediante `RADICACION_TRASPASO_COMMIT_OUTCOME_UNKNOWN` en el diagnóstico disponible.

Conservar la identidad y correlación disponibles antes de reducir la respuesta a un mensaje. No mostrar el éxito completo, no ejecutar la limpieza de éxito y no habilitar una nueva alta del mismo documento como mecanismo de recuperación. Informar que ya existe un radicado y debe verificarse su vínculo. No implementar desde este prompt una API de reparación ni repetir automáticamente el traspaso.

Ante timeout/corte con resultado desconocido, no asumir que nada se guardó. Mantener una vía de reconciliación con mecanismos existentes y evitar reenvíos automáticos. Documentar límites reales si el backend no permite resolver el resultado desde React.

## APLICABILIDAD / CONTRATO DE ERRORES

Tipo: frontend. No se crean ni modifican APIs, contratos de error ni manejo de errores servidor. Registrar `architecture-review.json.apiErrorReview.scope=not_applicable` con explicación del delta React y de las APIs consumidas. No atribuir cumplimiento ERR del servidor a pruebas mock del frontend.

Consumir `errors[].Code`, `errors[].UserMessage`, `message`, `meta.RequestId` y diagnóstico disponible mediante los helpers existentes. Conservar el significado de cada campo. Priorizar el mensaje funcional y mantener la correlación para soporte sin mostrar detalles técnicos sensibles como mensaje principal. No registrar JWT, conexiones, SQL, stack traces, rutas absolutas ni contenido documental; preservar la sanitización existente.

Distinguir fallo del alta, fallo parcial del traspaso, respuesta incoherente y fallo de impresión. Conservar datos útiles sin inventar causas. No cambiar códigos/estados HTTP ni implementar un normalizador global para resolver este caso.

Si se descubre que hace falta cambiar el servidor, documentar el bloqueo concreto y preparar un alcance backend separado. Ese traspaso debe incluir ERR-01 a ERR-08, compatibilidad de consumidores y pruebas HTTP serializadas, propagación de causa, sanitización, correlación y Production con evidencia por requisito. No ampliar silenciosamente este prompt.

## TAREAS ATÓMICAS

| ID | Tarea | Verificación mínima |
|---|---|---|
| T1 | Contrastar contrato, consumidores, impresión y estado de limpieza; declarar archivos y dependencias. | Inventario de campos, ramas y fuentes con revisión del código vigente. |
| T2 | Clasificar continuidad confirmada en tipos/normalizador sin cambiar el contrato HTTP. | Pruebas de booleanos, identidades, casing y respuestas incompatibles/incompletas. |
| T3 | Implementar la rama de éxito y omitir recuperación/navegación documental en este caso. | Formulario muestra el mensaje y no monta workbench ni consulta un estado inexistente. |
| T4 | Separar la copia para impresión y reutilizar resolución por consecutivo. | PDF y proveedor reciben el radicado correcto sin un ID de estado artificial. |
| T5 | Coordinar impresión única, reimpresión y limpieza completa. | Dos registros sucesivos, respuestas tardías y fallo/cancelación de impresión sin doble POST. |
| T6 | Preservar identidad/correlación ante fallo parcial y evitar reenvío de alta. | Respuesta fallida con alta confirmada no ejecuta la rama de éxito ni borra su identidad. |
| T7 | Ejecutar regresiones focales, build y E2E real autorizada. | Resultados diferenciados entre mocks, navegador, HTTP, persistencia e impresión observada. |
| T8 | Documentar el SCRUM real y validar documentación local. | Enlaces, inventario, diagramas y evidencias coherentes con el código final. |

## PRUEBAS OBLIGATORIAS

Reutilizar Vitest, Testing Library y Playwright instalados. Hay pruebas existentes de `useRegistrarRadicacion`, `RadicacionForm`, `useRadicacionFormReset`, `useRotuloRadicacion`, `RotuloRadicacionModal` y `postRegistrationIntentPolicy`; extender las afectadas con aserciones de comportamiento. Verificar los scripts vigentes antes de ejecutar:

```text
npm.cmd test -- --run <archivos de pruebas afectados>
npm.cmd run build
npm.cmd run test:e2e -- <spec de esta funcionalidad>
```

No ejecutar placeholders literalmente. Registrar los comandos finales, resultado y versiones/commits revisados. No añadir trabajo a CI.

| Caso | Resultado que se debe comprobar |
|---|---|
| Traspaso confirmado con estado cero | Éxito Workflow, misma pantalla, sin workbench, sin navegación ni GET de recuperación documental provocado por esta rama. |
| Bandera ausente, falsa, cadena o identidad inválida | No se declara continuidad confirmada por coerción o por estado cero solamente; tratamiento explícito y sin repetir alta. |
| Rótulo sin estado | Se resuelve por consecutivo; nunca se pide `/rotulos/0/pdf`; PDF válido y datos del radicado correcto. |
| Limpieza mientras se prepara el PDF | La impresión conserva los datos anteriores y el formulario queda disponible sin heredar expediente, relaciones o campos. |
| Re-render, StrictMode y doble clic | Una mutación por envío y una impresión automática por alta confirmada. |
| Dos altas consecutivas autorizadas | Dos identidades distintas; cada una imprime su rótulo, sin reutilizar la clave cero/null ni intercambiar datos. |
| Respuestas fuera de orden | No repueblan el formulario ni reemplazan el rótulo de otra operación. |
| Error o cancelación de impresión | Registro conservado; reimpresión explícita del mismo consecutivo y cero POST adicionales. Un error del proveedor no dispara impresión de respaldo automática. |
| Fallo parcial o commit desconocido | Identidad/correlación conservadas; sin éxito completo, limpieza de éxito ni reenvío automático. |
| Modalidad con captura documental en Radicación | Se conserva su entrada al workbench y la impresión existente, sin duplicarla. |
| Modalidad de solo soporte documental | Se conserva su captura documental en Radicación, contexto, documentos y cierre existentes. |
| Pendiente, toma y estado activo | No se modifica su contrato ni se aplica esta salida por ausencia genérica de contexto. |

### E2E real, con resultados

1. Usar el equipo y la base de pruebas actuales. No introducir Docker ni otra base como sustituto. Identificar actor, plantilla y trámite candidato leyendo la configuración vigente; exigir `util_tipo_modulo_envio=1` y validar todas las demás precondiciones. No usar nombres de trámite como sustituto de sus IDs.
2. Obtener aprobación para cada mutación de negocio nueva conforme a la coordinación del usuario. No tomar, liberar, cerrar ni modificar radicados existentes para despejar el escenario sin autorización. Los registros históricos solo sirven como referencia de lectura.
3. Registrar mediante el formulario real de React y backend real, con datos autorizados. Capturar petición/respuesta sanitizada, consecutivo, IDs y correlación. Verificar un único POST; una E2E HTTP aislada no demuestra el comportamiento del formulario.
4. Comprobar mensaje, permanencia, ausencia de workbench, limpieza y disponibilidad para el siguiente documento. Observar que la rama no solicite estado activo para suplir un estado cero. Distinguir solicitudes independientes del arranque de la página.
5. Obtener el rótulo real por consecutivo y verificar contenido/identidad, datos persistidos y ejecución única del proveedor. Diferenciar impresión solicitada de impresión física; si el entorno automatizado no puede acreditar la segunda, registrar la confirmación manual del usuario o el límite.
6. Verificar persistencia en lectura: documento y tarea confirmados, vínculo con la tarea retornada y ausencia de la fila de estado de Radicación propia de esta modalidad. Contrastar propietario, actividad y marcadores con la configuración/backend; no asumir que todo usuario debe recibir idéntica actividad ni editar la base para hacer pasar el resultado.
7. Probar las otras modalidades afectadas con fixtures autorizados. No exigir terminar tareas ni cargar documentos ajenos al alcance. Para fallos usar pruebas controladas/inyección en el entorno de pruebas, nunca alterar productivamente el código o romper la base para provocarlos.
8. Conservar evidencia de la operación antes de cualquier reintento. Si hay timeout o resultado ambiguo, consultar primero la persistencia; no repetir el alta automáticamente. Separar E2E real de escenarios con interceptaciones/mocks y enumerar los pendientes.

## DOCUMENTACIÓN Y ENTREGA

Crear documentación de implementación en carpeta propia identificada por el SCRUM real, en el área de Radicación correspondiente de cada repositorio. En el coordinador usar `Docs/Radicacion/Tramite/Core/SCRUM-<ticket-real>-alta-continuidad-workflow/` después de asignar el ticket. No inventar un número ni acumular esta entrega en los antecedentes. La carpeta `Revision` contiene este prompt por solicitud del usuario; no es la carpeta final de implementación.

Adoptar `documentation-local-policy: v1` y aplicar DOC-01 a DOC-08 al cierre, con infraestructura local existente y análisis estructural apropiado a TypeScript. Inventariar el alcance real, funciones/tipos afectados, estados, contratos consumidos y casos de uso. Mantener diagramas requeridos y trazabilidad hacia código, incluyendo éxito, impresión, limpieza y fallos. Distinguir símbolos implementados, actores externos y elementos conceptuales. Validar sintaxis, referencias y firmas con herramientas compatibles; no afirmar que Roslyn valida TypeScript.

Conservar resultados, hashes y exclusiones de la validación documental local. No ampliar CI ni declarar cobertura completa si hay archivos o casos pendientes. Esa validación comprueba correspondencia estructural; no sustituye las pruebas funcionales ni prueba por sí sola la fidelidad total del comportamiento.

Entregar tabla de archivos y funciones con motivo de cada cambio; contrato HTTP consumido y evidencia; comandos/resultados de pruebas y build; registros de la E2E; evidencia de impresión y limpieza; regresiones cubiertas y límites pendientes. Preservar secretos y datos documentales en las evidencias.

## CRITERIOS DE ACEPTACIÓN

1. El traspaso confirmado se reconoce como éxito y se informa que debe gestionarse desde Workflow.
2. El usuario permanece en Radicación; no se abre el módulo Workflow ni el workbench documental para esta modalidad.
3. El rótulo corresponde al consecutivo confirmado, se imprime una sola vez automáticamente y puede reimprimirse sin repetir el registro.
4. La limpieza elimina datos de la operación anterior y no destruye la identidad necesaria para impresión/reimpresión; las respuestas tardías no contaminan una nueva operación.
5. No se exige un estado de Radicación inexistente ni se recupera otro estado del usuario para obtener contexto.
6. Los fallos de impresión y de traspaso se distinguen; un alta ya confirmada no se duplica para recuperarlos.
7. Las demás modalidades conservan su comportamiento con evidencia de regresión focal y E2E real según disponibilidad/autorización.
8. No se modifican contratos backend, configuración de trámites, datos históricos ni operaciones de Workflow desde esta entrega.

Este prompt autoriza su implementación cuando sea invocado como tarea; su redacción no ejecuta la funcionalidad, no acredita pruebas y no autoriza publicar, mergear ni registrar otro ticket en Jira automáticamente.
