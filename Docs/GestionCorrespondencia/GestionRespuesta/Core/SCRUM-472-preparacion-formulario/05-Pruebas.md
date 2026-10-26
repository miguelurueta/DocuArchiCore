# Pruebas: evidencia base y plan de SCRUM-472

## Revisión documental posterior a la integración

Se ejecutó `Scrum472DocumentationContractTests` en la infraestructura xUnit existente: **9 correctas, 0 fallidas, 0 omitidas**. Valida 363 símbolos declarados dentro de 24 fuentes explícitas, propietarios y sobrecargas, parámetros/retornos/anotaciones, filas de inventario, relaciones de clases y los seis diagramas obligatorios con el parser real de Mermaid. Incluye cinco mutaciones de contrato rechazadas y una comprobación semántica de sobrecargas de igual aridad y funciones locales. El SDK Roslyn no modifica dependencias de aplicación.

`npm.cmd --prefix Tools/documentation-tests test`: **12 correctas, 0 fallidas, 0 omitidas**. Conserva la suite previa y agrega cinco controles negativos específicos SCRUM-472; comprueba también sintaxis YAML del workflow modificado. El paso nuevo en `.github/workflows/reusable-multirepo-backend-build.yml` reutiliza reconstrucción inmutable y perfiles backend/docs. **CI remoto se omite para este merge por instrucción explícita del usuario**, mediante `[skip ci]`; la configuración queda disponible para futuras ejecuciones. Una validación local no se presenta como ejecución remota.

