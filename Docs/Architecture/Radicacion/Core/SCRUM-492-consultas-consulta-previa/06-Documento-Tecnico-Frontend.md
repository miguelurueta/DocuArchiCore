# SCRUM-492 — Integración frontend

La opción afectada es **Consulta Previa de Radicados**, tanto su tabla como detalle y sugerencias configuradas. No se requiere cambiar la URL de API ni crear un DTO en React. Se conservan contratos [documentados aquí](05-Contratos-Api.md) y las acciones de AppTable.

El total y las sugerencias pueden aumentar: ahora la tabla se obtiene desde la configuración de la plantilla y la modalidad documental no excluye registros. La dirección sigue siendo `entrante`/`saliente`. En estructura saliente no se publica el fijo `cargoDestinatario`, pues ese rol no corresponde a `CARGO_REMITENTE`. Los componentes que renderizan metadata deben respetar los campos efectivamente publicados y su visibilidad.

Un documento del listado puede tener una referencia histórica ausente o inconsistente. Detalle contrasta el índice y no inventa una identidad usando la fila del listado. Conservar el error funcional y `RequestId` permite identificar ese caso para revisión de datos. No se propone reparar automáticamente ni ocultar el error.

En Network, una lectura fallida ofrece `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail` seguros. Este cambio backend no promete escribir esos campos en Console: su visualización depende del cliente. Se mantienen `message` y `errors[].UserMessage`; no debe tratarse `TechnicalCode` como sustituto de `errors[].Code`.

El problema previo de archivos PDF de aproximadamente 800 MB pertenece al visor documental y no se resuelve en SCRUM-492. La corrección de copia entre direcciones/referencias especiales corresponde al alcance posterior BE-04; el autocomplete general corresponde a BE-05.

## Trabajo React separado

Se detectó que el mapper descarta Operador de estructura. Por instrucción del usuario se revirtieron los tres archivos afectados y el commit aislado. La corrección sólo se prepara en [FE-06](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md); no se implementa desde este SCRUM backend ni se declara integración vigente por una prueba retirada.
