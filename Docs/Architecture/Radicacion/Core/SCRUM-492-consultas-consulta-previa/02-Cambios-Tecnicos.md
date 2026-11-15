# SCRUM-492 — Cambios implementados y límites de revisión

Consulta Previa adopta la resolución documental de [SCRUM-491](../SCRUM-491-resolucion-documental-compartida/Traspaso-BE02-BE05.md). Este documento describe el código local implementado; no declara terminada la aceptación ni aprobada la revisión arquitectónica. La captura previa permanece en [01-Baseline-Real.md](01-Baseline-Real.md).

## Recorrido de lectura

Query y autocomplete resuelven una vez la plantilla explícita y contrastan su dirección con `tipo`. Los planes internos llevan `PlantillaDocumentalRadicacion` y el alias autenticado; el repositorio utiliza su tabla. Detalle resuelve primero el consecutivo completo contra índice, configuración y fila documental. Después compara plantilla/dirección con la solicitud. Una identidad válida de otra plantilla da 404; una contradicción entre componentes de identidad conserva fallo técnico.

`FuenteDocumentalConsultaPreviaRepository` acredita el contexto y valida las columnas del plan contra `INFORMATION_SCHEMA.COLUMNS` en el alias actual. Los nombres físicos provienen del backend y se validan como identificadores simples; los valores de consultas permanecen parametrizados. No hay caché global por ID de plantilla. Un llamador interno sin contexto sólo puede resolver mediante la capacidad backend; una composición incompleta falla explícitamente.

Query usa la misma tabla, predicados y parámetros para filas y COUNT. Paginación y orden se aplican sólo a las filas. Se eliminó el filtro por modalidad: `Tipo_radicado_plantilla` no representa dirección. Detalle delimita por ID documental, plantilla y consecutivo, solicita hasta dos coincidencias y rechaza ambigüedad. Autocomplete conserva distintas, orden, límite+1, HasMore y búsqueda por contenido, sin COUNT.

La dirección pública se proyecta desde el contexto normalizado, sin exigir la columna física redundante `TipoRadicado`. Estructura conserva `cargoDestinatario` como fijo entrante y lo omite como fijo saliente; `CARGO_REMITENTE` no se renombra a destinatario. Los campos dinámicos siguen sujetos a configuración, visibilidad y whitelist. Si un campo realmente publicado/solicitado no existe, se informa incompatibilidad; no se rellena silenciosamente con null.

## Errores y recursos

Los resultados fallidos del motor conservan `Cause` mediante `DatabaseOperationDiagnostics`. Las cuatro acciones HTTP de lectura —estructura, query, detalle y autocomplete— proyectan metadata segura `Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail`. Se mantienen catálogo, códigos, mensajes funcionales y resolución HTTP existentes. Los motivos compartidos se adaptan al catálogo del consumidor; no se copia ciegamente `SuggestedHttpStatus`.

La causa no se serializa. Una asociación por identidad del objeto de respuesta, limitada a la fábrica scoped, conserva la captura entre estructura y consumidor. Los logs contienen correlación, operación, código funcional, estado, duración y actor conocido, sin excepción cruda ni SQL/contenido documental. Los fallos secundarios de logging/liberación no reemplazan la causa principal.

La cancelación se observa entre etapas y antes/después del motor legado; ese motor no recibe token para interrumpir SQL ya enviado. La consulta de metadata sí recibe token. Las conexiones propias de metadata se liberan; no se añaden escrituras ni locks documentales.

## Unidad local y verificación

| Repositorio | Commit local previo a aceptación |
|---|---|
| MiApp.Models | `0283ef463cea311ad8b81b489c0a85bf372bb621` |
| MiApp.Repository | `65ca4150a86898ce48126ef4ac1f2fccba7c6e5c` |
| MiApp.Services | `23ae283ea66d8be7fbe4a88e010f6df134662a01` |
| DocuArchi.Api | `f28104d1aad85c16c26510e7b0dc9838cd140843` |
| DocuArchiCore | `7e3d3a37578cb2b1e4e2fd1e9e114a7e5c096414` |

DTOs y Abstractions no tienen cambio funcional. El checkpoint development compiló la solución de los siete repositorios. Las [104 pruebas focales controladas](Evidencias/regresion-controlada.json) pasaron; no se presentan como E2E real. La aceptación con API/JWT/MySQL existentes se registra aparte, conservando intentos fallidos y datos faltantes. La revisión semántica LEG y la matriz ERR HTTP Production se actualizaron en esta carpeta; la documentación y revisión global aún requieren cierre. Esta tabla conserva el snapshot inicial; la unidad actual y la evidencia ampliada se identifican en 07-Resultados-Seleccion.md y los reportes de revisión.

## Alcance excluido

No se cambian rutas ni DTOs públicos. React permanece sin esos cambios: la corrección se retiró y se prepara por separado en FE-06; véase 08-Correccion-Operador-React.md. Se conserva el límite público de 60 caracteres; la capacidad interna de 120 no lo amplía. No se modifican persistencia de copia, anexado, relación, referencias especiales de BE-04 ni el autocomplete general de BE-05. No se reparan índices históricos para conseguir una prueba positiva. La prueba del documento saliente 449 encontró ausencia de referencia en el índice y se conserva como hallazgo de datos, separado del listado correcto.
