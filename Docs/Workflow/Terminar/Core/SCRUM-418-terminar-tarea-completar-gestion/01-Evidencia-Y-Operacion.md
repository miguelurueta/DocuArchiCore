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

Commits ejecutados por la reverificación E2E final: Core `bb519266`, Models `a508d9d`, DTOs `81c049a`, Repository
`2bbc6c1`, Services `2a348d3` y API `029829f`.

Inventario E2E:

`npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-418 --format json`

Resultado final: `specificCoverageFound=true`, mediante el escenario vivo
`scrum418ManagedDestinationCompletion.live.e2e.test.js`.

Ejecución real reproducida después de la corrección:

```powershell
$env:RUN_SCRUM418_REAL_RADICADO_E2E='1'
$env:FeatureFlags__RADICACION_TERMINATION_POLICY='true'
$env:E2E_BASE_URL='http://127.0.0.1:5024'
$env:E2E_SCRUM418_RADICADO='2600466700073'
npm.cmd --prefix Tools/e2e-agent run e2e:scrum418
```

La corrida `2600466700071` queda **invalidada** como evidencia de aceptación. El runner modificó
directamente `estados_tarea_workflow` y fabricó una respuesta terminada en
`ra_respuesta_radicado`; además dejó timestamps Workflow cinco horas adelantados y usuario de flujo
`139` aunque `ID_FLUJO_TRABAJO=0`. La comparación autoritativa fue el radicado funcional legacy
`2600466700072`, cuya solicitud conserva `ESTADO_RESPUESTA=0`, campos de respuesta nulos,
`ID_RUTA_WF=9`, `ID_TAREA_WF=1010`, hora local y los tres IDs de flujo en cero.

El runner corregido no contiene DML preparatorio. La corrida intacta `2600466700073` aprobó preview,
terminación y replay: cerró `2641`, creó `2642` para Workflow `139`/Carolina Cruz, actividad `116`,
grupo `63` y ruta `9`; cambió Radicación `0 -> 2`, dejó una sola asignación operacional, auditoría
`160` e idempotencia `COMPLETED`. Como el registro había sido creado antes de la corrección, la misma
transacción completó exclusivamente `ID_RUTA_WF=9`, `ID_TAREA_WF=1011` y la selección técnica desde
la fecha de inicio. Todos los campos funcionales de la respuesta `729` permanecieron sin cambio.

La evidencia vigente está en `Evidencias/e2e-real.json` con estado `passed`, los SHAs exactos y el
resultado retenido. La ejecución final desde los commits registrados confirmó 4 pruebas
aprobadas, 0 fallidas y 1 omitida (bandeja HTTP de destino sin credencial).

La auditoría posterior detectó que la respuesta `729` había quedado nuevamente sin vínculo técnico.
Se aplicó una corrección condicionada que afectó exactamente una fila sólo después de comprobar
radicado, responsable, estado final, tarea, estados Workflow, auditoría e idempotencia. El resultado
final es `ID_RUTA_WF=9`/`ID_TAREA_WF=1011`, sin modificar campos funcionales. La matriz posterior
aprobó 15/15 invariantes y el runner real reutilizado aprobó 4, falló 0 y omitió 1.

Como verificación final adicional se consumió el radicado de prueba `2600466700075` mediante el
mismo runner, contra Kestrel real en `http://localhost:5022` y MySQL real. Aprobó 4 pruebas, falló 0
y omitió 1. Cerró el origen `2643`, creó la sucesora `2644` para Carolina Cruz (Workflow `139`,
grupo `63`, actividad `116`, ruta `9`), dejó una sola asignación operativa y confirmó replay sin
duplicados. La respuesta `730` terminó enlazada a ruta `9`/tarea `1012` con sus campos funcionales
intactos. Una consulta SQL independiente verificó unicidad de Radicación, respuesta, estado activo,
asignación, auditoría e idempotencia. El artefacto completo está en
`Evidencias/e2e-real-2600466700075.json`; `Evidencias/e2e-real.json` conserva la trazabilidad del
caso `0073` y su reparación condicionada.

