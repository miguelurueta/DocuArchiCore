import path from 'node:path';
import {fileURLToPath} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../..');
for(const flag of ['COLLATIONS','COMPACTO','AUTONOMO','VARIABLES','MODOS'])process.env['ASISTENTE_QA_SQL_'+flag]='1';
process.env.ASISTENTE_QA_DOCROOT=path.join(root,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-collations');
process.env.ASISTENTE_QA_EVIDENCIA=process.env.ASISTENTE_QA_DOCROOT;
await import('./perfiles-aceptacion.mjs');
