## 1. Descubrimiento y especificación

- [x] 1.1 Revisar SCRUM-372, la exploración CI multi-repo y los prompts 07, 08, 09 y 10.
- [x] 1.2 Confirmar que el alcance es tooling/CI/documentación y que no se modifican repositorios satélite ni código de negocio.
- [x] 1.3 Localizar la documentación técnica vigente de orquestación y definir la ruta `Docs/Architecture/orquestador/Core/SCRUM-372-ci-multirepo-reproducible/`.
- [x] 1.4 Reemplazar la especificación y tareas genéricas por requisitos CI/OPSXJ verificables.

## 2. Manifest y reconstrucción reproducible

- [x] 2.1 Implementar helper de manifest: generar, validar schema/catálogo/SHAs/remotos y materializar repositorios requeridos en HEAD detached.
- [x] 2.2 Integrar la creación del manifest en la publicación inicial sin permitir que `-Resume` lo regenere o modifique estado versionado.
- [x] 2.3 Usar el manifest en `workspace-reconstruct.ps1` y mantener la ruta heredada sólo para cambios sin manifest.
- [x] 2.4 Añadir `global.json` con el SDK exacto y configurar CI para respetarlo.
- [x] 2.5 Cubrir manifest válido, SHA/remoto/nombre inválido, duplicados, omisión de un repo y checkout exacto.

## 3. Clasificador y workflows

- [x] 3.1 Extender `ci-pr-validation.ps1` con clasificación allowlist por archivos del rango entrante y fallback seguro.
- [x] 3.2 Actualizar el detector PR/push para usar `before..after`, publicar modo/razón y declarar concurrencia por PR/ref.
- [x] 3.3 Ajustar workflow reusable: manifest para full reconstruction, checkout pinneado, `docs_only` visible y `fast_check` para tooling.
- [x] 3.4 Ejecutar la suite OPSXJ para cambios de tooling y añadir pruebas de clasificación PR/push/documentación/código.

## 4. Resume, checks y archive

- [x] 4.1 Eliminar toda mutación de archivos versionados y Git del camino `publish -Resume`; devolver únicamente reconciliación JSON remota.
- [x] 4.2 Detectar archive remoto/preparado antes de gates activos y reutilizar su ruta/PR/worktree idempotentemente.
- [x] 4.3 Persistir `operationalSnapshot` y `flow-metrics.json` al archivar, sin commit posterior al merge.
- [x] 4.4 Aplicar política explícita para `skipped`, pending, missing y failed en checks requeridos.
- [x] 4.5 Añadir pruebas de no mutación Resume, archive preparado y política de checks.

## 5. Documentación, revisión y validación

- [x] 5.1 Documentar contrato JSON, funciones, flujos Mermaid, CLI/JSON, observabilidad, compatibilidad y riesgos en la carpeta SCRUM-372.
- [x] 5.2 Ejecutar OpenSpec strict validation, las suites focales y build proporcional; justificar las no aplicables.
- [x] 5.3 Registrar resultados y riesgos residuales en documentación; preparar revisión arquitectónica antes de publish. <!-- opsxj:post-publish -->
- [x] 5.4 Publicar únicamente mediante un comando explícito autorizado y entregar la evidencia final. <!-- opsxj:post-publish -->
