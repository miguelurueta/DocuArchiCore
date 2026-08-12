## 1. Discovery and design

- [x] 1.1 Confirmar el alcance de SCRUM-371 y los problemas de evidencia,
  reintento y métricas.
- [x] 1.2 Confirmar `DocuArchiCore` como único repo con implementación y los
  satélites como `traceability_only`.
- [x] 1.3 Definir estrategia `single_repo` y validación final
  `full_reconstruct`.

## 2. Implementation

- [x] 2.1 Escribir evidencia versionada y conservar la caché compatible.
- [x] 2.2 Priorizar evidencia versionada en gates y status, incluida evidencia
  ya archivada.
- [x] 2.3 Persistir el contrato de estado de archive y validar la ruta segura
  del worktree.
- [x] 2.4 Reanudar archives preparados sin compuertas de artefactos activos ni
  PR/worktree duplicados.
- [x] 2.5 Bloquear `-AutoMerge` hasta que los checks requeridos sean exitosos y
  confirmar remoto antes de Jira.
- [x] 2.6 Crear métricas archivadas y exponerlas en status JSON.
- [x] 2.7 Aislar concurrencia CI por repositorio/PR y publicar resumen de CI.

## 3. Documentation and verification

- [x] 3.1 Documentar el contrato CLI/JSON, observabilidad y riesgos.
- [x] 3.2 Ejecutar pruebas focales de evidence, archive, status y workflow.
- [ ] 3.3 Ejecutar validación OpenSpec y revisión arquitectónica de tooling.
- [ ] 3.4 Registrar evidencia de revisión y preparar publicación.
