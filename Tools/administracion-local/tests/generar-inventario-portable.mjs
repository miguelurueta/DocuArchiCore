import fs from 'node:fs';import path from 'node:path';import crypto from 'node:crypto';import {createRequire}from'node:module';
const req=createRequire(import.meta.url),ts=req(process.env.ASISTENTE_QA_TYPESCRIPT||'D:/imagenesda/React/DocuArchiCore.react/node_modules/typescript');
const folder='Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-plantillas-portables-rbac/';
const ps=JSON.parse(fs.readFileSync(folder+'evidencias/inventario-powershell.json','utf8').replace(/^\uFEFF/,''));
const hash=file=>crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
const js=[];
for(const file of ['Tools/administracion-local/plantillas.js','Tools/administracion-local/asistente.html']){
 const full=fs.readFileSync(file,'utf8');const segments=file.endsWith('.html')?[...full.matchAll(/<script>([\s\S]*?)<\/script>/g)].map(m=>m[1]):[full];
 for(const text of segments){const source=ts.createSourceFile(file,text,ts.ScriptTarget.Latest,true,ts.ScriptKind.JS);
  if(source.parseDiagnostics.length)throw new Error('JS parse failed '+file);
  function visit(node){if(ts.isFunctionLike(node)&&node.body){let name=node.name?.getText(source);if(!name&&ts.isVariableDeclaration(node.parent))name=node.parent.name.getText(source);const line=source.getLineAndCharacterOfPosition(node.pos).line+1;js.push({ruta:file,nombre:name||'callback_anónimo_L'+line,linea:line,parametros:node.parameters.map(p=>p.getText(source)),retornoDeclarado:node.type?.getText(source)||'No anotado; JavaScript dinamico',descripcion:name?'Funcion nombrada revisada en su modulo':'Callback/IIFE: contexto de llamada y closure revisados en su modulo',sha256:hash(file)});}ts.forEachChild(node,visit);}visit(source);
 }
}
fs.writeFileSync(folder+'evidencias/inventario-javascript.json',JSON.stringify(js,null,2)+'\n');
const esc=s=>String(s).replaceAll('|','\\|').replaceAll('\n',' ');
const table=rows=>rows.map(r=>`| DocuArchiCore | ${r.ruta.endsWith('.ps1')?'Función PS':'Función/callback JS'} | ${r.ruta} | No aplica: función/closure | ${esc(r.nombre)} | ${esc(r.parametros.join(', ')||'Sin parámetros')} | ${esc(r.retornoDeclarado)} | ${esc(r.descripcion)} | ${esc(r.dependencias?.join(', ')||'DOM/closure y helpers del módulo; revisión dinámica')} |`).join('\n');
fs.writeFileSync(folder+'08-Inventario.md',`# Inventario de fuentes de la extensión

Extracción AST de PowerShell y JavaScript del checkout local; no Roslyn ni inventario C#. Los parámetros son los declarados en fuente. Retornos dinámicos sin anotación se identifican como tales, sin inventar tipos estáticos. En el HTML, las líneas JS corresponden al bloque script. Los callbacks anónimos se localizan por línea/contexto y hash. Los modelos/retornos HTTP observables se detallan en 05-Contrato-Local.md y se prueban por transporte real.

Alcance: todas las funciones de src/*.ps1, plantillas.js y script de asistente.html. El iniciador se revisa como script sin funciones; tests y scripts temporales son contexto de verificación, no producción. No se inspeccionan ni cambian métodos C# en este alcance. Rutas por repo, funciones, firmas, ayuda y hashes en los JSON de evidencias. Las dependencias principales son las llamadas reales de 06-Arquitectura-Y-Diagramas.md: diagnóstico/configuración -> normalización/snapshot -> modelo -> proyección/SQL/informe -> transporte/UI.

## PowerShell: ${ps.length} funciones

| Repo | Tipo | Ruta | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno declarado | Descripción | Dependencias |
|---|---|---|---|---|---|---|---|
${table(ps)}

## JavaScript: ${js.length} funciones/callbacks

| Repo | Tipo | Ruta | Clase/interfaz | Nombre exacto | Parámetros/tipos | Retorno declarado | Descripción | Dependencias |
|---|---|---|---|---|---|---|---|
${table(js)}

Revisión semántica manual: privacidad del catálogo, separación de actores/destino, validación de dependencias, orden SQL, asignación opcional, impacto, guards/exportación, escape de UI y frontera HTTP. Se contrastaron parámetros y efectos con código y pruebas; los resultados vigentes y hashes se conservan en revision-local.json. La extracción estructural por sí sola no acredita todos esos comportamientos ni compatibilidad con todos los MySQL.
`);
console.log(JSON.stringify({powershell:ps.length,javascript:js.length}));
