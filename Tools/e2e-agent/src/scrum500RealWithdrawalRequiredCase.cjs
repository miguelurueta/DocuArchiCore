'use strict';
const R=require('./scrum500RealRadicacionNoopCase.cjs');
const scratch=R.path.join(R.root,'.tmp/scrum500-real-radicacion-withdrawal-required-16281');
const request={method:'PATCH',path:'/api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/16281',body:{Contexto:'RADICACION',NombreGabinete:'CONTABIL',Radicado:'2600496700166',Tipo:'entrante',IdTipologiaDocumental:null}};
const same=(a,b)=>JSON.stringify(a)===JSON.stringify(b);
function snapshot(){
 const state=R.snapshot();
 const withdrawalPolicy=R.readSql(["SELECT ID_RA_CONFIG AS ConfigurationId,tipo_doc_entrante_id_Tipo_Doc_Entrante AS TramiteId,OBLIGA_LISTA_CHEQUEO AS RequiresTypology FROM ra_dig_config_digitalizacion WHERE tipo_doc_entrante_id_Tipo_Doc_Entrante=296 ORDER BY ID_RA_CONFIG LIMIT 2"])[0].rows;
 return {...state,withdrawalPolicy};
}
function validateBefore(state){
 R.validateBefore(state);
 R.ensure(state.withdrawalPolicy.length===1&&state.withdrawalPolicy[0].ConfigurationId===30&&state.withdrawalPolicy[0].TramiteId===296&&state.withdrawalPolicy[0].RequiresTypology===1,'WITHDRAWAL_POLICY_NO_LONGER_REQUIRES_TYPOLOGY');
}
function compare(before,after){
 const permissions=rows=>rows.map(row=>[row.IdRadicador,row.UTIL_RA_UPDATE_TIPOLOGIA]).sort((a,b)=>a[0]-b[0]||a[1]-b[1]);
 return {...R.compare(before,after),withdrawalPolicyUnchanged:!!after&&same(before.withdrawalPolicy,after.withdrawalPolicy),authorizedRadicacionContextUnchanged:!!after&&same(before.contexts,after.contexts)&&same(before.gestionRelations,after.gestionRelations)&&same(before.targetRules,after.targetRules)&&same(permissions(before.permissionRows),permissions(after.permissionRows))};
}
function readPin(){
 const file=R.path.join(scratch,'preflight-ready.json');
 R.ensure(R.fs.existsSync(file),'WITHDRAWAL_REQUIRED_PREFLIGHT_NOT_READY');
 const pin=R.jsonc(file);
 R.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(pin.name)&&R.hash(R.path.join(R.evidence,pin.name))===pin.sha256,'WITHDRAWAL_REQUIRED_PREFLIGHT_PIN_INVALID');
 const value=R.jsonc(R.path.join(R.evidence,pin.name));
 R.ensure(value.status==='ready'&&value.caseId==='REAL-RA-02-REQUIRED','WITHDRAWAL_REQUIRED_PREFLIGHT_NOT_READY');return value;
}
module.exports={...R,scratch,request,snapshot,validateBefore,compare,readPin};
