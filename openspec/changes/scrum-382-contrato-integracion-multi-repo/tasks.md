## 1. Contrato OpenSpec

- [x] 1.1 Confirmar que SCRUM-382 corresponde al Prompt 10 y limitar el alcance a `DocuArchiCore`, tooling, fixtures y documentación.
- [x] 1.2 Reemplazar los artefactos genéricos de API por propuesta, diseño y especificación de contratos multi-repo.
- [x] 1.3 Registrar comandos y resultados de validación al cierre.

## 2. Fixtures y helpers

- [x] 2.1 Crear schemas y muestras versionadas, válidas e inválidas, sin secretos ni datos volátiles.
- [x] 2.2 Crear helper de normalización, digest, `validationUnitId` y validación contractual.
- [x] 2.3 Crear helper Git bare temporal que pruebe SHAs accesibles/inaccesibles sin red.
- [x] 2.4 Documentar contratos y consumidores de los Prompts 11 a 16.

## 3. Pruebas

- [x] 3.1 Cubrir topología de siete repositorios, manifiestos inválidos y dependencia transitoria.
- [x] 3.2 Cubrir estados 1.0/1.1, planes, atestaciones y clasificación post-snapshot.
- [x] 3.3 Demostrar identidad estable para JSON semánticamente equivalente.
- [x] 3.4 Ejecutar las suites existentes de manifiesto, reconstrucción, CI y estado.

## 4. Revisión y publicación

- [x] 4.1 Validar el cambio OpenSpec y revisar el diff.
- [ ] 4.2 Confirmar la publicación de la implementación en el PR existente #517. <!-- opsxj:post-publish -->
- [ ] 4.3 Fusionar mediante visibilidad pública temporal y restaurar todos los repositorios afectados a privado. <!-- opsxj:post-publish -->
