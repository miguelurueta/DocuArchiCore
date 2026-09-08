# Riesgos y compatibilidad

## Compatibilidad

La ruta legacy de `ci-pr-validation.ps1` permanece operativa sin manifiesto.
La nueva ruta de plan se activa al recibir `ManifestPath` y es compatible con
los contratos versionados de SCRUM-382, SCRUM-384 y SCRUM-385.

## Riesgos

- Falta de token, cuota o artifact remoto bloquea el gate en vez de degradarlo.
- Un manifiesto o SHA no verificable bloquea el plan antes de build.
- Una atestación expirada deja de ser reutilizable y requiere una nueva unidad.
- Un cambio funcional después del snapshot crea otra unidad y otra atestación.
- Un cierre documental sin atestación reutilizable ejecuta el perfil `docs` y
  puede requerir capacidad de CI; no se omite ni se marca exitoso de forma local.

## Rollback

Revertir los scripts y workflows de SCRUM-386 restituye la ruta metadata previa.
No hay migración de base de datos, API ni estado satélite que revertir. Antes de
activar branch protection, Prompt 15 debe acordar retención de artifacts y
procedimiento de excepción documentado.
