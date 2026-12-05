// Regresión del video: misma aceptación Docker, evidencia independiente del incremento UX.
import path from 'node:path';
import {fileURLToPath} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../..');
process.env.ASISTENTE_QA_UX_PERMISOS='1';
process.env.ASISTENTE_QA_EVIDENCIA=path.join(root,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-seleccion-permisos-sin-preparar');
await import('./perfiles-aceptacion.mjs');
