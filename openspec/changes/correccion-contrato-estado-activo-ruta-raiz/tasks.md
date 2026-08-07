## 1. Preparación y contrato

- [x] 1.1 Confirmar que la ruta efectiva se conserva desde la tarea activa y que la ruta configurada no se usa como fallback.
- [x] 1.2 Actualizar el DTO de respuesta con `IdRutaWorkflow` nullable en la raíz y documentar el campo anidado legado como deprecado.

## 2. Implementación backend

- [x] 2.1 Mapear la ruta efectiva existente a `RadicacionPendienteEstadoActivoDto.IdRutaWorkflow` sin modificar la consulta Workflow ni el controller.
- [x] 2.2 Mantener `IdRutaWorkflowConfigurada` como metadato documental independiente y verificar que el DTO/servicio compilen en el workspace.

## 3. Pruebas de contrato y regresión

- [x] 3.1 Actualizar pruebas unitarias del servicio para la ruta raíz, la igualdad del alias legado y los casos de ruta/alias/tarea no disponibles.
- [x] 3.2 Actualizar la prueba de serialización para validar la forma JSON raíz, configurada y compatibilidad aditiva.
- [x] 3.3 Actualizar la E2E live para consumir la ruta raíz y conservar una aserción de compatibilidad del alias legado.

## 4. Documentación técnica existente

- [x] 4.1 Actualizar el contrato API existente de SCRUM-365 con la ruta efectiva raíz, la semántica configurada y la deprecación temporal.
- [x] 4.2 Actualizar resumen, cambios técnicos, pruebas y especificación OpenSpec del cambio nuevo con migración, riesgos y rollback.

## 5. Validación

- [x] 5.1 Ejecutar las pruebas focales de contrato/servicio y la validación estricta OpenSpec/contexto multi-repo.
- [x] 5.2 Ejecutar la compilación integral y validación Swagger/API proporcional; documentar cualquier bloqueo ajeno.
