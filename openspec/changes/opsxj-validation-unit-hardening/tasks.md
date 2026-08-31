## 1. Contrato de unidad inmutable

- [ ] 1.1 Definir el esquema v2 de `validation-unit.json`, su serialización canónica y el generador que enlaza issue, change, manifest, digest, SHAs, perfiles y selectores permitidos.
- [ ] 1.2 Implementar el validador fail-closed de unidad/manifiesto y fixtures para identidad inválida, digest alterado, selector duplicado, path traversal, remote no autorizado y múltiples unidades.
- [ ] 1.3 Sustituir el detector de CI para resolver solo la unidad explícita del rango y admitir el camino docs-only sin manifiesto; eliminar por completo el fallback a `changes/archive`.
- [ ] 1.4 Añadir pruebas de regresión para F-01: varios manifests activos, manifest archivado más reciente, PR sin unidad y archive explícito; verificar que ninguno hace restore con un snapshot ajeno.

## 2. Ejecución de perfiles y evidencia CI

- [ ] 2.1 Añadir bootstrap Node reproducible (`npm ci` con `Tools/e2e-agent/package-lock.json`) y caché ligada a ese lockfile; probar la ejecución en workspace sin `node_modules`.
- [ ] 2.2 Implementar la matriz declarativa de perfiles y selectores focales, con runners predefinidos que no acepten comandos arbitrarios desde el manifiesto.
- [ ] 2.3 Implementar el recolector `profile-results.json` que ejecuta todos los perfiles seleccionados, captura duración, intento, código y siguiente acción aun cuando otro perfil falle.
- [ ] 2.4 Separar workflow focal de PR y workflow nocturno global; migrar las suites OCR/globales al segundo y verificar que el selector SCRUM-391 no las invoca.
- [ ] 2.5 Publicar el check durable de unidad en el head del PR e integrar su identidad y resultados al `Merge policy gate`; cubrir éxito, dos fallos heterogéneos y resultado bootstrap Node.

## 3. Reconciliación, archive y métricas

- [ ] 3.1 Extender el estado con eventos de ciclo de vida monotónicos, compatibilidad de lectura v1 y proyecciones consistentes de `orchestration-state.json` y `sync.md`.
- [ ] 3.2 Implementar `opsxj:orchestrate:reconcile` read-only y `--write`, con snapshot remoto, fingerprint semántico, log de auditoría sin secretos y pruebas de idempotencia.
- [ ] 3.3 Hacer que archive reconcilie y verifique la evidencia del PR final/merge-base mediante el check durable; eliminar la dependencia obligatoria de `runId` y de artifacts de Actions para archive.
- [ ] 3.4 Reemplazar las métricas de placeholder por un reductor de eventos y hechos remotos; exigir `operationalSnapshot.json` y `flow-metrics.json` válidos en el commit de archive.
- [ ] 3.5 Ajustar `orchestrate:status` para devolver `N/A` en reglas exclusivas de publicación activa y no elevar a `WARN` un archive íntegro.
- [ ] 3.6 Añadir fixtures para F-06/F-07/F-08/F-09: PR final fusionado con `runId` vacío, artefacto expirado, merge remoto manual, reconciliación sin cambios, métricas incompletas y regla histórica no aplicable.

## 4. Gobernanza de capacidad y excepciones

- [ ] 4.1 Definir y validar `waiver.json` con PR, head SHA, checks/códigos permitidos, motivo, pruebas sustitutas, aprobador, fuente de aprobación y expiración.
- [ ] 4.2 Implementar el verificador del waiver en el `Merge policy gate`, incluyendo lista no-waivable, autorización de equipo/Code Owners, salida `WAIVED` y trazabilidad hacia archive.
- [ ] 4.3 Configurar selección de capacidad privada (hosted con cuota aprobada o runner efímero aprobado), permisos mínimos de lectura cross-repo y errores `OPSXJ_CI_CAPACITY_*` accionables.
- [ ] 4.4 Retirar `-TemporaryPublicRepos`, mutaciones `gh repo edit --visibility`, restauración de visibilidad y documentación/pruebas asociadas; bloquear invocaciones heredadas con mensaje de migración.
- [ ] 4.5 Probar waiver válido, expirado, SHA ajeno y categoría no-waivable, además de falta de capacidad privada; confirmar que ningún caso modifica visibilidad de repositorios.

## 5. Higiene Git y fases de operación

- [ ] 5.1 Retirar únicamente el gitlink indexado `.tmp/DocuArchiCore.Front`, añadir la regla de ignore anclada y comprobar que no se elimina contenido local no rastreado.
- [ ] 5.2 Añadir preflight de gitlinks no declarados y pruebas para submódulo válido, gitlink residual y ruta temporal no rastreada.
- [ ] 5.3 Implementar contratos y comandos `discover`, `propose`, `apply`, `publish`, `reconcile` y `archive`, con digest de entrada/salida, transiciones permitidas y reintento idempotente.
- [ ] 5.4 Convertir `orchestrate:new` en wrapper compatible de `discover → propose`, sin mutación remota; actualizar ayuda, README y pruebas de migración.

## 6. Migración, verificación y deuda separada

- [ ] 6.1 Crear reparación documental de SCRUM-391 a partir de hechos GitHub verificables de PR #554: evidencia de unidad, estado reconciliado y métricas con `not_available` solo donde la historia no permita medir.
- [ ] 6.2 Ejecutar la matriz de pruebas OPSXJ/CI, validación OpenSpec estricta y un ensayo completo con workspace limpio que cubra discover, focal CI, reconcile, archive y reintento.
- [ ] 6.3 Crear y enlazar trabajo de producto separado para el fixture E2E JWT sin `defaulalias` y para la evolución compatible de `CancellationToken` en la API legacy; no usarlo como bypass del hardening de flujo.
