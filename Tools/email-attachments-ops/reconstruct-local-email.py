"""Private local reconstruction: Git HEAD archives plus explicitly scoped Email overlays.

Does not publish, commit, launch the API, or copy the private email test profile.
The resulting snapshots are local working-tree evidence, not remote release SHAs.
"""
import hashlib
import io
import json
import os
from pathlib import Path
import shutil
import subprocess
import sys
import uuid
import zipfile

root = Path(__file__).resolve().parents[2]
resume = len(sys.argv) == 3 and sys.argv[1] == '--resume'
if len(sys.argv) > 1 and not resume:
    raise RuntimeError('EXPECTED_RESUME_WITH_RUN_ID')
run = uuid.UUID(hex=sys.argv[2]).hex if resume else uuid.uuid4().hex
target = root / '.local/r' / run[:12]
if os.name == 'nt':
    target = Path('\\\\?\\' + str(target))
if resume:
    previous = json.loads((target / 'local-reconstruction.json').read_text(encoding='utf-8'))
    if previous['runId'] != run:
        raise RuntimeError('RECONSTRUCTION_OWNERSHIP_MISMATCH')
else:
    target.mkdir(parents=True, exist_ok=False)
names = ['DocuArchiCore.Abstractions', 'MiApp.Models', 'MiApp.DTOs',
         'MiApp.Repository', 'MiApp.Services', 'DocuArchi.Api', 'DocuArchiCore']
report = {'runId': run, 'kind': 'local_head_archives_with_scoped_email_overlay',
          'remoteReleaseVerified': False, 'privateEmailProfileCopied': False,
          'repositories': [], 'files': []}
skip_parts = {'bin', 'obj', 'node_modules', '.git', '.local', '.tmp', 'TestResults', 'reports'}

def git(source, *args):
    return subprocess.check_output(['git', '-c', 'safe.directory=' + source.as_posix(),
                                    '-C', str(source), *args], stderr=subprocess.PIPE)

def overlay(source, destination, relative, repo):
    item = source / relative
    candidates = item.rglob('*') if item.is_dir() else [item]
    for file in candidates:
        if not file.is_file():
            continue
        rel = file.relative_to(source)
        if any(part in skip_parts for part in rel.parts):
            continue
        # Current deployment configuration and credentials are never overlaid.
        if (file.name == 'web.config' or file.name.startswith('appsettings')
                or file.name.endswith('.local.json') or '.env' in file.name):
            continue
        output = destination / rel
        output.parent.mkdir(parents=True, exist_ok=True)
        shutil.copyfile(file, output)
        digest = hashlib.sha256(file.read_bytes()).hexdigest()
        if hashlib.sha256(output.read_bytes()).hexdigest() != digest:
            raise RuntimeError('SCOPED_OVERLAY_HASH_MISMATCH')
        report['files'].append({'repo': repo, 'path': rel.as_posix(), 'sha256': digest})

scopes = {
    'MiApp.Models': ['Models/Email'],
    'MiApp.DTOs': ['DTOs/Email'],
    'MiApp.Repository': ['Repositorio/Email', 'Repositorio/DataAccess/DapperCrudEngine.cs',
                         'Repositorio/DataAccess/DapperCrudEngine.Dispatch.cs',
                         'Repositorio/DataAccess/DapperCrudEngine.Despacho.cs',
                         'Repositorio/DataAccess/DapperCrudEngine.Transactions.cs',
                         'Repositorio/DataAccess/DatabaseOperationDiagnostics.cs'],
    'MiApp.Services': ['Service/Email'],
    'DocuArchi.Api': ['Controllers/Email', 'Infrastructure/DependencyInjection/EmailServiceCollectionExtensions.cs',
                      'Infrastructure/DependencyInjection/EmailConfigurationExtensions.cs',
                      'Infrastructure/DependencyInjection/HttpEmailAttachmentContextAccessor.cs', 'Program.cs'],
    'DocuArchiCore': ['DocuArchiCore.csproj', 'tests/EmailRepository.Tests',
                      'tests/TramiteDiasVencimiento.Tests/EmailContractsTests.cs',
                      'Docs/Email/Despacho/Core', 'Tools/documentation-tests',
                      'Tools/email-attachments-ops', 'Tools/e2e-agent',
                      '.github/workflows/multirepo-backend-build.yml',
                      '.github/workflows/reusable-multirepo-backend-build.yml'],
}
for name in names:
    source = root if name == root.name else root.parent / name
    destination = target / name
    destination.mkdir(exist_ok=resume)
    head = git(source, 'rev-parse', 'HEAD').decode().strip()
    if resume:
        baseline = next(entry for entry in previous['repositories'] if entry['repo'] == name)
        if baseline['baselineHead'] != head:
            raise RuntimeError('BASELINE_CHANGED_REQUIRES_NEW_RECONSTRUCTION')
        archive_hash = baseline['baselineArchiveSha256']
    else:
        archive = git(source, 'archive', '--format=zip', head)
        archive_hash = hashlib.sha256(archive).hexdigest()
        with zipfile.ZipFile(io.BytesIO(archive)) as zipped:
            for entry in zipped.infolist():
                location = (destination / entry.filename).resolve()
                if not location.is_relative_to(destination.resolve()):
                    raise RuntimeError('ARCHIVE_PATH_ESCAPES_RECONSTRUCTION')
            zipped.extractall(destination)
    for build_file in [name + '.csproj', 'packages.lock.json', 'global.json',
                       'Directory.Build.props', 'Directory.Build.targets', 'NuGet.config']:
        if (source / build_file).is_file():
            overlay(source, destination, build_file, name)
    for relative in scopes.get(name, []):
        if not (source / relative).exists():
            raise RuntimeError('RECONSTRUCTION_SOURCE_MISSING:' + name + '/' + relative)
        overlay(source, destination, relative, name)
    report['repositories'].append({'repo': name, 'baselineHead': head,
                                    'baselineArchiveSha256': archive_hash})
(target / 'local-reconstruction.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
print(json.dumps({'runId': run, 'workspace': str(target), 'repositories': len(names),
                  'overlayFilesHashVerified': len(report['files']), 'remoteReleaseVerified': False}))
