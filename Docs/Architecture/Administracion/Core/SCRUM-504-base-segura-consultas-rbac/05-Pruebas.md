# Pruebas y aceptación

Suite nueva: 55 casos correctos, 0 fallos, 0 omitidos (TRX adjunto). Incluye ocho rutas HTTP serializadas en Production, JWT sintético validado criptográficamente, DI/políticas, ámbito/claims contradictorios, 400/401/403/404/503/500, sanitización antes de truncado, causa conocida/desconocida y resultado fallido del engine sin excepción, correlación de respuesta/logs, rollback secundario y commit incierto. El recorrido con MySQL real usa controllers/services/repositories/unidad reales sobre el fixture externo; revocar autoridad deniega el JWT previo.

MySQL: 5.7.44, proveedor MySql.Data 9.5.0, runtime .NET 10.0.12. Fixture provisionado externamente por Docker CLI a partir de evidencias/fixture/schema-seed.sql; ninguna API/constructor instala DDL. Verifica total real/páginas, múltiples perfiles, dos orígenes del mismo permiso y una vía revocada, auditoría nueva/histórica de tres familias, key cruzada, reproducción, concurrencia de key y rollback de cambio ante FK inválida del evento. El fixture excluye adm_menu_permiso porque su SQL histórico versionado mezcla signed/unsigned con la PK de menú; no se cambió ese archivo ajeno ni se acredita su despliegue.

Regresión existente: 10 pruebas correctas de RbacPermissionServiceTests, AdministracionClaimsProviderTests y AdministracionMenuRbacTests. Son pruebas focales con dependencias sustituidas; no constituyen un login real o navegación viva.

Comandos ejecutados: dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore; dotnet test ../DocuArchi.Api/tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj --no-restore --filter FullyQualifiedName~DocuArchi.Api.Tests.Administracion (SCRUM504_FIXTURE_PORT apunta al contenedor exclusivo); dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore con filtro de las tres clases anteriores. Resultados sanitizados y hashes en evidencias/resultados-pruebas.json y los TRX. CI no se modifica ni se añade trabajo remoto por las normas locales.

Inventario E2E reutilizado: npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope rbac --format json. Detecta runner/escenarios existentes, pero inventario no es ejecución. El reconstructor general compiló y detuvo el arranque/Swagger con local_delivery_pending: completar la entrega local administrada antes de una prueba viva del host principal. No se omitió esa barrera ni se atribuyó aceptación a un servidor de otra versión.

Pendientes explícitos: login real de Gestión y validación del host principal tras local-delivery; confirmar y verificar la versión real del motor objetivo; instalación y acreditación de aislamiento por destino real; validación de las APIs futuras 505/506 cuando existan. Estos pendientes impiden declarar aceptación integral o publicar automáticamente. DOC verifica correspondencia del alcance propio con fuentes, no el cumplimiento runtime de esos pendientes.


SQL manual validado externamente en una segunda base sintética: ensayo de bootstrap conserva 2 capacidades,
aplicación agrega 7 (total 9); ensayo de reversión conserva 9 enlaces, aplicación conserva los 2 originales
y registra 7 eventos históricos. Copias configuradas para el fixture, originales en ensayo con ROLLBACK.
El resultado está en evidencias/sql-manual.json. Se usó SHA256 externo para el manifiesto, sin depender
de funciones criptográficas nuevas de MySQL para afirmar compatibilidad 5.1 que aún no fue probada.

Reutilización E2E contrastada con fuentes: [revisión de runners, escenarios y límites](08-Revision-E2E-Reutilizable.md). Los 30 casos del soporte y el plan seco no son ejecución E2E viva ni se suman a los 65 casos RBAC.

Suite E2E construida: [tres perfiles, login, ocho rutas y oráculos de dominio](09-E2E-Consultas-RBAC.md). Pruebas locales del runner y sus dependencias: evidencia separada en `evidencias/construccion-e2e-scrum504.json`. La integración HTTP local del runner usa un servidor doble; la entrada viva queda deshabilitada sin su flag explícito y la configuración local actual aún no declara el fixture ni los tres perfiles nuevos.

Preparación posterior: [configuración privada de los usuarios 141, 140 y 136](10-Perfiles-E2E-Preparados.md), con contexto real verificado por lectura y sin concesiones aplicadas. Pasaron 50 pruebas locales del soporte y runner (20 del ticket y 30 reutilizadas). `config.scrum504.local.json` resuelve las credenciales existentes y conserva una guarda previa al login mientras el bootstrap, ampliación y fixture de BD estén pendientes. La inspección observó MySQL 5.1.37-community; falta validar el backend/proveedor actual contra ese motor.
