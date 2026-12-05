// Entrada historica conservada. Evidencia vigente en carpeta propia del ajuste;
// no sobrescribe reportes de SCRUM-453.
import path from 'node:path';
import {fileURLToPath,pathToFileURL} from 'node:url';
const root=path.resolve(path.dirname(fileURLToPath(import.meta.url)),'../../../../../../..');
await import(pathToFileURL(path.join(root,'Tools/administracion-local/tests/sql-ocr-alineado.mjs')).href);