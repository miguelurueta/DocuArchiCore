# Pruebas

## Build

Comando: `dotnet build` en orden Models → DTOs → Repository → Services → Api → Core tests. Resultado: exit code 0 en todos los proyectos; warnings NU1900/NU1510 no bloqueantes.

## Unitarias y regresión

Comando: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore -p:SatelliteRoot=... --filter "FullyQualifiedName~ManagedDestination|FullyQualifiedName~CompleteWorkflowTask|FullyQualifiedName~WorkflowTerminationPreparation|FullyQualifiedName~RegistrarRadicacionEntrante|FullyQualifiedName~ValidaDimensionCampos"`.

Resultado: 184 aprobadas, 0 fallidas, 0 omitidas.

## E2E real

Ruta del agente E2E: `Tools/e2e-agent/test/scrum418ManagedDestinationCompletion.live.e2e.test.js`.

Comando: definir `RUN_SCRUM418_REAL_RADICADO_E2E=1`, `FeatureFlags__RADICACION_TERMINATION_POLICY=true`, `E2E_BASE_URL=http://127.0.0.1:5024`, `E2E_SCRUM418_RADICADO=2600466700073` y ejecutar `npm.cmd --prefix Tools/e2e-agent run e2e:scrum418`.

La ejecución `2600466700071` fue invalidada: preparó por SQL la asignación y una respuesta ficticia,
por lo que no prueba el flujo productivo. El artefacto se conserva únicamente como evidencia forense.
La E2E válida sobre `2600466700073` aprobó 3 casos, no falló ninguno y omitió únicamente la
comprobación HTTP como Carolina por falta de credencial. Validó la asignación equivalente en MySQL.
Tras reparar de forma condicionada la deuda técnica de la respuesta `729`, la reverificación
idempotente aprobó 4 casos, 0 fallos y 1 omisión, y la matriz SQL aprobó 15/15 invariantes.

Evidencia: `Evidencias/e2e-real.json` y `01-Evidencia-Y-Operacion.md`.

Una segunda ejecución destructiva reutilizó exactamente el mismo runner con
`E2E_BASE_URL=http://localhost:5022` y `E2E_SCRUM418_RADICADO=2600466700075`. Resultado: 4
aprobadas, 0 fallidas y 1 omitida. La auditoría posterior, independiente del runner, confirmó
Radicación `2`, respuesta única `730` enlazada a ruta `9`/tarea `1012`, exactamente dos estados
Workflow con una sola sucesora activa `2644` para Carolina (`139`), una asignación operativa, una
idempotencia `COMPLETED` y una auditoría gestionada sin conector. Evidencia trazable:
`Evidencias/e2e-real-2600466700075.json`.

La precondición de `0075` aún tenía forma histórica. El código corrector del escritor de Radicación
sí está en `MiApp.Repository` (`c52e8b4`, incluido en `2bbc6c1`); por tanto, la causa es que el alta
se hizo desde una instancia no desplegada con la rama SCRUM-418. La compatibilidad de cierre cubrió
el registro sin migración ni alteración de campos funcionales.

### Corrección forense posterior

La comparación con 49 transiciones legacy equivalentes detectó que la ejecución anterior dejó
`ESTADO_ACTIVIDA_MODULO_RAD = 1` en el estado origen cerrado; el histórico normaliza ese campo a
`0`. Se corrigió `DapperCrudWorkflowTaskTransitionStore.CloseAsync` para incluir la normalización
en el mismo `UPDATE` transaccional de cierre.

Validación ejecutada después de la corrección:

- Store focal: 6 aprobadas, 0 fallidas.
- Integración MySQL sobre esquemas desechables reales: 6 aprobadas, 0 fallidas; cubre commit,
  rollback, replay y concurrencia partiendo de marcador `1`.
- Regresión `Workflow.Terminar` sin las clases que requieren contenedor SQL Server: 331 aprobadas,
  0 fallidas.
- Contratos SQL Server sin contenedor: 7 aprobadas, 0 fallidas.
- Contrato del runner E2E: 1 aprobado; demuestra que marcador `1` hace fallar la evidencia.
- Integración SQL Server y smoke: no ejecutables porque Docker no está disponible.

La comparación integral usa el radicado legacy funcional `2600466700072`. Esta reveló y
motivó las correcciones de vínculo ruta/tarea, propiedad de respuesta, hora local, duración inicial
y metadatos sin flujo. La regresión corregida aprobó 396 casos, con 0 fallos y 9 omisiones de
integraciones que requieren contenedor. El contrato del runner aprobó 2 casos y omitió las 2
ejecuciones live cuando no se suministra un radicado. Tras adaptar registros abiertos sin migración,
la suite focal final aprobó 66 casos y la ejecución live de `2600466700073` quedó en estado `passed`.

## Pruebas no ejecutadas y motivo

La consulta HTTP autenticada como `carolina.cruz` no se ejecutó porque su contraseña no está almacenada. Con `E2E_SCRUM418_DESTINATION_PASSWORD` el runner la exige; la cobertura alternativa obligatoria valida estado, usuario, actividad y fila operacional directamente en MySQL.

## Contrato automático de documentación

Archivo: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/Scrum418DocumentationContractTests.cs`.

Inventario explícito: `Diagramas/diagram-contract.json`. El inventario enumera los cuatro diagramas y once documentos obligatorios; por tanto, un archivo ausente falla aunque no sea descubierto por búsqueda. Para cada referencia `[CODE]`, la prueba comprueba el archivo fuente, carga el tipo desde el ensamblado compilado y resuelve por reflexión el propietario, nombre, parámetros, nulabilidad, retorno y sobrecarga exacta. También comprueba propiedades DTO. Sólo los símbolos declarados `[EXTERNAL]` o `[CONCEPT]` se excluyen de resolución C#.

Comando ejecutado contra los worktrees fijados de SCRUM-418:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj `
  --configuration Release `
  -p:SatelliteRoot=D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\.tmp\opsxj\scrum-418 `
  --filter FullyQualifiedName~Scrum418DocumentationContractTests `
  --verbosity minimal
```

Resultado del 2026-10-14: **3 aprobadas, 0 fallidas, 0 omitidas**. La restauración/compilación emitió warnings preexistentes de nulabilidad, paquetes y vulnerabilidades; no produjo errores. El filtro se agregó al paso `Validate documentation diagrams against compiled code` de `.github/workflows/reusable-multirepo-backend-build.yml`.

El guard global `Validate SCRUM-242 documentation references` se ejecuta desde el checkout sometido y
recibe `SatelliteRoot` apuntando al workspace inmutable reconstruido. Esto evita buscar el proyecto de
pruebas en un snapshot Core anterior a su creación, sin sustituir ni omitir la validación. Comprobación
local de la corrección: **1 aprobada, 0 fallidas, 0 omitidas**; el contrato SCRUM-418 permaneció en
**3 aprobadas, 0 fallidas, 0 omitidas**.

Esta prueba demuestra existencia, estructura Mermaid soportada y correspondencia estructural con metadatos compilados. Por sí sola no demuestra la fidelidad conductual completa de los diagramas ni que estén representados todos los casos de uso; esa conclusión requiere revisión arquitectónica y las pruebas funcionales/E2E descritas arriba.
