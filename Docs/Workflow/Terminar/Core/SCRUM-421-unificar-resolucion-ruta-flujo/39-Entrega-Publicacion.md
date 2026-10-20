# Entrega SCRUM-421

## Resultado y composición

GET preview, preparación manual y adaptador del motor comparten `ResolveSelectionAsync`. La fuente Ruta/Flujo, identidad, filtros, normalización y orden se resuelven en una sola política. El POST conserva la revalidación del estado y del conector antes del motor existente.

| Repositorio | Entrega | PR |
|---|---|---|
| MiApp.Models | Contratos y metadatos de selección canónica; lectura nullable para distinguir configuración ausente | [#131](https://github.com/miguelurueta/MiApp.Models/pull/131) |
| MiApp.Repository | Lectura seleccionada compartida, consistencia de flujo, filtros de grupo y pertenencia | [#206](https://github.com/miguelurueta/MiApp.Repository/pull/206) |
| MiApp.Services | Política canónica, consumidores GET/POST y errores tipados | [#317](https://github.com/miguelurueta/MiApp.Services/pull/317) |
| DocuArchiCore | Pruebas, documentación, evidencia E2E, revisión y manifiesto final | [#705](https://github.com/miguelurueta/DocuArchiCore/pull/705) |

API y DTOs conservan trazabilidad sin PR vacío. Abstractions y Web no requieren cambios. Los SHA y estados observados se mantienen en `sync.md`, `orchestration-state.json` y `build-manifest.json` del cambio. La publicación no equivale a archivo ni autoriza desplegar una combinación intermedia.

## Verificación

- Línea base: 150 pruebas aprobadas, sin fallidas ni omitidas; detalle en `02-Continuacion-Linea-Base.md`.
- Regresión: 433 aprobadas, 0 fallidas, 8 omitidas por infraestructura; familias focales finales: 113 aprobadas. Comandos, filtros y comparación en `07-Pruebas.md`.
- Paridad E2E: 78/83 casos reales aprobados y limpieza verificada. Los cinco límites de esquema/outbox aceptados por el usuario no se contabilizan como E2E aprobado. Matriz en `38-Matriz-Resultados-Por-Caso.md` y decisión en `evidencias/acceptance-decision.json`.
- Corrección de CI: build Release local de Models, Repository y Services aprobado; YAML válido. Los satélites validan su proyecto y dependencias; Core conserva la reconstrucción completa. Las pruebas manuales de solución siguen disponibles.
- CI de Models: run `39433780159`, aprobado y PR integrado. CI de Repository: run `39434790686`, aprobado y PR integrado. Services: run `39435440232`, pendiente al emitir esta entrega; su resultado definitivo y el de Core deben consultarse en los PR y en el estado reconciliado.

## Límites y dependencias residuales

No se modifican transacción, concurrencia bajo bloqueo, idempotencia, auditoría, outbox ni notificaciones. Se preservan los Prompts 12/15 y el tokenVersion numérico. No se mantienen políticas funcionales distintas entre preview y preparación.

La detección de reemplazos de destino/grupo depende del procedimiento administrativo acordado: eliminar el conector anterior y crear otro ID. Escrituras SQL directas que reutilicen el ID quedan fuera de esa garantía. Persisten las ocho omisiones y los cinco límites documentados; no se presentan como pruebas aprobadas.

La integración final y el archivo requieren checks remotos aprobados y dependencias integradas. Las ventanas públicas están autorizadas para superar el límite de Actions; cada repositorio debe volver a PRIVATE al terminar su ventana. Historial operativo y diagnóstico: `10-Estado-Publicacion.md`.
