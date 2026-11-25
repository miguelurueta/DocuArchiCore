'use strict';
const C=require('./src/scrum500RealSupport.cjs');
const {spawnSync}=require('node:child_process');
const actions={close:{evidence:'232-cierre-temporal-autorizado-expediente-575.json'},open:{evidence:'238-restauracion-estado-expediente-575.json',required:'237-host-real-expediente-cerrado-detenido.json'},sign:{evidence:'239-activacion-temporal-flags-firma-19263.json',required:'238-restauracion-estado-expediente-575.json'},unsign:{evidence:'245-restauracion-flags-firma-19263.json',required:'244-host-real-documento-firmado-detenido.json'}};
function run(){
 const action=process.argv[2],definition=actions[action];
 C.ensure(definition,'TEMP_STATE_ACTION_OUT_OF_SCOPE');
 const baseline=C.jsonc(C.path.join(C.evidence,'231-preparacion-estados-temporales-restricciones-autorizadas.json'));
 C.ensure(baseline.userAuthorizedTemporaryBusinessStates&&baseline.before.document.ID===19263&&baseline.before.expedientes[0].id===575,'TEMP_STATE_BASELINE_MISSING');
 const sourceCheckpointSha256=C.assertProductSources();
 if(definition.required){const prior=C.jsonc(C.path.join(C.evidence,definition.required));C.ensure(prior.stoppedOwnedHost===true||prior.result?.status==='applied','TEMP_STATE_PRIOR_STEP_NOT_VERIFIED');}
 C.ensure(!C.fs.existsSync(C.path.join(C.evidence,definition.evidence)),'PRESERVE_EXISTING_EVIDENCE');
 const scratch=C.path.join(C.root,'.tmp/scrum500-authorized-temporary-restrictions');C.fs.mkdirSync(scratch,{recursive:true});
 const marker=C.path.join(scratch,action+'-attempt.json');
 C.ensure(!C.fs.existsSync(marker),'TEMP_STATE_PREVIOUS_ATTEMPT_REQUIRES_READ_ONLY_VERIFICATION');
 const settings=C.privateSettings(),key=Object.keys(settings.connections).find(k=>k.toUpperCase()==='MYSQLCONNECTION_DA');
 C.ensure(key&&settings.connections[key],'TEMP_STATE_DA_CONNECTION_MISSING');
 C.fs.writeFileSync(marker,JSON.stringify({action,startedAtUtc:new Date().toISOString(),automaticRetryAllowed:false})+'\n',{flag:'wx'});
 const child=spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',C.path.join(C.root,'Tools/e2e-agent/src/scrum500TemporaryRestrictionState.ps1'),'-Action',action],{encoding:'utf8',windowsHide:true,timeout:90000,maxBuffer:1024*1024,env:{...process.env,SCRUM500_TEMP_STATE_CONNECTION:settings.connections[key]}});
 let result;try{result=JSON.parse(child.stdout.replace(/^\uFEFF/,''));}catch{result={status:'unconfirmed',code:'TEMP_STATE_TRANSPORT_UNCONFIRMED',automaticRetryAllowed:false};}
 const evidence=C.writeEvidence(definition.evidence,{phase:'explicitly_authorized_temporary_business_state',action,result,sourceCheckpointSha256,authorizedByUserCurrentInstruction:true,onlyStatesChanged:true,storageCodeOrConfigurationChanged:false,cryptographicSignatureCreated:false,automaticRetryAllowed:false});
 process.stdout.write(JSON.stringify({action,...result,evidence})+'\n');if(child.status!==0||result.status!=='applied')process.exitCode=1;
}
try{run();}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'TEMP_STATE_PREPARATION_FAILED',automaticRetryAllowed:false})+'\n');process.exitCode=1;}
