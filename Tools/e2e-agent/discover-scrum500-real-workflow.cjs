'use strict';
const S=require('./src/scrum500RealSupport.cjs');
const discovery=[];let phase='gestion';let gestionRelation=[];
try{
 const da=S.readSql(["SELECT Id_Remit_Dest_Int,Relacion_Workflow,Relacion_Id_Usuario_Radicacion FROM remit_dest_interno WHERE Id_Remit_Dest_Int=141"]);
 gestionRelation=da[0].rows;
 for(const alias of ['WF','WFR']){
  phase=alias+'_schema';
  const schema=S.readSql(["SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('usuario_workflow','rutas_workflow','grupos_workflow','inicio_tareas_workflow','estados_tarea_workflow','permisos_usuario_workflow','configuracion_listado_ruta','configuracion_gabinete')"],alias)[0].rows;
  const result={alias,tables:schema,actors:[],routes:[],permissions:[],configuredTramiteFields:[],tasks:[]};
  discovery.push(result);
  if(schema.some(t=>t.TABLE_NAME.toLowerCase()==='usuario_workflow')){
   phase=alias+'_actor_and_permission';
   const r=S.readSql([
    "SELECT u.idU_suario AS IdUsuario,u.Relacion_Gestion AS IdGestion,g.Id_Grupo AS IdGrupo,u.Grupos_Workflow_Rutas_Workflow_id_Ruta AS IdRuta,g.id_Actividad AS IdActividad,g.Estado_Grupo AS EstadoGrupo,rw.Estado_Ruta AS EstadoRuta,rw.Nombre_Ruta AS NombreRuta FROM usuario_workflow u LEFT JOIN grupos_workflow g ON g.Id_Grupo=u.Grupos_Workflow_Id_Grupo AND g.Rutas_Workflow_id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta LEFT JOIN rutas_workflow rw ON rw.id_Ruta=u.Grupos_Workflow_Rutas_Workflow_id_Ruta WHERE u.Relacion_Gestion=141",
    "SELECT Usuario_Workflow_idU_suario,UTIL_WF_UPDATE_TIPOLOGIA FROM permisos_usuario_workflow WHERE Usuario_Workflow_idU_suario=137"
   ],alias);
   result.actors=r[0].rows;result.permissions=r[1].rows;
   for(const actor of result.actors){
    phase=alias+'_configured_route';
    S.ensure(/^[A-Za-z_][A-Za-z0-9_]{0,63}$/.test(actor.NombreRuta||''),'WORKFLOW_ROUTE_IDENTIFIER_INVALID');
    const table='DAT_ADIC_TAR'+actor.NombreRuta;
    S.ensure(table.length<=64,'WORKFLOW_ROUTE_TABLE_TOO_LONG');
    const columns=S.readSql(["SELECT COLUMN_NAME FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='"+table+"'"],alias)[0].rows;
    const configured=S.readSql(["SELECT Nombre_Campo,campo_tramite FROM configuracion_listado_ruta WHERE Rutas_Workflow_id_Ruta="+Number(actor.IdRuta)+" AND campo_tramite=1"],alias)[0].rows;
    result.configuredTramiteFields.push(...configured.map(x=>({...x,routeId:actor.IdRuta})));
    if(columns.length&&configured.length===1&&/^[A-Za-z_][A-Za-z0-9_]{0,63}$/.test(configured[0].Nombre_Campo)){
     const tasks=S.readSql(["SELECT INICIO_TAREAS_WORKFLOW_ID_TAREA AS IdTarea,RADICADO,ID_GABINETE,estado_modulo_radicado,"+configured[0].Nombre_Campo+" AS NombreTramite FROM "+table+" WHERE RADICADO='2600496700167'"],alias)[0].rows;
     result.tasks.push(...tasks.map(x=>({...x,routeId:actor.IdRuta})));
    }
   }
  }
 }
 const file=S.writeEvidence('172-discovery-real-workflow-radicado-167.json',{phase:'read_only_workflow_discovery',gestionRelation:da[0].rows,discovery,realPatchSent:false});
 process.stdout.write(JSON.stringify({status:'completed',gestionRelation:da[0].rows,discovery:discovery.map(x=>({alias:x.alias,actors:x.actors,permissions:x.permissions,configuredTramiteFields:x.configuredTramiteFields,tasks:x.tasks})),evidence:file})+'\n');
}catch(error){
 const record={status:'blocked',phase,code:error.safeCode||'WORKFLOW_DISCOVERY_FAILED',gestionRelation,discovery,realPatchSent:false};
 const file=S.writeEvidence('172-discovery-real-workflow-radicado-167.json',record);
 process.stdout.write(JSON.stringify({status:record.status,phase,code:record.code,gestionRelation,discovery:discovery.map(x=>({alias:x.alias,tables:x.tables,actors:x.actors,permissions:x.permissions,tasks:x.tasks})),realPatchSent:false,evidence:file})+'\n');process.exitCode=1;
}
