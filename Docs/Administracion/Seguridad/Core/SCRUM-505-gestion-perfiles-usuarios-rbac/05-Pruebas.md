# Pruebas y evidencia SCRUM-505

206/206 correctas, cero fallos y cero omitidas en la última ejecución registrada. El [índice canónico](07-Pruebas.md) y el cierre R13/OpenAPI identifican el resultado vigente; los conteos intermedios son antecedentes. Se conservan las ejecuciones anteriores como antecedentes. Runtime .NET 10, MySql.Data 9.5, DapperCrudEngine y host HTTP Production. MySQL 5.1.37-community del entorno actual, usando base sintética `scrum504_fixture_<nonce>` independiente de docuarchi, con marcador de propietario y eliminación verificada en finally. La creación del fixture es externa a la API; ninguna ruta/constructor provisiona tablas o datos. [Resultados y hashes de las fuentes aplicadas](evidencias/resultados-pruebas.json). Evidencia detallada: `openspec/changes/archive/2026-12-11-scrum-505-rbac-02-gestionar-perfiles-y-asignacione/evidencias/integracion-mysql51-real.json`.

## Cobertura observada

- Regresión de las 74 pruebas de SCRUM-504: consultas, filtros, autoridad actual, correlación/sanitización Production, engine fallido sin excepción, rollback secundario y commit incierto.
- Seis fronteras HTTP nuevas: capacidad específica, respuestas serializadas, binding cerrado, campos inyectados, claves inválidas, envelope y causa preservada sin publicar secretos.
- R06 exacto: activo/inactivo/ausente, perfil fuera de primera página, total parametrizado y rechazo de filtros de auditoría. R02 exige también capacidad de operación antes de consultar recurso y comparte snapshot de detalle/impacto.
- Cálculo efectivo con otra vía, canonicalización independiente de orden y sustitución de vínculos con igual conteo; huella obsoleta provoca 409 sin evento propio confirmado.
- Recorrido real de seis comandos: crear vacío/inactivo, editar, activar, asignar, revocar/reactivar y desactivar conservando relaciones e historia. Observación de filas y eventos; autoría intacta en no-op/revocación y revocación limpiada al reactivar.
- Cada comando con dos peticiones concurrentes de la misma intención produce una sola aplicación/evento y replay autorizado. Se conserva resultado histórico después de otro cambio; payload divergente 409 y autoridad retirada 403 también en replay.
- Fallo real de FK al insertar evento mediante adaptador de prueba: rollback del perfil recién creado, causa MySQL 1452 observable de forma segura por HTTP y cero evento confirmado.
- POST confirmado seguido de GET fallido conserva fila/evento y permite replay. Confirmación perdida después de commit real, inyectada en el límite de unidad: primer HTTP 503 incierto, segundo 201 reproducido con la misma clave/cuerpo y un solo evento real.

