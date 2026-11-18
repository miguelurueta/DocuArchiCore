'use strict';
const fs=require('node:fs'),path=require('node:path'),cp=require('node:child_process'),crypto=require('node:crypto');
const shared=require('../run-scrum485-real.cjs');
const ci=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const hash=o=>crypto.createHash('sha256').update(Buffer.isBuffer(o)?o:JSON.stringify(o)).digest('hex');
const norm=v=>String(v??'').trim().toUpperCase();

async function run({root,own,connection,client,baseUrl,auth,claims,report,check,save}){
 const evidence=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-494-identidades-copiar-datos/Evidencias');
 const rawPlan=fs.readFileSync(path.join(evidence,'plan-fixture-minimo.json')),plan=JSON.parse(rawPlan),authorization=JSON.parse(fs.readFileSync(path.join(evidence,'autorizacion-fixture-minimo.json'),'utf8'));
 check('owned_fixture_authorization',authorization.issueKey==='SCRUM-494'&&authorization.status==='approved_bounded_fixture_scope'&&authorization.planSha256===hash(rawPlan));
 check('exact_owned_fixture_scope',plan.newRows===2&&plan.document.id===5&&plan.document.indexId===7&&plan.document.templateId===67&&plan.document.table==='rad_gestion'&&/^SCRUM494-E2E-[a-f0-9]{10}-IN$/.test(plan.document.sequence));
 const identityPath=path.join(own,'real-login-identity-private.json');fs.writeFileSync(identityPath,JSON.stringify({realLogin:true,usuarioid:Number(claims.usuarioid),alias:String(claims.defaulalias).toUpperCase()}));
 const privateResponses=[];let baseline,queries,primaryError;const secondaryErrors=[];
 function operation(operation){
  const result=cp.spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'scrum494OwnedFixture.ps1'),'-Operation',operation,'-PrivateDirectory',own,'-IdentityPath',identityPath],{cwd:root,windowsHide:true,encoding:'utf8',timeout:180000,maxBuffer:8*1024*1024,env:{...process.env,SCRUM494_MYSQL_CONNECTION_STRING:connection}});
  fs.writeFileSync(path.join(own,'helper-'+operation+'-private.json'),JSON.stringify({exitCode:result.status,stdout:result.stdout,stderr:result.stderr,errorType:result.error?.code??null}));
  if(result.status!==0){let code;try{code=JSON.parse(result.stderr.trim()).reason;}catch{}throw Error(/^[A-Z_]+$/.test(code||'')?code:'OWNED_FIXTURE_HELPER_FAILED');}
  const output=JSON.parse(result.stdout.replace(/^\uFEFF/,''));report.fixtureOperations??=[];report.fixtureOperations.push({operation,...output});save();return output;
 }
 function snapshot(label){
  check('read_only_snapshot_'+label,queries.every(q=>/^SELECT\s/i.test(q)&&!q.includes(';')));
  // The full comparison is about 2 MB; the legacy wrapper limits stdout to 1 MB.
  const result=cp.spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',path.join(__dirname,'scrum426ReadCatalog.ps1')],{input:JSON.stringify(queries),encoding:'utf8',windowsHide:true,maxBuffer:16*1024*1024,timeout:180000,env:{...process.env,SCRUM307_MYSQL_CONNECTION_STRING:connection}});
  if(result.status!==0){
   report.snapshotFailure={label,exitCode:result.status,errorCode:result.error?.code??null,helperFailure:(result.stderr||'').match(/SCRUM426_READ_ONLY_BATCH_FAILED query=\d+ type=[A-Za-z]+(?: phase=[A-Za-z]+)?/)?.[0]??null};save();throw Error('OWNED_SNAPSHOT_READ_FAILED');
  }
  const rows=JSON.parse(result.stdout).map(r=>r.rows);fs.writeFileSync(path.join(own,'sql-'+label+'-private.json'),JSON.stringify(rows));return hash(rows);
 }
 async function preview(phase,mode,expectedSender){
  const body={RadicadoOrigen:plan.document.sequence,IdPlantillaOrigen:67,IdPlantillaDestino:67,TipoDestino:'entrante',Modo:mode,CamposDestinoActuales:{}};
  const response=await client.request({method:'POST',url:baseUrl+'/api/radicacion/consulta-previa/copiar-datos',data:body,headers:{Accept:'application/json',Authorization:'Bearer '+auth.token}});
  privateResponses.push({name:phase+'_'+mode,request:body,response:response.data});fs.writeFileSync(path.join(own,'respuestas-privadas.json'),JSON.stringify(privateResponses,null,2));
  const fields=ci(ci(response.data,'data'),'Campos')||[],special=fields.filter(f=>['remitente','destinatario'].includes(ci(f,'NombreCanonico')));
  const row={name:phase+'_'+mode,status:response.statusCode,success:ci(response.data,'success')??null,durationMs:response.durationMs,specialFields:special.map(f=>({canonical:ci(f,'NombreCanonico'),strategy:ci(f,'Estrategia'),referenceId:ci(ci(f,'Referencia'),'Id')??null,referenceRole:ci(ci(f,'Referencia'),'Rol')??null,referenceType:ci(ci(f,'Referencia'),'Tipo')??null,targetKey:ci(ci(f,'Referencia'),'NombreCampoIdDestino')??null})),requestId:ci(ci(response.data,'meta'),'RequestId')??null};
  report.cases.push(row);save();check('http_'+row.name,row.status===200&&row.success===true);check('both_special_fields_'+row.name,special.length===2);
  const [stored,external,internal]=shared.readBatch(connection,[`SELECT Remit_Dest_Interno_id_Remit_Dest_Int,Destinatario_Externo_id_Dest_Ext,Remitente_Cor,Destinatario_Cor FROM rad_gestion WHERE id_Radicado=5 AND System_Plantilla_Radicado_id_Plantilla=67 AND Consecutivo_Rad='${plan.document.sequence}'`,'SELECT id_Dest_Ext,Nombre_Remitente FROM destinatario_externo WHERE id_Dest_Ext=7','SELECT id_Remit_Dest_Int,Nombre_Remitente,Estado_Usuario FROM remit_dest_interno WHERE id_Remit_Dest_Int=178']);
  check('independent_oracle_'+row.name,stored.length===1&&external.length===1&&internal.length===1&&Number(ci(stored[0],'Remit_Dest_Interno_id_Remit_Dest_Int'))===(expectedSender?7:0)&&Number(ci(stored[0],'Destinatario_Externo_id_Dest_Ext'))===(expectedSender?178:0)&&Number(ci(internal[0],'Estado_Usuario'))===0);
  for(const role of ['remitente','destinatario']){
   const field=special.find(f=>ci(f,'NombreCanonico')===role),ref=ci(field,'Referencia'),available=role==='remitente'&&expectedSender;
   check('strategy_'+row.name+'_'+role,ci(field,'Estrategia')===(available?'copiar':'sugerir'));
   check('source_text_'+row.name+'_'+role,norm(ci(field,'Valor'))===norm(ci(stored[0],role==='remitente'?'Remitente_Cor':'Destinatario_Cor')));
   if(available){
    check('external_reference_'+row.name,ref&&Number(ci(ref,'Id'))===7&&ci(ref,'Rol')==='remitente'&&ci(ref,'Tipo')==='tercero_externo'&&ci(ref,'NombreCampoIdDestino')==='Destinatario_Externo_id_Dest_Ext');
    check('external_catalog_match_'+row.name,norm(ci(stored[0],'Remitente_Cor'))===norm(ci(external[0],'Nombre_Remitente')));
   }else check('omitted_reference_'+row.name+'_'+role,!Object.keys(field).some(k=>k.toLowerCase()==='referencia'));
  }
  row.oracleMatches=true;save();
 }
 try{
  const [templates]=shared.readBatch(connection,["SELECT id_Plantilla,Nombre_Plantilla_Radicado FROM system_plantilla_radicado WHERE UPPER(TRIM(Tipo_Plantilla)) IN ('RADICACION ENTRANTE','RADICACION SALIENTE') ORDER BY id_Plantilla"]);
  const tables=[...new Set(templates.map(t=>String(ci(t,'Nombre_Plantilla_Radicado'))))];check('safe_snapshot_tables',tables.length>0&&tables.every(t=>/^[A-Za-z_][A-Za-z0-9_]{0,99}$/.test(t)));
  queries=[...tables.map(t=>'SELECT * FROM `'+t+'` ORDER BY id_Radicado'),...['ra_registro_general_radicacion','ra_entr_relacion_radicados','ra_relacion_radicados_respuestas','ra_relacion_radicado_externo_expediente','system_plantilla_consecutivo_radicado','system_plantilla_radicado'].map(t=>'SELECT * FROM '+t+' ORDER BY 1'),'SELECT * FROM destinatario_externo WHERE id_Dest_Ext=7','SELECT * FROM remit_dest_interno WHERE id_Remit_Dest_Int=178',"SELECT TABLE_NAME,ENGINE,AUTO_INCREMENT FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('rad_gestion','ra_registro_general_radicacion') ORDER BY TABLE_NAME"];
  report.phase='fixture_snapshot';save();baseline=snapshot('baseline');report.sql={beforeSha256:baseline,queryCount:queries.length,querySha256:hash(queries),scope:'Full configured document tables, general index, three link tables, templates/consecutive config, referenced catalogue rows and two auto-increments'};
  report.phase='fixture_seed';save();operation('seed');report.fixtureRowsInserted=2;report.documentWritesExecuted=2;
  operation('inspect');const seeded=snapshot('inactive-before');
  report.phase='inactive_internal';save();for(const mode of ['agrega','remplaza'])await preview('inactive_internal',mode,true);
  const afterInactive=snapshot('inactive-after');check('inactive_preview_sql_unchanged',seeded===afterInactive);
  report.phase='fixture_zero';save();operation('zero');report.fixtureOwnedUpdates=1;report.documentWritesExecuted=3;operation('inspect');const zeroed=snapshot('zero-before');
  report.phase='zero_ids';save();for(const mode of ['agrega','remplaza'])await preview('zero_ids',mode,false);
  const afterZero=snapshot('zero-after');check('zero_preview_sql_unchanged',zeroed===afterZero);
  report.phaseSnapshots={inactiveBefore:seeded,inactiveAfter:afterInactive,zeroBefore:zeroed,zeroAfter:afterZero};
 }catch(error){primaryError=error;report.primaryFixtureError=/^[A-Z_a-z0-9]+$/.test(error.message)?error.message:'OWNED_FIXTURE_RUN_FAILED';}
 finally{
  const journal=path.join(own,'ownership.json');
  if(fs.existsSync(journal)){
   const state=JSON.parse(fs.readFileSync(journal,'utf8').replace(/^\uFEFF/,''));
   if(state.seedCommitConfirmed&&state.state!=='cleaned'){
    try{operation('cleanup');report.fixtureRowsDeleted=2;report.documentWritesExecuted=(report.documentWritesExecuted||0)+2;report.fixtureCleanupConfirmed=true;}
    catch(error){report.fixtureCleanupConfirmed=false;report.fixtureCleanupError=/^[A-Z_]+$/.test(error.message)?error.message:'OWNED_CLEANUP_FAILED';secondaryErrors.push(error);}
   }else if(state.seedCommitAttempted&&!state.seedCommitConfirmed){report.fixtureCleanupConfirmed=false;report.fixtureCommitStateUncertain=true;}
  }
  if(baseline){try{const final=snapshot('final');report.sql.afterSha256=final;check('outside_scope_and_auto_increments_unchanged',baseline===final);}catch(error){secondaryErrors.push(error);}}
  report.fixtureSecondaryErrors=secondaryErrors.map(e=>/^[A-Z_a-z0-9]+$/.test(e.message)?e.message:'OWNED_FIXTURE_SECONDARY_FAILURE');
  save();
 }
 if(primaryError)throw primaryError;if(secondaryErrors.length)throw secondaryErrors[0];
 check('four_owned_fixture_cases',report.cases.length===4&&report.cases.every(c=>c.oracleMatches));check('owned_fixture_cleaned',report.fixtureCleanupConfirmed===true);
 report.fixturePlanSha256=hash(rawPlan);report.fixtureAuthorizationSha256=hash(fs.readFileSync(path.join(evidence,'autorizacion-fixture-minimo.json')));report.fixtureHelperSha256=hash(fs.readFileSync(path.join(__dirname,'scrum494OwnedFixture.ps1')));report.fixtureModuleSha256=hash(fs.readFileSync(__filename));report.previewDatabaseWrites=0;
}
module.exports={run};
