# Pruebas

Build: `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`; compilación correcta, 0 errores. Advertencia preexistente NU1903 de Microsoft.OpenApi 2.3.0 fuera del alcance.

Inventario: `npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope tipologias-documentales --format json`; encontró dos runners vivos y se reutilizó su patrón de configuración/login/HTTP.

Focal: `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TipologiasDocumentales|ContextoTipologiaResolver|SolicitaListaTipologiasDocumentales"`; resultado 44/44.

E2E real: `$env:RUN_SCRUM393_LIVE_E2E='1'; node --test Tools/e2e-agent/test/scrum393TipologiasObligatorias.live.e2e.test.js`; resultado 1/1. Trámite real `idTipoTramite=1`, entrante: V1 2 filas; V2 política true y 2 filas. Evidencia: `Tools/e2e-agent/reports/scrum-393-tipologias-obligatorias-live/summary.json`.

El primer intento detectó SQL inválido por `COALESCE` dentro de RawSelect; se corrigió con proyección directa compatible con MySQL 5.1/8 y el segundo intento pasó.

Evidencia versionada: `Evidencias/e2e-real.json`, con trámite, dirección, política y lista real completa sin secretos.
