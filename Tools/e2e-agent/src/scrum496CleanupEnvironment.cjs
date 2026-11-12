'use strict';
if(process.env.RUN_SCRUM496_CLEANUP!=='1')throw Error('SCRUM496_CLEANUP_OPT_IN_REQUIRED');
const fs=require('node:fs'),path=require('node:path'),fx=require('./scrum496Fixtures.cjs');
const environment=JSON.parse(fs.readFileSync(fx.manifestPath,'utf8'));
const report=fx.cleanupEnvironment(environment);
fs.writeFileSync(path.join(fx.root,'Docs/Architecture/Radicacion/Core/SCRUM-496-correccion-plantilla-predeterminada/Evidencias/limpieza-local.json'),JSON.stringify(report,null,2)+'\n');
console.log(JSON.stringify(report));
