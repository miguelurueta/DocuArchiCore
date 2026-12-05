// Mismo fixture y aceptación de perfiles; guarda resultados nuevos en su carpeta propia.
import path from 'node:path';
import {fileURLToPath} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../..');
process.env.ASISTENTE_QA_UX_PERMISOS='1';
process.env.ASISTENTE_QA_EVIDENCIA=path.join(root,'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ux-permisos-perfil');
await import('./perfiles-aceptacion.mjs');
