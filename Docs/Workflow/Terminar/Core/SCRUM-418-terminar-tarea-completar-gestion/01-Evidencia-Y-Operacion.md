# SCRUM-418 — evidencia y operación

## Alcance entregado

La política produce un preview ejecutable de `Enviar a gestión`. Preview y POST usan el mismo
resolvedor; la confirmación no consulta ni sintetiza conectores y recalcula respuesta, aprobaciones
y destino. La transición cierra Workflow, crea la sucesora y actualiza Radicación `0 -> 2` en una
UoW. La auditoría usa `ManagedDestination` y `ConnectorId=null`.

La resolución corregida toma el responsable interno desde `ra_respuesta_radicado.ID_REMIT_DEST_INT`
de la respuesta única asociada a tarea y radicado. No interpreta las columnas históricamente cruzadas
de la plantilla. Radicación conserva el DTO público y adapta su escritura al contrato físico legacy:
responsable interno en `Destinatario_Externo_id_Dest_Ext` y remitente externo en
`Remit_Dest_Interno_id_Remit_Dest_Int`.

## Verificación reproducible (2026-10-14)

Los comandos .NET usaron
`-p:SatelliteRoot=D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\opsxj\scrum-418`.

| Filtro | Aprobadas | Fallidas | Omitidas |
|---|---:|---:|---:|
| `FullyQualifiedName~ManagedDestination` | 35 | 0 | 0 |
| `FullyQualifiedName~CompleteWorkflowTask` | 72 | 0 | 0 |
| `WorkflowTerminationPreparation` o `CompleteWorkflowTask` | 90 | 0 | 0 |
| política, gateway, controller, JSON y DI | 53 | 0 | 0 |
| repositorio/transacción Radicación e integración de motores | 3 | 0 | 7 |
| regresión final combinada ManagedDestination/CompleteWorkflowTask/preparación/sucesora | 127 | 0 | 0 |
| regresión corregida ManagedDestination/CompleteWorkflowTask/preparación/Radicación | 184 | 0 | 0 |

Los builds se ejecutaron en orden `MiApp.Models`, `MiApp.DTOs`, `MiApp.Repository`,
`MiApp.Services`, `DocuArchi.Api` y `TramiteDiasVencimiento.Tests`; todos terminaron con exit code
0. Hubo warnings preexistentes y `NU1900` al consultar vulnerabilidades sin acceso a NuGet, sin
errores de compilación.

Commits corregidos y verificados estáticamente: Models `875139e`, DTOs `81c049a`, Repository
`c52e8b4`, Services `882b8c2` y API `029829f`. El artefacto E2E conserva los SHAs históricos de la
corrida invalidada; deberá reemplazarlos al ejecutar la prueba nueva.

Inventario E2E:

`npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-418 --format json`

Resultado final: `specificCoverageFound=true`, mediante el escenario vivo
`scrum418ManagedDestinationCompletion.live.e2e.test.js`.

Ejecución real requerida después de la corrección:

```powershell
$env:RUN_SCRUM418_REAL_RADICADO_E2E='1'
$env:FeatureFlags__RADICACION_TERMINATION_POLICY='true'
$env:E2E_BASE_URL='http://localhost:5023'
$env:E2E_SCRUM418_RADICADO='<RADICADO_NUEVO_INTACTO>'
npm.cmd --prefix Tools/e2e-agent run e2e:scrum418
```

La corrida `2600466700071` queda **invalidada** como evidencia de aceptación. El runner modificó
directamente `estados_tarea_workflow` y fabricó una respuesta terminada en
`ra_respuesta_radicado`; además dejó timestamps Workflow cinco horas adelantados y usuario de flujo
`139` aunque `ID_FLUJO_TRABAJO=0`. La comparación autoritativa fue el radicado funcional legacy
`2600466700072`, cuya solicitud conserva `ESTADO_RESPUESTA=0`, campos de respuesta nulos,
`ID_RUTA_WF=9`, `ID_TAREA_WF=1010`, hora local y los tres IDs de flujo en cero.

El runner corregido ya no contiene DML preparatorio en su sección de radicado real. Exige que
Radicación haya creado naturalmente la asignación, selección y vínculos ruta/tarea; toma snapshot
completo de la solicitud de respuesta y comprueba igualdad exacta después del POST. También valida
hora local/duraciones y ausencia de metadatos de flujo ficticios.

La evidencia histórica se conserva en `Evidencias/e2e-real.json` con estado `invalidated` para
trazabilidad, pero no habilita publicación. Falta ejecutar el runner sobre un radicado nuevo e
intacto y sustituir ese artefacto por el resultado vigente.

## Key ring y despliegue

El preview usa Data Protection, propósito versionado y TTL de cinco minutos. La configuración falla
cerrado fuera de 30 segundos–15 minutos o con `SharedKeyRingConfirmed=false`. Para múltiples
réplicas, operaciones debe comprobar que la ruta configurada es un volumen compartido, durable,
con permisos mínimos y rotación coordinada. Perder claves invalida previews pendientes; el replay
comprometido se resuelve antes de validar el token actual.

## Limitaciones y riesgos residuales

- Nueve pruebas de integración quedaron omitidas al no configurarse Docker/fixtures dedicados.
- La nueva E2E específica SCRUM-418 está pendiente de un radicado nuevo e intacto; `2600466700071`
  no es evidencia válida.
- La evidencia live vigente aún no referencia los commits corregidos porque está invalidada.
- La confirmación del key ring es un gate operativo; el código no demuestra el montaje entre hosts.
- No se modificó frontend, `CloseRadication`, conectores Ruta/Flujo ni scripts legacy.

## Rollback

Deshabilitar la modalidad si el key ring no está garantizado y revertir el conjunto multi-repo en
orden inverso: API, Services, Repository, DTOs y Models. No separar versiones incompatibles ni
revertir estados ya confirmados; idempotencia conserva su resultado canónico.
