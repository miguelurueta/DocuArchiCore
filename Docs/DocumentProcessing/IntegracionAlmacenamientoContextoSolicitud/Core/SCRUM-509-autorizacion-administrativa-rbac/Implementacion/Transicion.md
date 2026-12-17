# Transición de autorización — SCRUM-509

Inventario contrastado el 2026-12-15 con código y consultas de solo lectura del entorno local. El corte elimina la suficiencia de `gd.manager.configuracion` para las nueve operaciones administrativas. Las capacidades son independientes y se emiten bajo el claim existente `perm`.

| Consumidor observado | Fuente | Condición de transición |
|---|---|---|
| Swagger de la API | `../DocuArchi.Api/Program.cs`, `Infrastructure/Swagger/StorageProcessingPermissionsOperationFilter.cs` | Publicar el permiso específico de cada acción. El arranque no incorpora XML; el filtro registrado en el módulo publica el metadato. Probar descripción y registro DI. |
| Ejemplo TypeScript documental de SCRUM-453; sin consumo productivo confirmado | `Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Contratos/cliente-storage.ts` | Mantener URLs, DTOs y errores. La sesión que llama cada método debe recibir su capacidad; quien siga `statusUrl` necesita además CONSULTAR. No se convierte OPERAR en permiso de consulta. |
| Runner HTTP/worker existente | `Tools/e2e-agent/run-scrum453-live.cjs` | Su JWT sintético contiene el permiso antiguo. Parametrizar autenticación y evidencia preservando los once recorridos. La ejecución con JWT sintético acredita regresión aislada; la emisión normal requiere login real adicional. |
| Prueba de emisión de claims | `Tools/e2e-agent/test/scrum362RbacClaims.live.e2e.test.js` | Reutilizar login/configuración/extracción de `perm`; comprobar capacidades obtenidas desde perfiles activos y revocación con nuevo login. No introducir nuevos emisores. |
| Operador RBAC HTTP existente | `Tools/e2e-agent/run-scrum505-rbac-http.cjs` | Reutilizar asignación/revocación mediante API y sus controles reservados. Catalogar estas tres capacidades no autoriza al operador a concedérselas. |
| Lecturas documentales D10/D11 | `StorageProcessingTextQueryService`, repositorio de autorización persistida | Conservar IdUsuarioDa, ACL y ámbito. Ninguna de las tres capacidades ni la visibilidad de menú da lectura documental. |
| Workers | `StorageProcessingBackfillService.RunPageAsync`, dispatcher y hosted services | Continuar con identidad del servidor. Solo StartAsync/ResumeAsync de admisión exigen OPERAR; no trasladar la guarda al recorrido del worker. |
| Frontend React disponible | `D:/imagenesda/React/DocuArchiCore.react/src` | La búsqueda literal de `document-processing/storage`, `StorageProcessing`, `gd.manager.configuracion` y `ADM_OCR_ALMACENAMIENTO_CONSULTA` no encontró consumidores en este árbol. Esto no descarta clientes externos. |

Rutas de código de repos hermanos resueltas desde la raíz del coordinador; el cliente TypeScript ilustrativo pertenece a la documentación previa enlazada, sin consumidor productivo confirmado. Antecedente funcional: [documentación SCRUM-453](../../SCRUM-453-politicas-consulta-autorizada/README.md).

| Operaciones | Capacidad requerida |
|---|---|
| A01 policy GET, A04 intents GET, A05 intención GET, A08 operación GET | `ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR` |
| A02 policy PUT | `ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR` |
| A03 pause PUT, A06 retry POST, A07 backfills POST, A09 resume POST | `ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR` |

Perfiles observados en la [prevalidación real](../Evidencias/Preflight/resultado.json): ADMINISTRADOR, ADMIN_SEGURIDAD_RBAC, E2E_RBAC_CONSULTA_A y E2E_RBAC_CONSULTA_B estaban activos, cada uno con una membresía activa. Dos perfiles históricos estaban inactivos, sin membresías activas. Estos agregados no justifican nuevas concesiones. El único permiso encontrado de este ámbito era `ADM_OCR_ALMACENAMIENTO_CONSULTA`, de visibilidad de menú; las tres capacidades nuevas aún no existían en la base inspeccionada.

Mientras no se seleccione expresamente otro plan, las concesiones permanecen parametrizadas y sin aplicar. Para cualquier perfil de la tabla: identificar las acciones que necesita, seleccionar cada capacidad de forma independiente en `Sql/perfiles/02-asignaciones-explicitas.sql`, confirmar actor/perfil activos y autorización, conservar snapshot y aplicar con parada al primer error. No conceder por nombre del perfil ni por pertenecer al menú; no tocar `adm_usuario_perfil` ni los permisos reservados ADM_RBAC.

Avance real al 2026-12-16: catálogo y tres concesiones a ADMINISTRADOR aplicados en docuarchi con actor 141 y COMMIT visible desde otra conexión; [evidencia SQL](../Evidencias/Sql/Aplicacion-Docuarchi-20261216T211914Z-concesiones/RESUMEN.md). Un nuevo login de 141 emite las tres capacidades; 136 continúa sin ellas. El host propio sigue observando STORAGE_PROCESSING_SCOPE_MISSING al superar la guarda; no se declara aceptación funcional de esas respuestas 500. E2E-A por capacidad aprobado con asignación/revocación API y restauración; [evidencia](../Evidencias/E2E/A/scrum509-e2ea-a3698b57483d4b7c/README.md). Pendiente E2E-D sobre el conjunto documental autorizado y decisión del backfill acotado. Una sesión ya emitida conserva sus claims hasta expirar: revocar relaciones cambia el siguiente login, mientras revocar ACL documental debe surtir efecto con el mismo JWT. La [reversión](../Sql/rollback/04-rollback.md) exige identificar cambios propios y detectar cambios concurrentes.
