# Exploración de integración y migración backend

Fecha de actualización: 2026-09-16

## Orden de lectura

1. [`INVENTARIO-AS-IS-BACKEND-DOTNET.md`](INVENTARIO-AS-IS-BACKEND-DOTNET.md): estructura real de los siete repositorios, proyectos, dependencias y CI actual.
2. [`TOPOLOGIA-AS-IS-DESPLIEGUE-IIS.md`](TOPOLOGIA-AS-IS-DESPLIEGUE-IIS.md): instalación comprobada, unidad de publicación y estado persistente.
3. [`PLAN-OPERATIVO-GIT-MIGRACION-MONOREPO-Y-NUEVO-CI.md`](PLAN-OPERATIVO-GIT-MIGRACION-MONOREPO-Y-NUEVO-CI.md): decisión TO-BE y procedimiento detallado de migración, OPSXJ, CI, cutover y rollback.
4. [`GUIA-SPEC-DRIVEN-BOOTSTRAP-MONOREPO.md`](GUIA-SPEC-DRIVEN-BOOTSTRAP-MONOREPO.md): secuencia de ejecución con Codex, OpenSpec y comandos por gate.
5. [`GUIA-AGENTE-MIGRACION-OPSXJ-MONOREPO.md`](GUIA-AGENTE-MIGRACION-OPSXJ-MONOREPO.md): adaptación del orquestador, contratos, comandos, pruebas y transición dual.
6. [`GUIA-AGENTE-CI-GITHUB-WORKFLOW-MONOREPO.md`](GUIA-AGENTE-CI-GITHUB-WORKFLOW-MONOREPO.md): construcción, validación, ejecución remota y cutover del CI monorepo.
7. [`PRECHECK-EJECUTABLE-MIGRACION.md`](PRECHECK-EJECUTABLE-MIGRACION.md): gate técnico y remoto obligatorio antes de importar o cortar.
8. [`REGISTRO-DECISIONES-BOOTSTRAP-MONOREPO.md`](REGISTRO-DECISIONES-BOOTSTRAP-MONOREPO.md): decisiones vinculantes, pendientes y estructura definitiva del bootstrap.

## Decisiones vigentes

- Alcance: siete repositorios backend.
- Exclusiones: Front, Web y el producto `DocuarchiOrchest`.
- Unidad de integración objetivo: un repositorio, un SHA, una rama y un PR.
- Unidad de build: solución completa con dos hosts compilables.
- Unidad de publicación comprobada: `DocuArchi.Api`.
- Estado persistente IIS: `C:\AppData\DocuArchiApi`, siempre fuera del paquete.
- Estrategia: migración estructural sin refactor funcional.
- Duración estimada para cutover controlado: 8 a 15 días hábiles.

## Estado de autorización

Estos documentos definen exploración y planificación. No autorizan todavía comandos de migración, congelación, cambios de visibilidad, modificación de branch protection ni despliegue IIS.
