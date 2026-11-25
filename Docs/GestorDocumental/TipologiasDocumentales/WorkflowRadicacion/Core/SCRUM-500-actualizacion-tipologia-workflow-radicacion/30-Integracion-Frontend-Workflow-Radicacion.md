# Integración frontend — actualización de tipología WF/RA

Guía de consumo del PATCH implementado en SCRUM-500. Complementa el [contrato HTTP completo](06-Contrato-HTTP.md), los [casos y revisión de frontera](28-Casos-De-Uso-Y-Revision-HTTP.md) y el [traspaso](09-Traspaso-Repositorios.md). Está contrastada con `D:/imagenesda/React/DocuArchiCore.react/src`; documenta cómo integrar la acción, **todavía no implementada en React**. No acredita una E2E de interfaz ni publicación de la API.

## Archivos existentes y punto de integración

Las rutas de esta tabla son relativas a `src` del frontend inspeccionado.

| Archivo existente | Uso en la integración |
|---|---|
| `api/Clienteaxios.ts` | Cliente HTTP compartido; incorpora el Bearer de la sesión y conserva el rechazo HTTP original. Reutilizarlo para PATCH |
| `modules/documentalWorkbench/types/documentalWorkbench.types.ts` | `DocumentalBusinessContext` conserva gabinete, `sourceModule` y `queryIntent`; la intención identifica tarea/ruta/radicado y modo WF |
| `modules/documentalWorkbench/adapters/listaDocumentosTable.mapper.ts` | Construye filas y sus `values`/`meta`; su `row.id` puede ser un identificador de presentación generado |
| `modules/documentalWorkbench/adapters/documentosAction.mapper.ts` | Ejemplo existente de extracción de identidades de fila; devuelve un contrato de acciones del listado, **no** el body de este PATCH |
| `modules/documentalWorkbench/ports/documentalDataSource.port.ts` | Puerto existente de carga y acciones; un futuro manejador puede coordinar la acción con su consumidor sin modificar upload/delete |
| `modules/documentalWorkbench/hooks/useDocumentalTableController.ts` | Expone `loadInitial()` para recuperar el listado autoritativo tras guardar |
| `modules/documentalWorkbench/components/DocumentalWorkbench.tsx` | Acepta `refreshKey`; cambiarlo dispara una nueva carga del consumidor que ya use este componente |
| `modules/radicacion/components/documentos/RadicacionDocumentosPanel.tsx` | Panel RA real; usa el controller compartido y construye `queryIntent.intent=RADICACION`. Punto de conexión de la acción en RA |
| `modules/radicacion/context/RadicacionDocumentosContext.tsx` | Conserva gabinete, consecutivo y referencias del documento radicado desde el contexto canónico de Radicación |
| `modules/radicacion/adapters/documentalOperationalTipo.mapper.ts` | Convierte la dirección de Radicación al `tipo` operacional entrante/saliente |
| `modules/gestionCorrespondencia/services/tipologiasDocumentalesWorkflow.service.ts` | Carga el catálogo WF existente mediante GET V2 |
| `modules/almacenamientoDocumental/services/tipologiasDocumentalesV2.service.ts` y `types/tipologiasDocumentalesV2.types.ts` | GET V2 y opciones normalizadas `id/descripcion/obligatorio/unico`; el consumidor RA usa su trámite y dirección |
| `app/auth/Infraestructura/authClaimsAdapter.ts` | Adaptadores de permisos de sesión y `hasPermissionClaim`; la UI no inventa capacidades |
| `shared/api/appResponseError.ts` y `appResponseDiagnostic.ts` | Lectura de Code, UserMessage y RequestId y diagnóstico sanitizado; reutilizar sus helpers |

Propuesta de implementación frontend: colocar los tipos del nuevo comando, su mapper de contexto/fila y un servicio de PATCH en el módulo documental compartido, y conectarlos desde cada consumidor WF/RA. Esos archivos nuevos no existen todavía. Mantener la lógica de contexto fuera de los componentes visuales y la lógica SQL/XML exclusivamente en backend. No reenviar esta operación al endpoint genérico de acciones del listado ni al de almacenamiento.

## Contexto y mapeo al contrato de escritura

`sourceModule` sirve como discriminador del consumidor, pero no acredita acceso ni basta para decidir todos los modos. Usar una allowlist explícita del módulo y la intención del contexto; comprobar que son coherentes. La intención de consulta por sí sola tampoco concede capacidad de escritura.

