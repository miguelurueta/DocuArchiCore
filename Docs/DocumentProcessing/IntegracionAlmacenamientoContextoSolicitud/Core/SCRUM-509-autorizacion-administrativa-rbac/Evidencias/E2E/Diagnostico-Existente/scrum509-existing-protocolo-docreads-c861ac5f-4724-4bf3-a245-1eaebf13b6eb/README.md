# Lecturas reales de PROTOCOLO — SCRUM-509

Ejecución con tres cuentas existentes y login normal, documentos 5006, 5007, 5009, MySQL docuarchi y API propia en Production. Sin JWT fabricado, clones ni escrituras de procesamiento/ACL/esquema. Los workers permanecieron deshabilitados y el host quedó detenido.

| Actor administrativo | IdUsuarioDa emitido | Capacidades Storage ADM | ACL según SELECT independiente | Texto / búsqueda HTTP |
|---|---|---|---|---|
| 141 | 4 | 3 | Permitida | 200 / 200 |
| 136 | 8 | 0 | Permitida | 200 / 200 |
| 140 | 3 | 0 | Denegada | 404 / 404 |

Resultado: 27 intercambios: tres logins normales, seis GET anónimos 401 y dieciocho GET autenticados (12 respuestas 200, 6 respuestas 404). GET no lleva cuerpo JSON. Los accesos permitidos devuelven availability=excluded/fragments=[] y búsqueda total=0/items=[]; no acreditan extracción ni contenido indexado. La cuenta 140 recibió STORAGE_PROCESSING_DOCUMENT_NOT_VISIBLE sin datos, conforme a su ACL persistida.

[Comandos reales](commands.json), [entradas](entradas-http.json), [salidas](salidas-http.json), [intercambios completos](intercambios-http.json), [SQL/ACL y documentos antes/después](resultado.json), [tablas antes](tablas-antes.json), [tablas después](tablas-despues.json), [Swagger recibido](swagger.json) y [hashes](manifiesto.json). Las filas de procesamiento comparadas y los metadatos de los tres documentos no cambiaron. La autenticación puede conservar su auditoría normal; no se afirma ausencia de toda escritura en la base.

El comando y sus tiempos de ejecución están conservados; no se capturaron duraciones individuales de petición. Esta evidencia cubre acceso y contrato sin índice, no pausa/política, retry/backfill/resume ni aceptación de extracción.
