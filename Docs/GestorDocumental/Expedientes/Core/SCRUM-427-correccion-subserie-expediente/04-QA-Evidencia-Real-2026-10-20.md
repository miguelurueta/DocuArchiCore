# SCRUM-427 — Evidencia real de registro y edición (2026-10-20)

## Resultado

Se ejecutó el escenario contra la API local real `http://localhost:5022`, cuenta autorizada **LUZ.AGUILERA**, usuario **141**, empresa **2**, alias **DA**, base **docuarchi**, servidor **MySQL 5.1.37-community**.

Resultado del runner: **1 E2E aprobado, 0 fallidos, 0 omitidos**, con **10 casos internos aprobados** y duración aproximada de **365 segundos**.

Los nueve registros permanecen en la base para revisión. No se modificaron expedientes anteriores ni se borraron los datos QA.

| Caso | ID real | Resultado |
|---|---:|---|
| Registro y edición con subserie 1 | 612 | Aprobado |
| Registro y edición sin subserie | 613 | Aprobado |
| Mismo nombre que 612, identidad distinta | 614 | Aprobado |
| Nombre omitido, generado por backend | 615 | Aprobado |
| Nombre null, generado por backend | 616 | Aprobado |
| Nombre vacío, generado por backend | 617 | Aprobado |
| Nombre con espacios, generado por backend | 618 | Aprobado |
| Nombre de 70 caracteres | 619 | Aprobado |
| Nombre con espacios exteriores, normalizado | 620 | Aprobado |
| Nombre de 71 caracteres | Sin registro | HTTP 400; alias del intento no insertado |

## Qué se comprobó realmente

Para cada ID se ejecutaron POST 201, GET edit-model 200, GET detalle 200, PUT 200, nuevas lecturas SQL/HTTP y PUT con versión vencida 409.

- **19 propiedades del DTO de creación** cubiertas por el oráculo, incluidas las variantes de omisión/null del nombre.
- **18 propiedades del DTO de edición**, incluida `rowVersion`.
- **68 columnas** capturadas y comprobadas en la persistencia posterior a edición.
- Nombre, tema y asunto independientes al registrar.
- Alias, folios, nombre e identificación del responsable modificados al editar.
- Folios: **3 al registrar → 9 al editar**.
- Nombre del expediente, tema, asunto, clasificación, fechas, retenciones y columnas ajenas a la edición conservados.
- Nombres de catálogo contrastados mediante SELECT contra sus referencias.
- Un evento `CREA EXPEDIENTE` y uno `EDITA UNIDAD` por cada ID.
- Archivo XML real existente y no vacío; hash conservado después de edición y rechazo.
- `rowVersion` cambia; repetir el PUT con la versión anterior devuelve `EXPEDIENTE_EDIT_CONCURRENCY` sin alterar ninguna columna, los recuentos de auditoría ni el XML.

Los catálogos usados fueron: tipo de expediente 6, tipo de unidad documental 1, instrumento 3, ciclo 4, fondo 1, organigrama 1, área 46, serie 1 y tipo de unidad de conservación 3. Subserie 1 salvo el caso 613, que usó null.

## Cómo revisar los registros

Ejecutar consultas de solo lectura en `docuarchi`:

```sql
SELECT *
FROM expediente_archivo
WHERE ID_EXPEDIENTE IN (612,613,614,615,616,617,618,619,620)
ORDER BY ID_EXPEDIENTE;

SELECT ID_UNIDAD, desc_op, COUNT(*) AS cantidad
FROM ra_log_expediente
WHERE ID_UNIDAD IN (612,613,614,615,616,617,618,619,620)
GROUP BY ID_UNIDAD, desc_op
ORDER BY ID_UNIDAD, desc_op;
```

En la aplicación, buscar los nombres/aliases con el marcador:

```text
SCRUM427-1792518939369-fa4bc7
```

Los nombres generados no contienen el marcador; sus aliases sí. Los IDs son la referencia inequívoca, especialmente para los nombres repetidos 612/614.

Consulta final independiente confirmó estos nombres generados:

| ID | CODIGO_UNICO |
|---:|---|
| 615 | `2600000633` |
| 616 | `2600000634` |
| 617 | `2600000635` |
| 618 | `2600000636` |

Los nueve registros terminaron con 9 folios, un evento de creación y uno de edición por ID.

## Evidencia del runner

Reporte local completo, ignorado por Git:

```text
Tools/e2e-agent/reports/scrum-427-expediente-lifecycle/SCRUM427-1792518939369-fa4bc7/summary.json
```

Contiene los estados de cada caso, IDs, HTTP esperado/obtenido, RequestId y campos comprobados.

En el mismo directorio se guardaron mediante SELECT posteriores:

- `persisted-after-edit.json`: valores reales finales de las 68 columnas de los nueve registros QA.
- `audit.json`: los 18 recuentos de auditoría (creación y edición por ID).
- `review.sql`: consultas de solo lectura para reproducir la revisión.
- `mysql-helper.json`: comprobación real del formato TSV y JsonHex, incluidos null, vacío, tabulación, salto de línea, Unicode, fecha y número.

La prueba auxiliar de texto tipó explícitamente su expresión como texto UTF-8: en MySQL 5.1, `CONCAT` con `CHAR` puede devolver un valor binario, que el helper representa correctamente como bytes. Esto no fue un fallo de persistencia de expedientes.

Ejemplo de trazabilidad del primer expediente:

| Operación | RequestId | HTTP |
|---|---|---:|
| POST del 612 | `0HNPEPOOOF8V7:00000001` | 201 |
| GET edit-model del 612 | `0HNPEPOOOF8V8:00000001` | 200 |
| GET detalle del 612 | `0HNPEPOOOF8V9:00000001` | 200 |
| PUT del 612 | `0HNPEPOOOF8VA:00000001` | 200 |

El commit Core registrado por el runner es `18386f2e05b6e7be641e392ea87213496ceda53f`, con cambios locales posteriores. No se presenta ese hash como prueba de que todos los cambios estén publicados ni como identificación completa del binario backend.

## Fallo encontrado durante la ejecución

El primer intento falló antes del POST: el verificador suponía funciones JSON modernas del servidor. La base real usa MySQL 5.1.37. Se corrigió el helper existente `mysqlQuery.ps1` agregando salida opcional `JsonHex` serializada en el cliente y conservando TSV como formato predeterminado. También se sustituyó `utf8mb4` por `utf8` en los literales de consulta.

No se cambió el esquema ni se modificó código funcional de la API para hacer pasar la prueba. Se conserva el reporte del intento fallido:

```text
Tools/e2e-agent/reports/scrum-427-expediente-lifecycle/SCRUM427-1792517887185-7cf8c2/summary.json
```

## Límites de esta aprobación

- Es E2E de backend por HTTP/SQL/XML; no se ejecutaron los formularios React.
- Observación, solicitante y contadores aún no tienen escritura frontend/backend acordada. Sus columnas se comprobaron como defaults/preservación, no como valores enviados desde React.
- Tema/asunto se guardaron al registrar y se conservaron al editar; el contrato PUT vigente no permite modificarlos.
- No se cambió el nombre al editar: renombrado sigue pendiente de definición.
- Se comprobó conservación de clasificación y fechas; no se alteró cada FK ni se revalidaron aquí todas las combinaciones posibles de retención.
- Estos resultados no equivalen a ausencia absoluta de regresiones ni al cierre completo de SCRUM-427.
