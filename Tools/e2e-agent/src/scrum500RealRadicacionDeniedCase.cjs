'use strict';
const R=require('./scrum500RealRadicacionNoopCase.cjs');
const {resolveEnvPlaceholders}=require('./config');
const scratch=R.path.join(R.root,'.tmp/scrum500-real-radicacion-denied-carolina-16281');
const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
function authConfig(){
 const cfg=R.authConfig();
 const local=R.jsonc(R.path.join(R.root,'Tools/e2e-agent/config.local.json'));
 const profile=local.authProfiles?.carolina;
 let body=null;
 if(profile){
  body=resolveEnvPlaceholders(profile).body;
  R.ensure(String(body?.User||'').trim().toLowerCase()==='carolina.cruz','CAROLINA_AUTH_PROFILE_USER_MISMATCH');
 }
 const password=process.env.E2E_SCRUM500_CAROLINA_PASSWORD||body?.Password;
 R.ensure(typeof password==='string'&&password.length>0,'CAROLINA_REAL_LOGIN_CREDENTIAL_REQUIRED');
 cfg.auth={...cfg.auth,...(profile?resolveEnvPlaceholders(profile):{}),transportRetryAttempts:1,
  body:{...cfg.auth.body,...body,User:'carolina.cruz',Password:password}};
 cfg.authProfiles={};
 return cfg;
}
function actorState(){
 const da=R.readSql([
  "SELECT Id_Remit_Dest_Int AS IdGestion,Relacion_Workflow AS IdWorkflow,Relacion_Id_Usuario_Radicacion AS IdRadicador FROM remit_dest_interno WHERE Id_Remit_Dest_Int=136 AND LOWER(TRIM(Login_Usuario))='carolina.cruz'",
  'SELECT Usuario_Radicador_id_usuario AS IdRadicador,UTIL_RA_UPDATE_TIPOLOGIA AS FlagRadicacion FROM perfilar_usuario_radicador WHERE Usuario_Radicador_id_usuario=30'
 ]);
 const wf=R.readSql([
  'SELECT idU_suario AS IdWorkflow,Relacion_Gestion AS IdGestion FROM usuario_workflow WHERE idU_suario=139',
  'SELECT idPermisos_Usuario_Workflow AS IdPerfil,Usuario_Workflow_idU_suario AS IdWorkflow,UTIL_WF_UPDATE_TIPOLOGIA AS FlagWorkflow FROM permisos_usuario_workflow WHERE Usuario_Workflow_idU_suario=139'
 ],'WF');
 return {gestionRelations:da[0].rows,radicacionProfiles:da[1].rows,workflowActors:wf[0].rows,workflowProfiles:wf[1].rows};
}
function snapshot(){return {...R.snapshot(),deniedActor:actorState()};}
function validateBefore(s){
 R.validateBefore(s);
 const a=s.deniedActor;
 R.ensure(a.gestionRelations.length===1&&a.gestionRelations[0].IdGestion===136&&a.gestionRelations[0].IdWorkflow===139&&a.gestionRelations[0].IdRadicador===30,'CAROLINA_GESTION_RELATIONS_CHANGED');
 R.ensure(a.radicacionProfiles.length===1&&a.radicacionProfiles[0].FlagRadicacion===0,'CAROLINA_RA_PERMISSION_NOT_DISABLED');
 R.ensure(a.workflowActors.length===1&&a.workflowActors[0].IdGestion===136&&a.workflowActors[0].IdWorkflow===139,'CAROLINA_WF_RELATION_CHANGED');
 R.ensure(a.workflowProfiles.length===1&&a.workflowProfiles[0].IdPerfil===110&&a.workflowProfiles[0].FlagWorkflow===1,'CAROLINA_WF_PERMISSION_NOT_ENABLED');
}
function compare(before,after){return {...R.compare(before,after),
 protectedRadicacionContextUnchanged:!!after&&same(before.contexts,after.contexts),
 selectedRuleUnchanged:!!after&&same(before.targetRules,after.targetRules),
 actorPermissionsAndRelationsUnchanged:!!after&&same(before.deniedActor,after.deniedActor)};}
function readPin(){
 const file=R.path.join(scratch,'preflight-ready.json');R.ensure(R.fs.existsSync(file),'RA_DENIED_PREFLIGHT_NOT_READY');
 const pin=R.jsonc(file);
 R.ensure(pin.name==='309-preflight-real-radicacion-sin-permiso-carolina.json'&&R.hash(R.path.join(R.evidence,pin.name))===pin.sha256,'RA_DENIED_PREFLIGHT_PIN_INVALID');
 const result=R.jsonc(R.path.join(R.evidence,pin.name));
 R.ensure(result.status==='ready'&&result.caseId==='REAL-RA-03-PERMISO','RA_DENIED_PREFLIGHT_NOT_READY');
 return result;
}
module.exports={...R,scratch,authConfig,actorState,snapshot,validateBefore,compare,readPin};
