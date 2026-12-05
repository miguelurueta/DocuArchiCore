import assert from 'node:assert/strict';

export async function ejecutarCasosSqlCollations({sql,sqlContinuar,test,plan,create,exportPlan,file}){
  const request=create('QA_COLLATIONS',[{permisoCodigo:'ADM_MENU_VER',accion:'agregar',estadoEsperado:'ausente'}]);
  request.perfil.nombre='Perfil de colación';request.perfil.descripcion='Información de prueba';
  const p=await plan(request),pkg=await exportPlan(p),app=(await file(pkg,'aplicacion')).text,ensayo=(await file(pkg,'ensayo')).text;
  const state=()=>sql("SELECT COUNT(*) FROM adm_perfil WHERE codigo='QA_COLLATIONS'; SELECT COUNT(*) FROM adm_rbac_evento WHERE perfil_codigo='QA_COLLATIONS';");
  const first=app.split(/\r?\n/).find(line=>line.startsWith('SET @asistente_comprobadas := @asistente_comprobadas + IF('));assert.ok(first&&first.endsWith(';'));
  const expected=Number(app.match(/SET @asistente_aplicar := IF\(@asistente_comprobadas=(\d+)/)[1]);
  await test('collations-latin1-y-utf8-metadata-y-variable-heredada-mixta',async()=>{
    for(const charset of ['latin1','utf8']){const result=sql(`SET NAMES ${charset}; SET @asistente_fallos=_latin1'ANTERIOR' COLLATE latin1_swedish_ci;\n`+ensayo);assert.match(result,/^1(?:\r?\n|$)/);assert.equal(state(),'0\n0');}
    assert.ok(app.includes("CONCAT_WS(_binary':'"));assert.ok(app.includes("NULLIF(@asistente_fallos,_binary'')"));
  });
  await test('collations-error-ignorado-no-habilita-dml',async()=>{
    const broken=app.replace(first,'SET @asistente_comprobadas := @asistente_comprobadas + @@session.qa_variable_inexistente;');
    const result=sqlContinuar('SET NAMES utf8;\n'+broken);assert.ok(result.errores.includes(1193));assert.match(result.salida,/^0(?:\r?\n|$)/);
    const diagnostic=result.salida.split(/\r?\n/)[1].split('\t');assert.equal(Number(diagnostic[1]),expected-1);assert.equal(Number(diagnostic[2]),expected);assert.equal(state(),'0\n0');
  });
  await test('collations-comprobacion-omitida-no-habilita-dml',async()=>{
    const result=sql(app.replace(first,'-- Comprobacion omitida por QA'));
    assert.match(result,/^0(?:\r?\n|$)/);const diagnostic=result.split(/\r?\n/)[1].split('\t');assert.equal(Number(diagnostic[1]),expected-1);assert.equal(state(),'0\n0');
  });
  await test('collations-contador-nulo-no-habilita-dml',async()=>{
    const broken=app.replace('SET @asistente_aplicar := IF(@asistente_comprobadas=','SET @asistente_comprobadas=NULL;\nSET @asistente_aplicar := IF(@asistente_comprobadas=');
    assert.match(sql(broken),/^0(?:\r?\n|$)/);assert.equal(state(),'0\n0');
  });
  await test('collations-fallo-logico-completa-conteo-pero-bloquea',async()=>{
    const result=sql(app.replace(/^SET @responsable_id := .*;$/m,'SET @responsable_id := 999999;'));
    assert.match(result,/^0(?:\r?\n|$)/);const diagnostic=result.split(/\r?\n/)[1].split('\t');assert.match(diagnostic[0],/C\d{4}/);assert.equal(Number(diagnostic[1]),expected);assert.equal(state(),'0\n0');
  });
  await test('collations-aplicacion-utf8-y-replay-latin1-preservan-datos',async()=>{
    assert.match(sql('SET NAMES utf8;\n'+app),/^1(?:\r?\n|$)/);assert.equal(state(),'1\n1');
    const before=sql("SELECT HEX(nombre),HEX(descripcion),creado_por FROM adm_perfil WHERE codigo='QA_COLLATIONS';");
    assert.match(sql('SET NAMES latin1;\n'+app),/^1(?:\r?\n|$)/);assert.equal(state(),'1\n1');assert.equal(sql("SELECT HEX(nombre),HEX(descripcion),creado_por FROM adm_perfil WHERE codigo='QA_COLLATIONS';"),before);
    assert.ok(before.includes(Buffer.from('Perfil de colación').toString('hex').toUpperCase().replace('C3B3','F3')));
  });
}