Comando final C# local sobre la compilación actualizada:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~Scrum472DocumentationContractTests -p:NuGetAudit=false --logger 'trx;LogFileName=scrum472-documentation.trx' --results-directory .tmp/s472-docs/results -v:q -clp:ErrorsOnly
```

La ejecución final compila el proyecto actualizado y sus referencias antes de ejecutar la selección. La exportación local de candidato falla intencionalmente y no se contabiliza como prueba superada. Véanse [convención, comando desde checkout y límites](08-Validacion-Documentacion.md), [evidencia de esta revisión](Evidencias/13-Revision-Documentacion.json) y [TRX](Evidencias/13-Pruebas-Documentacion.trx).

La prueba documental verifica existencia y correspondencia estructural, no fidelidad completa del comportamiento ni cobertura exhaustiva de los casos de uso. No acredita integración React, base Production ni los ejecutores posteriores. Las ejecuciones funcionales de las secciones siguientes son **históricas** y no se reejecutaron como parte de esta corrección documental.

## Implementación verificada

La implementación cuenta con pruebas focales y de regresión en `Tests/TramiteDiasVencimiento.Tests/PreparacionRespuestaTests.cs` y `PreparacionRespuestaLiveReadTests.cs`. Ejecución final sobre repos hermanos: **72 superadas, 0 fallidas, 0 omitidas**. Incluye HTTP/Swagger Production con identidad controlada, DI scoped y HTTP con servicio/repositorios/datos reales de Development. Además pasó un E2E separado con login y JWT reales, sin crear ni reasignar datos. No se certifica Production DB ni UI React.

Runner reproducible: `node Tests/TramiteDiasVencimiento.Tests/run-preparacion-respuesta-read.cjs`. Reutiliza configuración local existente sin imprimir conexiones; `SCRUM472_SATELLITE_ROOT` opcional selecciona checkouts aislados. Ejecuta tests de preparación y regresión de estructura/tipos/firmas/correo existentes. La lectura real exige configuración; no se omite ni se sustituye silenciosamente por mocks.

Los primeros intentos de lectura real detectaron que la BD legacy no tiene SHA2 y retorna MD5 como bytes; se corrigió exclusivamente el checksum de la prueba. La referencia de preparación continúa SHA256 en .NET. Las pruebas nuevas comprobaron también que la respuesta Swagger debe referenciar Bearer desde el documento OpenAPI, no desde una referencia sin documento. Tras las correcciones, la selección completa pasó.

E2E real: `RUN_SCRUM472_LIVE_E2E=1`, `SCRUM472_BASE_URL` apuntando a la instancia local aislada y `node --test Tools/e2e-agent/test/scrum472PreparacionRespuesta.live.e2e.test.js`: 1 prueba superada, 0 fallidas y 0 omitidas. Cinco escenarios registrados sin tokens/payloads/datos personales en `Evidencias/09-E2E-Login-Real.json`: login 200, preparación autorizada 200, recarga estable sin reasignación, tarea inconsistente 409 y sin JWT 401. Se reutilizaron auth/HTTP/MySQL del runner. La API temporal tenía workers desactivados y temporales aislados, y fue detenida al terminar. Esto no modifica la configuración persistente ni el proveedor de correo.

La reconstrucción del conjunto real pasó Build/API con 0 errores y 3 advertencias de higiene/guard/doctor. Después se ubicó el filtro de model binding en Infrastructure/Filters; la API volvió a compilar y las 72 pruebas y el E2E real verificaron esa versión. El reporte de reconstrucción conserva su fecha y alcance; no se atribuye a un manifiesto de commits que no generó.

Las evidencias finales y commits están en `Evidencias/` y `architecture-review.json` del cambio OpenSpec. A continuación se conserva el baseline histórico anterior a la implementación; no confundirlo con la evidencia final.

## Baseline histórico previo

## Ejecutado en esta sesión

1. `npm.cmd --prefix Tools/jira-open run opsxj:workspace:reconstruct -- -NonInteractive`: primer intento FAIL, DLL bloqueadas por DocuArchi.Api PID 51624 y Swagger no validado. Tras detener esa API por instrucción del usuario, reintento terminado exit 0, estado WARN: Build PASS, ApiValidation PASS, errores 0, advertencias 3 (hygiene, guard, doctor). Restore y manifest SKIPPED. No se afirma restauración ni integración de un manifiesto final.
2. Evidencia registrada en `openspec/changes/scrum-472-formalizar-respuesta-inicio-formulario/validation-evidence.json`: `dotnet_build/full_reconstruct PASS` y `api_run/swagger_validate PASS`, ligada al HEAD base `0369b0f8f2b6d93652cb17bd97b58331db168e0a`. Fuentes locales: `Tools/jira-open/.opsxj/reports/workspace-reconstruction-report.json` y `api-run-report.json`. Son baseline; no trasladar el PASS al código futuro.
3. `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope gestion-respuesta --format json`: exit 0, modo local_read_only, 20 hallazgos (19 documentación y 1 runner vivo), recomendación de reutilizar/extender `Tools/e2e-agent/test/gestionRespuestaAnexoCorrespo.live.e2e.test.js`. El inventario no ejecuta ese runner y su nombre no acredita cobertura de preparación. No se hizo login ni se mutaron datos para este inventario.

## Matriz de aceptación pendiente

| Cobertura | Aserción observable |
|---|---|
| HTTP/DI | Envelope y casing acordados con 01, códigos/estados reales, resolución modular scoped, claims/contexto inválidos. |
| Aislamiento | Empresa/área/objeto y respuesta-radicado-tarea cruzados no divulgan datos. |
| Lectura pura | Sin UPDATE de tarea ni firma/PDF/expediente/envío/operación durable; sin adjuntos/cantidad en payload. |
| Correo | Principal válido/ausente/inválido, configuración insuficiente y fallo técnico distinguibles; solo lectura y recarga externa. |
| Aprobación | Sin operación, pendiente opcional/obligatoria, sin solicitud obligatoria, anulación con fecha, positiva vigente/desactualizada, múltiples solicitudes y fallo sin degradación permisiva. |
| Firmantes | Con/sin aprobación, principal y autorizadas, candidato revocado, cero candidatos, ambigüedad y ausencia de selección por certificado default. |
| Tipos | Activos, vacío real y fallo de consulta distintos. |
| Políticas | Cada fila P-01..16, dominio verificado y desconocido, 0/NULL de firma frente a fallo, independencia correo certificado/firma/canal. |
| Concurrencia | Referencia cambia cuando cambia documento/política/aprobación según 01; no confiar en snapshot cliente ni habilitar confirmación 06. |
| ERR-01..08 | HTTP serializado, causa conocida/desconocida, Success=false sin excepción, sanitización antes de truncar, datos sensibles, correlación observada, Production y compatibilidad de consumidores. Fallo secundario solo donde exista; no simular rollback en una lectura pura. |

Los resultados finales sanitizados se conservarán en `Evidencias/` con comandos, hashes y commits por repo. La disponibilidad de Docker/MySQL se verificará al ejecutar las pruebas de repositorio; si no existe, registrar omisión explícita, nunca PASS de integración.

Archivo del cambio: la referencia histórica al baseline conserva su ruta original; los artefactos y evidencias OpenSpec están ahora en `openspec/changes/archive/2026-10-25-scrum-472-formalizar-respuesta-inicio-formulario/`. Ver estado y manifiesto archivados para integración final.
