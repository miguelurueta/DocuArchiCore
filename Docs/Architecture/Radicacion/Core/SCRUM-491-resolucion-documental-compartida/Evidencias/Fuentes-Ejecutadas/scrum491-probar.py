from pathlib import Path
from datetime import datetime, timezone
import json, os, subprocess, sys

root = Path.cwd()
env = os.environ.copy()
env['SCRUM491_LOCAL_MYSQL'] = '1'
env['SCRUM491_LOCAL_API_ROOT'] = str(root.parent / 'DocuArchi.Api')
env['SCRUM491_REAL_READ'] = '1'
env['SCRUM491_REAL_ID_PLANTILLA'] = '67'
env['SCRUM491_REAL_ID_DOCUMENTO'] = '1050'
env['SCRUM491_REAL_CONSECUTIVO'] = '2600466700158'
stamp = datetime.now(timezone.utc).strftime('%Y%m%dT%H%M%SZ')
results = root / '.tmp/scrum491-resultados' / stamp
results.mkdir(parents=True, exist_ok=True)
command = ['dotnet', 'test', 'tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj',
           '--no-build', '--no-restore', '--configuration', 'Debug',
           '-p:SatelliteRoot=' + str(root / '.tmp/scrum491-build'),
           '--filter', sys.argv[1] if len(sys.argv) > 1 else 'FullyQualifiedName~Radicacion.ResolucionDocumental',
           '--logger', 'trx;LogFileName=scrum491-resultados.trx', '--results-directory', str(results)]
log = results / 'ejecucion.log'
with log.open('w', encoding='utf-8') as output:
    result = subprocess.run(command, env=env, stdout=output, stderr=subprocess.STDOUT)
text = log.read_text(encoding='utf-8', errors='replace')
print('TEST_EXIT', result.returncode, 'RESULTS', results.relative_to(root))
print(text[-9000:])
(root / '.tmp/scrum491-ultima-prueba.json').write_text(json.dumps({'exitCode': result.returncode, 'results': str(results), 'command': command}, indent=2), encoding='utf-8')
raise SystemExit(result.returncode)
