# SCRUM-496 — Traspaso del selector a BE-01 / SCRUM-491

Estado de implementación en curso, con entrega local gestionada de desarrollo verificada. Este documento no declara publicación, merge ni aceptación E2E completa.

Snapshots locales revisados y entregados: MiApp.Models `e672ffaae398b14bf62a8b4c94b896799cfba1d4`, MiApp.Repository `e9561143d4c617eff5e4583f4f051dfbc9a89db2`, MiApp.Services `9a582e08656741ae9210ae9ad8ca81f573fb4973` y DocuArchi.Api `6b9e8717b8f992400f0f0b282eaa0747b404c5a3`. Procedencia y archivos en `implementation-snapshots.json` del cambio OpenSpec; el checkpoint development verifica esos commits sobre los checkouts primarios.

SCRUM-491 debe reutilizar `ISystemPlantillaRadicadoR` y `DireccionPlantillaRadicacion` de SCRUM-496; no crear un segundo selector ni regresar a una consulta global por marca/mayor ID. El flujo entrante aporta `DireccionPlantillaRadicacion.Entrante` desde backend. La dirección no se incorpora al request HTTP y no equivale a interna/externa, modalidad ni módulo.

```csharp
Task<AppResponses<SystemPlantillaRadicado>> ConsultarPlantillaPredeterminadaPorDireccionAsync(
    string defaultDbAlias, DireccionPlantillaRadicacion direccion,
    DatabaseOperationDiagnostics? diagnostico = null);

Task<AppResponses<SystemPlantillaRadicado>> RevalidarPlantillaPredeterminadaPorDireccionAsync(
    string defaultDbAlias, DireccionPlantillaRadicacion direccion, int idPlantillaEsperada,
    IDbConnection conexion, IDbTransaction transaccion,
    DatabaseOperationDiagnostics? diagnostico = null);
```

La selección consulta hasta dos activas de la dirección sin filtrar primero la marca. Exige una sola activa, marcada como predeterminada y con identidad/tabla válidas. Rechaza dirección desconocida, cero/varias activas, marca incoherente y metadata inválida. No repara datos ni sustituye identidades históricas. La consulta existente por ID explícito conserva su contrato y puede recuperar inactivas, sin concederles permiso de transición.

La revalidación exige conexión abierta y transacción correspondiente del llamador; utiliza esa conexión con bloqueo y no confirma, revierte, cierra ni reemplaza recursos. El alta conserva el primer bloqueo de secuencia Q01 y revalida antes del consumo/escritura. El fixture MySQL 5.1/InnoDB con RepeatableRead mostró LOCK WAIT de una activación competidora. No se certifican otros proveedores/índices por inferencia ni exclusividad administrativa permanente. Las firmas actuales no reciben CancellationToken: no prometer cancelación que no existe.

La implementación requiere el `IDapperCrudEngine` existente en DI. Se registra `ISystemPlantillaRadicadoR` con `SystemPlantillaRadicadoR`; no registrar otro motor/selector por consumidor. La API incorpora correlación mediante su módulo `AddRadicacionCore`, conservando el contexto existente de requestId.

Preservar `DatabaseOperationDiagnostics` como contexto interno, incluida causa disponible de resultados fallidos sin excepción y fallos secundarios de rollback/limpieza. Nunca adjuntarlo al DTO ni registrar sus excepciones. La proyección pública controlada de `ErroresSeleccionPlantilla` conserva códigos y mensajes funcionales por consumidor y publica Stage/Operation/TechnicalCode/TechnicalDetail separados. Los fallos desconocidos se identifican como causa no disponible; no usar un mensaje arbitrario de proveedor como detalle.

Aplicar expresamente [AGENTS del coordinador](../../../../../AGENTS.md), [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md) y [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) en DocuArchi.Api, MiApp.Repository, MiApp.Services y MiApp.Models. Estas reglas no se heredan automáticamente a repos hermanos. Se exige nombre descriptivo en español, XML útil, excepciones de nombre por miembro y revisión semántica con hash vigente; no renombrar código histórico fuera del cambio.

Antes de aprobar errores API se deben inspeccionar contrato, consumidores y puntos de pérdida de causa; ejecutar pruebas HTTP serializadas, compatibilidad, causa conocida/desconocida/fallo sin excepción, sanitización previa a límites, correlación y Production. Mantener primaria y secundarias distinguibles. Registrar ocho requisitos con evidencia real y commits revisados en `architecture-review.json.apiErrorReview`; no atribuir cumplimiento a compilación o prompt-review.

Evidencias actuales: [MySQL local](Evidencias/selector-mysql-local.json), [alta con dobles](Evidencias/alta-transacciones-unitarias.json), [HTTP Production con dependencias controladas](Evidencias/http-production.json) y [revisión semántica](Evidencias/legibilidad-semantica.json). Las pruebas con dobles no sustituyen E2E con login y persistencia reales. SCRUM-491 debe contrastar las firmas contra los commits efectivamente entregados y conservar su documentación/evidencia en su propia carpeta.
