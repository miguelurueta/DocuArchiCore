# Prompt 03 — Reutilizar validación por identidad

Actúa como ingeniero de CI multi-repo. Implementa E-03 según el diseño del SCRUM seleccionado. Lee el [README común](README.md), decisiones de 00 y resultados de 01–02. Origen: H-04, E-03; QA-02, QA-05 y QA-10.

## Objetivo concreto

Reutilizar una validación remota compatible de la misma unidad sin repetir la reconstrucción pesada por observaciones operativas o cambios admitidos después del snapshot. Mantener las comprobaciones del head presentado y los perfiles documentales aplicables.

## Implementación

1. Inspecciona `ci-validation-plan.ps1`, `validation-gate.ps1`, `multirepo-contracts.ps1`, fixtures de plan/attestation y los workflows `multirepo-backend-build.yml` y `reusable-multirepo-backend-build.yml`. Ya existe identidad y reutilización: evita mecanismos paralelos.
2. Explica qué entradas forman la identidad actual: SHA funcional, manifest/digest, repositorios/SHAs, perfiles, versión de clasificador y selectores/configuración que apliquen. Prueba su comportamiento antes de modificarlo.
3. Clasifica cambios posteriores al snapshot con la allowlist vigente y los requisitos del diseño. Un archivo operativo no debe esconder cambios funcionales; no amplíes la allowlist a tooling/workflows/código sin revisar su efecto sobre la validación.
4. Reutiliza evidencia únicamente si contrato, unidad, perfiles y resultado remoto son compatibles. Si falta, expiró o pertenece a otra unidad, explica la causa y exige la ruta de validación aprobada; nunca fabricar PASS.
5. Conserva el gate en el head actual. Aunque se reutilice el build, los documentos presentados deben recibir la validación que determine el plan. Distingue el run que produjo la evidencia del run que validó el head actual.
6. Evita duplicar ejecuciones pesadas para la misma unidad durante reintentos. Respeta la concurrencia existente: un commit documental/operativo no debe cancelar injustificadamente la validación pesada útil de esa unidad. No omitas eventos con filtros genéricos que eliminen el gate requerido del PR.

## Pruebas obligatorias

| Caso | Resultado |
|---|---|
| Misma unidad, evidencia aprobada, cambios permitidos | Reutiliza el build y ejecuta los gates/documentación aplicables. |
| Código, manifest, dependencia o configuración relevante cambia | Nueva unidad o invalidación según contrato; no reutiliza evidencia ajena. |
| Perfil/selector requerido distinto | La evidencia incompleta no aprueba. |
| Artifact ausente/expirado, contrato inválido o run no aprobado | Fallback explícito o bloqueo; nunca PASS silencioso. |
| Nuevo commit operativo durante build | Conserva el trabajo pesado válido; el gate se vincula al head correcto. |
| Documentación cambia con evidencia compatible | Valida la documentación presentada, no solo la histórica. |

Amplía fixtures de `multirepo-contracts`, `test-validation-gate.ps1`, `test-ci-pr-validation.ps1` y las suites existentes del plan/CI identificadas en el repo. Verifica generación del plan y decisión del gate, no solo el hash calculado.

## Entrega

Incluye una matriz de invalidación/reutilización, comandos/resultados por perfil, prueba de no duplicación y límites de disponibilidad remota. El ahorro de tiempo se mide después; no se considera demostrado por una compilación aislada ni por modificar el workflow.
