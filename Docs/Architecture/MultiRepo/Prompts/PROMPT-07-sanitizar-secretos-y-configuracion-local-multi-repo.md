# Prompt 7 - Sanitizar secretos y configuracion local multi-repo

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente | Docs/Architecture/MultiRepo/PROMPTS-Deuda-Tecnica-MultiRepo.md |
| Documento base | Docs/Architecture/DevWorkflow/MultiRepo-Architecture-Audit.md |
| Decision base | Conservar multi-repo con guardrails de CLI, catalogo versionado y CI |
| Fecha | 2026-06-05 |

## Prompt

````text
Actua como arquitecto senior de seguridad y configuracion .NET.

Necesito crear un cambio OpenSpec para eliminar secretos versionados y normalizar configuracion local/dev sin romper el arranque de la API.

Contexto:

Existen `appsettings*.json` con connection strings, usuarios, passwords, DSN y secretos de prueba. Esto complica Codespaces, CI, onboarding y seguridad.

Objetivo:

Separar configuracion ejemplo de configuracion real.

Trabajo requerido:

1. Identificar claves requeridas por `DocuArchi.Api` y `DocuArchiCore`.
2. Crear `appsettings.Development.example.json` sin secretos.
3. Mover valores reales a:
   - User Secrets en local;
   - variables de entorno;
   - Codespaces Secrets;
   - `.env.local` no versionado si aplica.
4. Actualizar `.gitignore`.
5. Actualizar README/dev docs.
6. Agregar regla `workspace:guard` que detecte secretos obvios:
   - `pwd=`;
   - `Password=`;
   - `Secret`;
   - tokens;
   - DSN sensibles.
7. No imprimir secretos en `workspace:doctor`.

Entregables OpenSpec:

- `proposal.md`: riesgo de secretos versionados.
- `design.md`: modelo de configuracion por entorno.
- `tasks.md`: migracion incremental.
- `sync.md`: impacto por repo.
- specs:
  - archivos example existen;
  - appsettings reales no contienen secretos productivos;
  - doctor valida claves sin imprimir valores;
  - guard detecta secreto nuevo;
  - API sigue arrancando con variables/user secrets.

Restricciones:

- No borrar configuracion necesaria sin alternativa documentada.
- No exponer secretos en logs.
- No subir dumps, imagenes reales o datos sensibles.
````

