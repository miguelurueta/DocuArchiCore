# Pruebas ejecutadas — SCRUM-493

| Nivel | Resultado final | Evidencia |
|---|---|---|
| Controladas C#/HTTP TestServer Production | 116 PASS, 0 FAIL | [Reporte](Evidencias/pruebas-http-production-final.json) |
| Integración de persistencia MySQL real con fallos inducidos | 13 PASS, 0 FAIL, 0 omitidas | [Reporte](Evidencias/integracion-mysql-controlada-aprobada.json) |
| API completa Production con login/JWT real | 18 verificaciones PASS | [Reporte](Evidencias/e2e-real-propiedad-aprobada.json) |

Las 116 incluyen 17 de identidad, 57 de regresión ConsultaPrevia y 42 HTTP: matriz de 32 fallos, cuatro de seguridad, cuatro de frontera/correlación insegura y dos de longitud destino. La misma invocación descubre diez resultados omitidos correspondientes a 13 escenarios MySQL declarados; esas omisiones no se cuentan como PASS. Los 13 se ejecutan aparte, sin omisiones, con el flag y seed reales.

Las 13 integraciones usan repositorio/engine/resolvedor/proveedor reales y conexión decorada para inducir fallos después de escrituras reales: cada escritura de anexo/relación, FK 1452 real, commit antes/después de confirmación del motor, rollback/dispose secundarios, cancelación, índice eliminado y expediente cambiado entre preparar e iniciar tx, idempotencia UseAffectedRows=true y fallos DELETE/UPDATE de remplaza. El SQL final se contrasta y los cambios temporales propios se restauran. Commit incierto conserva estado completo y no se reintenta; la fábrica expone MYSQL_1452 real y detalle seguro.

Las 18 HTTP prueban ambas direcciones de anexo, repetición con la misma PK, origen sin expediente/401, previews sin cambios, agrega/duplicado, dos solicitudes concurrentes con un único vínculo, segundo padre, remplaza de varios padres preservando otro hijo y familias de tipos. Las 17 respuestas que alcanzan el controller tienen correlación observable; 401 se resuelve antes por autenticación.

Se usa la base MySQL local existente y 14 registros nuevos delimitados por ejecución: seis radicados, seis índices y dos expedientes, hasta doce vínculos simultáneos. No se mutan documentos históricos ni configuraciones/permisos/consecutivos. Limpieza por PK y referencias completas, guardas contra referencias ajenas, comparación del ámbito anterior, host detenido y puerto cerrado. [Plan/autorización](Plan-E2E.md). No Docker ni JWT sintético en la API completa.

Comandos ejecutados:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum493-probar-acciones.ps1
node Tools/e2e-agent/run-scrum493-owned-live.cjs --allow-owned-writes --repository-integration
node Tools/e2e-agent/run-scrum493-owned-live.cjs --allow-owned-writes
python .tmp/scrum493-revisar-leg.py --verify
```

Los reportes conservan los commits/checkpoint, hashes y referencias al TRX privado. Las primeras ejecuciones fallidas de seed/canonicalización están preservadas y no se ocultan como PASS. La restauración del segundo intento se acreditó independientemente. Baseline y previews anteriores son históricos, no ejecución adicional del código final.

Límites: no E2E visual React ni certificación IIS, otros motores o todas las posibles intercalaciones concurrentes. Los fallos inducidos son integración controlada sobre MySQL real, separados de las confirmaciones HTTP reales. DOC/LEG no certifican aceptación funcional; la integración remota tendrá sus propios gates/recibos.

## Regresión de capacidades compartidas

[104 pruebas adicionales aprobadas](Evidencias/regresion-compartida.json), sin fallos ni omisiones: resolvedor/composición/contexto ajeno, identidades históricas e inactivas controladas, lecturas/selecciones de SCRUM-492 y arquitectura/contratos de Consulta Previa. Se conserva el intento inicial con una aserción estática obsoleta y su corrección para leer los archivos parciales reales. El cambio posterior a la E2E sólo afecta esa prueba y documentación; los cuatro commits productivos permanecen idénticos. No se atribuye una ejecución nueva de API a este ajuste.