| Entrada del frontend | Destino en PATCH / regla |
|---|---|
| Documento canónico de la fila | `{idDocumento}` de la ruta: ID del documento dentro del gabinete |
| `context.nombreGabinete` y gabinete acreditado de la fila | `NombreGabinete`; deben referirse al mismo gabinete. Contradicción local: no enviar |
| `sourceModule=WORKFLOW` y `queryIntent.intent=WORKFLOW`, modo `WORKFLOW_INBOX` | `Contexto: WORKFLOW`, sujeto a autorización WF vigente del servidor |
| `queryIntent.idTareaWorkflow` | `IdTareaWf`, obligatorio en WF |
| `queryIntent.idRutaWorkflow` | `IdRutaWf`, hint opcional para el PATCH, aunque el contrato de consulta frontend actual exige ruta |
| `queryIntent.radicado` | `Radicado`; obligatorio para RA, opcional en WF y siempre consistente con el contexto |
| `sourceModule=RADICACION` y `queryIntent.intent=RADICACION` | `Contexto: RADICACION`; no convertir una intención `CONSULTA` en escritura por compartir radicado |
| `queryIntent.tipo` operacional | `Tipo: entrante/saliente`, opcional solo en RA. Si se omite, el servidor debe resolver un candidato único |
| `opcion.id` del catálogo normalizado | `IdTipologiaDocumental`: ID público de la tipología, no ID de regla |
| Acción explícita «Quitar tipología» | `IdTipologiaDocumental: null`; la retirada debe estar permitida por la política del servidor |

No serializar el objeto de contexto ni el plan de consulta con spread. El PATCH **no admite** `SourceModule`, `ResolutionSource`, `WorkflowAccessMode`, `VersionContrato`, `IdTipoTramite`, `TipoPlantillaTramite`, clasificación, nombres de catálogo, usuario o alias. Construir un body nuevo con la allowlist de [06](06-Contrato-HTTP.md). La selección debe aparecer siempre: `undefined` se omite al serializar y ocasiona 400; no convertirlo implícitamente a null.

El GET V2 usa `versionContrato: 2`; WF recibe `idTareaWf/idRutaWf`, y RA recibe `idTipoTramite/tipoPlantillaTramite` del contexto canónico. El PATCH RA recibe **radicado/gabinete**, con `Tipo` operacional opcional, y resuelve el trámite en servidor. No copiar los parámetros GET al PATCH. Ni `obligatorio` de una opción ni una lista vacía acreditan por sí solos que esté permitida la retirada; no confundir la regla de una opción con la política general de null.

## Identidad del documento

Buscar el ID canónico en los campos acreditados por el listado (`values.IdDocumento`, `values.IDDOCUMENTO` o `meta.IdDocumento`) y verificar su correspondencia con el gabinete/contexto. El mapper existente de acciones muestra estas ubicaciones, pero acepta números finitos: el mapper de este comando también debe exigir entero positivo y precisión segura.

`row.id/RowId` puede tener formato generado y no es autoridad documental. Tampoco sustituir el ID del gabinete por `IdRegistroProduccionDocumental`, un ID de respuesta, de versión o de nodo. `DocumentId`/`IdAlmacen` solo se pueden usar cuando el contrato de ese listado demuestre que designan el mismo documento de gabinete; no incorporar un fallback indiscriminado por ser numéricos. Si falta la identidad canónica o hay identidades contradictorias, no habilitar la acción hasta resolverlas mediante la fuente existente.

Los IDs del backend admiten long; JavaScript no representa exactamente todos sus valores. Mantener como texto decimal el ID de ruta cuando llegue así del contrato y verificar rango positivo de 64 bits sin redondearlo. Para IDs numéricos del body exigir `Number.isSafeInteger`, positivos y dentro de los rangos publicados; no convertir un string grande con `Number()` ni enviarlo entre comillas: el PATCH rechaza strings numéricos. Si el catálogo/contexto entrega un ID fuera del rango seguro, detener la operación y resolver la compatibilidad de representación antes de escribir.

## Peticiones HTTP

Ruta: `PATCH /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/{idDocumento}`. Usar `Content-Type: application/json`, `Accept: application/json` y el cliente de sesión existente. Los IDs de los ejemplos siguientes son ficticios; no constituyen instrucciones para ejecutar sobre datos reales.

Workflow, seleccionar una tipología:

```json
{
  "Contexto": "WORKFLOW",
  "NombreGabinete": "gabinete_ejemplo",
  "IdTareaWf": 901,
  "IdRutaWf": 12,
  "Radicado": "RAD-EJEMPLO-001",
  "IdTipologiaDocumental": 45
}
```

Radicación, seleccionar una tipología:

```json
{
  "Contexto": "RADICACION",
  "NombreGabinete": "gabinete_ejemplo",
  "Radicado": "RAD-EJEMPLO-002",
  "Tipo": "entrante",
  "IdTipologiaDocumental": 44
}
```

