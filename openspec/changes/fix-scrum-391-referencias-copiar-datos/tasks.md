## 1. Recuperar una base verificable

- [x] 1.1 Obtener y verificar los SHAs remotos de DTOs, Models, Repository, Services y coordinador en worktrees aislados; fallar si no coinciden con el nuevo manifest.
- [x] 1.2 Crear el manifest de integración del fix con los SHAs realmente materializados y comprobar restore/build bloqueado antes de modificar código.

## 2. Implementar el recorrido de referencias

- [x] 2.1 Agregar el tipo de referencia opcional y la propiedad `Referencia` a `ConsultaPreviaRadicadoCampoCopiableDto` en MiApp.DTOs.
- [x] 2.2 Agregar el modelo interno de referencia y la propiedad correspondiente al campo copiable en MiApp.Models.
- [x] 2.3 Agregar a la interfaz y repositorio las lecturas parametrizadas de IDs especiales y existencia de tercero externo, con alias, plantilla, tipo, radicado y cancelación.
- [x] 2.4 Enriquecer en MiApp.Services los campos visibles ya mapeados según la lista blanca, validando tercero externo y usuario interno activo sin alterar `valor`.
- [x] 2.5 Copiar la referencia validada al DTO de respuesta y asegurar que JSON la omite cuando es nula.

## 3. Pruebas focales y contrato

- [x] 3.1 Agregar pruebas unitarias de ambos casos positivos: remitente externo y destinatario interno con ID y `NombreCampoIdDestino` correctos.
- [x] 3.2 Agregar pruebas negativas para ID cero, tercero inexistente, usuario ausente/inactivo, campo no compatible y campo ordinario sin referencia.
- [x] 3.3 Agregar prueba de repositorio para proyección parametrizada y propagación de cancelación en las lecturas nuevas.
- [x] 3.4 Ejecutar E2E live focal contra el endpoint y afirmar `campos[].referencia.id` para ambos campos, sin exponer IDs en campos no autorizados.

## 4. Integrar y cerrar evidencia

- [x] 4.1 Publicar PRs en orden DTOs → Models → Repository → Services → DocuArchiCore y reconstruir con el manifest del fix.
- [x] 4.2 Actualizar documentación SCRUM-391 solo con evidencia real del fix y registrar la limitación legacy de `CancellationToken` si permanece.
- [x] 4.3 Ejecutar validación OpenSpec estricta, build integrado, pruebas focales y E2E; adjuntar resultados y SHAs al cierre.
