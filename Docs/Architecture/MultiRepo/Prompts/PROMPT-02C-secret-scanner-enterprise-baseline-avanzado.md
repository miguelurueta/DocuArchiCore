# Prompt 2C - Secret scanner enterprise + baseline avanzado

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |
| Tipo | Seguridad, Gobernanza Arquitectonica Multi-Repo |
| Prioridad | Alta |
| Impacto | Workspace guard, configuracion local, seguridad de repos |
| Dependencia | Prompt 2A - Guard base; Prompt 2B recomendado |
| Fase | 2C - Secret scanner enterprise |

## Prompt

````text
Actua como arquitecto senior de plataforma, especialista en seguridad de repositorios, secret scanning, PowerShell y CI/CD.

Necesito crear un cambio OpenSpec para extender:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

con un secret scanner enterprise y baseline avanzado.

---

# Objetivo

Detectar secretos versionados en el workspace multi-repo sin bloquear falsos positivos historicos ya aceptados, usando baseline formal, severidad, expiracion y reglas de sanitizacion de output.

---

# Dependencias

Debe existir:

```text
openspec/context/repo-catalog.json
openspec/context/workspace-guard-baseline.json
Tools/jira-open/workspace-guard.ps1
```

Debe existir el comando:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard
```

---

# No objetivos

No implementar:

```text
CI enforcement obligatorio
Codespaces enforcement obligatorio
rotacion de secretos
conexion a gestores externos de secretos
modificacion de connection strings reales
publicacion automatica de hallazgos
```

---

# Alcance de archivos

Escanear como minimo:

```text
appsettings*.json
*.env
.env*
*.config
*.ps1
*.psm1
*.psd1
*.json
*.yml
*.yaml
*.props
*.targets
Dockerfile
docker-compose*.yml
```

Excluir por defecto:

```text
bin/
obj/
node_modules/
.git/
.vs/
dist/
build/
coverage/
.tmp/
```

Permitir exclusiones adicionales desde `repo-catalog.json` si el catalogo ya soporta allowlists de tooling.

---

# Patrones obligatorios

Detectar:

```text
password
pwd
connectionString
Bearer
ApiKey
ClientSecret
PrivateKey
JWT
AccessToken
RefreshToken
SasToken
StorageKey
AccountKey
AWS access key
Azure connection string
GitHub token
Jira token
MySQL connection string
SQL Server connection string
```

Clasificar con severidad:

```text
error: secreto de alta confianza
warning: posible secreto o valor sensible ambiguo
info: marcador sensible sin valor real
```

---

# Sanitizacion obligatoria

El guard nunca debe imprimir el valor completo del secreto.

Output permitido:

```text
nombre de archivo
linea
tipo de patron
severidad
fragmento redacted
```

Ejemplo:

```text
ConnectionString=Server=***;User=***;Password=***
```

Prohibido:

```text
imprimir passwords completos
imprimir tokens completos
imprimir JWT completos
imprimir connection strings completas
imprimir claves privadas completas
```

---

# Baseline avanzado

Extender entradas de baseline para soportar secretos:

```json
{
  "rule": "secret-detected",
  "file": "DocuArchiCore/appsettings.Development.json",
  "line": 12,
  "fingerprint": "sha256:redacted-fingerprint",
  "reason": "Valor local historico pendiente de migracion a secret manager.",
  "owner": "security",
  "acceptedUntil": "2026-07-31",
  "severity": "warning",
  "classification": "connection-string",
  "redaction": "required"
}
```

Campos nuevos:

```text
line
fingerprint
classification
redaction
```

El fingerprint debe:

```text
ser deterministico
no revelar el secreto
cambiar si cambia el valor sensible
permitir diferenciar falso positivo historico de secreto nuevo
```

---

# Reglas de enforcement

Modo advisory:

```text
reporta secretos
respeta baseline
no falla por warnings
falla solo por errores runtime
```

Modo strict:

```text
falla por secretos error no baselined
falla por baseline vencido
falla por fingerprint distinto al baseline
falla si baseline intenta aceptar secreto sin owner/reason/acceptedUntil
```

---

# Output JSON

Extender JSON:

```json
{
  "rule": "secret-detected",
  "severity": "error",
  "file": "DocuArchiCore/appsettings.Development.json",
  "line": 12,
  "classification": "connection-string",
  "fingerprint": "sha256:redacted-fingerprint",
  "redactedPreview": "Password=***",
  "baseline": false
}
```

Nunca incluir el valor secreto.

---

# Pruebas obligatorias

Crear pruebas para:

```text
password detectado
connection string detectada
Bearer token detectado
ApiKey detectada
PrivateKey detectada
JWT detectado
valor dummy no bloquea como error
secret output redacted
JSON no contiene secreto
baseline acepta fingerprint historico
baseline falla si fingerprint cambia
baseline falla si acceptedUntil vence
baseline falla sin owner
baseline falla sin reason
ChangedOnly solo escanea archivos cambiados si Prompt 2B existe
exclusiones bin obj node_modules funcionan
```

---

# Entregables OpenSpec

Crear:

```text
proposal.md
design.md
tasks.md
sync.md
```

Specs:

```text
guard detects high confidence secrets
guard redacts secret values
guard supports secret fingerprints
guard supports secret baseline expiration
guard fails changed secret fingerprint
guard excludes generated folders
```

---

# Documentacion

Actualizar:

```text
Docs/Architecture/MultiRepo/SCRUM-XXX-Workspace-Guard-Rules.md
Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md
```

Documentar:

```text
patrones detectados
severidad
redaccion
fingerprint
baseline de secretos
politica de expiracion
falsos positivos
acciones esperadas
```

---

# Validaciones

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode advisory
```

Ejecutar:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:workspace:guard -- -Mode strict -Output json
```

Ejecutar:

```powershell
openspec validate <CHANGE_ID> --strict
```

---

# Criterios de aceptacion

```text
secret scanner detecta patrones obligatorios
output humano redacted
output JSON redacted
baseline soporta fingerprint
baseline vencido falla en strict
fingerprint cambiado falla en strict
falsos positivos pueden aceptarse temporalmente
no se imprimen secretos completos
no se activa CI enforcement obligatorio en esta fase
```

---

# Instruccion final

Implementar secret scanning enterprise dentro de `opsxj:workspace:guard`, con baseline avanzado, fingerprint deterministico, expiracion, severidad y redaccion obligatoria, sin activar CI/Codespaces enforcement obligatorio todavia.
````