Para solicitar retirada, conservar el contexto anterior y enviar `"IdTipologiaDocumental": null`. RA no envía tarea/ruta WF con valor y WF no envía Tipo con valor. Nombres PascalCase publicados; no duplicar una propiedad con variantes de mayúsculas.

Esquema de uso **a implementar** en un servicio del módulo compartido; `idDocumentoCanonico` y `solicitudValidada` proceden del mapper nuevo, no de `row.id` ni de un formulario arbitrario:

```ts
import clienteApi from "../../../api/Clienteaxios";

const respuesta = await clienteApi.patch<unknown>(
  `/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/${encodeURIComponent(idDocumentoCanonico)}`,
  solicitudValidada,
  { headers: { Accept: "application/json", "Content-Type": "application/json" } },
);
// Validar respuesta.data como AppResponses del comando antes de actualizar la UI.
```

El interceptor actual añade Authorization y conserva el error HTTP original. No añadir un segundo gestor de tokens ni un reintento automático del PATCH. La cancelación o timeout del cliente no demuestra rollback; el servidor puede haber aplicado el cambio.

## Permisos y comportamiento de la interfaz

Exigir en la sesión `wf.documentos.cambiar-tipologia` para WF o `ra.documentos.cambiar-tipologia` para RA, con los adaptadores de claims existentes. `permissionContext.codigoImpl` identifica permisos del visor y no reemplaza esa capacidad. Los permisos de otros módulos no habilitan la acción. Tras cambiar un flag persistido se necesita una sesión emitida/renovada que lo refleje; no fabricar el claim en React.

Mostrar la acción para un documento existente con contexto coherente y permiso. Abrir el selector con su tipología actual y cargar el catálogo del contexto. No filtrar opciones por la serie/subserie actual: la regla puede permitir otra clasificación. La tipología actual puede no pertenecer al catálogo vigente; conservar su etiqueta como dato actual sin inventar una opción elegible. No bloquear la acción por ausencia legítima de expediente.

Guardar solo después de una selección explícita o una retirada explícita. Mantener estado pendiente y evitar dos envíos simultáneos para el documento. Vincular el resultado al documento/contexto que originó la petición para que un cambio de fila/tarea durante la espera no aplique una respuesta antigua sobre otra fila. La UI no escribe expediente, inventario, índice ni XML y no incorpora documentos por este recorrido.

## Éxito y refresco

Comprobar HTTP 200, `success=true` y `data` con identidad/contexto coherentes. El resultado es `AppResponses<ActualizarTipologiaDocumentalResponseDto>`, **no** el arreglo del catálogo GET. Contiene `IdDocumento`, `NombreGabinete`, `IdRegistroProduccionDocumental`, `Contexto`, `CambioAplicado` y `Clasificacion` con ocho campos de área/serie/subserie/tipología. Ver ejemplo completo en [06](06-Contrato-HTTP.md).

Usar `Clasificacion` de la respuesta; el servidor decide y acredita los valores. Un cambio positivo puede modificar área/serie/subserie además de tipología. No mostrar únicamente el nombre elegido mientras se conservan columnas antiguas. En retirada, `IdTipologiaDocumental` y `DescripcionTipologia` vienen null presentes y la clasificación restante se conserva.

Con `CambioAplicado=true`, informar que se actualizó; con false, informar «La clasificación ya estaba actualizada» sin tratarlo como fallo. En ambos casos recuperar el listado con `table.loadInitial()` o el mecanismo `refreshKey` existente del consumidor y conservar selección por identidad canónica cuando siga visible. Una clasificación nueva puede cambiar agrupación, filtros o posición: no prometer que la fila permanecerá en el mismo nodo.

Si el PATCH fue correcto y falla el refresco, mantener el resultado de guardado confirmado y mostrar el error de recarga por separado. Reintentar la **consulta**, no repetir el PATCH para corregir la pantalla. La respuesta de otra fila/contexto o una forma JSON inesperada exige reconciliar mediante lectura; no inventar un éxito local.

## Errores, correlación y reintentos

En rechazo Axios, leer `error.response.status` y `error.response.data`. Reutilizar `getAppResponseErrorCode`, `getAppResponseRequestId` y `getUserVisibleAppResponseMessage` de `shared/api/appResponseError.ts`; mostrar `errors[].UserMessage` seguro y conservar Code/RequestId para soporte. `message` del backend contiene el código estable de error, no una frase de éxito. Diagnóstico mediante helpers sanitizados existentes, sin imprimir tokens, payloads documentales ni errores crudos.

