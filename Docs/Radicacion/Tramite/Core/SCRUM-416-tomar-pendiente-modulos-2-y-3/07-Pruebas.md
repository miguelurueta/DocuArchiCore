# Pruebas y evidencia

| Verificación | Resultado registrado |
|---|---|
| Suite focal ampliada .NET | 134 aprobadas,0 fallidas,2 omitidas por Docker en ejecución restringida. Incluye registro inicial y consumidores compartidos. |
| Dos integraciones MySQL ejecutadas con permisos Docker | 2 aprobadas,0 omitidas; fixtures propios MySQL5.7. |
| Live con login real LUZ.AGUILERA | 16 escenarios + concurrencia misma fila; API completa en Production, Dapper y MySQL reales; contenedor eliminado. |
| OpenAPI real | tarea nullable y403 de pertenencia presentes. |
| React existente | 16 aprobadas;0 cambios de código frontend. |

Comandos/resultados/hashes definitivos en evidencias/implementation-validation.json, capturas live-tomar-pendiente.json y mysql-http-results.json. Las pruebas unitarias/hosting con doubles están diferenciadas del runner live autenticado.

Runner: Tools/e2e-agent/test/scrum416TomarPendienteModulos.live.e2e.test.js, RUN_SCRUM416_LIVE_E2E=1. SCRUM416_CONFIG_CORE permite leer configuración privada existente del entorno de login; NODE_PATH reutiliza dependencias existentes. No se incluyen credenciales/tokens/conexiones en reportes. El runner valida etiqueta de propiedad antes de eliminar su contenedor. No modifica registros de negocio reales ni ejecuta el runner322 que mueve activos arbitrarios.

Defectos detectados y corregidos durante verificación: delegación de firma antigua de RouteService; finalizador del fake de conexión; snapshot del fixture mientras se inducía fallo SQL; causa del update descartada por engine. Las ejecuciones fallidas no se contabilizan como aprobación. El placeholder Workflow vacío fue reemplazado por prueba de commit/rollback real.

No se certifican navegador, carga, exclusión entre filas diferentes, atomicidad distribuida ni resultados de otras APIs. La consulta de vulnerabilidades NuGet emitió NU1900 por indisponibilidad del índice incluso al restaurar con permisos; restore/build se completaron con paquetes disponibles. No es un fallo de compilación ni una auditoría de vulnerabilidades aprobada.

Reconstrucción final: PASS, runId 24c2d367028a464e82864aa7297754eb, perfil backend-integration-release-v1, siete repositorios fijados por SHA y digest sha256:893f5bd5921fdeeba3029345b0313824e80b7340ca7b5571cfcaea92a0f2fffd. Restore bloqueado y build Release aprobados. El plan adicional de pruebas y apiValidation figuran SKIPPED porque no se suministró ese plan al reconstruct; los E2E y OpenAPI anteriores conservan su evidencia independiente. Reporte: evidencias/final-reconstruction.json.
