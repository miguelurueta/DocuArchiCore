# Preparación documental de la composición de entrega

Fecha: 2026-11-18. Estado del SCRUM: 61/63; siguen pendientes publicación con gates y merge/cierre. No se declara CI remoto aprobado ni se modifica la lógica de la aplicación.

## Trabajo completado

Se integraron la documentación, el inventario semántico, los diagramas y el esquema TXT en la copia local aislada de entrega. Se compararon los 81 archivos de fuente inventariados con esa composición: nueve diferían respecto del código de trabajo principal. No se copiaron esas diferencias sobre las bibliotecas de entrega para forzar un resultado.

La entrega conserva el contrato publicado: `EMAIL_COMPANY_REQUIRED`, `CancellationToken` opcional y la sobrecarga histórica de `IServiceDespachoCorreo`. Conserva también los diagnósticos de repositorio y el motor transaccional preparados. En esta composición `InsertDispatchAtomicAsync` delega al método con adjuntos usando una lista vacía; no existe el helper `InsertRelatedCoreAsync` que aparece en el código de trabajo. Se actualizaron las referencias de la copia documental aislada para expresar esa realidad.

Los nueve archivos de `Diagramas` del proyecto principal conservan sus hashes. En la copia de entrega solo se ajustó, respecto de la copia documental recién generada, la firma opcional de la secuencia HTTP. El inventario de entrega contiene 81 archivos y 1.033 entradas por archivo; el TXT conserva 51 referencias existentes y 36 mapeos HTTP. Estos números no se mezclan con los del código de trabajo principal.

## Pruebas e integración

- Composición preparada: 28 pruebas .NET documentales aprobadas y 37 pruebas Node aprobadas, cero fallidas.
- Proyecto principal: las diez pruebas del nuevo contrato arquitectónico/documental siguen aprobadas después del ajuste de compatibilidad con CI.
- La prueba semántica ahora respeta `SCRUM244_SATELLITE_ROOT`: puede comparar la documentación sometida con las bibliotecas reconstruidas, sin exigir que estén junto al checkout principal. El proyecto de pruebas preparado conserva `-p:SatelliteRoot`.
- Se conservaron las protecciones existentes de los workflows: selección de manifest por ticket, rutas largas, manejo de credenciales del checkout, validaciones de otros SCRUM y attestations. El cambio documental no elimina sus jobs.

Las pruebas funcionales anteriores de la composición preparada son evidencia separada; este cambio no modifica sus fuentes de aplicación ni las declara reejecutadas.

## Comprobación real de GitHub

Los seis PRs continúan privados, abiertos y en borrador. Se consultó su estado actual y se solicitó un nuevo reintento del workflow existente sobre el SHA remoto previamente publicado. El intento **3** de la ejecución **43987157185** falló antes de ejecutar pasos. GitHub mantiene la anotación de pagos fallidos o necesidad de aumentar el límite de gasto.

Ejecución: https://github.com/miguelurueta/DocuArchiCore/actions/runs/43987157185

Este reintento comprueba disponibilidad de CI para el head remoto anterior; no valida los commits locales nuevos. No se cambiaron facturación, visibilidad ni referencias remotas, y no se realizaron merges.

## Pendientes para cerrar

Habilitar una vía operativa de CI; publicar la composición local definitiva; obtener revisión vigente y resultados sobre sus SHAs reales; ejecutar los gates, integrar PRs y después cerrar Jira/archivar. Las copias filtradas de historial continúan como propuestas locales: no se aplica una reescritura masiva ni se declara saneado el historial remoto por haber revisado una copia.

La evidencia de esta preparación está en `Evidencias/documentation-delivery/validation.json`. La preparación local facilita retomar publicación; no equivale a completar 8.4 ni 8.5.


Commit local de documentación validada: `7740d721e81920d3fe4dcf90f036fb14849f8d40`, sobre el runtime previamente preparado `5232dc678797c5ba81f3ed455291495f1fabf942`. Es un commit real local; no está publicado ni aprobado por CI remoto.