## Comandos ejecutados

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .tmp/scrum505-compilar-probar.ps1
powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum505-rbac-mysql.ps1 -PrivateConfigPath <perfil-privado> -NoBuild
```

El primero compila/prueba el proyecto API y sus referencias con OutDir dedicado; sin fixture los casos externos se omiten y ese resultado no se presenta como integración completa. El segundo proporciona el fixture explícito y ejecuta la suite completa sin omisiones. Logs y TRX permanecen locales; el reporte versionado conserva estado/casos/hashes sin credenciales o tokens.

## E2E y límites

Se reutilizaron host Production, fixture, políticas, autenticación JWT validada criptográficamente y unidades reales de SCRUM-504, no otro backend de pruebas. Se ejecutó `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope rbac --format json`; el inventario del agente y el plan seco no son pruebas vivas.

Las 116 pruebas no incluyen navegador React ni un login real nuevo del usuario final. La regresión de login real/menú del agente existente pasó por separado: 71 pasos y cuatro comprobaciones adicionales con tres identidades. El recorrido TCP por las 16 APIs usa JWT de login real y conserva evidencia propia; no se suma al conteo de 116 pruebas. No se ejecutan mutaciones de prueba en la base real. La confirmación perdida es un fallo controlado en el límite de unidad tras commit real, no una avería física del servidor.

Validación documental, revisión semántica de legibilidad, CI, build Release de solución completa, reconstrucción de los SHA mergeados y entrega local final mantienen evidencias propias. Ningún PASS estructural o de prompt-review sustituye aceptación de comportamiento o de despliegue productivo. No se añaden trabajos nuevos a CI por documentación.

El runner versionado exige perfil privado explícito, base original/local esperada, fixture con nonce y propietario verificado, suite completa y eliminación comprobada; no imprime la conexión. Conserva SCRUM504_FIXTURE_CONNECTION porque las pruebas reutilizan el contrato de fixture anterior. El caso focal con 201 personas prueba que el impacto no se calcula desde PageSize; se incluyen personas/permisos/vínculos inactivos.

## Verificación local del 10 de diciembre de 2026

La solución completa compila en Debug (entrega de desarrollo verificada) y Release con cero errores, con referencias ausentes tratadas como error MSB9008 en Release. Release conserva 573 advertencias del conjunto. La reconstrucción oficial concluyó con build PASS, API/Swagger PASS y estado global WARN por avisos de higiene/guard/doctor; no se presenta como una reconstrucción final de SHA mergeados.

La matriz con login real pasó: 71 pasos, tres identidades y cuatro comprobaciones adicionales de R06/R02. El primer intento estuvo bloqueado por vigencia del usuario 136; el usuario corrigió la fecha y el nuevo login funcionó. La corrección no fue ejecutada por el runner. [Regresión](evidencias/regresion-login-real.json).

La nueva [matriz por API](07-Matriz-E2E-Por-Api.md) acredita 16/16 APIs mediante 64 solicitudes TCP, seis comandos con login real, lectura posterior, replay, denegaciones y observación SQL independiente de eventos/estado. Sin mocks ni escrituras RBAC en la base real. Host detenido y fixture eliminado. Las 116 pruebas backend también pasaron en la misma ejecución, sin fallos ni omisiones.

## Precision del error al crear perfil

Nueva ejecucion: 120/120 pruebas y 16/16 APIs TCP correctas, sin omisiones y con fixture eliminado. Tres casos HTTP Production distinguen codigo existente de conflicto de metadatos/idempotencia; un caso MySQL real acredita duplicado exacto/equivalente por collation, sin nuevo perfil ni evento. [Contrato y detalle](09-Precision-Error-Crear-Perfil.md). La respuesta visible del host primario debe repetirse despues de actualizar la entrega local; no se atribuye a un proceso que sigue cargando la version anterior.

## Precision de conflictos de estado e impacto

130/130 pruebas correctas y 16/16 APIs HTTP TCP. Nueve nuevos casos HTTP Production validan causa de estado/huella, fallback desconocido/no canonico, privacidad y commit incierto; un caso de integracion prueba separadamente ambas causas en activar, desactivar, asignar y revocar, con datos MySQL reales aislados y sin cambios/eventos de comandos rechazados. El fixture se elimino. [Contrato y limites](10-Precision-Conflictos-Revision.md). La repeticion visible sobre docuarchi requiere actualizar primero el host primario.

## Precision de validaciones de clave y motivo (7.11)

Ultima ejecucion: 198/198, cero fallos/omitidas y 16/16 APIs HTTP TCP (64 solicitudes), fixture eliminado. Se agregaron 68 casos HTTP Production: diez entradas invalidas por cada uno de los seis comandos y ocho variantes de contexto desconocido/incorrecto, dependencia y confirmacion incierta. Se acreditan respuesta serializada, causa controlada, accion correctiva, ausencia de llamadas al repositorio y privacidad/correlacion en logs. El recorrido visible sobre docuarchi se registra despues de actualizar el host, no se infiere del fixture. [Detalle](11-Precision-Validaciones-Comandos.md).

[Cierre del diagnostico de edicion y contrato OpenAPI](12-Cierre-Diagnostico-Edicion-Y-OpenApi.md): 206 pruebas y 16 APIs TCP; mensajes precisos de R13 y declaraciones de error en seis acciones, con compatibilidad y limites documentados.

[Integración candidata de Core con los cinco backends fusionados](13-Integracion-Candidata-Core.md): manifiesto de siete SHA, reconstrucción Release PASS, 206 pruebas, 16 APIs TCP y Swagger Production. Fotografía previa al merge; el cierre posterior se acredita en el informe 14.

[Entrega local final del conjunto mergeado](14-Entrega-Local-Final.md): siete checkouts en main, receipt verified, Debug/Release, Swagger Production y configuración preservada.