| Resultado | Tratamiento frontend |
|---|---|
| 400 / REQUEST-INVALID | Revisar body, selección presente, rangos y campos por contexto; no repetir sin corregir |
| 401 / AUTH-REQUIRED | Aplicar el flujo de autenticación existente; exigir una nueva acción explícita después de resolver la sesión |
| 403 / ACCESS-DENIED | Informar falta de acceso; no cambiar módulo, identidad o tarea para reintentar |
| 404 / CONTEXT-NOT-FOUND o DOCUMENT-NOT-FOUND | Recargar/invalidar el recurso seleccionado; no crear documento ni inventario |
| 406 o 415 | Corregir Accept/Content-Type del cliente |
| 409 / CONCURRENT-CHANGE o CONTEXT-MISMATCH | Recargar contexto/fila y pedir revisar la selección antes de una nueva confirmación |
| Otros 409 | Mostrar la restricción concreta: inventario, regla, obligatoriedad, unicidad, firma, expediente o relación. No convertir ausencia legítima de expediente en un rechazo local |
| 500 / PERSISTENCE-FAILED | El servidor acredita reversión para ese código; mostrar fallo y permitir revisar/consultar. No repetir automáticamente |
| 500 / RECOVERY-PENDING | Resultado pendiente de reconciliación; impedir reenvíos incompatibles, conservar RequestId y recuperar estado mediante lectura/soporte |
| Timeout, corte de red o cancelación | Resultado desconocido para el cliente; no asumir que nada cambió ni que ocurrió éxito. Reconciliar mediante lectura y soporte si persiste incertidumbre |

Los nombres abreviados de esta tabla llevan el prefijo `TIPDOC-UPD-`; el catálogo exacto está en [06](06-Contrato-HTTP.md). `meta.Metadata` expone Stage, Operation, TechnicalCode y TechnicalDetail seguros también en Production; no sustituye al mensaje funcional. Stage/Operation/TechnicalCode pueden ser null. No existe una clave de idempotencia publicada ni un endpoint nuevo de sondeo de recuperación; una lectura de estado tampoco autoriza por sí sola a repetir una mutación cuyo resultado sigue incierto. Network conserva la respuesta pública; los logs de consola dependen de los controles de diagnóstico del frontend y no se prometen activos en Production.

## Gestión Respuesta y otros módulos

`GestionRespuestaDocumentosProvider` conserva tarea/ruta/radicado/respuesta/gabinete. `GestionRespuestaDocumentosWorkbenchSharedAdapter` produce `sourceModule: WORKFLOW`, `queryIntent.intent: WORKFLOW` y `workflowAccessMode: GESTION_RESPUESTA`, y usa `documentosRefreshKey`. Esto identifica su procedencia, **no habilita el PATCH actual para su política específica**. No borrar el modo ni forzar WORKFLOW_INBOX para pasar la autorización.

La acción nueva debe quedar deshabilitada/no conectada en ese modo hasta su ticket dependiente. El catálogo GET de Gestión Respuesta sigue siendo válido para sus usos existentes, pero la política de escritura necesita el contrato y las comprobaciones de [26](26-Refinamiento-Propuesto-Gestion-Respuesta-Workflow.md). No enviar `WorkflowAccessMode` al PATCH vigente: se rechaza como campo desconocido. Tampoco integrar por esta guía Producción, Migración, un borrador del editor HTML o un archivo que aún no tiene documento/inventario.

## Verificación para implementar en React

Casos propuestos, **sin ejecución frontend en este cierre documental**:

1. Mapper WF/RA correcto; rechazo de modo GR/CONSULTA, contexto contradictorio, ID visual, identidad ausente y números inseguros. Body con allowlist, selección positiva/null y omisión inválida; sin copiar parámetros GET.
2. Transporte PATCH con ruta canónica, cliente de sesión, headers y normalización de 200 true/false, null y errores HTTP. No generar una segunda petición por un error ni por recarga fallida.
3. Permisos por módulo, selector basado en catálogo correcto, cambio de serie/subserie, retirada condicionada, doble clic, respuesta obsoleta y actualización de todas las columnas/agrupaciones.
4. Code/UserMessage/RequestId, 401/403/404/409/500, RECOVERY-PENDING, timeout y diagnóstico sanitizado en Production sin prometer consola habilitada.
5. Después de implementar y desplegar coordinadamente, E2E real de interfaz con datos acordados y supervisión del usuario: una mutación por escenario y resultado visible más comprobación independiente de backend/SQL/XML cuando aplique. Las E2E de API previas no certifican la UI.

Aplicar [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) al consumidor y compatibilidad del diagnóstico, [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) al traspaso documental y [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) si el ticket requiere modificar C# en repos hermanos. No cerrar esas revisiones ni afirmar implementación por disponer de esta guía. Fuentes inspeccionadas, hashes y resultado de revalidación documental se conservan en las evidencias 259..261.