El registro `0075` nació aún sin selección ni enlaces técnicos porque la instancia que ejecutó el
alta no tenía desplegado el escritor corregido. La rama sí contiene la corrección en Repository
`c52e8b4` (incluida en `2bbc6c1`), de modo que el pendiente es desplegar la secuencia multi-repo; el
adaptador de cierre ya protege registros históricos sin una migración masiva.

## Key ring y despliegue

El preview usa Data Protection, propósito versionado y TTL de cinco minutos. La configuración falla
cerrado fuera de 30 segundos–15 minutos o con `SharedKeyRingConfirmed=false`. Para múltiples
réplicas, operaciones debe comprobar que la ruta configurada es un volumen compartido, durable,
con permisos mínimos y rotación coordinada. Perder claves invalida previews pendientes; el replay
comprometido se resuelve antes de validar el token actual.

## Publicación multi-repositorio

La publicación se ejecutó en el orden de dependencias y cada satélite fue fusionado únicamente después
de una reconstrucción multi-repositorio verde. El inventario autoritativo permanece en `sync.md`.

| Repositorio | PR | Implementación | Merge | Corrida CI |
|---|---|---|---|---|
| MiApp.DTOs | `#192` | `81c049a` | `c196265` | `38557671088` |
| MiApp.Models | `#130` | `a508d9d` | `fe8b3ee` | `38658336286` |
| MiApp.Repository | `#201` | `2bbc6c1` | `4c7bbe6` | `38660920109` |
| MiApp.Services | `#313` | `2a348d3` | `0f32379` | `38672060409` |
| DocuArchi.Api | `#244` | `029829f` | `21cf20f` | `38672617889` |
| DocuArchiCore | `#692` | `cfec0d4` (contenido y manifiesto revisados; seguido sólo por sello) | pendiente | pendiente de reconstrucción final |

Los fallos iniciales de Actions en repositorios privados correspondieron al límite de facturación y no
a errores de compilación. Para cada satélite se abrió una ventana pública temporal y exclusiva, se
reintentó la corrida, se obtuvo resultado verde y se restauró la visibilidad `PRIVATE` antes del merge.
El coordinador no se declara validado ni fusionado en esta sección hasta completar la misma comprobación.

La primera reconstrucción del coordinador (`38674372045`) compiló sin errores, pero no se acepta como
evidencia verde: el guard global `SCRUM-242` buscó `EmailRepository.Tests` dentro del snapshot funcional
inmutable `cb36271`, anterior a la creación de ese proyecto. La corrección mantiene el código y la
documentación sometidos en HEAD, inyecta únicamente los satélites reconstruidos mediante `SatelliteRoot`
y conserva el filtro estructural. La verificación local posterior aprobó 1/1 prueba SCRUM-242 y 3/3
pruebas documentales SCRUM-418; la aceptación final exige una nueva corrida remota completa.

La segunda corrida (`38675728576`) tampoco se acepta: confirmó la resolución de `SatelliteRoot`, pero el
manifiesto ajeno aún fijaba un API anterior a los archivos de correo compilados por el guard. Se añadió el
`build-manifest.json` propio de SCRUM-418 con Core revisado y los cinco merges satélite. Su reconstrucción
local obtuvo `Manifest: PASS`, `Restore: PASS`, cero errores; sobre esa materialización exacta pasaron
SCRUM-242 1/1 y SCRUM-418 3/3. La corrida remota final continúa siendo el gate de aceptación.

## Limitaciones y riesgos residuales

- Nueve pruebas de integración quedaron omitidas al no configurarse Docker/fixtures dedicados.
- La consulta HTTP autenticada como Carolina no se ejecutó por falta de su credencial; la asignación
  exacta se comprobó directamente en MySQL y el runner la exige por HTTP si se aporta la contraseña.
- La confirmación del key ring es un gate operativo; el código no demuestra el montaje entre hosts.
- No se modificó frontend, `CloseRadication`, conectores Ruta/Flujo ni scripts legacy.

## Rollback

Deshabilitar la modalidad si el key ring no está garantizado y revertir el conjunto multi-repo en
orden inverso: API, Services, Repository, DTOs y Models. No separar versiones incompatibles ni
revertir estados ya confirmados; idempotencia conserva su resultado canónico.
