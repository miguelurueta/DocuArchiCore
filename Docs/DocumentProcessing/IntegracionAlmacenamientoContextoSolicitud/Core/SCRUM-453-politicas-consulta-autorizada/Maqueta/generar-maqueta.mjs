import { createRequire } from "node:module";
import { readFile, writeFile } from "node:fs/promises";
import { existsSync } from "node:fs";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";

const directory = dirname(fileURLToPath(import.meta.url));
const reactRoot = resolve(process.env.DOCUARCHI_REACT_ROOT || "D:/imagenesda/React/DocuArchiCore.react");
if (!existsSync(join(reactRoot, "node_modules/esbuild"))) throw new Error("Indica DOCUARCHI_REACT_ROOT con el frontend y sus dependencias ya instaladas.");
const require = createRequire(join(reactRoot, "package.json"));
const { build } = require("esbuild");
const ts = require("typescript");
const entry = join(directory, "administrador-ocr-almacenamiento.tsx");
const program = ts.createProgram([entry, join(reactRoot, "node_modules/vite/client.d.ts")], {
  noEmit: true, strict: true, jsx: ts.JsxEmit.ReactJSX, module: ts.ModuleKind.ESNext,
  moduleResolution: ts.ModuleResolutionKind.Bundler, target: ts.ScriptTarget.ES2022,
  esModuleInterop: true, skipLibCheck: true, types: [],
  baseUrl: reactRoot,
  paths: { "@react-ui/*": [join(reactRoot, "src/app/Components/UI/*")], "react": [join(reactRoot,"node_modules/@types/react/index.d.ts")], "react/jsx-runtime": [join(reactRoot,"node_modules/@types/react/jsx-runtime.d.ts")], "react-dom/client": [join(reactRoot,"node_modules/@types/react-dom/client.d.ts")], "*": [join(reactRoot,"node_modules/*")] },
  typeRoots: [join(reactRoot, "node_modules/@types")],
  lib: ["lib.es2022.d.ts", "lib.dom.d.ts", "lib.dom.iterable.d.ts"],
});
const diagnostics = ts.getPreEmitDiagnostics(program);
if (diagnostics.length) {
  console.error(ts.formatDiagnosticsWithColorAndContext(diagnostics, {getCanonicalFileName: file=>file,getCurrentDirectory: ()=>process.cwd(),getNewLine: ()=>"\n"}));
  throw new Error("La maqueta no pasó TypeScript estricto.");
}
const result = await build({ entryPoints:[entry], outdir:join(directory,".bundle-not-written"),
  bundle:true, write:false, minify:true, format:"iife", platform:"browser", target:"es2022", jsx:"automatic",
  alias:{"@react-ui":join(reactRoot,"src/app/Components/UI")}, nodePaths:[join(reactRoot,"node_modules")],
  loader:{".module.css":"local-css"}, legalComments:"inline", define:{"process.env.NODE_ENV":'"production"'},
});
const script=result.outputFiles.find(file=>file.path.endsWith(".js"))?.text;
const css=result.outputFiles.find(file=>file.path.endsWith(".css"))?.text;
if(!script||!css)throw new Error("Falta JS/CSS compilado.");
const output=join(directory,"administrador-ocr-almacenamiento.html");
const html='<!doctype html>\n<html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1"><meta name="description" content="Maqueta React del administrador OCR de almacenamiento de SCRUM-453. Componentes existentes, datos sintéticos y sin conexión a APIs."><meta http-equiv="Content-Security-Policy" content="default-src \'none\'; script-src \'unsafe-inline\'; style-src \'unsafe-inline\'; img-src data:; font-src data:; connect-src \'none\'; base-uri \'none\'; form-action \'none\'"><title>OCR de almacenamiento · Maqueta DocuArchi</title><style>'+css.replace(/<\/style/gi,"<\\/style")+'</style></head><body><div id="root"></div><noscript>Activa JavaScript para explorar esta maqueta local.</noscript><script>'+script.replace(/<\/script/gi,"<\\/script")+'</script></body></html>\n';
await writeFile(output,html,"utf8");
console.log(JSON.stringify({status:"passed",typeScriptDiagnostics:0,output,bytes:Buffer.byteLength(html),reactRoot,components:["AppButton","AppInputSelect","AppModal","AppTabs","AppDataTableMui"],realNetwork:false}));
