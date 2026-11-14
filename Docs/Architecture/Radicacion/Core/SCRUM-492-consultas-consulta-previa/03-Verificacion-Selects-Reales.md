# SCRUM-492 — Verificación real de campos de selección

La verificación ejecutó nueve solicitudes HTTP y 17 comprobaciones contra la API completa en Production, con login/JWT real y MySQL local existente. Ocho comprobaciones pasaron y nueve fallaron. El resultado confirma el defecto previo a su corrección; no aprueba los desplegables ni declara completado SCRUM-492. No se ejecutó navegación de React.

Evidencia de ejecución, commits de los siete repositorios, hash de la API, correlaciones y comprobaciones: [verificacion-selects-reales.json](Evidencias/verificacion-selects-reales.json). Comando ejecutado: `node .tmp/scrum492-verificar-selects.cjs`.

## Resultados por campo de la plantilla 67

| Comprobación | Tipo de Población | Tipo de Recepción |
|---|---|---|
| Columna persistida | GRUPOSOCIAL | MEDIORECEPCION |
| Configuración visible SELECCION | Sí | Sí |
| Opciones en catálogo existente | 5 | 7 |
| Documentos con valor no vacío | 359 | 761 |
| Canónico esperado | tipoPoblacion | tipoRecepcion |
| Canónico publicado | gruposocial | mediorecepcion |
| Control publicado | text | text |
| Opciones publicadas | 0 | 0 |
| Query con canónico esperado | 400, campo no permitido | 400, campo no permitido |
| Query con canónico publicado | 400, campo no permitido | 400, campo no permitido |
| Total SQL para el valor existente seleccionado | 206 | 275 |

Los valores usados provienen de documentos existentes y se contrastaron con SELECT independientes. La evidencia conserva hashes de los valores seleccionados y cantidades, sin publicar su contenido ni credenciales. El código público observado en las cuatro consultas individuales es `CONSULTA_PREVIA_QUERY_CAMPO_NO_PERMITIDO`.

El filtro combinado también devuelve 400 con ese código. La consulta sin filtros responde 200 y total 944, coincidente con SQL. Un campo desconocido se rechaza con 400 y una petición sin JWT responde 401: estas guardias permanecen operativas.

## Representación histórica que debe contemplar la corrección

En GRUPOSOCIAL se observaron seis valores distintos no vacíos: cuatro coinciden exactamente con textos de catálogo y dos con IDs de catálogo. En MEDIORECEPCION se observaron once: seis coinciden con textos y cuatro con IDs. Estas cantidades describen coincidencias de valores distintos; no prueban que todo el histórico sea válido ni que cada valor tenga una equivalencia única.

Antes de aceptar la corrección se debe definir y probar qué Value publica cada opción y cómo se relaciona con la representación persistida. Reutilizar el catálogo por plantilla/campo y mantener compatibilidad con valores históricos acreditados. No reescribir documentos ni asumir que el ID del catálogo es siempre el valor almacenado. La ejecución actual filtró un valor textual existente por campo; todavía no certifica una solución para las distintas representaciones.

## Preservación y alcance

No se ejecutaron escrituras documentales. Se conservaron hashes de metadata/catálogos, IDs y valores de ambos campos en las filas de la plantilla y secuencias consultadas. Esta comprobación tiene ese alcance; no acredita toda la base ni concurrencia externa. El host propio fue detenido y se verificó que su puerto ya no atendía conexiones.

La corrección funcional sigue pendiente: publicar select/opciones, acreditar nombres canónicos y permitir exclusivamente los campos de selección autorizados en query. La reproducción de la imposibilidad de escribir en la pantalla del equipo reportado sigue siendo una comprobación de frontend distinta de estas lecturas HTTP.
