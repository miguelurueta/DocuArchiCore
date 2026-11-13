from pathlib import Path
from datetime import datetime, timezone
import json,os,subprocess,re

root=Path.cwd()
# Q01/Q04 reutilizan fixtures previos: sólo crean y eliminan esquemas aleatorios propios.
api=root.parent/'DocuArchi.Api'
connection=None
for name in ['appsettings.json','appsettings.Development.json']:
 file=api/name
 if not file.exists():continue
 text=file.read_text(encoding='utf-8-sig')
 # El lexer preserva cadenas (incluidas URLs) y omite únicamente comentarios JSONC.
 text=re.sub(r'("(?:\\.|[^"\\])*"|//[^\n]*|/\*[\s\S]*?\*/)',lambda m:m[0] if m[0].startswith('"') else '',text)
 text=re.sub(r',\s*([}\]])',r'\1',text)
 config=json.loads(text)
 for key,value in config.get('ConnectionStrings',{}).items():
  if key.lower()=='mysqlconnection_da':connection=value
if not connection:raise SystemExit('PRIVATE_LOCAL_CONNECTION_MISSING')
env=os.environ.copy();env['SCRUM485_LOCAL_MYSQL_CONNECTION_STRING']=connection
results=root/'.tmp/scrum491-regresion'/datetime.now(timezone.utc).strftime('%Y%m%dT%H%M%SZ');results.mkdir(parents=True)
command=['dotnet','test','tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj','--no-build','--no-restore','-p:SatelliteRoot='+str(root/'.tmp/scrum491-build'),'--filter','FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests|FullyQualifiedName~RelacionadosSqlReal|FullyQualifiedName~PlantillaPredeterminadaDireccionErrorHostingTests','--logger','trx;LogFileName=regresion.trx','--results-directory',str(results)]
with (results/'ejecucion.log').open('w',encoding='utf-8') as output:
 result=subprocess.run(command,env=env,stdout=output,stderr=subprocess.STDOUT)
print('REGRESSION_EXIT',result.returncode,'RESULTS',results.relative_to(root))
output=(results/'ejecucion.log').read_text(encoding='utf-8',errors='replace')
# El detalle privado se conserva localmente; salida únicamente de contadores/errores de aserción.
for line in output.splitlines():
 if any(s in line for s in ['Correctas!','Con error:','Total:','Failed','Error Message:','Assert.']):print(line)
raise SystemExit(result.returncode)
