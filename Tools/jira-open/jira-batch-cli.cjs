'use strict';
const path = require('node:path');
const fs = require('node:fs');
const { spawnSync } = require('node:child_process');
const { BatchService, read, check, hash } = require('./jira-batch-core.cjs');
const { JiraRepository } = require('./jira-batch-repository.cjs');
const HELP = `opsxj:jira-batch
  plan <prompt.md|carpeta> [opciones]      Solo lecturas Jira; genera un plan local
  update <KEY> <prompt.md> [opciones]     Planifica adopción/actualización
  update <carpeta> [opciones]             Planifica usando vínculos locales
  apply <plan-id>                        Publica el plan revisado
  resume <plan-id>                       Reconcilia y continúa
  verify <plan-id>                       Solo lecturas; código 2 si hay diferencias
Opciones: --project KEY --issue-type ID --assignee-id ID --sprint-id ID
  --sprint-name NOMBRE --board-id ID --create-sprint
  --labels etiqueta1,etiqueta2 --recursive
  --review backend|manual --review-note "evidencia de revisión"
  --adopt-existing (solo update KEY archivo; reconoce prompt publicado por ruta/hash/contenido)
Frontend: --review manual exige nota; no certifica el contrato backend.
No hace falta crear plan.json. Opcional: .opsxj-batch.json y comentario opsxj.
update genera un plan: apply realiza la escritura. No inicia sprints ni CI.
`;
function parse(args) {
  const positional = [], options = {};
  const names = { project: 'project', 'issue-type': 'issueType', 'assignee-id': 'assigneeId', 'sprint-id': 'sprintId', 'sprint-name': 'sprintName', 'board-id': 'boardId', labels: 'labels', review: 'review', 'review-note': 'reviewNote', recursive: 'recursive', 'create-sprint': 'createSprint', 'adopt-existing': 'adoptExisting' };
  for (let n = 0; n < args.length; n++) {
    const arg = args[n];
    if (!arg.startsWith('--')) { positional.push(arg); continue; }
    const key = names[arg.slice(2)]; check(key, `Opción desconocida: ${arg}`);
    check(options[key] === undefined, `Opción repetida: ${arg}`);
    if (['recursive', 'createSprint', 'adoptExisting'].includes(key)) options[key] = true;
    else { check(args[n + 1] && !args[n + 1].startsWith('--'), `Falta valor: ${arg}`); options[key] = args[++n]; }
  }
  if (options.labels) options.labels = options.labels.split(',');
  return { positional, options };
}
function reviewer(root, run = spawnSync) {
  return async item => {
    const mode = item.settings.review || 'backend';
    if (mode === 'manual') { check(typeof item.settings.reviewNote === 'string' && item.settings.reviewNote.trim().length >= 10, '--review manual exige --review-note con evidencia.'); return { passed: true, mode, note: item.settings.reviewNote, at: new Date().toISOString() }; }
    check(mode === 'backend', 'Review debe ser backend o manual.');
    const file = path.join(root, item.source.path), report = path.join(root, 'Tools/jira-open/.opsxj/reports/prompt-review-report.json');
    const started = Date.now();
    const result = run('powershell.exe', ['-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', path.join(__dirname, 'opsxj.ps1'), 'prompt-review', file], { cwd: root, encoding: 'utf8', windowsHide: true, timeout: 120000 });
    check(result.status === 0 && fs.existsSync(report) && fs.statSync(report).mtimeMs >= started - 2000, `prompt-review falló para ${item.source.path}; ejecute opsxj:prompt-review para ver hallazgos.`);
    const data = read(report);
    check(path.resolve(data.promptPath).toLowerCase() === path.resolve(file).toLowerCase(), 'Informe de revisión corresponde a otro prompt.');
    check(hash(fs.readFileSync(file)) === item.source.hash, 'Prompt cambió durante revisión.');
    check(data.status === 'pass' && data.summary?.blockers === 0 && data.summary?.major === 0, `Revisión con blockers/major: ${item.source.path}. Corrija antes de publicar.`);
    return { passed: true, mode, at: data.reviewedAtUtc, reportHash: hash(data), summary: data.summary };
  };
}
async function main(args = process.argv.slice(2)) {
  if (!args.length || args.includes('--help')) { console.log(HELP); return 0; }
  const raw = process.env.OPSXJ_BATCH_AUTH_CONTEXT; delete process.env.OPSXJ_BATCH_AUTH_CONTEXT;
  check(raw, 'Ejecute mediante npm run opsxj:jira-batch para reutilizar la configuración Jira.');
  const context = JSON.parse(raw), { positional, options } = parse(args);
  const [command, input, file] = positional;
  check(['plan', 'update', 'apply', 'resume', 'verify'].includes(command), 'Comando inválido; consulte --help.');
  check(input, 'Falta archivo, carpeta o plan ID.');
  check(positional.length <= (command === 'update' ? 3 : 2), 'Demasiados argumentos.');
  // Resolve relative input from the caller directory, not npm --prefix package cwd.
  const inputPath = p => path.resolve(context.callerDirectory || context.root, p);
  const service = new BatchService({ root: context.root, repo: new JiraRepository(context), review: reviewer(context.root) });
  if (command === 'plan' || command === 'update') {
    const opts = { ...options, ...(command === 'update' ? { update: true } : {}) };
    // Config defaults are resolved by discovery; environment project is only a fallback.
    if (context.project) opts.defaultProject = context.project;
    const plan = await service.store.lock(() => service.plan(inputPath(file || input), opts, file ? input : undefined));
    console.log(JSON.stringify({ planId: plan.id, planFile: service.store.file(plan.id, 'plan'), excluded: plan.excluded, items: plan.items.map(i => ({ prompt: i.id, action: i.adoption ? 'adopt-existing' : i.key ? 'update' : 'create', key: i.key, summary: i.summary, target: i.target, dependencies: i.dependsOn, adoption: i.adoption, descriptionCharacters: JSON.stringify(i.description).length })), next: `npm.cmd --prefix Tools/jira-open run opsxj:jira-batch -- apply ${plan.id}` }, null, 2));
    return 0;
  }
  check(Object.keys(options).length === 0, 'apply/resume/verify usan exclusivamente el plan congelado.');
  const result = command === 'verify' ? await service.verify(input) : await service.apply(input);
  console.log(JSON.stringify(result, null, 2)); return result.ok === false ? 2 : 0;
}
if (require.main === module) main().then(code => { process.exitCode = code; }).catch(e => { console.error(`jira-batch: ${e.message}`); process.exitCode = 1; });
module.exports = { main, parse, reviewer };
