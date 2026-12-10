# Pruebas y evidencia SCRUM-505

116/116 correctas, cero fallos y cero omitidas. Runtime .NET 10, MySql.Data 9.5, DapperCrudEngine y host HTTP Production. MySQL 5.1.37-community del entorno actual, usando base sintética `scrum504_fixture_<nonce>` independiente de docuarchi, con marcador de propietario y eliminación verificada en finally. La creación del fixture es externa a la API; ninguna ruta/constructor provisiona tablas o datos. [Resultados y hashes de las fuentes aplicadas](evidencias/resultados-pruebas.json). Evidencia detallada: `openspec/changes/scrum-505-rbac-02-gestionar-perfiles-y-asignacione/evidencias/integracion-mysql51-real.json`.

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

Las 116 pruebas no incluyen navegador React ni un login real nuevo del usuario final. La regresión de login real/menú del agente existente se registra por separado cuando se ejecute contra el host actualizado; no se atribuye al conteo HTTP del fixture. No se ejecutan mutaciones de prueba en la base real. La confirmación perdida es un fallo controlado en el límite de unidad tras commit real, no una avería física del servidor.

Validación documental, revisión semántica de legibilidad, CI, build Release de solución completa, reconstrucción de los SHA mergeados y entrega local final mantienen evidencias propias. Ningún PASS estructural o de prompt-review sustituye aceptación de comportamiento o de despliegue productivo. No se añaden trabajos nuevos a CI por documentación.

El runner versionado exige perfil privado explícito, base original/local esperada, fixture con nonce y propietario verificado, suite completa y eliminación comprobada; no imprime la conexión. Conserva SCRUM504_FIXTURE_CONNECTION porque las pruebas reutilizan el contrato de fixture anterior. El caso focal con 201 personas prueba que el impacto no se calcula desde PageSize; se incluyen personas/permisos/vínculos inactivos.
