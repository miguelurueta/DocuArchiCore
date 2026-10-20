const assert=require('node:assert/strict');
const {queryRows,executeSql,cloneColumns,first}=require('./workflowLiveFixtures');

// Every inserted connector is ineligible for the operational source from creation.
async function runRouteFilters({connection,fixture,taskId,route,activity,connectorId,candidate,expected,get,post,payload,check,evidence,save}) {
  const journal=[];const columns=new Map();
  const copy=(table,pk,source,overrides)=>{
    if(!columns.has(table))columns.set(table,cloneColumns(connection,table));
    const names=columns.get(table);
    const result=executeSql(connection,`INSERT INTO ${table} (${names.map(n=>`\`${n}\``).join(',')}) SELECT ${names.map(n=>overrides[n.toLowerCase()]??`src.\`${n}\``).join(',')} FROM ${table} src WHERE ${pk}=${source}`);
    assert.equal(result.affected,1);assert.ok(result.lastInsertId>0&&result.lastInsertId!==source);
    journal.push({table,pk,id:result.lastInsertId});evidence.routeFilterFixture={status:'running',rows:journal};save(evidence);
    return result.lastInsertId;
  };
  try {
    const foreignRoute=copy('rutas_workflow','Id_Ruta',route,{nombre_ruta:`'SCRUM421_FILTER_${taskId}'`});
    const foreignActivity=copy('listado_actividades_workflow','Id_Actividad',Number(candidate[1]),
      {rutas_workflow_id_ruta:String(foreignRoute),nombre_actividad:`'SCRUM421_FILTER_ACT_${taskId}'`});
    const variants=[
      ['route-filter/wrong-route',{id_ruta:String(foreignRoute)}],
      ['route-filter/wrong-source-activity',{listado_actividades_workflow_id_actividad:String(foreignActivity)}],
      ['route-filter/foreign-route-destination',{id_actividad_siguiente:String(foreignActivity)}]
    ];
    for(const [id,overrides] of variants) {
      const inserted=copy('actividades_disponibles_envio','id_actividades_disponibles_envio',connectorId,overrides);
      await check(id,{getHttp:200,postHttp:409,code:'WORKFLOW_CONNECTOR_NOT_AVAILABLE',noWrites:true},async row=>{
        row.fixture={...row.fixture,rejectedConnector:inserted,foreignRoute,foreignActivity};
        const preview=await get();
        const ids=(first(first(preview.data,['data']),['transiciones'])||[]).map(c=>Number(first(c,['idConector'])));
        row.observed={getHttp:preview.statusCode,connectorIds:ids};
        assert.equal(preview.statusCode,200);assert.deepEqual(ids,expected.map(r=>Number(r[0])));assert.ok(!ids.includes(inserted));
        const completion=await post({...payload,idConector:inserted},`scrum421-route-filter-${taskId}-${inserted}`);
        Object.assign(row.observed,{postHttp:completion.statusCode,codes:(first(completion.data,['errors'])||[]).map(e=>first(e,['code']))});
        row.httpEvidence={preview:preview.data,completion:completion.data};
        assert.equal(completion.statusCode,409);assert.ok(row.observed.codes.includes('WORKFLOW_CONNECTOR_NOT_AVAILABLE'));
      });
    }
  } finally {
    for(const row of [...journal].reverse())executeSql(connection,`DELETE FROM ${row.table} WHERE ${row.pk}=${row.id}`);
    const residues=journal.length?queryRows(connection,journal.map(row=>`SELECT '${row.table}:${row.id}',COUNT(*) FROM ${row.table} WHERE ${row.pk}=${row.id}`).join(' UNION ALL ')):[];
    evidence.routeFilterFixture={status:residues.every(r=>Number(r[1])===0)?'cleaned':'residue',rows:journal,residues};save(evidence);
    assert.equal(evidence.routeFilterFixture.status,'cleaned');
  }
}
module.exports={runRouteFilters};
