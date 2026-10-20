const fs=require('node:fs');
const assert=require('node:assert/strict');
const descriptions={
 'identity/foreign-owner':['Tarea de otro responsable','Rechazar el acceso de quien no es propietario vigente y conservar la tarea.'],
 'identity/closed-task':['Tarea ya cerrada','Rechazar una terminación nueva sobre un estado cerrado, sin crear otro sucesor.'],
 'identity/unselected-task':['Tarea sin selección activa','Rechazar la operación cuando no existe un estado activo seleccionado.'],
 'source/contradictory-flow':['Flujos contradictorios','Rechazar cuando el ID de flujo del estado no coincide con el dato adicional.'],
 'source/missing-flow-activity':['Actividad de flujo inexistente','Rechazar cuando el estado referencia una actividad de flujo que no existe.'],
 'contract/cancellation':['Cancelar una solicitud en ejecución','Observar el POST real esperando el bloqueo de su estado desechable, cancelar el cliente y comprobar que no quedan escrituras confirmadas.'],
 'regression/managed-destination':['Destino administrado desde Radicación','La política real debe emitir el preview firmado y permitir terminar sin conector, actualizar Radicación y repetir sin duplicación.'],
 'regression/virtual-filing-responsible':['Responsable virtual de radicación','Resolver al usuario mediante las relaciones reales del radicado y persistirlo como responsable del destino.'],
 'regression/notification-boundary-no-real-email':['Límite de notificaciones','El conector exige correo y la transición funciona con el despachador deshabilitado; no acredita entrega de correo ni eventos de outbox.'],
 'regression/rollback-after-write':['Rollback después de una escritura real','Un decorador exclusivo de prueba provoca un fallo tras el INSERT real del sucesor; comprobar HTTP 500 y reversión completa de la transacción.'],
 'normalization/opposite-priority-order':['Orden por nombre frente a prioridad','A debe preceder a Z aunque sus prioridades numéricas sean 100 y 1 respectivamente.'],
 'normalization/invalid-required-id':['ID de conector cero persistido','La lista completa debe rechazarse con 409 de configuración y POST de otro ID válido tampoco debe ejecutar.'],
 'configuration-change/administrative-group-delete-recreate':['Cambio administrativo de grupo destino','Eliminar el conector anterior y crear otro hacia un grupo distinto debe invalidar el ID anterior sin sustituirlo automáticamente.'],
 'route-filter/wrong-route':['Conector de otra Ruta','El conector desechable con otra ruta debe excluirse del GET y rechazarse con 409 en POST.'],
 'route-filter/wrong-source-activity':['Conector de otra actividad origen de Ruta','Solo los conectores del origen vigente deben poder seleccionarse.'],
 'route-filter/foreign-route-destination':['Destino perteneciente a otra Ruta','El JOIN debe excluir el destino ajeno a la ruta y POST debe rechazar el conector sin escrituras.'],
 'configuration-change/added-other-connector-allowed':['Agregar otro conector después del preview','El conector seleccionado conserva su ID y permiso; añadir otra opción debe permitir confirmar con el mismo token.'],
 'configuration-change/renamed-destination-allowed':['Renombrar el destino después del preview','El cambio de nombre no debe invalidar el conector vigente ni impedir persistir su destino.'],
 'parity/flow-get-post-destination-rules':['Paridad de Flujo GET y POST','El conector y regla de correo mostrados deben corresponder al destino de flujo persistido por POST.'],
 'regression/virtual-responsible':['Destino virtual de usuario responsable','Con metadatos USUARIORESPONSABLE, POST debe resolver y persistir al responsable actual.'],
 'configuration-change/new-unsatisfied-requirement':['Activar un requisito después del preview','POST debe volver a evaluar el requisito y rechazar sin transición cuando no puede validarlo.'],
 'regression/document-requirements':['Requisito documental sin lector disponible','Cada requisito activado debe impedir la transición: la implementación actual devuelve 503 de preparación no disponible; no demuestra validación documental satisfactoria.'],
 'regression/ordinary-destination':['Destino ordinario por grupo','POST debe crear el estado en la actividad prevista, con usuario NULL, grupo destino único y flujo cero.'],
 'regression/audit-once':['Auditoría única después de repetir','Repetir el POST confirmado debe devolver el mismo resultado y conservar exactamente un registro de auditoría.'],
 'regression/idempotency-payload-conflict':['Misma clave con contenido distinto','Cambiar tokenVersion conservando la clave ya completada debe producir 409 de idempotencia sin escrituras adicionales.'],
 'regression/concurrent-confirmations':['Dos confirmaciones simultáneas','Con claves distintas, solo una solicitud debe terminar la tarea; la otra debe rechazarse, dejando un único sucesor y una única auditoría.'],
 'parity/preview-no-writes':['Preview sin escrituras','GET debe conservar los estados y conteos de auditoría, idempotencia y outbox.'],
 'configuration-change/source-becomes-inconsistent':['Flujo cambia después del preview','Tras un GET válido, los datos adicionales dejan de coincidir con el estado; GET y POST deben rechazar con 409 de configuración.'],
 'parity/post-revalidates-current-context':['Revalidar permiso después del preview','El conector visible deja de autorizar al usuario; POST con el mismo token e ID debe rechazar sin transición.'],
 'contract/unavailable-connector-409':['Conector ya no disponible','POST debe responder 409 WORKFLOW_CONNECTOR_NOT_AVAILABLE y conservar la persistencia.'],
 'contract/spoofed-context-not-authoritative':['Contexto falso enviado por el cliente','El DTO prohíbe campos adicionales: enviar usuario, grupo, ruta, actividad, flujo, fuente o alias debe rechazarse con 400, sin transición.'],
 'route-filter/wrong-effective-group':['Grupo actual sin acceso al conector de Ruta','Con el mismo JWT y token de estado, GET debe excluir el conector y POST rechazarlo con 409 según el grupo vigente en MySQL.'],
 'configuration-change/new-group-still-authorized':['Nuevo grupo que conserva el conector autorizado','Con el mismo token de estado e ID de conector, GET y POST deben permitir la transición si el grupo actual sigue habilitando el origen.'],
 'identity/missing-identity':['Identidad Workflow ausente','Sin relación actual con Gestión, GET y POST deben denegar acceso con 403 aunque el JWT siga vigente.'],
 'identity/ambiguous-identity':['Dos identidades para Gestión','GET y POST deben rechazar la configuración ambigua con 409.'],
 'identity/invalid-group':['Grupo del usuario NULL','GET y POST deben rechazar la configuración incompleta con 409.'],
 'identity/stale-user-claim':['Usuario del JWT desactualizado','La relación actual de base de datos debe prevalecer; el antiguo propietario no conserva acceso por su JWT.'],
 'configuration-change/lost-authorization':['Pérdida de autorización tras GET','Después de un preview válido, retirar la relación actual debe impedir confirmar sin modificar la tarea.'],
 'normalization/ordinal-name-id-order':['Orden ordinal de nombres','GET debe ordenar A_upper antes de Z_upper y de a_lower, conservando todos los conectores, independientemente del orden de inserción.'],
 'contract/numeric-state-token':['Versión numérica del estado','GET debe devolver el ID numérico del estado seleccionado y conservar la persistencia.'],
 'contract/stale-token-409':['Versión desactualizada','POST debe rechazar con conflicto 409 sin realizar la transición.'],
 'regression/normal-transition':['Transición normal','POST debe persistir el destino y responsable esperados.'],
 'regression/final-transition-no-successor':['Finalizar sin tarea sucesora','Debe cerrar el estado, crear el estado final en la misma tarea y permitir repetir la solicitud sin duplicar efectos.'],
 'contract/get-unexpected-500-sanitized':['Error real de persistencia en GET','Debe devolver 500 con identificador de solicitud, sin exponer SQL ni detalles internos y sin modificar estados.'],
 'contract/post-unexpected-500-sanitized':['Error real de persistencia en POST','Debe devolver 500 sin detalles internos ni una transición parcial.'],
 'identity/contradictory-owner':['Responsables contradictorios','GET y POST deben denegar acceso cuando los dos campos de responsable no coinciden.'],
 'identity/missing-task':['Tarea inexistente','GET y POST deben devolver 404 y conservar la ausencia de la tarea.'],
 'source/negative-dynamic-flow':['Flujo negativo en datos adicionales','Debe rechazar la configuración persistida con 409 sin transición.'],
 'preview-contract':['Preview inicial de Flujo','Comprueba el token numérico y el conector visible.'],
 'obsolete-version':['Versión desactualizada','Debe rechazar con conflicto y conservar los estados.'],
 'get-to-post-literal-token':['Confirmación con versión del GET','Comprueba el destino y responsable persistidos.'],
 'source/route-zero-matches':['Ruta: ambos valores de flujo son cero','Debe consultar Ruta y conservar la persistencia.'],
 'identity/anonymous':['Sin autenticación','GET y POST deben denegar acceso con 401.'],
 'identity/invalid-task-id':['ID de tarea cero','GET y POST deben rechazar con sus códigos de solicitud inválida.'],
 'contract/invalid-post-400':['TokenVersion cero','Debe rechazar el POST sin transición.'],
 'parity/route-get-post-destination-rules':['Terminar por Ruta','El destino persistido debe coincidir con el preview; en este caso se asigna a grupo.'],
 'regression/idempotent-replay':['Repetir la operación confirmada','Debe devolver el mismo resultado sin duplicar estados ni efectos registrados.'],
 'source/positive-flow-matches':['Flujo positivo consistente','Debe mostrar únicamente el conector del flujo desechable.'],
 'identity/multiple-selected-states':['Dos estados activos seleccionados','Debe rechazar la ambigüedad sin elegir un estado arbitrario.'],
 'source/missing-dynamic-row':['Sin fila de datos adicionales','Debe rechazar por configuración incompleta.'],
 'source/multiple-dynamic-rows':['Dos filas de datos adicionales','Debe rechazar la ambigüedad sin transición.'],
 'source/foreign-flow-activity':['Actividad de otro flujo','Debe rechazar la contradicción con el flujo del estado.'],
 'source/different-workflow-activity':['Actividad Workflow contradictoria','La actividad del estado debe coincidir con la registrada en el flujo.'],
 'flow-filter/foreign-user':['Conector de otro usuario','Debe excluirlo del GET y rechazar su selección en POST.'],
 'flow-filter/wrong-flow':['Conector de otro flujo','Debe excluirlo del GET y rechazar su selección en POST.'],
 'flow-filter/wrong-source-flow-activity':['Conector de otra actividad origen','Debe excluirlo del GET y rechazar su selección en POST.'],
 'flow-filter/missing-destination':['Destino de flujo inexistente','Debe excluir el conector y rechazar su selección.'],
 'flow-filter/foreign-flow-destination':['Destino perteneciente a otro flujo','Debe excluir el conector y rechazar su selección.'],
 'flow-filter/mismatched-workflow-destination':['Destino Workflow contradictorio','Debe excluir el conector cuyo destino no coincide con la actividad de flujo.'],
 'normalization/equivalent-duplicates':['Duplicados equivalentes del JOIN','Debe devolver un solo conector por ID.'],
 'normalization/conflicting-duplicates':['Duplicados con nombres contradictorios','Debe rechazar toda la selección, sin lista parcial.'],
 'normalization/empty-destination-name':['Nombre destino vacío','Debe rechazar por configuración incompleta.'],
 'normalization/nonbinary-flags':['Flag configurado con valor 2','Debe rechazar GET y POST; no admite un flag distinto de 0 o 1.'],
 'normalization/distinct-ids-same-destination':['IDs distintos con el mismo destino','Debe conservar las tres opciones, ordenadas por ID al coincidir el nombre.'],
 'normalization/more-than-two-connectors':['Más de dos conectores','Debe conservar las tres opciones autorizadas.'],
 'configuration-change/deleted-connector':['Eliminar el conector mostrado','POST del ID anterior debe rechazarse, aunque el token de estado sea el mismo.'],
 'source/empty-flow-no-route-fallback':['Flujo vacío con alternativa real de Ruta','Debe devolver lista vacía y rechazar el conector de Ruta.'],
 'configuration-change/recreated-id-same-destination':['Recrear el mismo destino con otro ID','El ID eliminado debe seguir rechazado; no se sustituye por el nuevo.'],
 'flow-filter/global-zero-user':['Usuario fuente cero','GET y POST deben permitir el conector global y persistir el destino esperado.'],
 'flow-filter/global-null-user':['Usuario fuente NULL','GET y POST deben permitir el conector global y persistir el destino esperado.'],
 'flow-filter/effective-user':['Usuario fuente efectivo','GET y POST deben permitir el conector del usuario autenticado.']
};
module.exports={descriptions};
if(require.main===module){
const report=JSON.parse(fs.readFileSync(process.argv[2],'utf8'));
assert.equal(report.issueKey,'SCRUM-421');
const escape=value=>String(value ?? '').replaceAll('|','\\|').replaceAll('\n',' ');
const lines=['# SCRUM-421 — resultados observados por escenario','',
 `Ejecución: ${report.executedAtUtc}. Estado de la corrida: **${report.status}**. HTTP real sobre Kestrel y MySQL real.`,
 '', 'Un caso se considera aprobado solamente cuando pasaron sus aserciones. El archivo conserva también fallos; no acredita cobertura global.','',
 '| Prueba | Resultado observado | Estado | Explicación |','|---|---|---|---|'];
for(const row of report.scenarios) {
 const id=row.id || row.name;
 const [label,description]=descriptions[id] || [id,'Consultar evidencia del caso.'];
 const observed=row.observed || {};
 const parts=[];
 if(row.preflight) parts.push(`Preview previo ${row.preflight.http}, conectores [${row.preflight.connectorIds.join(', ')}]`);
 if(row.http!==undefined) parts.push(`HTTP ${row.http}`);
 if(observed.http!==undefined) parts.push(observed.http===0?'Sin respuesta HTTP (transporte interrumpido)':`HTTP ${observed.http}`);
 if(observed.getHttp!==undefined) parts.push(`GET ${observed.getHttp}`);
 if(observed.postHttp!==undefined) parts.push(`POST ${observed.postHttp}`);
 if(observed.responses) parts.push(`POST simultáneos: ${observed.responses.map(r=>r.http).join(' / ')}`);
 if(observed.auditCount!==undefined) parts.push(`Auditorías: ${observed.auditCount}`);
 if(observed.replayHttp!==undefined) parts.push(`Repetición ${observed.replayHttp}`);
 if(observed.serverLockWaitCount!==undefined) parts.push(`Solicitudes observadas esperando bloqueo: ${observed.serverLockWaitCount}; cancelada: ${observed.cancelled}`);
 if(observed.successorRowsAfterRollback!==undefined) parts.push(`Sucesores después del rollback: ${observed.successorRowsAfterRollback}`);
 if(observed.createdStateId!==undefined) parts.push(`Estado creado ${observed.createdStateId}`);
 if(observed.finalState) parts.push(`Actividad final ${observed.finalState[0]}, usuario NULL comprobado: ${observed.finalState[1]===1?'sí':'no'}, campos de flujo ${observed.finalState.slice(2).join('/')}`);
 if(observed.destinationState) parts.push(`Actividad destino ${observed.destinationState[0]}, usuario NULL comprobado: ${observed.destinationState[1]===1?'sí':'no'}, flujo ${observed.destinationState[2]}`);
 if(Array.isArray(observed.successor) && observed.successor.length===5 && !Array.isArray(observed.successor[0]))
   parts.push(`Destino: actividad ${observed.successor[0]}, actividad de flujo ${observed.successor[1]}, flujo ${observed.successor[2]}, responsables ${observed.successor[3]}/${observed.successor[4]}`);
 if(observed.connectorIds) parts.push(`Conectores [${observed.connectorIds.join(', ')}]`);
 if(observed.identityIds) parts.push(`Identidades actuales [${observed.identityIds.join(', ')}]`);
 if(row.restoration) parts.push(`Restauración ${row.restoration.status==='passed'?'comprobada':row.restoration.status}`);
 const codes=[...new Set([...(observed.getCodes || []),...(observed.postCodes || []),...(observed.codes || [])])];
 parts.push(...codes);
 if(observed.successor && !Array.isArray(observed.successor)) parts.push(`Sucesor ${observed.successor.stateId}, actividad ${observed.successor.activity}, grupo ${observed.successor.group ?? 'ver JSON'}`);
 if(row.error) parts.push(row.error);
 const observerIncluded=id==='contract/cancellation' && observed.observerConnectionExcluded!==true;
 if(observerIncluded) parts.push('La consulta puede incluir al observador; exige repetición excluyéndolo');
 lines.push(`| ${escape(label+(row.variant?` (${row.variant})`:''))} | ${escape(parts.join('; ') || 'Sin respuesta registrada')} | ${observerIncluded?'REQUIERE REPETICIÓN':row.status==='passed'?'APROBADO':escape(row.status)} | ${escape(description)} |`);
}
lines.push('','## Limpieza','',`Clon principal: **${report.cleanup?.status || 'pendiente'}**.`);
if(report.error) lines.push('',`Motivo registrado de detención de la corrida: ${escape(/foreign key/i.test(report.error)
  ? 'Restricción de clave foránea durante el manejo del fixture; detalle técnico en el JSON preservado'
  : String(report.error).split('\n').filter(Boolean).slice(0,2).join(' '))}.`);
if(report.routeFixture) lines.push(`Clon de Ruta ${report.routeFixture.taskId}: **${report.routeFixture.status}**.`);
if(report.routeFilterFixture) lines.push(`Configuración desechable de filtros de Ruta: **${report.routeFilterFixture.status}**; ${report.routeFilterFixture.rows.length} registros identificados.`);
if(report.routeEdgeFixture) lines.push(`Configuración de orden, ID cero y sustitución: **${report.routeEdgeFixture.status}**.`);
if(report.routeEdgeTask) lines.push(`Clon ${report.routeEdgeTask.taskId}: **${report.routeEdgeTask.status}**.`);
if(report.routeEdgeRestoration) lines.push(`Restauración de la relación del usuario: **${report.routeEdgeRestoration.status}**.`);
 if(report.managedFixture) lines.push(`Clones de Workflow y Radicación del destino administrado: **${report.managedFixture.status}**.`);
if(report.identityFixture) lines.push(`Restauración del usuario y verificación del grupo originales: **${report.identityFixture.status}**; residuos de usuario desechable: **${report.identityFixture.residues ?? 'pendiente'}**.`);
if(report.groupChangeFixture) lines.push(`Cambios temporales de grupo: **${report.groupChangeFixture.status}**; residuos de configuración: **${report.groupChangeFixture.residues ?? 'pendiente'}**.`);
if(report.finalFixture) lines.push(`Clon de finalización ${report.finalFixture.taskId}: **${report.finalFixture.status}**.`);
if(report.finalConfigurationFixture) lines.push(`Configuración desechable de finalización: **${report.finalConfigurationFixture.status}**.`);
if(report.technicalFailureFixture) lines.push(`Datos para errores de persistencia: **${report.technicalFailureFixture.status}**.`);
if(report.isolatedFlowFixture) lines.push(`Configuración aislada: **${report.isolatedFlowFixture.status}**; ${report.isolatedFlowFixture.rows.length} registros identificados para limpieza.`);
lines.push('','Las comparaciones de persistencia cubren estados y conteos de auditoría, idempotencia y outbox según cada caso. No son una huella de todas las tablas del ambiente.','');
fs.writeFileSync(process.argv[3],lines.join('\n'));
}
