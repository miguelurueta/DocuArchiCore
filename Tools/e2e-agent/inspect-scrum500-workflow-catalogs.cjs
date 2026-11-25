'use strict';
const S=require('./src/scrum500RealSupport.cjs');
try{
 const args=process.argv.slice(2);
 S.ensure(args.length===0||(args.length===2&&args[0]==='--evidence'),'CATALOG_ARGUMENTS_INVALID');
 const name=args.length?args[1]:'178-metadatos-catalogos-workflow-solo-lectura.json';
 S.ensure(/^\d{3}-[a-z0-9-]+\.json$/.test(name),'EVIDENCE_NAME_INVALID');
 S.ensure(!S.fs.existsSync(S.path.join(S.evidence,name)),'PRESERVE_EXISTING_EVIDENCE');
 const r=S.readSql([
  "SELECT VERSION() AS VersionServidor",
  "SELECT TABLE_NAME,ENGINE,TABLE_ROWS AS FilasEstimadas,TABLE_COLLATION,AUTO_INCREMENT,CREATE_OPTIONS FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('configuracion_gabinete','actividades_generales_workflow')",
  "SELECT TABLE_NAME,COLUMN_NAME,ORDINAL_POSITION,COLUMN_TYPE,IS_NULLABLE,COLUMN_DEFAULT,COLUMN_KEY,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('configuracion_gabinete','actividades_generales_workflow') ORDER BY TABLE_NAME,ORDINAL_POSITION",
  "SELECT TABLE_NAME,INDEX_NAME,NON_UNIQUE,SEQ_IN_INDEX,COLUMN_NAME,SUB_PART,INDEX_TYPE FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('configuracion_gabinete','actividades_generales_workflow') ORDER BY TABLE_NAME,INDEX_NAME,SEQ_IN_INDEX",
  "SELECT TABLE_NAME,CONSTRAINT_NAME,CONSTRAINT_TYPE FROM information_schema.TABLE_CONSTRAINTS WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('configuracion_gabinete','actividades_generales_workflow')",
  "SELECT ENGINE,SUPPORT,TRANSACTIONS FROM information_schema.ENGINES WHERE ENGINE='InnoDB'"
 ],'WF');
 const record={phase:'workflow_catalog_schema_inspection',server:r[0].rows,tables:r[1].rows,columns:r[2].rows,indexes:r[3].rows,constraints:r[4].rows,engineSupport:r[5].rows,realSqlWritesExecutedByAgent:false,realSchemaChangesExecutedByAgent:false,realPatchSent:false};
 const evidence=S.writeEvidence(name,record);
 process.stdout.write(JSON.stringify({server:record.server,tables:record.tables,indexes:record.indexes,engineSupport:record.engineSupport,evidence,realSchemaChangesExecutedByAgent:false})+'\n');
}catch(error){process.stdout.write(JSON.stringify({status:'blocked',code:error.safeCode||'WORKFLOW_CATALOG_INSPECTION_FAILED',realSchemaChangesExecutedByAgent:false})+'\n');process.exitCode=1;}
