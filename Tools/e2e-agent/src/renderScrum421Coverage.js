const fs=require('node:fs');
const path=require('node:path');
const {evaluateCoverage}=require('./scrum421Coverage');
const {descriptions}=require('./renderScrum421Results');
const root=path.resolve(__dirname,'../../..');
const docs=path.join(root,'Docs/Workflow/Terminar/Core/SCRUM-421-unificar-resolucion-ruta-flujo');
const report=JSON.parse(fs.readFileSync(path.join(docs,'evidencias/coverage-evidence.json'),'utf8'));
const status=evaluateCoverage(report);
const acceptanceFile=path.join(docs,'evidencias/acceptance-decision.json');
const acceptance=fs.existsSync(acceptanceFile)?JSON.parse(fs.readFileSync(acceptanceFile,'utf8')):null;
const accepted=new Set(acceptance?.status==='accepted-with-documented-limits'?acceptance.acceptedNonE2ECases:[]);
const boundaries={
 'source/null-state-flow':['Flujo NULL en el estado','La columna es NOT NULL; condición no representable sin cambiar esquema.'],
 'source/null-dynamic-flow':['Flujo NULL en datos adicionales','La columna es NOT NULL; condición no representable sin cambiar esquema.'],
 'source/negative-state-flow':['Flujo negativo en el estado','La columna es unsigned; no admite ese valor.'],
 'normalization/global-versus-specific-duplicate':['Duplicado global y específico con el mismo ID','La PK única y el JOIN real no permiten dos usuarios fuente distintos para un mismo ID.'],
 'regression/outbox-once':['Crear un evento outbox una sola vez','La API registra catálogo y outbox deshabilitados; cero eventos no demuestra creación única.']
};
const escape=value=>String(value??'').replaceAll('|','\\|').replaceAll('\n',' ');
function observed(value){
 if(Array.isArray(value))return value.map(v=>`${v.variant}: ${observed(v)}`).join('; ');
 const parts=[];
 for(const [key,label] of [['http','HTTP'],['getHttp','GET'],['postHttp','POST'],['replayHttp','Replay']])
  if(value?.[key]!==undefined)parts.push(value[key]===0?'Transporte cancelado, sin respuesta HTTP':`${label} ${value[key]}`);
 for(const key of ['codes','getCodes','postCodes'])if(Array.isArray(value?.[key]))parts.push(...value[key]);
 if(value?.code)parts.push(value.code);
 if(value?.tokenVersion!==undefined)parts.push(`token ${value.tokenVersion}`);
 if(value?.connectorIds)parts.push(`conectores [${value.connectorIds.join(', ')}]`);
 if(value?.responses)parts.push(`POST concurrentes ${value.responses.map(v=>v.http).join('/')}`);
 if(value?.auditCount!==undefined)parts.push(`auditorías ${value.auditCount}`);
 if(value?.createdStateId!==undefined)parts.push(`estado creado ${value.createdStateId}`);
 if(value?.radicationState!==undefined)parts.push(`Radicación ${value.radicationState}`);
 if(value?.successorRowsAfterRollback!==undefined)parts.push(`sucesor tras rollback ${value.successorRowsAfterRollback}`);
 if(value?.serverLockWaitCount!==undefined)parts.push(`POST observado en espera: ${value.serverLockWaitCount}; observador excluido: ${value.observerConnectionExcluded===true?'sí':'no'}`);
 if(value?.emailDispatchDisabled)parts.push('despachador de correo deshabilitado');
 return [...new Set(parts)].join('; ')||'Observaciones y aserciones en la evidencia enlazada';
}
const lines=['# SCRUM-421 — matriz de resultados reales por caso','',
 `**${status.passed}/${status.total} casos E2E acreditados; ${accepted.size} límites aceptados sin acreditación E2E; ${status.cases.filter(c=>c.status!=='passed'&&!accepted.has(c.id)).length} casos sin resolver.** Limpieza del último intento: ${status.cleanupPassed?'comprobada':'sin acreditar'}.`,
 '', 'Cada aprobación procede de HTTP Kestrel/MySQL reales y aserciones de persistencia. Los intentos fallidos se conservan; una repetición posterior no cambia su resultado histórico. Los casos impedidos por el esquema o por servicios deshabilitados no se suman como aprobaciones E2E.',
 '', '| Caso | Resultado | Observado / limitación | Qué comprueba | Evidencia |','|---|---|---|---|---|'];
const missing=[];
for(const item of status.cases){
 const row=report.cases.find(r=>r.id===item.id);
 const description=descriptions[item.id]||boundaries[item.id];
 if(!description)missing.push(item.id);
 const [label,explanation]=description||[item.id,'Consultar las aserciones de la evidencia.'];
 const detail=item.status==='passed'?observed(row.observed):boundaries[item.id]?.[1]||item.reason;
 const target=row?.evidencePath?path.relative(docs,path.resolve(root,row.evidencePath)).replaceAll('\\','/'):'29-Limites-Verificados-Del-Ambiente.md';
 lines.push(`| ${escape(label)} — ${item.requirement} | ${item.status==='passed'?'APROBADO':accepted.has(item.id)?'LÍMITE ACEPTADO — NO E2E':'PENDIENTE'} | ${escape(detail)} | ${escape(explanation)} | [${escape(item.id)}](${target}) |`);
}
lines.push('','Los seis requisitos documentales se ensayaron con el lector no disponible: el rechazo 503 sin transición acredita ese comportamiento, no una validación documental satisfactoria. Rollback utiliza una inyección de fallo explícita en el host de pruebas después del INSERT real. Notificaciones se verifica con correo deshabilitado; no acredita entrega ni creación de outbox.','',
 accepted.size?'El usuario autorizó cerrar con los cinco límites documentados. [Decisión de aceptación](evidencias/acceptance-decision.json). La cobertura E2E cruda conserva 78/83; publicación, CI y archivo mantienen sus gates independientes.':'La clasificación de los cinco límites comprobados está pendiente de decisión explícita del usuario. La revisión de arquitectura y las tareas de aceptación permanecen abiertas.','');
fs.writeFileSync(path.join(docs,'38-Matriz-Resultados-Por-Caso.md'),lines.join('\n'));
console.log(JSON.stringify({passed:status.passed,pending:status.pending,missingDescriptions:missing}));
