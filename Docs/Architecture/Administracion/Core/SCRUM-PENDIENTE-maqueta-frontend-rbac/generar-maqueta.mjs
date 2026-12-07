import { createRequire } from "node:module";
import { readFile, writeFile, mkdir } from "node:fs/promises";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { createHash } from "node:crypto";

const directory = dirname(fileURLToPath(import.meta.url));
const frontend = resolve(
  process.env.RBAC_FRONTEND_ROOT || "D:/imagenesda/React/DocuArchiCore.react",
);
const requireFrontend = createRequire(join(frontend, "package.json"));
const { build } = requireFrontend("esbuild");
const ts = requireFrontend("typescript");
const entry = join(directory, "maqueta-rbac.tsx");
const evidence = join(directory, "evidencias");
await mkdir(evidence, { recursive: true });
const aliases = {
  "@ui": join(frontend, "src/app/Components/UI"),
  "@dashboard": join(frontend, "src/modules/dashboard"),
};
const options = {
  noEmit: true,
  strict: true,
  jsx: ts.JsxEmit.ReactJSX,
  module: ts.ModuleKind.ESNext,
  moduleResolution: ts.ModuleResolutionKind.Bundler,
  target: ts.ScriptTarget.ES2022,
  esModuleInterop: true,
  skipLibCheck: true,
  types: [join(frontend, "node_modules/vite/client")],
  typeRoots: [join(frontend, "node_modules/@types")],
  lib: ["lib.es2022.d.ts", "lib.dom.d.ts", "lib.dom.iterable.d.ts"],
  baseUrl: frontend,
  paths: {
    "@ui/*": ["src/app/Components/UI/*"],
    "@dashboard/*": ["src/modules/dashboard/*"],
  },
};
const host = ts.createCompilerHost(options);
host.resolveModuleNames = (names, containingFile) =>
  names.map((name) => {
    const result = ts.resolveModuleName(
      name,
      containingFile,
      options,
      host,
    ).resolvedModule;
    return (
      result ??
      ts.resolveModuleName(name, join(frontend, "src/main.tsx"), options, host)
        .resolvedModule
    );
  });
const program = ts.createProgram([entry], options, host);
const diagnostics = ts.getPreEmitDiagnostics(program);
if (diagnostics.length) {
  console.error(
    ts.formatDiagnosticsWithColorAndContext(diagnostics, {
      getCanonicalFileName: (file) => file,
      getCurrentDirectory: () => directory,
      getNewLine: () => "\n",
    }),
  );
  throw new Error(
    `TypeScript: ${diagnostics.length} diagnósticos. No se generó HTML.`,
  );
}
const result = await build({
  entryPoints: [entry],
  outdir: join(directory, ".bundle-no-escrito"),
  bundle: true,
  write: false,
  metafile: true,
  minify: true,
  format: "iife",
  platform: "browser",
  target: "es2022",
  jsx: "automatic",
  define: {
    "process.env.NODE_ENV": '"production"',
    "import.meta.env": JSON.stringify({
      PROD: true,
      MODE: "production",
      VITE_API_URL: "",
    }),
  },
  alias: aliases,
  nodePaths: [join(frontend, "node_modules")],
  loader: {
    ".module.css": "local-css",
    ".png": "dataurl",
    ".svg": "dataurl",
    ".woff2": "dataurl",
    ".woff": "dataurl",
    ".ttf": "dataurl",
    ".eot": "dataurl",
  },
  plugins: [
    {
      name: "normalizar-css-sidebar-para-esbuild",
      setup(build) {
        build.onLoad(
          { filter: /[\\/]dashboard[\\/]style[\\/]side\.module\.css$/ },
          async ({ path }) => ({
            contents: (await readFile(path, "utf8")).replace(
              /:global\(([^)]*,[^)]*)\)/g,
              (_, selectors) => `:global(:is(${selectors}))`,
            ),
            loader: "local-css",
            resolveDir: dirname(path),
          }),
        );
      },
    },
    {
      name: "logo-autonomo-sidebar",
      setup(build) {
        build.onLoad(
          { filter: /[\\/]dashboard[\\/]components[\\/]Sidebar\.tsx$/ },
          async ({ path }) => {
            const content = await readFile(path, "utf8");
            const logo = await readFile(join(frontend, "public/DocuCorew.png"));
            return {
              contents: content.replace(
                '"/DocuCorew.png"',
                JSON.stringify(
                  "data:image/png;base64," + logo.toString("base64"),
                ),
              ),
              loader: "tsx",
              resolveDir: dirname(path),
            };
          },
        );
      },
    },
  ],
  logLevel: "warning",
});
const script = result.outputFiles.find((file) =>
  file.path.endsWith(".js"),
)?.text;
const css = result.outputFiles.find((file) => file.path.endsWith(".css"))?.text;
if (!script || !css) throw new Error("No se generaron JS y CSS.");
const html = `<!doctype html>
<html lang="es"><head><meta charset="utf-8"><meta name="viewport" content="width=device-width,initial-scale=1">
<meta name="description" content="Maqueta interactiva RBAC con componentes reales del frontend DocuArchiCore. Datos ficticios, sin conexión a APIs.">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src data:; font-src data:; connect-src 'none'; base-uri 'none'; form-action 'none'">
<title>Perfiles y permisos · DocuArchiCore · Maqueta</title>
<style>${css.replace(/<\/style/gi, "<\\/style")}</style></head><body><div id="root"></div>
<noscript>Activa JavaScript para explorar la maqueta de administración RBAC.</noscript>
<script>${script.replace(/<\/script/gi, "<\\/script")}</script></body></html>`;
const output = join(directory, "maqueta-rbac.html");
await writeFile(output, html, "utf8");
const digest = (data) => createHash("sha256").update(data).digest("hex");
const sources = [];
for (const name of Object.keys(result.metafile.inputs)) {
  if (name.startsWith("<")) continue;
  const path = resolve(name);
  if (path.includes("node_modules")) continue;
  const data = await readFile(path);
  sources.push({
    path: path.replaceAll("\\", "/"),
    sha256: digest(data),
    bytes: data.length,
  });
}
await writeFile(
  join(evidence, "construccion.json"),
  JSON.stringify(
    {
      atUtc: new Date().toISOString(),
      command: "node " + fileURLToPath(import.meta.url),
      frontendRoot: frontend,
      frontendWritten: false,
      typescript: {
        strict: true,
        diagnostics: 0,
        scope:
          "Entrada de maqueta y dependencias importadas; no equivale al build completo del frontend.",
      },
      artifact: {
        file: "maqueta-rbac.html",
        bytes: Buffer.byteLength(html),
        sha256: digest(html),
        selfContained: true,
      },
      sources,
    },
    null,
    2,
  ) + "\n",
  "utf8",
);
console.log(
  `PASS TypeScript estricto: 0 diagnósticos. ${sources.length} fuentes/recursos registrados.`,
);
console.log(`HTML autónomo: ${output} (${Buffer.byteLength(html)} bytes).`);
