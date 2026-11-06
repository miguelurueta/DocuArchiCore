# SCRUM-487 — Pruebas y evidencia local

Resultado actual D-07:530Workflow,31MySQL y253Radicaci?n (814casos ?nicos); E2E real0129 con consulta de bandeja y continuaci?n. Ver [14](14-E2E-Actividad-Virtual-Y-Continuidad.md) y sus evidencias. Los conteos previos inferiores corresponden a revisiones hist?ricas, no se suman.

Resultados de integración principal posteriores: [12 — revisión local485+487](12-Revision-Local-Integracion.md),792casos únicos aprobados y [Flujo Normal1/0128](11-Integracion-Principal-Y-Flujo-0128.md) conPOST200. La tabla siguiente conserva las ejecuciones anteriores del worktree; no sustituye ni suma dos veces sus casos a la ejecución principal.

| Comprobación | Resultado final | Evidencia |
|---|---|---|
| Línea base de preparación/DA |35 aprobadas, 0 fallidas/omitidas |Reporte local baseline antes de cambios funcionales |
| Regresión Workflow y composición |508 aprobadas, 0 fallidas/omitidas |[Resultados](Evidencias/unit-results.json) |
| MySQL físico local 5.1.37 |31 aprobadas, 0 fallidas/omitidas |[Resultados](Evidencias/mysql-results.json) |
| LEG-01..08 |34 miembros revisados y validados |[Inventario y resultado](Evidencias/code-readability.json) |
| DOC-01..08 |610 símbolos, 17 archivos, cuatro diagramas y siete casos; validación local |documentation-local.json y reporte local/documental final |
| Primera E2E real de negocio |Ruta Normal marcador 1: envío y replay HTTP 200; DA 0→2; aceptación del usuario pendiente |[Resultado y registros](10-E2E-Real-Ruta-Normal-1.md) |

Verificación adicional2026-11-05: [E2E frontend0131/flujo25](15-E2E-Front-0131-Flujo-25-Y-Asignacion.md), con17controles, un POST200 y recepción grupal del estado2803. Hallazgo separado: envío aceptado con cero documentos. No completa la matriz global ni vuelve a ejecutar las suites históricas siguientes.

Verificación adicional 2026-11-05: [E2E frontend0132 por Ruta](16-E2E-Front-0132-Ruta-Y-Asignacion.md), 17 controles aprobados, un único POST 200 por conector 1, DA304 en 2 y sucesor2805 disponible al grupo45/melbaa. Política documental pendiente fuera de aceptación. Matriz 4.3 y revisión 4.5 siguen abiertas.

Verificación adicional 2026-11-05: [E2E frontend0133/TUTELAS gestionado](17-E2E-Front-0133-Tutelas-Destino-Gestionado.md), 19 controles aprobados, GET de política/preview y POST200 sin idConector, DA305 en2 y sucesor2807 para MARIA.BLANCO135/JURIDICA115. Solicitud753 pendiente conservada; consulta equivalente de Gestión de Respuesta incluye el estado. Sin UI de la receptora; no completa4.3/4.5.

Verificación adicional 2026-11-05: [E2E frontend0134/DEMANDAS solo soporte](18-E2E-Front-0134-Cierre-Solo-Soporte.md), 17 controles aprobados, política CloseRadication y un POST de cierre200. DA306 de0 a2, intención3COMPLETED y auditoría3; sin crear Workflow ni respuesta y con documento/general/relaciones conservados. Política documental pendiente fuera de aceptación; no completa4.3/4.5.

Comando de regresión realmente ejecutado:

```powershell
dotnet test Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Workflow.Terminar&FullyQualifiedName!~IntegrationTests&FullyQualifiedName!~WorkflowTerminationSqlServerSmokeTests" --logger "trx;LogFileName=scrum487-regresion.trx" --results-directory .tmp/scrum487-tests/regresion --verbosity quiet
```

MySQL: wrapper local carga la conexión privada solo en memoria y usa el mismo servidor de pruebas sin Docker. Cada test crea y elimina sus propios esquemas; el selector es WorkflowTerminationMySqlIntegrationTests. El detalle de comando y TRX original con SHA256 consta en el resultado persistido. No se publican conexiones ni variables secretas.

La matriz física incluye ocho variantes iniciales Ruta/Flujo × Normal/Final × marcador 0/1, cinco cambios de contexto con rollback, dos bloqueos de vínculo fantasma hasta commit/rollback, dos rechazos de tabla de contexto no transaccional dos lecturas mínimas sin tablas de configuración, un deadlock real con causa DA preservada, dos carreras manuales Normal/Final y seis regresiones existentes de commit/replay/rollback/concurrencia. Los casos HTTP Production incluyen cinco nuevos (vínculo, pendiente, propietario y conflicto con/sin fallo de rollback) y siete antecedentes de causa/descriptores. Son complementarios: WebApplicationFactory usa autenticación/repositorios controlados; MySQL usa repositorios/UoW reales, y ninguna suite por sí sola equivale al E2E real completo.

El intento de prueba bloqueado se corrigió en el arnés: la conexión competidora se dispone después de liberar la transacción. Se verificaron nombres exactos, fecha de creación e IDs sintéticos antes de limpiar sus dos esquemas; [evidencia de limpieza](Evidencias/cleanup-owned-fixture.json). No se alteraron esquemas históricos de septiembre ni datos de negocio. Los intentos de desarrollo con fallos no se cuentan como éxitos; los resultados de esta tabla corresponden a las ejecuciones finales.

SQL Server físico y contención del entorno compartido no se ejecutaron. Las pruebas de composición de MySQL/SQL Server pasan sin consultar datos; no certifican el proveedor físico. La correspondencia documental local no acredita por sí sola la cobertura completa del comportamiento.

Validación documental local:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/Workflow/Terminar/Core/SCRUM-487-envio-inicial-radicacion-manual/documentation-local.json
```

En estos worktrees se aplica confianza Git solo al proceso para las siete rutas propias; no se cambia configuración global. Referencias de compilador disponibles localmente y hashes incluidos en el reporte. CI permanece intacto.

Preflight adicional de solo lectura con el gate C# real y aliases actuales: topología elegible, tablas Workflow y contexto DA transaccionales, contrato de idempotencia válido. [Resultado](Evidencias/current-environment-topology.json). No se ejecutó ninguna escritura de negocio para este diagnóstico.

Las tres pruebas físicas añadidas verifican cero, uno y dos vínculos propios cuando existen vínculos de otras tareas. Antes del ajuste WHERE fallaban dos casos; después pasan los tres dentro de las 31 pruebas físicas. Reproducción: Evidencias/diagnostico-filtro-contexto.json.
