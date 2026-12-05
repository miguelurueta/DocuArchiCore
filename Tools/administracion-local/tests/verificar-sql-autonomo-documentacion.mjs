import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import assert from 'node:assert/strict';
import {fileURLToPath} from 'node:url';
import {execFileSync} from 'node:child_process';

const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../..');
const base='Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-autonomo';
const change='openspec/changes/asistente-local-administracion-html-powershell';
const read=p=>fs.readFileSync(path.join(root,p),'utf8'),json=p=>JSON.parse(read(p));
const hash=p=>crypto.createHash('sha256').update(fs.readFileSync(path.join(root,p))).digest('hex');
const refs=paths=>paths.map(p=>({path:p,sha256:hash(p)}));
const doc=read(base+'/README.md');
const symbols={
  'PaquetesSql.ps1':['Crear-PredicadoFilaRbac','Crear-ConfiguracionPersonasSqlRbac','Crear-ComprobacionesSqlRbac','Crear-SqlPrevalidacionRbac','Crear-SqlOperacionRbac','Crear-SqlVerificacionRbac','Exportar-PaqueteRbac'],
  'AlcancePlanRbac.ps1':['Crear-CondicionesEsquemaAcotadoSqlRbac'],
  'InformesHtml.ps1':['Crear-InformeHtmlRbac']
};
for(const [file,names] of Object.entries(symbols))for(const name of names){assert.ok(doc.includes('| '+name+' |'),name);assert.match(read('Tools/administracion-local/src/'+file),new RegExp('function '+name+' \\{'));}
assert.equal((doc.match(/```mermaid/g)||[]).length,4);
for(let n=1;n<=4;n++)assert.ok(doc.includes('UC-AUTO-0'+n));
for(const marker of ['DOC-01..08','LEG-01..08','ERR-01..08','templateVersion: 4','HTTP','conexión nueva','No se promete','No aplica'])assert.ok(doc.includes(marker),marker);
for(const match of doc.matchAll(/\]\(([^)]+\.md)\)/g))assert.ok(fs.existsSync(path.resolve(path.dirname(path.join(root,base,'README.md')),match[1])),match[1]);
for(const file of ['asistente.html','perfiles.js','plantillas.js','ayuda-perfiles.html','ayuda-campos.js','README.md']){
  const text=read('Tools/administracion-local/'+file);
  assert.ok(!/MISMA CONEXI[ÓO]N|misma conexión|transacción abierta|No edite los archivos|no edites los archivos/.test(text),file);
  assert.match(text,/aut[óo]nomo/i,file);
}
const resultNames=['aceptacion-perfiles.json','regresion-docker.json','aceptacion-menus-autonomos.json','aceptacion-alcance-docker.json','perfiles-componentes.json','sql-modos-componentes.json'];
const results=resultNames.map(name=>{
  const p=base+'/evidencias/'+name,r=json(p);
  assert.match(r.resultado,/^(passed|PASS)$/);assert.ok(r.casos.length>0);assert.ok(r.casos.every(c=>/^(passed|PASS)$/.test(c.resultado)));
  if(r.sources)for(const source of r.sources)assert.equal(hash(source.path),source.sha256,source.path);
  return {path:p,sha256:hash(p),cases:r.casos.length};
});
const sdk=base+'/evidencias/sdk-aislamiento.json';assert.equal(json(sdk).resultado,'PASS');
const restart=base+'/evidencias/reinicio-local.json';const restartResult=json(restart);assert.equal(restartResult.resultado,'passed');assert.equal(restartResult.httpStatus,200);assert.equal(restartResult.bootstrapSecretRecorded,false);
const syntax=execFileSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File','Tools/administracion-local/tests/validar-sintaxis.ps1'],{cwd:root,encoding:'utf8',windowsHide:true});assert.match(syntax,/correcta/);
const sources=refs(['src/PaquetesSql.ps1','src/AlcancePlanRbac.ps1','src/InformesHtml.ps1','asistente.html','perfiles.js','plantillas.js','ayuda-campos.js','ayuda-perfiles.html','README.md'].map(p=>'Tools/administracion-local/'+p));
const contextSources=refs(['src/ServidorLocal.ps1','src/PlanRbac.ps1','src/PerfilesRbac.ps1','src/DesplieguesRbac.ps1','src/ConsultasRbac.ps1','iniciar-asistente.ps1'].map(p=>'Tools/administracion-local/'+p).concat(['DocuArchiCore.csproj']));
const tests=refs(['sql-autonomo-aceptacion.mjs','casos-sql-autonomo.mjs','sql-menus-autonomo-docker.mjs','sql-archivos-separados-docker.mjs','sql-alcance-docker.mjs','casos-sql-variables.mjs','casos-sql-modos.mjs','perfiles-aceptacion.mjs','aceptacion.mjs','perfiles-componentes.ps1','sql-modos-componentes.ps1','verificar-aislamiento-sdk.mjs','validar-sintaxis.ps1','verificar-sql-autonomo-documentacion.mjs'].map(p=>'Tools/administracion-local/tests/'+p));
const documents=refs([base+'/README.md',change+'/tasks.md',change+'/design.md',change+'/README.md',change+'/proposal.md',change+'/contrato-local.md',change+'/trazabilidad.md',change+'/specs/admin-assistant-autonomous-sql/spec.md',change+'/specs/admin-assistant-sql-packages/spec.md',change+'/specs/admin-assistant-sql-person-variables/spec.md',change+'/specs/admin-assistant-sql-execution-modes/spec.md']);
const sourceDigest=crypto.createHash('sha256').update(JSON.stringify({sources,contextSources,tests,documents})).digest('hex');
const review={resultado:'reviewed_locally',fechaUtc:new Date().toISOString(),reviewedBy:'Codex',scope:'D-16/RQ-46..48/tareas18: SQL autonomo y comprobaciones individuales; manual PS/JS/SQL, sin certificacion Roslyn.',head:execFileSync('git',['rev-parse','HEAD'],{cwd:root,encoding:'utf8'}).trim(),uncommitted:true,sourceDigest,sources,contextSources,tests,documents,results,totalCases:results.reduce((s,r)=>s+r.cases,0),sdk:{path:sdk,sha256:hash(sdk)},syntax:syntax.trim(),commands:["$env:ASISTENTE_QA_SQL_VARIABLES='1'; $env:ASISTENTE_QA_SQL_MODOS='1'; node Tools/administracion-local/tests/sql-autonomo-aceptacion.mjs","$env:ASISTENTE_QA_SQL_SEPARADO='1'; $env:ASISTENTE_QA_EVIDENCIA='"+base+"/evidencias'; node Tools/administracion-local/tests/aceptacion.mjs",'powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/perfiles-componentes.ps1 -Salida '+base+'/evidencias/perfiles-componentes.json','powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/sql-modos-componentes.ps1 -Salida '+base+'/evidencias/sql-modos-componentes.json',"$env:ASISTENTE_QA_EVIDENCIA='"+sdk+"'; node Tools/administracion-local/tests/verificar-aislamiento-sdk.mjs",'node Tools/administracion-local/tests/verificar-sql-autonomo-documentacion.mjs','openspec.cmd validate asistente-local-administracion-html-powershell --strict'],manualReview:{pending:[],DOC01:'Fuentes documentadas/contexto/exclusiones declarados; solo tooling de este repo.',DOC02:'Cuatro vistas requeridas y cuatro casos contrastados con el codigo.',DOC03:'Simbolos de codigo reales; archivos/estados conceptuales; DBA y MySQL externos.',DOC04:'Firmas PS inspeccionadas manualmente; Roslyn C# no aplicable.',DOC05:'Nueve funciones afectadas inventariadas con parametros/retorno y funcion interna retirada identificada.',DOC06:'Cuatro casos con precondiciones/principal/alternativas/errores; no cambia autorizacion HTTP.',DOC07:'Resultados actuales ejecutados y hashes actuales; sin reutilizar PASS historico ni afirmar fidelidad total.',DOC08:'Comandos, resultados, alcance y limites registrados; CI intacto.'},limits:['MySQL5.7 Docker sintetico no certifica DML MySQL5.1 ni bases reales.','Revalidacion propia no excluye modificaciones de otros DBA: ventana operativa controlada.','Cliente debe detenerse al primer error; no atomicidad garantizada si ignora errores.','Personas editadas requieren configurar03; verificador HTTP conserva el plan original.','Paquetes viejos inmutables y proceso anterior requieren regeneracion/reinicio.','Correspondencia documental manual y pruebas acotadas no prueban fidelidad total del producto.']};
review.commands[1]="$env:ASISTENTE_QA_SQL_ACOTADO='1'; "+review.commands[1];
review.restart={path:restart,sha256:hash(restart)};
review.commands.push("Invoke-WebRequest -Uri 'http://127.0.0.1:8766/' -UseBasicParsing -TimeoutSec 10");
fs.writeFileSync(path.join(root,base,'evidencias/revision-local.json'),JSON.stringify(review,null,2)+'\n');
console.log('Revision local SQL autonomo: '+review.totalCases+' casos registrados, SDK/sintaxis, documentos y hashes actuales.');
