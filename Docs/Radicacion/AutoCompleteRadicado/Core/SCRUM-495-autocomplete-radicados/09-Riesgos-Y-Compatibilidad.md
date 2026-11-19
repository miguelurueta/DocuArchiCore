# Riesgos y compatibilidad — SCRUM-495

## Compatibilidad

El endpoint y DTO son nuevos. Los nombres JSON camelCase se fijan mediante atributos en esos tipos; se conserva la configuración JSON global y AppMeta/AppError PascalCase. El filtro de binding se aplica sólo a la acción nueva. Autenticación y 401/403 mantienen su comportamiento existente. No cambian las rutas ni contratos de alta, detalle, copia, acciones o filtros de Consulta Previa.

Se reutilizan el resolver SCRUM-491 y el selector SCRUM-496; no se duplica la resolución ni se cambia la plantilla seleccionada como fallback. La identidad publicada usa la PK de la tabla documental y el ID de plantilla; el consecutivo permanece string. El [GET de detalle real de ambas direcciones](Evidencias/compatibilidad-detalle-entrada-salida.json) y las [225 regresiones focales](Evidencias/pruebas-controladas.json) aportan evidencia acotada, sin acreditar recorridos que no ejecutaron.

## Riesgos abiertos

| Riesgo | Evidencia y consecuencia | Próximo paso |
|---|---|---|
| Ambigüedad histórica entrante | Cuatro consecutivos documentales duplicados y tres duplicidades de índice en el inventario local. Algunas búsquedas responden 409. | Tratar el fallo como identidad inconsistente; no ocultar ni reparar automáticamente. |
| Coste de contiene literal | EXPLAIN muestra escaneos, filesort y subconsultas dependientes; LIMIT no elimina el coste de búsqueda. | Medir volumen/plan representativo antes de prometer rendimiento de producción. |
| Cancelación heredada | El token se comprueba entre llamadas; el motor existente no garantiza interrupción del SQL ya enviado. | Mantener este límite explícito; una mejora del motor requiere alcance propio. |
| Otros motores | Existen ramas de SQL para proveedores reconocidos, pero sólo MySQL fue ejecutado. | No declarar portabilidad verificada sin pruebas del proveedor objetivo. |
| Publicación pendiente | Los commits y entrega development revisados son locales; la reubicación documental modifica referencias del coordinador. | Renovar las comprobaciones de entrega cuando continúe el flujo antes de publicar. |

## Datos, acceso y operación

La tabla procede de la configuración de cada plantilla y se valida antes de formar SQL. Aunque el acceso admita tablas compartidas, la consulta filtra siempre por la plantilla seleccionada; no se presupone que dos configuraciones reales compartan tabla. Se revisan columnas fijas por metadata y cardinalidad contra `registroGeneral`. Valores opcionales legítimamente vacíos se publican null; columnas ausentes son incompatibilidad de esquema.

El endpoint no añade DDL, índices, transacciones de escritura, documentos de prueba, relaciones, reparación histórica ni consumo de consecutivos. Los snapshots de la E2E real permanecieron iguales. Fuera del endpoint, se ejecutó el ajuste administrativo autorizado de una sola marca en la plantilla 69; fue transaccional, preservó la entrante y precedió los snapshots de la E2E aprobada. Ver [diario de ajuste](Evidencias/ajuste-autorizado-plantilla-69.json).

## Exclusiones y aceptación

React se integra mediante [su documento técnico](06-Documento-Tecnico-Frontend.md); no se modificó ni se certificó su recorrido visual. No se inicia Docker ni se despliega IIS. El código no incorpora políticas nuevas por propietario ni una migración general de APIs históricas. Entrada/salida y el cambio de usuario de 8.5 están aprobados según sus fronteras. La revisión global, CI/PR y entrega final mantienen sus verificaciones propias; no se sustituyen por compilación, prompt-review o validación DOC.

## Riesgo saliente resuelto

El usuario autorizó cambiar sólo la marca de la plantilla 69. La configuración fue validada antes/después, una fila y columna afectadas, entrante y otras filas idénticas. La E2E posterior acredita búsqueda saliente, límite/hasMore y detalle real de la misma identidad; su [evidencia](Evidencias/e2e-saliente-aprobada.json) se conserva separada de la posterior ejecución de 8.5.

## Cambio de contexto acreditado

Se completó BE-02 con los usuarios existentes 141 y 140, misma empresa/módulo/alias, sin modificar cuentas o permisos. Cinco casos reales, actores correlacionados, oráculos correctos, snapshots iguales y host/puerto cerrados: [resultado](Evidencias/contexto-real-8.5.json). La [matriz](Evidencias/aceptacion-e2e.json) distingue las fronteras backend y contrato de consumidor; no afirma E2E visual React ni entrega final.
