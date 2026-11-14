# SCRUM-492 — Aceptación real de selecciones de Consulta Previa

La corrección de API pasó 23 solicitudes HTTP y 33 comprobaciones con API completa, login/JWT real y MySQL local existente. Runtime Production sobre la compilación Debug de la unidad entregada por el checkpoint development. No se utilizaron respuestas simuladas. Los controles y valores vienen del catálogo existente, no de valores distintos de documentos.

La estructura publica tipoPoblacion/GRUPOSOCIAL con cinco opciones y tipoRecepcion/MEDIORECEPCION con siete, Control=select y Operador=equals. Value es un ID del catálogo como string; Label su descripción. La política de equivalencias admite IDs/textos históricos inequívocos y rechaza ambigüedades sin modificar datos. Las pruebas controladas cubren descripciones repetidas; los catálogos reales inspeccionados no tenían duplicados.

## Resultado por opción real

Los IDs de esta tabla pertenecen al catálogo de la plantilla 67; los totales son documentos, no cantidad de opciones. Cada consulta también contrastó la identidad de las filas devueltas y su orden contra SQL independiente.

| Campo | Value | Total API | Total SQL | HTTP |
|---|---|---:|---:|---:|
| Tipo de Población | 12 | 256 | 256 | 200 |
| Tipo de Población | 43 | 78 | 78 | 200 |
| Tipo de Población | 44 | 23 | 23 | 200 |
| Tipo de Población | 45 | 0 | 0 | 200 |
| Tipo de Población | 46 | 2 | 2 | 200 |
| Tipo de Recepción | 6 | 129 | 129 | 200 |
| Tipo de Recepción | 7 | 292 | 292 | 200 |
| Tipo de Recepción | 8 | 52 | 52 | 200 |
| Tipo de Recepción | 9 | 2 | 2 | 200 |
| Tipo de Recepción | 79 | 79 | 79 | 200 |
| Tipo de Recepción | 80 | 0 | 0 | 200 |
| Tipo de Recepción | 81 | 47 | 47 | 200 |

Los filtros por texto histórico devolvieron el mismo total del grupo que su ID. Las selecciones vacías restauraron el total de 944. Las opciones sin documentos devolvieron 200 y total cero. El filtro combinado devolvió 76 documentos, coincidente con SQL. Un valor sin correspondencia y un operador no admitido conservaron errores 400; un campo desconocido conservó rechazo y sin JWT se obtuvo 401.

Se conservaron hashes de metadata, catálogos, IDs/valores de los dos campos en las filas comprobadas y secuencias. Este alcance no certifica toda la base ni concurrencia externa. El host propio quedó detenido y su puerto se comprobó cerrado.

La coincidencia con el catálogo no se presume para todo valor histórico: los datos sin equivalencia acreditada permanecen intactos y visibles en el listado sin filtros; no se inventan opciones ni se hace una migración para aumentar los conteos de selección.

## Evidencia y pendientes

- [Reporte real por caso](Evidencias/aceptacion-selects-reales.json): hashes, unidad de repositorios, correlaciones, SQL/oráculos observados y resultados sin credenciales ni contenido documental.
- [Regresión controlada de 153 pruebas](Evidencias/regresion-selects-controlada.json): incluye agrupación, IDs/textos, rechazo de ambigüedad y aislamiento. No es E2E real.
- [Defecto previo](03-Verificacion-Selects-Reales.md) y [baseline de 17 comprobaciones](Evidencias/verificacion-selects-reales.json): se conservan sus nueve fallos previos; no se reescriben como PASS.
- Ejecutar `node Tools/e2e-agent/run-scrum492-selects-real.cjs --live --current-test-db` con entorno local configurado y recibo development vigente.

La interacción visual de React tiene evidencia separada y no queda aprobada por estas solicitudes HTTP. La [matriz ERR HTTP Production controlada](Evidencias/http-production-selects-controlado.json) pasó sus 24 casos y forma parte de la regresión focal final de 153 pruebas. La revisión arquitectónica/LEG/DOC y los casos generales de plantilla histórica inactiva/tabla compartida siguen pendientes antes del cierre del SCRUM. La [interacción React](Evidencias/react-selects-intentos.json) está pendiente por una radicación activa de la cuenta disponible; se preserva la protección de la aplicación y no se alteran registros para habilitarla.
