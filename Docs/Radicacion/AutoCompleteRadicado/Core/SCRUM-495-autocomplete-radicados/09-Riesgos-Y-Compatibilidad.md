# Riesgos y compatibilidad — SCRUM-495

## Compatibilidad

El endpoint y DTO son nuevos. Los nombres JSON camelCase se fijan mediante atributos en esos tipos; se conserva la configuración JSON global y AppMeta/AppError PascalCase. El filtro de binding se aplica sólo a la acción nueva. Autenticación y 401/403 mantienen su comportamiento existente. No cambian las rutas ni contratos de alta, detalle, copia, acciones o filtros de Consulta Previa.

Se reutilizan el resolver SCRUM-491 y el selector SCRUM-496; no se duplica la resolución ni se cambia la plantilla seleccionada como fallback. La identidad publicada usa la PK de la tabla documental y el ID de plantilla; el consecutivo permanece string. El [GET de detalle real](Evidencias/compatibilidad-detalle-real.json) y las [225 regresiones focales](Evidencias/pruebas-controladas.json) aportan evidencia acotada, sin acreditar recorridos que no ejecutaron.

## Riesgos abiertos

| Riesgo | Evidencia y consecuencia | Próximo paso |
|---|---|---|
| Configuración saliente local | Plantilla 69 activa con default 0; la API responde 500 de configuración. Falta éxito HTTP saliente. | Obtener autorización del plan acotado y repetir la E2E real saliente. |
| Aislamiento entre contextos reales | Tres perfiles equivalen a un único contexto. El aislamiento SQL está probado de forma controlada, pero falta segunda identidad real. | Proveer otro contexto autorizado y ejecutar la comprobación real. |
| Ambigüedad histórica entrante | Cuatro consecutivos documentales duplicados y tres duplicidades de índice en el inventario local. Algunas búsquedas responden 409. | Tratar el fallo como identidad inconsistente; no ocultar ni reparar automáticamente. |
| Coste de contiene literal | EXPLAIN muestra escaneos, filesort y subconsultas dependientes; LIMIT no elimina el coste de búsqueda. | Medir volumen/plan representativo antes de prometer rendimiento de producción. |
| Cancelación heredada | El token se comprueba entre llamadas; el motor existente no garantiza interrupción del SQL ya enviado. | Mantener este límite explícito; una mejora del motor requiere alcance propio. |
| Otros motores | Existen ramas de SQL para proveedores reconocidos, pero sólo MySQL fue ejecutado. | No declarar portabilidad verificada sin pruebas del proveedor objetivo. |
| Publicación pendiente | Los commits y entrega development revisados son locales; la reubicación documental modifica referencias del coordinador. | Renovar las comprobaciones de entrega cuando continúe el flujo antes de publicar. |

## Datos, acceso y operación

La tabla procede de la configuración de cada plantilla y se valida antes de formar SQL. Aunque el acceso admita tablas compartidas, la consulta filtra siempre por la plantilla seleccionada; no se presupone que dos configuraciones reales compartan tabla. Se revisan columnas fijas por metadata y cardinalidad contra `registroGeneral`. Valores opcionales legítimamente vacíos se publican null; columnas ausentes son incompatibilidad de esquema.

No se añaden DDL, índices, transacciones de escritura, documentos de prueba, relaciones, reparación histórica ni consumo de consecutivos. Los snapshots de la E2E real permanecieron iguales. La medición directa de SQL saliente no satisface la precondición de configuración para un éxito de negocio HTTP.

## Exclusiones y aceptación

React se integra mediante [su documento técnico](06-Documento-Tecnico-Frontend.md); no se modificó ni se certificó su recorrido visual. No se inicia Docker ni se despliega IIS. El código no incorpora políticas nuevas por propietario ni una migración general de APIs históricas. El resultado E2E global y la revisión arquitectónica permanecen pendientes de los dos casos reales abiertos. Una compilación, prompt-review o validación DOC no reemplaza esa aceptación.
