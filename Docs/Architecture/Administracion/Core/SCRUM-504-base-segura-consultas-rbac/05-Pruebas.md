# Pruebas y aceptación

Suite nueva: 55 casos correctos, 0 fallos, 0 omitidos (TRX adjunto). Incluye ocho rutas HTTP serializadas en Production, JWT sintético validado criptográficamente, DI/políticas, ámbito/claims contradictorios, 400/401/403/404/503/500, sanitización antes de truncado, causa conocida/desconocida y resultado fallido del engine sin excepción, correlación de respuesta/logs, rollback secundario y commit incierto. El recorrido con MySQL real usa controllers/services/repositories/unidad reales sobre el fixture externo; revocar autoridad deniega el JWT previo.

MySQL: 5.7.44, proveedor MySql.Data 9.5.0, runtime .NET 10.0.12. Fixture provisionado externamente por Docker CLI a partir de evidencias/fixture/schema-seed.sql; ninguna API/constructor instala DDL. Verifica total real/páginas, múltiples perfiles, dos orígenes del mismo permiso y una vía revocada, auditoría nueva/histórica de tres familias, key cruzada, reproducción, concurrencia de key y rollback de cambio ante FK inválida del evento. El fixture excluye adm_menu_permiso porque su SQL histórico versionado mezcla signed/unsigned con la PK de menú; no se cambió ese archivo ajeno ni se acredita su despliegue.

Regresión existente: 10 pruebas correctas de RbacPermissionServiceTests, AdministracionClaimsProviderTests y AdministracionMenuRbacTests. Son pruebas focales con dependencias sustituidas; no constituyen un login real o navegación viva.

Comandos ejecutados: dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore; dotnet test ../DocuArchi.Api/tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj --no-restore --filter FullyQualifiedName~DocuArchi.Api.Tests.Administracion (SCRUM504_FIXTURE_PORT apunta al contenedor exclusivo); dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore con filtro de las tres clases anteriores. Resultados sanitizados y hashes en evidencias/resultados-pruebas.json y los TRX. CI no se modifica ni se añade trabajo remoto por las normas locales.

Inventario E2E reutilizado: npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope rbac --format json. Detecta runner/escenarios existentes, pero inventario no es ejecución. El reconstructor general compiló y detuvo el arranque/Swagger con local_delivery_pending: completar la entrega local administrada antes de una prueba viva del host principal. No se omitió esa barrera ni se atribuyó aceptación a un servidor de otra versión.

Pendiente de aceptación: completar la matriz del tercer perfil después de resolver su vigencia de acceso. La entrega local, el host Production y la compatibilidad del proveedor real con MySQL 5.1 ya se verificaron; resultados y límites actuales en [ejecución real](11-Ejecucion-E2E-Real.md). Las APIs futuras 505/506 conservan su propia validación.


SQL manual validado externamente en una segunda base sintética: ensayo de bootstrap conserva 2 capacidades,
aplicación agrega 7 (total 9); ensayo de reversión conserva 9 enlaces, aplicación conserva los 2 originales
y registra 7 eventos históricos. Copias configuradas para el fixture, originales en ensayo con ROLLBACK.
El resultado está en evidencias/sql-manual.json. Se usó SHA256 externo para el manifiesto, sin depender
de funciones criptográficas nuevas de MySQL para afirmar compatibilidad 5.1 que aún no fue probada.

Reutilización E2E contrastada con fuentes: [revisión de runners, escenarios y límites](08-Revision-E2E-Reutilizable.md). Los 30 casos del soporte y el plan seco no son ejecución E2E viva ni se suman a los 65 casos RBAC.

Suite E2E construida sobre soporte existente: [contrato del runner](09-E2E-Consultas-RBAC.md). La configuración privada de las personas 141/140/136 y el estado aplicado están en [perfiles](10-Perfiles-E2E-Preparados.md). Pasaron 50 pruebas locales del runner/soporte (20 del ticket y 30 reutilizadas); estas cifras no equivalen a una matriz viva.

Ejecución posterior: [resultados reales](11-Ejecucion-E2E-Real.md), 44 pasos de matriz parcial, 16 comprobaciones de autenticación y revocación con JWT previo restaurada. Las doce pruebas de integración existentes pasaron además contra MySQL 5.1.37-community con el proveedor MySql.Data 9.5 en base aislada eliminada. El tercer login está pendiente por vigencia vencida del usuario 136. La aceptación integral continúa abierta.
