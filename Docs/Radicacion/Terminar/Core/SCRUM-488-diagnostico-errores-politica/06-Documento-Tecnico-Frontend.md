# SCRUM-488 — Consumidor existente

El incremento agrega `meta.Metadata.Stage`, `Operation`, `TechnicalCode` y `TechnicalDetail` al GET de política. Conserva el envelope, nombres PascalCase de los DTOs, `errors[].Code`, `UserMessage`, `message`, HTTP y las tres modalidades. El diagnóstico interno de Models no se serializa en el DTO exitoso.

No se modificaron parser, Axios, componentes ni hooks React. Se inspeccionó el consumidor en `D:/imagenesda/React/DocuArchiCore.react/src/modules/radicacion/terminarTarea/`: parser, servicio, política de acciones, hook y componentes. Las seis suites vigentes pasan, 182 pruebas sin omitidos; el reporte está en [react.json](evidencias/react.json). Las 28 pruebas HTTP .NET observan el contrato serializado que recibe el consumidor.

El detalle sanitizado se observa en Network. No se promete impresión automática en Console: requeriría comportamiento frontend adicional, fuera de este alcance. Ni las pruebas de componentes ni el host HTTP con dobles sustituyen la corrida live/navegador.


Ampliación autorizada por el usuario: `errors[].UserMessage` explica la condición tipada comprobada e indica el siguiente paso. Se conserva el mensaje genérico del catálogo cuando falta un diagnóstico reconocido. Los textos usan constantes controladas; no incluyen SQL, nombres ajenos ni datos del proveedor. `message`, `errors[].Message`, códigos, HTTP y estructura permanecen compatibles. Véase [mensajes detallados](12-Mensajes-Funcionales-Detallados.md).
