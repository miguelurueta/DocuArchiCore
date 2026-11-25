'use strict';
const W=require('./scrum500RealWorkflowNoopCase.cjs');
const S=require('./scrum500RealSupport.cjs');
const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
function createCase(mode){
 W.ensure(['closed','signed'].includes(mode),'CONTROLLED_RESTRICTION_MODE_INVALID');
 const closed=mode==='closed',caseId=closed?'REAL-COM-02-CIERRE-CONTROLADO':'REAL-COM-02-FLAG-FIRMA-CONTROLADO';
 const scratch=W.path.join(W.root,'.tmp/scrum500-real-controlled-'+mode+'-19263');
 const request={method:'PATCH',path:'/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/19263',body:{Contexto:'RADICACION',NombreGabinete:'CONTABIL',Radicado:'2600496700167',Tipo:'entrante',IdTipologiaDocumental:44}};
 function snapshot(){
  const state=W.snapshot();
  const radicacionContexts=W.readSql(["SELECT consecutivo_radicado AS Radicado,id_usuario_radicado AS RadicadorId,tipo_doc_entrante_id_Tipo_Doc_Entrante AS TramiteId FROM ra_rad_estados_modulo_radicacion WHERE consecutivo_radicado='2600496700167'"])[0].rows;
  return {...state,radicacionContexts,restrictionState:{expedienteState:state.expedientes[0]?.state,documentSignature:state.document.ESTADO_FIRMA_DIGITAL,inventorySignature:state.inventory.ESTADO_FIRMA_DIGITAL}};
 }
 function validateBefore(state){
  W.ensure(state.restrictionState.expedienteState===(closed?2:1)&&state.restrictionState.documentSignature===(closed?0:1)&&state.restrictionState.inventorySignature===(closed?0:1),'CONTROLLED_RESTRICTION_STATE_DIFFERS');
  W.ensure(state.radicacionContexts.length===1&&state.radicacionContexts[0].Radicado==='2600496700167'&&state.radicacionContexts[0].RadicadorId===27&&state.radicacionContexts[0].TramiteId===307,'CONTROLLED_RA_CONTEXT_CHANGED');
  const normalized=structuredClone(state);
  normalized.document.ESTADO_FIRMA_DIGITAL=0;normalized.inventory.ESTADO_FIRMA_DIGITAL=0;normalized.expedientes[0].state=1;
  W.validateBefore(normalized);
 }
 function compare(before,after){return {...W.compare(before,after),controlledRestrictionStateUnchanged:!!after&&same(before.restrictionState,after.restrictionState),radicacionAndWorkflowContextsUnchanged:!!after&&same(before.radicacionContexts,after.radicacionContexts)&&same(before.workflow,after.workflow)};}
 function readPin(){
  const pin=W.jsonc(W.path.join(scratch,'preflight-ready.json'));
  W.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(pin.name)&&W.hash(W.path.join(W.evidence,pin.name))===pin.sha256,'CONTROLLED_RESTRICTION_PREFLIGHT_PIN_INVALID');
  const value=W.jsonc(W.path.join(W.evidence,pin.name));W.ensure(value.status==='ready'&&value.caseId===caseId,'CONTROLLED_RESTRICTION_PREFLIGHT_NOT_READY');return value;
 }
 return {...W,authConfig:S.authConfig,mode,caseId,scratch,request,snapshot,validateBefore,compare,readPin};
}
module.exports={createCase};
