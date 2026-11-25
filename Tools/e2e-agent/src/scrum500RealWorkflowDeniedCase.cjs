'use strict';
const W=require('./scrum500RealWorkflowNoopCase.cjs');
const S=require('./scrum500RealSupport.cjs');
const scratch=S.path.join(S.root,'.tmp/scrum500-real-workflow-denied-19263');
const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
function deniedActorState(){
 const wf=S.readSql([
  "SELECT idU_suario AS IdUsuario,Relacion_Gestion AS IdGestion,Grupos_Workflow_Rutas_Workflow_id_Ruta AS IdRuta FROM usuario_workflow WHERE idU_suario=137",
  "SELECT Usuario_Workflow_idU_suario AS IdUsuario,UTIL_WF_UPDATE_TIPOLOGIA FROM permisos_usuario_workflow WHERE Usuario_Workflow_idU_suario=137"
 ],'WF');
 const da=S.readSql(["SELECT Id_Remit_Dest_Int AS IdGestion,Relacion_Workflow AS IdWorkflow,Relacion_Id_Usuario_Radicacion AS IdRadicador FROM remit_dest_interno WHERE Id_Remit_Dest_Int=141"]);
 return {actors:wf[0].rows,permissions:wf[1].rows,gestionRelations:da[0].rows};
}
function snapshot(){return {...W.snapshot(),deniedActor:deniedActorState()};}
function validateBefore(s){
 W.validateBefore(s);
 const a=s.deniedActor;
 S.ensure(a.actors.length===1&&a.actors[0].IdUsuario===137&&a.actors[0].IdGestion===141&&a.actors[0].IdRuta===9,'DENIED_WORKFLOW_ACTOR_CHANGED');
 S.ensure(a.permissions.length===1&&a.permissions[0].UTIL_WF_UPDATE_TIPOLOGIA===0,'DENIED_WORKFLOW_PERMISSION_IS_NOT_DISABLED');
 S.ensure(a.gestionRelations.length===1&&a.gestionRelations[0].IdGestion===141&&a.gestionRelations[0].IdWorkflow===137&&a.gestionRelations[0].IdRadicador===27,'DENIED_WORKFLOW_GESTION_RELATION_CHANGED');
}
function compare(before,after){return {...W.compare(before,after),protectedWorkflowContextUnchanged:!!after&&same(before.workflow,after.workflow),actorPermissionsAndRelationsUnchanged:!!after&&same(before.deniedActor,after.deniedActor)};}
function readPin(){
 const pinFile=S.path.join(scratch,'preflight-ready.json');
 S.ensure(S.fs.existsSync(pinFile),'DENIED_WORKFLOW_PREFLIGHT_NOT_READY');
 const pin=S.jsonc(pinFile);
 S.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(pin.name)&&S.hash(S.path.join(S.evidence,pin.name))===pin.sha256,'DENIED_WORKFLOW_PREFLIGHT_PIN_INVALID');
 const value=S.jsonc(S.path.join(S.evidence,pin.name));
 S.ensure(value.status==='ready'&&value.caseId==='REAL-WF-03-PERMISO','DENIED_WORKFLOW_PREFLIGHT_NOT_READY');return value;
}
module.exports={...W,scratch,snapshot,validateBefore,compare,readPin,authConfig:S.authConfig};
