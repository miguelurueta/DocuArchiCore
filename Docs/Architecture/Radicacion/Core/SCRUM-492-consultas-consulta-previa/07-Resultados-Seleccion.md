# SCRUM-492 — Aceptación real de selecciones de Consulta Previa

La corrección de API pasó 23 solicitudes HTTP y 33 comprobaciones con API completa, login/JWT real y MySQL local existente. Runtime Production sobre la compilación Debug de la unidad entregada por el checkpoint development. No se utilizaron respuestas simuladas. Los controles y valores vienen del catálogo existente, no de valores distintos de documentos.

La estructura publica tipoPoblacion/GRUPOSOCIAL con cinco opciones y tipoRecepcion/MEDIORECEPCION con siete, Control=select y Operador=equals. Value es un ID del catálogo como string; Label su descripción. La política de equivalencias admite IDs/textos históricos inequívocos y rechaza ambigüedades sin modificar datos. Las pruebas controladas cubren descripciones repetidas; los catálogos reales inspeccionados no tenían duplicados.

## Resultado por opción real

Los IDs de esta tabla pertenecen al catálogo de la plantilla 67; los totales son documentos, no cantidad de opciones. Cada consulta también contrastó la identidad de las filas devueltas y su orden contra SQL independiente.

| Campo | Value | Total API | Total SQL | HTTP |
|---|---|---:|---:|---:|
| Tipo de Población | 12 | 257 | 257 | 200 |
| Tipo de Población | 43 | 79 | 79 | 200 |
| Tipo de Población | 44 | 23 | 23 | 200 |
| Tipo de Población | 45 | 0 | 0 | 200 |
| Tipo de Población | 46 | 2 | 2 | 200 |
| Tipo de Recepción | 6 | 130 | 130 | 200 |
| Tipo de Recepción | 7 | 292 | 292 | 200 |
| Tipo de Recepción | 8 | 53 | 53 | 200 |
| Tipo de Recepción | 9 | 2 | 2 | 200 |
| Tipo de Recepción | 79 | 79 | 79 | 200 |
| Tipo de Recepción | 80 | 0 | 0 | 200 |
| Tipo de Recepción | 81 | 47 | 47 | 200 |

Los filtros por texto histórico devolvieron el mismo total del grupo que su ID. Las selecciones vacías restauraron el total de 946. Las opciones sin documentos devolvieron 200 y total cero. El filtro combinado devolvió 77 documentos, coincidente con SQL. Un valor sin correspondencia y un operador no admitido conservaron errores 400; un campo desconocido conservó rechazo y sin JWT se obtuvo 401.

Se conservaron hashes de metadata, catálogos, IDs/valores de los dos campos en las filas comprobadas y secuencias. Este alcance no certifica toda la base ni concurrencia externa. El host propio quedó detenido y su puerto se comprobó cerrado.

La coincidencia con el catálogo no se presume para todo valor histórico: los datos sin equivalencia acreditada permanecen intactos y visibles en el listado sin filtros; no se inventan opciones ni se hace una migración para aumentar los conteos de selección.

## Evidencia y pendientes

- [Reporte real por caso](Evidencias/aceptacion-selects-reales.json): hashes, unidad de repositorios, correlaciones, SQL/oráculos observados y resultados sin credenciales ni contenido documental.
- [Regresión controlada de 161 pruebas](Evidencias/regresion-selects-controlada.json): incluye agrupación, IDs/textos, rechazo de ambigüedad y aislamiento. No es E2E real.
- [Defecto previo](03-Verificacion-Selects-Reales.md) y [baseline de 17 comprobaciones](Evidencias/verificacion-selects-reales.json): se conservan sus nueve fallos previos; no se reescriben como PASS.
- Ejecutar `node Tools/e2e-agent/run-scrum492-selects-real.cjs --live --current-test-db` con entorno local configurado y recibo development vigente.

La implementación frontend fue descartada de SCRUM-492 por el usuario y su aceptación corresponde a un trabajo separado. El experimento React 15/15 fue revertido; sus resultados se conservan como historial, sin aprobación vigente. El fallo contains/equals y el contrato están en [FE-06](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md), entregado por el PR documental #777 ya mergeado. La API real 23/33 y las pruebas backend mantienen su alcance propio; el merge del prompt no integra ni cierra la implementación backend.
