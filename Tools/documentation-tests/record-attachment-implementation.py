"""Record local implementation state and evidence, without publishing or approving gates."""
import hashlib
import json
import re
import shutil
import subprocess
import sys
import xml.etree.ElementTree as ET
from datetime import datetime, timezone
from pathlib import Path

root = Path(__file__).resolve().parents[2]
workspace = root.parent
change = root / 'openspec/changes/scrum-246-envio-correo-decide-llama-proveedor-emai'
docs = root / 'Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono'
evidence = docs / 'Evidencias'
evidence.mkdir(parents=True, exist_ok=True)
now = datetime.now(timezone.utc).isoformat()
repos = ['MiApp.Models', 'MiApp.DTOs', 'MiApp.Repository', 'MiApp.Services', 'DocuArchi.Api', 'DocuArchiCore']

def git(repo, *args):
    return subprocess.check_output(['git', '-C', str(workspace / repo), *args], encoding='utf-8').strip()

def digest(path): return hashlib.sha256(path.read_bytes()).hexdigest()

manifest = {'recordedAtUtc': now, 'status': 'implemented_locally_not_activated', 'repositories': []}
for repo in repos:
    base = workspace / repo
    files = set(git(repo, 'diff', '--name-only').splitlines()) | set(git(repo, 'ls-files', '--others', '--exclude-standard').splitlines())
    # Preserve historical coordinator changes but hash only the attachment runtime/tests/migration for this record.
    relevant = [f for f in sorted(files) if f.endswith(('.cs', '.sql')) and
                ('Email' in f or 'Email' in str(base / f) or 'DataAccess/DapperCrudEngine' in f)]
    manifest['repositories'].append({'name': repo, 'baselineSha': git(repo, 'rev-parse', 'HEAD'),
        'workingTreeUncommitted': True, 'files': [{'path': f, 'sha256': digest(base / f)} for f in relevant if (base / f).is_file()]})
    if repo != 'DocuArchiCore':
        forbidden = [f for f in files if not (f.startswith(('Models/Email/', 'DTOs/Email/', 'Repositorio/Email/',
            'Repositorio/DataAccess/', 'Service/Email/', 'Controllers/Email/', 'Infrastructure/DependencyInjection/')))]
        if forbidden: raise RuntimeError(f'Unexpected runtime scope: {repo}: {forbidden}')

log_bytes = (root / (sys.argv[1] if len(sys.argv) > 1 else '.tmp/scrum246-mysql-final.log')).read_bytes()
log = log_bytes.decode('utf-16' if log_bytes.startswith((b'\xff\xfe', b'\xfe\xff')) else 'utf-8-sig', errors='replace')
match = re.search(r'Test logs and disposable data:\s*(.+)', log)
if not match: raise RuntimeError('Final MySQL result not available')
trx_source = Path(match.group(1).strip()) / 'results/email-mysql.trx'
trx = ET.parse(trx_source)
ns = {'t': 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010'}
counters = trx.find('.//t:Counters', ns).attrib
if int(counters.get('failed', '1')) != 0: raise RuntimeError('Final suite failed; do not record completion')
shutil.copyfile(trx_source, evidence / 'email-mysql-final.trx')
manifest['testCounters'] = counters
manifest['testSummary'] = {'passed': int(counters['passed']), 'failed': int(counters['failed']),
    'skipped': int(counters['total']) - int(counters['executed']), 'total': int(counters['total'])}
manifest['mysqlVersion'] = '8.0.45 isolated disposable local instance'
manifest['providerCoverage'] = 'Azure SDK message construction mocked; no remote delivery; Certimail blocked'
manifest['activationBlockers'] = [
    'Business-specific source selection and explicit send authorization adapters',
    'Approved content/MIME/malware scanner registration',
    'Shared durable email-only volume, permissions, backup and operational verification',
    'Retention, orphan reconciliation and controlled cleanup policy',
    'Email-only migration on target DB, all consumers upgraded before producers enabled',
    'Certimail official contract and adapter implementation for that provider'
]
(evidence / 'implementation-manifest.json').write_text(json.dumps(manifest, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

state_path = change / 'orchestration-state.json'
state = json.loads(state_path.read_text(encoding='utf-8-sig'))
state['phase'] = 'implementation'
state['updatedAtUtc'] = now
dependencies = {'MiApp.Models': [], 'MiApp.DTOs': [], 'MiApp.Repository': ['MiApp.Models', 'MiApp.DTOs'],
    'MiApp.Services': ['MiApp.Models', 'MiApp.DTOs', 'MiApp.Repository'], 'DocuArchi.Api': ['MiApp.Services'],
    'DocuArchiCore': ['MiApp.Models', 'MiApp.DTOs', 'MiApp.Repository', 'MiApp.Services', 'DocuArchi.Api']}
for row in state['repos']:
    name = row['name']
    if name in repos:
        row.update(impact='yes', impactType='implementation_required', reason='Ampliacion autorizada de adjuntos Email; gabinete excluido', status='implementation_local')
        row['dependsOn'] = dependencies[name]
        row['pr']['state'] = 'planned'
        row['validation']['mode'] = 'full_reconstruct' if name == 'DocuArchiCore' else 'repo_build'
        row['validation']['conclusion'] = 'pending'
        row['validation']['nextAction'] = 'Commit/CI/publicacion y dependencias de activacion pendientes; evidencia local en Docs SCRUM-246'
    elif name == 'DocuArchiCore.Web':
        row.update(impact='no', impactType='traceability_only', reason='Sin cambios frontend', status='not_required')
state['localAttachmentEvidence'] = str((evidence / 'implementation-manifest.json').relative_to(root)).replace('\\', '/')
state_path.write_text(json.dumps(state, ensure_ascii=False, indent=2) + '\n', encoding='utf-8')

rows = '\n'.join(f'| {repo} | implementation_required | {", ".join(dependencies[repo]) or "none"} | Local, sin publicar |' for repo in repos)
(change / 'sync.md').write_text('# Coordinacion SCRUM-246 — adjuntos opcionales\n\n'
    'Ampliación autorizada del alcance original; sin cambios al gabinete. Se conservan las tareas W01..W10.\n\n'
    '| Repositorio | Impacto | Dependencias | Estado |\n|---|---|---|---|\n' + rows + '\n'
    '| DocuArchiCore.Abstractions | build dependency sin cambios | none | Baseline local |\n'
    '| DocuArchiCore.Web | no aplica | none | Sin cambios |\n\n'
    'Checkouts locales bajo .tmp/scrum246-workspace. Baselines y hashes del código en Evidencias/implementation-manifest.json. '
    'Los SHAs corresponden a baselines, no a cambios publicados. No hay SHAs futuros ni dependencias remotas certificadas. '
    'No se ejecutó publish, merge ni actualización de Jira. La migración solo se probó en MySQL desechable.\n', encoding='utf-8')

tasks = (change / 'tasks.md').read_text(encoding='utf-8-sig')
for task in ['9.7', '9.8', '9.9']:
    tasks = tasks.replace(f'- [ ] {task} ', f'- [x] {task} ')
(change / 'tasks.md').write_text(tasks, encoding='utf-8')
print(f"Recorded {manifest['testSummary']}; activation remains blocked")
