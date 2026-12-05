import fs from 'node:fs';
import path from 'node:path';
import crypto from 'node:crypto';
import assert from 'node:assert/strict';

export async function probarSqlSeparado({peticion,sql,herramienta,salidaActual}){
  const out=(process.env.ASISTENTE_QA_DOCROOT?path.join(process.env.ASISTENTE_QA_DOCROOT,'evidencias'):path.resolve(herramienta,'../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-autonomo/evidencias')),cases=[];
  fs.mkdirSync(out,{recursive:true});
  const test=async(nombre,run)=>{await run();cases.push({nombre,resultado:'passed'});console.log('PASS menus autonomos '+nombre);};
  const ok=async(route,body)=>{const r=await peticion(route,body);assert.ok(r.status<300,JSON.stringify({route,status:r.status,errors:r.body?.errors}));return r.body.data;};
  const template=JSON.parse(fs.readFileSync(path.join(herramienta,'catalogo/administracion-ocr.json'),'utf8'));
  template.modulo.codigo='QA_AUTO_MENUS';
  template.menus[0].valueNode='ADM-SEP-PDOC-01';template.menus[1].valueNode='ADM-SEP-OCR-01';template.menus[1].padreValueNode='ADM-SEP-PDOC-01';template.menus[1].ruta='/dashboard/administrador/sql-autonomo';template.menus[1].valueCard='ADM-SEP-OCR-01_card_boton';
  template.permisos[1].codigo='ADM_SEPARADO_MENU_CONSULTA';template.enlacesMenu=[{valueNode:'ADM-SEP-PDOC-01',permisoCodigo:'ADM_SEPARADO_MENU_CONSULTA'},{valueNode:'ADM-SEP-OCR-01',permisoCodigo:'ADM_SEPARADO_MENU_CONSULTA'}];
  const request={connectionId:'fixture',plantilla:template,operadorGestionId:200,motivo:'QA SQL autonomo menus',asignacion:null};
  const plan=await ok('/local/despliegues/planes',request),bundle=await ok('/local/paquetes',{planId:plan.planId,revision:plan.revision,fingerprint:plan.fingerprint,confirmaciones:{revisionRevisada:true}});
  const raw=async(id)=>(await peticion(`/local/paquetes/${bundle.packageId}/archivos/${id}`)).text;
  const pre=await raw('prevalidacion'),main=await raw('ensayo'),app=await raw('aplicacion'),verify=await raw('verificacion');
  const rows=()=>sql("SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode IN ('ADM-SEP-PDOC-01','ADM-SEP-OCR-01');");
  await test('seis-archivos-version4-integridad',async()=>{
    assert.equal(bundle.files.length,6);const manifest=JSON.parse(await raw('manifiesto'));assert.equal(manifest.templateVersion,4);assert.equal(manifest.files.length,5);
    for(const f of manifest.files)assert.equal(crypto.createHash('sha256').update(await raw(f.fileId)).digest('hex'),f.sha256);
  });
  await test('consultas-separadas-transaccion-propia-y-solo-dml-solicitado',async()=>{
    for(const text of [pre,main,app]){assert.equal((text.match(/^START TRANSACTION;/gm)||[]).length,1);assert.ok(!text.includes('UNION ALL'));assert.ok(!text.includes('@asistente_plan_validado'));assert.ok(text.includes('information_schema.COLUMNS'));}
    assert.match(pre,/ROLLBACK;\s*$/);assert.match(main,/ROLLBACK;\s*$/);assert.match(app,/COMMIT;\s*$/);
    assert.ok(!/^UPDATE /m.test(main));assert.equal((main.match(/^INSERT INTO /gm)||[]).length,5);assert.ok(!verify.includes('INSERT INTO'));assert.ok(!plan.diff.some(d=>d.action==='reordenar'));
    assert.ok(Math.max(...main.split(';').map(s=>Buffer.byteLength(s)))<10000);
  });
  await test('ensayo-solo-sin00-valida-y-revierte',async()=>{assert.equal(sql(main).split('\n')[0],'1');assert.equal(rows(),'0');});
  await test('diagnostico-y-ensayo-en-conexiones-distintas',async()=>{assert.equal(sql(pre).split('\n')[0],'1');assert.equal(sql(main).split('\n')[0],'1');assert.equal(rows(),'0');});
  await test('repetir-ensayo-no-requiere00-ni-autorizacion-previa',async()=>{assert.deepEqual(sql(main+'\n'+main).split('\n').slice(0,2),['1','1']);assert.equal(rows(),'0');});
  await test('cambio-tras-diagnostico-bloquea-aplicacion-nueva',async()=>{
    const before=sql("SELECT HEX(NombreModulo) FROM ra_menu_principal WHERE ValueNode='ADM-PR-00';");assert.match(before,/^[a-f0-9]+$/i);
    assert.equal(sql(pre).split('\n')[0],'1');sql("UPDATE ra_menu_principal SET NombreModulo='Raiz modificada QA' WHERE ValueNode='ADM-PR-00';");
    try{assert.match(sql(app),/^0(?:\r?\n|$)/);assert.equal(rows(),'0');}
    finally{sql("UPDATE ra_menu_principal SET NombreModulo=CONVERT(0x"+before+" USING utf8mb4) WHERE ValueNode='ADM-PR-00';");}
  });
  await test('aplicacion-sola-y-replay-preservan-padre-hijo-y-auditoria',async()=>{
    assert.equal(sql(app).split('\n')[0],'1');assert.equal(rows(),'2');
    const audit="SELECT m.IdMenuPrincipal,m.IdPadre,mp.creado_en,mp.creado_por FROM ra_menu_principal m JOIN adm_menu_permiso mp ON mp.id_menu_principal=m.IdMenuPrincipal WHERE m.ValueNode IN ('ADM-SEP-PDOC-01','ADM-SEP-OCR-01') ORDER BY m.ValueNode;",before=sql(audit);
    assert.equal(sql(app).split('\n')[0],'1');assert.equal(sql(audit),before);
    assert.equal(sql("SELECT COUNT(*) FROM ra_menu_principal h JOIN ra_menu_principal p ON h.IdPadre=p.IdMenuPrincipal WHERE h.ValueNode='ADM-SEP-OCR-01' AND p.ValueNode='ADM-SEP-PDOC-01';"),'1');
    assert.equal((await ok('/local/verificaciones',{planId:plan.planId,revision:plan.revision})).estado,'coincidente');assert.match(sql(verify),/^200\tNULL/);
  });
  await test('descarga-anonima-y-paquete-inexistente-rechazados',async()=>{assert.equal((await peticion(`/local/paquetes/${bundle.packageId}/archivos/prevalidacion`,undefined,{headers:{Cookie:''}})).status,401);assert.equal((await peticion(`/local/paquetes/${'0'.repeat(32)}/archivos/prevalidacion`)).status,404);});
  await test('archivo-alterado-no-supera-integridad',async()=>{
    const target=path.resolve(salidaActual,bundle.packageId,'00-prevalidacion.sql');assert.ok(target.startsWith(path.resolve(salidaActual)+path.sep));const bytes=fs.readFileSync(target);
    try{fs.appendFileSync(target,'\n-- QA integridad');const r=await peticion(`/local/paquetes/${bundle.packageId}/archivos/prevalidacion`);assert.equal(r.status,409);assert.equal(r.body.errors[0].Code,'ADMIN_ASSISTANT_CONFLICT');}finally{fs.writeFileSync(target,bytes);}
  });
  fs.writeFileSync(path.join(out,'aceptacion-menus-autonomos.json'),JSON.stringify({resultado:'passed',fechaUtc:new Date().toISOString(),casos:cases,alcance:'SQL/HTTP reales en Docker exclusivo, configuracion sin personas y padre/hijo; sin bases reales.'},null,2)+'\n');
}
