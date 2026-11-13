from pathlib import Path
import json, shutil, os

root=Path.cwd()
change=root/'openspec/changes/scrum-491-prompt-be-01-resoluci-n-documental-compa'
docs=root/'Docs/Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida'
checkout=json.loads((change/'implementation-checkouts.json').read_text(encoding='utf-8-sig'))['checkouts']
scope={
 'MiApp.Models':['Models/Radicacion/ResolucionDocumental'],
 'MiApp.Repository':['Repositorio/Radicador/ResolucionDocumental'],
 'MiApp.Services':['Service/Radicacion/ResolucionDocumental'],
 'DocuArchi.Api':['Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs']}
bin=root/'tests/TramiteDiasVencimiento.Tests/bin/Debug/net10.0'
frameworks=Path(os.environ.get('ProgramFiles',r'C:\Program Files'))/'dotnet/shared/Microsoft.AspNetCore.App'
framework=sorted([p for p in frameworks.iterdir() if p.name.startswith('10.')],key=lambda p:tuple(int(n) for n in p.name.split('.') if n.isdigit()))[-1]
refs={p.name:p for p in bin.glob('*.dll') if p.name.startswith(('MiApp.','DocuArchi','Dapper','Microsoft.Extensions.'))}
refs.update({p.name:p for p in framework.glob('Microsoft.*.dll')})
repositories=[]
for checkout in checkout:
 repo=Path(checkout['root']); assert repo.is_dir() and repo.is_relative_to(root.parent)
 folder=repo/'obj/scrum491-doc-references';folder.mkdir(parents=True,exist_ok=True)
 names=[]
 for name,source in refs.items():
  shutil.copy2(source,folder/name);names.append('obj/scrum491-doc-references/'+name)
 old=repo/'.tmp/scrum491-doc-references'
 if old.exists():
  import hashlib
  assert old.resolve().is_relative_to(repo.resolve()) and not old.is_symlink()
  for name in refs:
   previous=old/name
   if previous.exists():
    assert previous.is_file() and not previous.is_symlink()
    assert hashlib.sha256(previous.read_bytes()).digest()==hashlib.sha256((folder/name).read_bytes()).digest()
    previous.unlink()
  if not list(old.iterdir()):old.rmdir()
  if not list((repo/'.tmp').iterdir()):(repo/'.tmp').rmdir()
 repositories.append(dict(name=checkout['repo'],include=scope[checkout['repo']],context=[],references=sorted(names),globalUsings=['Microsoft.Extensions.DependencyInjection','Microsoft.Extensions.Configuration'] if checkout['repo']=='DocuArchi.Api' else [],defines=[],exclude=[]))
docs.mkdir(parents=True,exist_ok=True);(docs/'Diagramas').mkdir(exist_ok=True)
documents=['01-Resumen.md','02-Cambios-Tecnicos.md','02-Modelo-De-Requerimientos.md','04-Funciones.md','05-Pruebas.md','05-Contratos-Api.md','06-Documento-Tecnico-Frontend.md','Traspaso-BE02-BE05.md']
for name in documents+['Diagramas/'+name for name in ['01-Casos-De-Uso.md','02-Secuencia.md','03-Estados.md','04-Clases.md']]:
 if not (docs/name).exists():(docs/name).write_text('Pendiente de contraste con símbolos implementados.\n',encoding='utf-8')
config=dict(schemaVersion=1,repositories=repositories,contract='diagram-contract.json',inventory='04-Funciones.md',useCaseDocument='02-Modelo-De-Requerimientos.md',requiredUseCases=['UC-01','UC-02','UC-03'],requiredDocuments=documents,requiredDiagrams=[])
(docs/'documentation-local.json').write_text(json.dumps(config,indent=2,ensure_ascii=False)+'\n',encoding='utf-8')
if not (docs/'diagram-contract.json').exists():(docs/'diagram-contract.json').write_text('{"symbols":[],"diagrams":[],"relations":[],"useCases":[]}',encoding='utf-8')
checkouts=json.loads((change/'implementation-checkouts.json').read_text(encoding='utf-8-sig'))['checkouts']
(root/'.tmp/scrum491-repo-map.json').write_text(json.dumps({c['repo']:c['root'] for c in checkouts},indent=2),encoding='utf-8')
(root/'.tmp/scrum491-leg-request.json').write_text(json.dumps(dict(repositories=[dict(name=c['repo'],root=c['root'],baseRef=c['baseRef']) for c in checkouts]),indent=2),encoding='utf-8')
(change/'local-documentation.json').write_text(json.dumps(dict(schemaVersion=1,scopes=[str((docs/'documentation-local.json').relative_to(root)).replace('\\','/')]),indent=2)+'\n',encoding='utf-8')
print('PREPARED_DOC_SCOPES',len(repositories),'REFERENCE_FILES',len(refs))
