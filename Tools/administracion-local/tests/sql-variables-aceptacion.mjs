import path from 'node:path';import {fileURLToPath} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../..');
process.env.ASISTENTE_QA_SQL_VARIABLES='1';
process.env.ASISTENTE_QA_EVIDENCIA=path.join(root,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-variables-personas-sql');
await import('./perfiles-aceptacion.mjs');
