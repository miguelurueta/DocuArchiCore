'use strict';
// Reutiliza configuración local del runner. La conexión nunca se imprime ni se escribe.
const { execFileSync } = require('node:child_process');
const path = require('node:path');
const fixtures = require('../../Tools/e2e-agent/src/workflowLiveFixtures.js');
const root = path.resolve(__dirname, '../..');
const filter = 'FullyQualifiedName~PreparacionRespuesta|FullyQualifiedName~ServiceSolicitaEstructuraRespuestaTests|FullyQualifiedName~SolicitaEstructuraRespuestaIdTareaControllerTests|FullyQualifiedName~SolicitaEstructuraRespuestaIdTareaRepositoryTests|FullyQualifiedName~ServiceSolicitaListaTiposRespuestaTests|FullyQualifiedName~SolicitaListaTiposRespuestaRepositoryTests|FullyQualifiedName~ServiceSolicitaFirmasDocumentoRespuestaOrquestadoTests|FullyQualifiedName~SolicitaCorreoElectronicoRemitenteControllerTests';
const args = ['test', path.join(__dirname, 'TramiteDiasVencimiento.Tests.csproj'), '--filter', filter,
  '-p:NuGetAudit=false', '--logger', 'trx;LogFileName=scrum472-regression.trx',
  '--results-directory', path.join(root, '.tmp/s472/results'), '-v:q', '-clp:ErrorsOnly'];
if (process.env.SCRUM472_SATELLITE_ROOT) args.push('-p:SatelliteRoot=' + path.resolve(process.env.SCRUM472_SATELLITE_ROOT));
try {
  execFileSync('dotnet', args, { cwd: root, stdio: 'inherit', env: {
    ...process.env, SCRUM472_READ_CONNECTION: fixtures.connectionString('DA', 'radicacion')
  } });
} catch (error) { process.exitCode = error.status || 1; }
