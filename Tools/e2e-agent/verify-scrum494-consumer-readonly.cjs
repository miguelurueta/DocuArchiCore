'use strict';
const fs=require('node:fs'),path=require('node:path'),crypto=require('node:crypto'),cp=require('node:child_process');
const root=path.resolve(__dirname,'../..');
const ci=(o,k)=>o?.[Object.keys(o||{}).find(n=>n.toLowerCase()===k.toLowerCase())];
const hash=v=>crypto.createHash('sha256').update(v).digest('hex');
const check=(name,v)=>{if(!v)throw Error(name);};
async function main(){
 const [reactArg,resultArg,metadataArg=resultArg]=process.argv.slice(2);check('REACT_ROOT_AND_REAL_RESULT_REQUIRED',reactArg&&resultArg);
 const react=path.resolve(reactArg),resultFile=path.resolve(resultArg);check('REAL_RESULT_MUST_BE_LOCAL',resultFile.startsWith(path.join(root,'.tmp')+path.sep));
 const actual=JSON.parse(fs.readFileSync(resultFile,'utf8'));check('SUCCESSFUL_REAL_HTTP_REQUIRED',actual.status==='real_http_passed'&&actual.realLogin===true&&actual.syntheticJwt===false);
 const metadataFile=path.resolve(metadataArg);check('METADATA_RESULT_MUST_BE_LOCAL',metadataFile.startsWith(path.join(root,'.tmp')+path.sep));
 const metadataReport=JSON.parse(fs.readFileSync(metadataFile,'utf8'));check('REAL_CAPTURE_METADATA_REQUIRED',['real_form_metadata_read','real_http_passed'].includes(metadataReport.status)&&metadataReport.formMetadata?.status===200&&metadataReport.realLogin&&metadataReport.apiAssemblySha256===actual.apiAssemblySha256&&JSON.stringify(metadataReport.runtimeAssemblies??{})===JSON.stringify(actual.runtimeAssemblies??{}));
 const metadata=JSON.parse(fs.readFileSync(path.join(path.dirname(metadataFile),'campos-formulario-privados.json'),'utf8'));
 const realFields=ci(metadata,'data');check('REAL_FIELDS_AVAILABLE',Array.isArray(realFields)&&realFields.some(f=>f.name_campo==='REMITENTE_COR'));
 const responses=JSON.parse(fs.readFileSync(path.join(path.dirname(resultFile),'respuestas-privadas.json'),'utf8'));
 const files={normalizer:'src/modules/radicacion/consulta/hooks/useCopiarDatosRadicado.ts',adapter:'src/modules/radicacion/consulta/adapters/RadicacionFormCopyAdapter.ts',request:'src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts',options:'src/modules/radicacion/utils/radicacionOptionMappers.ts',metadata:'src/modules/radicacion/services/mapCamposPlantillaToPlantillaRadicado.ts'};
 const snapshots=Object.values(files).map(p=>({path:p,sha256:hash(fs.readFileSync(path.join(react,p)))}));
 const status=()=>cp.execFileSync('git',['-c','safe.directory='+react.replace(/\\/g,'/'),'-C',react,'status','--porcelain'],{encoding:'utf8',windowsHide:true,env:{...process.env,GIT_OPTIONAL_LOCKS:'0'}});
 const beforeStatus=status();const esbuild=require(path.join(react,'node_modules/esbuild/lib/main.js'));
 const source=fs.readFileSync(path.join(react,files.normalizer),'utf8');
 const start=source.indexOf('const isRecord ='),end=source.indexOf('const normalizeSnapshotLookupKey =');check('UNCHANGED_NORMALIZER_BOUNDARIES',start>0&&end>start);
 // Exact source slice of the pure normalizer and its helpers. No hook, API client or UI executes.
 const normalizer=source.slice(start,end);
 const quoteFile=p=>JSON.stringify(path.join(react,p).replace(/\\/g,'/'));
 const entry=normalizer+'\nexport { normalizePreview };\nexport { applyCopiarDatosRadicadoPreview, buildRadicacionFormCopySnapshot } from '+quoteFile(files.adapter)+';\nexport { buildRegistrarRadicacionEntranteRequest } from '+quoteFile(files.request)+';\nexport { mapCamposPlantillaToPlantillaRadicado } from '+quoteFile(files.metadata)+';';
 const own=path.join(root,'.tmp/scrum494-consumer-'+Date.now());fs.mkdirSync(own,{recursive:true});const bundle=path.join(own,'consumer.cjs');
 await esbuild.build({stdin:{contents:entry,resolveDir:react,sourcefile:'scrum494-readonly-normalizer.ts',loader:'ts'},absWorkingDir:react,bundle:true,platform:'node',format:'cjs',target:'node20',outfile:bundle,logLevel:'silent',treeShaking:true});
 const consumer=require(bundle);const cases=[];
 for(const response of responses.filter(r=>ci(r.response,'success')===true)){
  const preview=consumer.normalizePreview(ci(response.response,'data'));check('REAL_PREVIEW_NORMALIZED',preview);
  const fields=realFields;
  const previous={remitente:{value:5001,label:'Selección anterior externa'},destinatario:{value:5002,label:'Selección anterior interna'},Destinatario_Externo_id_Dest_Ext:5001,Remit_Dest_Interno_id_Remit_Dest_Int:5002,numeroFolios:1};
  const snapshot=consumer.buildRadicacionFormCopySnapshot({currentValues:previous,camposPlantilla:fields});
  const prepared=consumer.applyCopiarDatosRadicadoPreview({preview,currentValues:previous,camposPlantilla:fields,expectedSnapshot:snapshot});check('CURRENT_SNAPSHOT_ACCEPTED',prepared.stale===false);
  const values={...previous,...prepared.values};
  const request=consumer.buildRegistrarRadicacionEntranteRequest({values,camposPlantilla:fields,plantilla:consumer.mapCamposPlantillaToPlantillaRadicado(fields)});
  const observed=[];
  for(const [canonical,typed,old]of [['remitente',request.Remitente,5001],['destinatario',request.Destinatario,5002]]){
   const field=preview.campos.find(f=>f.nombreCanonico===canonical);check('SPECIAL_FIELD_PRESENT',field);
   const id=canonical==='remitente'?typed.id_Dest_Ext:typed.id_Remit_Dest_Int;
   const label=canonical==='remitente'?typed.Nombre:typed.Destinatario;
   if(field.referencia){
    check('REFERENCE_SURVIVES_NORMALIZATION',field.referencia.id>0);
    if(id!==field.referencia.id)fs.writeFileSync(path.join(own,'discrepancia-privada.json'),JSON.stringify({case:response.name,canonical,expectedId:field.referencia.id,typedId:id,currentKeys:Object.keys(previous),preparedKeys:Object.keys(prepared.values),preparedValues:prepared.values,normalizedPreview:preview,typedRequest:request},null,2));
    check('TYPED_ID_MATCHES_REAL_REFERENCE',id===field.referencia.id);check('TYPED_LABEL_MATCHES_REAL_DOCUMENT',String(label).trim()===String(field.valor).trim());
    check('LOGICAL_TARGET_PRESERVED',values[field.referencia.nombreCampoIdDestino]===field.referencia.id);
   }else{
    check('MISSING_REFERENCE_IS_SUGGESTION',field.estrategia==='sugerir');check('PREVIOUS_ID_PRESERVED_WITHOUT_NEW_TEXT',id===old);
    check('PREVIOUS_LABEL_PRESERVED',label===(canonical==='remitente'?previous.remitente.label:previous.destinatario.label));
   }
   observed.push({canonical,hasReference:Boolean(field.referencia),strategy:field.estrategia,typedId:id,logicalKey:field.referencia?.nombreCampoIdDestino??null,coherentPair:true});
  }
  cases.push({name:response.name,fields:observed,stale:false,typedRequestSubmitted:false});
 }
 check('REAL_SUCCESS_CASES_PROCESSED',cases.length>0);
 check('REACT_WORKTREE_UNCHANGED',status()===beforeStatus);
 check('REACT_SOURCE_BYTES_UNCHANGED',snapshots.every(s=>hash(fs.readFileSync(path.join(react,s.path)))===s.sha256));
 const report={issueKey:'SCRUM-494',status:'passed_consumer_contract_bridge',executedAtUtc:new Date().toISOString(),realHttpResultSha256:hash(fs.readFileSync(resultFile)),realMetadataResultSha256:hash(fs.readFileSync(metadataFile)),realLoginSource:true,reactRoot:react,sourceHashes:snapshots,normalizerSourceSlice:{start,end,sha256:hash(normalizer),implementationChanged:false},bundleSha256:hash(fs.readFileSync(bundle)),cases,reactFilesChanged:false,networkRequestsByBridge:0,typedRequestsSubmitted:0,visualE2E:false,limits:['Ejecuta el normalizador puro extraído sin alterar sus instrucciones, el adaptador y los mappers originales.','El estado inicial del formulario es controlado en memoria; preview y metadata provienen de API completa/login/MySQL real.','No ejecuta hooks de React, selector visual, navegador, servicios de red ni alta de radicación.']};
 const output=path.join(root,'Docs/Architecture/Radicacion/Core/SCRUM-494-identidades-copiar-datos/Evidencias/puente-consumidor-real.json');fs.writeFileSync(output,JSON.stringify(report,null,2));console.log(JSON.stringify({status:report.status,cases:cases.length,reactChanged:false,typedRequestsSubmitted:0,visualE2E:false,evidence:path.relative(root,output)}));
}
main().catch(e=>{console.error(JSON.stringify({status:'consumer_bridge_failed',reason:/^[A-Z_]+$/.test(e.message)?e.message:'READONLY_CONSUMER_FAILED'}));process.exitCode=1;});
