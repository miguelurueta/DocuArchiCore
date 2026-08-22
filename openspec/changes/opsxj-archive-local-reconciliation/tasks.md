## 1. Reconciliación local del archive

- [x] 1.1 Implementar una operación idempotente que resuelva y limpie solo el worktree y metadato administrados por el archive confirmado, previa validación de limpieza y pertenencia.
- [x] 1.2 Normalizar el checkout raíz hacia la rama base remota mediante una transición fast-forward segura, sin merges, resets ni sobrescritura de cambios locales.
- [x] 1.3 Integrar la reconciliación y su resultado detallado en todos los caminos de éxito remoto, incluido `-Resume` cuando el archive ya existía.

## 2. Salvaguardas y observabilidad

- [x] 2.1 Informar acciones completadas y causas de reconciliación pendiente sin convertir un archive remoto confirmado en fallo.
- [x] 2.2 Documentar el comportamiento, la recuperación segura y el alcance limitado a recursos administrados del archive actual.

## 3. Verificación

- [x] 3.1 Extender las pruebas de archive para la limpieza exitosa, la reanudación remota y la exclusión de worktrees ajenos.
- [x] 3.2 Cubrir worktree sucio, checkout raíz sucio y rama base divergente como estados pendientes no destructivos.
- [x] 3.3 Ejecutar pruebas de OPSXJ y validación estricta de OpenSpec.
