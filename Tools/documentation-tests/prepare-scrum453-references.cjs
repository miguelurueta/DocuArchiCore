// Local semantic references for DOC-01..08; no package restore or source/config edits.
const fs = require('node:fs');
const path = require('node:path');
const cp = require('node:child_process');
const crypto = require('node:crypto');

const root = path.resolve(__dirname, '../..');
const configPath = path.join(root, 'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/documentation-local.json');
const config = JSON.parse(fs.readFileSync(configPath, 'utf8'));
const argumentIndex = process.argv.indexOf('--api-bin');
const binaryRoot = path.resolve(root, argumentIndex >= 0 ? process.argv[argumentIndex + 1] : '.tmp/scrum453-implementation/artifacts/bin/DocuArchi.Api/debug');
if (!fs.existsSync(path.join(binaryRoot, 'DocuArchi.Api.dll'))) throw new Error('SCRUM453_COMPILED_API_REQUIRED');
const installed = cp.execFileSync('dotnet', ['--list-runtimes'], { encoding: 'utf8', windowsHide: true });
const sharedCandidates = [...installed.matchAll(/^Microsoft\.AspNetCore\.App (10\.\d+\.\d+) \[([^\]]+)\]/gm)]
    .map(match => ({ version: match[1], directory: path.join(match[2], match[1]) }))
    .sort((left, right) => left.version.localeCompare(right.version, 'en', { numeric: true }));
const shared = sharedCandidates.at(-1)?.directory;
if (!shared) throw new Error('SCRUM453_ASPNET_RUNTIME_REQUIRED');

const copies = [];
for (const repository of config.repositories) {
    if (!['MiApp.DTOs', 'MiApp.Models', 'MiApp.Repository', 'MiApp.Services', 'DocuArchi.Api'].includes(repository.name))
        throw new Error('SCRUM453_UNEXPECTED_REFERENCE_REPOSITORY');
    const repositoryRoot = fs.realpathSync(path.resolve(root, '..', repository.name));
    for (const relative of repository.references) {
        if (!/^\.tmp\/scrum453-doc-refs\/[A-Za-z0-9._-]+\.dll$/.test(relative)) throw new Error('SCRUM453_UNEXPECTED_REFERENCE_PATH');
        const name = path.basename(relative);
        const source = fs.existsSync(path.join(binaryRoot, name)) ? path.join(binaryRoot, name) : path.join(shared, name);
        if (!fs.existsSync(source)) throw new Error('SCRUM453_REFERENCE_MISSING_' + name);
        const target = path.resolve(repositoryRoot, relative);
        if (!target.startsWith(repositoryRoot + path.sep)) throw new Error('SCRUM453_REFERENCE_OUTSIDE_REPOSITORY');
        copies.push({ source, target, repository: repository.name, relative });
    }
}
for (const item of copies) {
    fs.mkdirSync(path.dirname(item.target), { recursive: true });
    if (fs.realpathSync(path.dirname(item.target)) !== path.dirname(item.target)) throw new Error('SCRUM453_REFERENCE_LINK_FORBIDDEN');
    fs.copyFileSync(item.source, item.target);
}
const hash = file => crypto.createHash('sha256').update(fs.readFileSync(file)).digest('hex');
if (copies.some(item => hash(item.source) !== hash(item.target))) throw new Error('SCRUM453_REFERENCE_COPY_CHANGED');
console.log(JSON.stringify({ status: 'prepared', references: copies.length, repositories: config.repositories.length,
    note: 'Local DLL references prepared; this is not a documentation PASS or runtime certification.' }));
