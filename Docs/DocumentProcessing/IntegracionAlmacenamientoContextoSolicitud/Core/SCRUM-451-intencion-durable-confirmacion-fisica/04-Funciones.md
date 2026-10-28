# Funciones

Interfaces e implementaciones permanecen en los componentes indicados en 03-Cambios-Tecnicos.

| Firma/pieza | Parámetros y retorno | Validación/dependencias | Error y prueba |
|---|---|---|---|
| PrepareAsync(context,reservation,token) | Task; asigna ProcessingAdmission o null | opciones, identidad, política, configuración OCR y plan; hashes antes de abrir transacción | errores de preparación entran a compensación de reserva; disabled no consulta dependencias |
| EnlistAsync(context,connection,transaction,token) | Task; asigna IntentId | repositorio usa exactamente recursos del coordinador | rollback documental; StorageTransactionCoordinatorTests |
| Store.Enlist(scope,connection,transaction,work,token) | Task<T> | alias/proveedor/estado y transaction.Connection | no administra recursos ajenos; DB real y fallo sin excepción del proveedor |
| RegisterEnlistedAsync(admission,requestId,connection,transaction,token) | intención waiting_physical_confirmation | snapshot v2, perfil, clave canónica, identidad y admisión equivalente | conflicto conserva causa; idempotencia DB |
| ConfirmAsync(context,token) | Task | lee intención y verifica registro/raíz/XML/archivos/política; registra manifiesto y materializa con revisión | fallo posterior queda pendiente sin cambiar éxito |
| CancelAtomicAsync(identity,id,token) | bool | fila bloqueada; waiting/ready/paused a cancelled; no destruir contenido dispatched | prueba de carrera real; false bloquea compensación destructiva |
| ReconcileAsync(alias,afterId,token) | Confirmed y NextCursor | página de 1..1000; revalidación por documento | error por fila no detiene otras; cancelación de token se propaga |
| IsCurrentAsync(alias,cabinet,documentId,jobId,token) | bool | último intent, vínculo job/manifiesto, existencia y archivos actuales | no vinculado no se sirve; diferencia física invalida revisión a obsolete |
| PhysicalManifest.VerifyAsync(snapshot,root,paths,token) | manifiesto calculado | XML propio, archivos, hashes, tamaños, temporales, companions y paths seguros | StorageProcessingException controlada; filesystem real |
| ErrorResponseFactory.BuildFromException<T>(code,requestId,stage,exception) | AppResponses<T?> | catálogo público existente y proyección allowlist de causa disponible | no inventa causa desconocida; Production HTTP y logs |

La lectura de texto no concede autorización documental. Los permisos siguen correspondiendo al flujo existente. La guardia de vigencia añade una condición para documentos admitidos, no una nueva política de acceso.
