# Calidad documental obligatoria en OPSXJ

El inicio de un cambio generaba tareas documentales generales, pero no exigía las correcciones de legibilidad y correspondencia aplicadas en [SCRUM-508](../../../../Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/Diagramas/00-Radiografia-Por-Api.md). Los cambios nuevos de `opsxj:orchestrate:new` incorporan ahora `documentation-radiography-policy: v1`. Cada scope declara `qualityPolicy: radiografia-v1` y completa `qualityReview` conforme a [la norma documental local](../../REGLA-VALIDACION-DOCUMENTAL-LOCAL.md#calidad-obligatoria-para-cambios-nuevos-radiografia-v1).

La comprobación obligatoria se ejecuta antes de publicar incluso si el control arquitectónico está configurado como `advisory` u `off`. Los cambios históricos conservan su comportamiento hasta adoptar explícitamente la política. El comando de inicio sigue generando tareas y revisando documentación de forma informativa; no inicia APIs, bases de datos ni renderizadores.

| Requisito | Comprobación y revisión |
|---|---|
| Resumen de funciones con rutas | Archivo obligatorio y columnas de responsabilidad. Contrastar enlaces y fuentes durante la revisión. |
| Secuencia por API | Endpoints descubiertos por Roslyn, una vista principal por verbo/ruta, acción vinculada y registro independiente de vistas requeridas. |
| Frontera HTTP | Filtros ServiceFilter/TypeFilter de acción/controlador descubiertos desde atributos, callbacks/helpers con símbolos y llamadas; exclusiones por API justificadas. Middleware, filtros globales y orden real requieren revisión semántica. |
| Clases | Miembros declarados de los tipos representados vinculados a símbolos, propietario y líneas dentro de Mermaid; se permite distribuirlos entre vistas. |
| Legibilidad | Visor con zoom, referencias a las vistas, exportaciones SVG/PNG y hashes vigentes. La revisión humana comprueba recortes, flechas y lectura. |
| E2E | Declarar ejecutado/no ejecutado/no aplicable con motivo. Si se afirma ejecución real, conservar comandos, entradas, salidas y tablas antes/después cuando corresponda. La verificación del origen real exige inspeccionar el contenido. |
| SQL | Archivos de creación/migración presentes cuando se declaran requeridos, o motivo concreto de no aplicabilidad. |

## Cambios de implementación

| Ruta | Responsabilidad |
|---|---|
| `Tools/jira-open/opsxj.ps1`, `Write-ChangeArtifacts` | Genera marcador y tareas 5.6 a 5.9. `Assert-ArchitectureReviewGate` exige la política antes de evaluar el modo arquitectónico. |
| `Tools/jira-open/documentation-local.ps1`, `Test-DocumentacionLocalCambio` | Comprueba qualityPolicy en cada scope nuevo sin alterar la excepción de tooling/contexto. |
| `Tools/documentation-tests/validate-radiography.mjs`, `validarRadiografia` | Comprueba cobertura por endpoint, miembros, filtros, revisiones y artefactos declarados. |
| `Tools/documentation-tests/validate-local.mjs` | Integra el control y añade el módulo, visor, exportaciones, evidencia y SQL a los hashes de vigencia cuando se adopta la política. |
| `AGENTS.md`, `openspec/context/OPSXJ_BACKEND_RULES.md`, estándar y norma documental | Conservan las instrucciones reutilizables para agentes y revisores. |

## Pruebas y evidencia

- `npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks`: flujo de inicio con Git real y Jira/GitHub simulados; comprueba tareas nuevas y conservación de refinamientos humanos.
- `npm.cmd --prefix Tools/jira-open run opsxj:test-documentation-local`: pruebas del runner con Roslyn y Mermaid, bloqueo de publicación en modos required/advisory/off, fallos por omisión y caducidad de artefactos. Las fixtures no son E2E de la aplicación.
- [Resultados y hashes revisados](Evidencias/validacion.json), con salidas completas de los comandos.

Alcance: tooling e instrucciones documentales del coordinador. Sin cambios de API, C# productivo, esquema SQL ni CI; LEG y ERR no aplican a esta modificación. No se requiere un inventario Roslyn vacío para este tooling. Se conserva el alcance de DOC-01 a DOC-08 y se revisan las rutas, contratos y evidencias existentes. Esta carpeta usa SCRUM-PENDIENTE porque la mejora del flujo no tiene un ticket propio asignado; no se acumula en la implementación del sidebar.

Reversión: retirar el marcador de la plantilla y los controles nuevos de esta mejora de forma conjunta. Una política ya adoptada necesita una decisión explícita sobre sus obligaciones; no borrar solo archivos/evidencias para eludirla.
