import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import {spawnSync} from 'node:child_process';
import {fileURLToPath} from 'node:url';
import assert from 'node:assert/strict';
const herramienta=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'..');
const repo=path.resolve(herramienta,'../..'),raiz=path.join(repo,'.tmp');
const temporal=path.join(raiz,'asistente-inicio-'+crypto.randomBytes(8).toString('hex'));
fs.mkdirSync(path.join(temporal,'config'),{recursive:true});
try{
  fs.copyFileSync(path.join(herramienta,'iniciar-asistente.ps1'),path.join(temporal,'iniciar-asistente.ps1'));
  fs.cpSync(path.join(herramienta,'src'),path.join(temporal,'src'),{recursive:true});
  fs.copyFileSync(path.join(herramienta,'config/conexiones.example.json'),path.join(temporal,'config/conexiones.local.json'));
  const r=spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(temporal,'iniciar-asistente.ps1'),'-SoloDoctor'],{encoding:'utf8',windowsHide:true});
  assert.equal(r.status,1);
  assert.equal(JSON.parse(r.stdout).aprobado,false,'Debe encontrar la configuracion predeterminada y bloquear el proveedor de ejemplo');
  assert.equal(r.stderr.trim(),'');
  const evidencia=path.join(repo,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-asistente-html-powershell/evidencias/inicio-predeterminado.json');
  fs.writeFileSync(evidencia,JSON.stringify({resultado:'PASS',fechaUtc:new Date().toISOString(),comando:'node Tools/administracion-local/tests/inicio-predeterminado.mjs',caso:'Inicio sin -Configuracion encuentra config/conexiones.local.json; doctor devuelve JSON controlado. Sin conexiones de BD.',sha256Iniciador:crypto.createHash('sha256').update(fs.readFileSync(path.join(herramienta,'iniciar-asistente.ps1'))).digest('hex')},null,2));
  console.log('Inicio con configuracion predeterminada: PASS');
}finally{
  const resuelto=path.resolve(temporal);
  if(!resuelto.startsWith(path.resolve(raiz)+path.sep)||!/^asistente-inicio-[a-f0-9]{16}$/.test(path.basename(resuelto)))throw new Error('Limpieza fuera de fixture');
  fs.rmSync(resuelto,{recursive:true,force:true});
}
