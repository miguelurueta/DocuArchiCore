# Priorización de prompts — Casos atómicos con BEGIN/COMMIT/ROLLBACK

## 1. Decisión

Los casos que abren transacciones explícitas tendrán prioridad técnica en la validación y migración a MultiMotor V2, sin comenzar la migración legacy antes del gate H1.

La prioridad se divide en dos momentos:

1. **Antes de H1:** construir y certificar el patrón atómico V2 mediante `Prompt/02-Nucleo-Executor-UoW.md` y el piloto de `Prompt/06-Piloto-Habilitacion-V2.md`.
2. **Después de H1:** ejecutar primero prompts de migración atómica, ordenados desde el caso mejor acotado hasta las fronteras críticas con múltiples participantes.

Priorizar `BEGIN` no significa migrar primero el archivo que contiene `BeginTransaction`. La unidad correcta incluye al dueño de la transacción, todos los participantes que reciben conexión/transacción, el servicio orquestador, las operaciones externas y el mecanismo de compensación.

## 2. Resultado del escaneo

Corte: **2026-09-06**.

Se detectaron 11 archivos que abren una transacción explícitamente en `MiApp.Repository/Repositorio`:

| ID | Archivo dueño de BEGIN | BEGIN | Commit detectados | Rollback detectados | Acepta transacción externa | Clasificación |
|---|---|---:|---:|---:|---|---|
| ATOM-001 | `Workflow/Terminar/WorkflowTransitionUnitOfWork.cs` | 1 | 2 | 2 | No | Patrón MySQL existente |
| ATOM-002 | `Workflow/Terminar/SqlServerWorkflowTransitionUnitOfWork.cs` | 1 | 2 | 2 | No | Patrón SQL Server existente |
| ATOM-003 | `Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs` | 1 | 1 | 1 | Sí | Escritura workflow acotada |
| ATOM-004 | `Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs` | 2 | 2 | 2 | No | Dos acciones atómicas |
| ATOM-005 | `GestorDocumental/PermisosVisorPdf/IPermisosVisorPdfRepository.cs` | 2 | 2 | 5 | No | Reglas y múltiples salidas |
| ATOM-006 | `GestorDocumental/Editor/GuardaEditorDocumentRepository.cs` | 1 | 1 | 3 | Sí | Participante/orquestador dual |
| ATOM-007 | `GestorDocumental/Editor/GuardaEditorDocumentContextRepository.cs` | 1 | 2 | 3 | Sí | Participante/orquestador dual |
| ATOM-008 | `GestorDocumental/Editor/SincronizaEditorDocumentImagesRepository.cs` | 1 | 1 | 2 | Sí | Sincronización de vínculos |
| ATOM-009 | `GestorDocumental/Editor/LimpiezaEditorImagesRepository.cs` | 1 | 1 | 1 | Sí | Base de datos + eliminación posterior |
| ATOM-010 | `GestorDocumental/Editor/TemplateDefinitionsRepository.cs` | 2 | 2 | 7 | Sí | Dos operaciones creadoras |
| ATOM-011 | `Radicador/Tramite/RegistrarRadicacionEntranteRepository.cs` | 1 | 1 | 1 | Sí | Transacción crítica de radicación |

Los conteos son señales estructurales, no una afirmación de corrección. Varios rollback corresponden a retornos anticipados y manejo de excepción. Cada prompt deberá construir un mapa de caminos antes de modificar código.

## 3. Cola priorizada de prompts

### Prioridad P0 — Fundamento atómico V2, antes de H1

#### P0-01 — Contrato y máquina de estados de Unit of Work V2

+- Fuente: `Prompt/02-Nucleo-Executor-UoW.md`.
- Debe cubrir `Created → Active → Committed | RolledBack | Faulted → Disposed`.
- Debe probar doble commit, rollback después de commit, cancelación, excepción durante rollback y dispose sin finalizar.
- Debe garantizar que executor y participantes usan la misma conexión y transacción.
- Resultado: patrón neutral certificado sin lógica de dominio.

#### P0-02 — Paridad física de BEGIN por perfil

- Ejecutar el mismo contrato en MySQL 5.1, MySQL 8 y SQL Server 2022.
- Verificar isolation level, cancelación, timeout, constraint, deadlock y pérdida de conexión.
- Prohibido declarar equivalencia basándose solo en mocks.

#### P0-03 — Piloto atómico de H1

- Seleccionar una frontera pequeña con escritura múltiple y rollback observable.
- Candidato recomendado: patrón de `Workflow/RutaTrabajo/RegistroRadicadoTareaWorkflowRepository.cs`, siempre que la caracterización confirme que sus efectos están confinados a base de datos.
- Alternativa: una operación acotada de `ConsultaPreviaRadicadoActionRepository.cs`.
- No usar `RegistrarRadicacionEntranteRepository.cs` como primer piloto: combina demasiado riesgo funcional con validación inicial de infraestructura.

### Prioridad P1 — Convergencia del precedente SCRUM-377

#### P1-01 — Workflow/Terminar sobre UoW V2

- Inventario relacionado: MIG-013.
- Incluir `CompleteWorkflowTaskService`, ambas UoW, dialectos, topology gate, stores, idempotencia, metadata y repositories participantes.
- Objetivo: sustituir las UoW por proveedor por la UoW neutral V2 sin perder comportamiento ya certificado.
- No reescribir SCRUM-377 ni duplicar adaptadores por dominio.
- Debe preservar una conexión, una transacción, idempotencia y orden de efectos.

Esta es la primera migración atómica recomendada después de H1 porque ya existe soporte MySQL/SQL Server y aporta el patrón de convergencia con menor incertidumbre arquitectónica.

### Prioridad P2 — Fronteras atómicas acotadas

#### P2-01 — Registro de radicado en tarea workflow

- Inventario relacionado: MIG-012; dueño `RegistroRadicadoTareaWorkflowRepository.cs`.
- Incluir `RegistrarRadicacionEntranteService` y `TomarRadicadoPendienteService` como consumidores, sin mezclar todavía la transacción completa de radicación entrante.
- Caracterizar validación de ruta, inserción de inicio, campos, estado y lectura de metadatos.

#### P2-02 — Acciones de Consulta Previa

- Inventario relacionado: MIG-020.
- Incluir `ConsultaPreviaRadicadoActionService` y los tres repositories de ConsultaPrevia cuando compartan comportamiento.
- Separar las dos operaciones que abren transacción si no comparten la misma invariantes funcionales.

#### P2-03 — Permisos del visor PDF

- Inventario relacionado: MIG-033.
- Mapear todos los retornos anticipados que ejecutan rollback.
- Caracterizar creación/actualización de permisos, duplicados, autorización e identidad generada.

### Prioridad P3 — Editor como agregado transaccional

No crear cinco prompts independientes por cada archivo con `BEGIN`. Primero determinar las fronteras reales:

#### P3-01 — Guardado completo del documento editor

- Orquestador: `ServiceFullSaveEditorDocument`.
- Participantes mínimos: `GuardaEditorDocumentRepository`, `GuardaEditorDocumentContextRepository`, `SincronizaEditorDocumentImagesRepository` y repositories de consulta usados dentro del flujo.
- Objetivo: una única UoW externa; los participantes no abren transacciones cuando reciben una sesión V2.
- Incluir consistencia entre documento, contexto y vínculos de imágenes.

#### P3-02 — Definiciones y versiones de plantilla

- Dueño: `TemplateDefinitionsRepository.cs`.
- Consumidores: `ServiceTemplateDefinitions`, `ServiceInitialContentEditor` y `ServiceResolveEditorDocument` según llamadas verificadas.
- Separar `CreateDefinition` y `CreateVersion` como escenarios, pero compartir el adaptador/migración si usan las mismas tablas e invariantes.

#### P3-03 — Limpieza de imágenes

- Dueño: `LimpiezaEditorImagesRepository.cs`.
- Incluir `ServiceLimpiezaEditorImages` y el efecto irreversible sobre almacenamiento.
- La transacción de base de datos no puede prometer atomicidad con filesystem; exige estrategia de outbox, estado intermedio o compensación explícita.

### Prioridad P4 — Radicación entrante crítica

#### P4-01 — Registrar radicación entrante

- Inventario relacionado: MIG-022.
- Dueño: `RegistrarRadicacionEntranteRepository.cs` (~1.042 LOC).
- Orquestador: `RegistrarRadicacionEntranteService`.
- Participantes relacionados: registro de tarea workflow y cualquier escritura/consulta que reciba la conexión y transacción externas.
- Precondición: P2-01 estabilizado; no migrar ambos lados de la frontera en paralelo sin un único prompt rector.
- Exigir caracterización por camino funcional, tablas tocadas, orden, identidad, concurrencia, rollback y reintento.

Se ubica después de los casos acotados, aunque sea de máximo valor, porque no debe convertirse en la prueba inicial de la UoW V2.

### Prioridad P5 — Atomicidad lógica con compensación

#### P5-01 — Almacenamiento documental

- Inventario relacionado: MIG-035.
- Identificar qué componente es dueño real de la UoW y cuáles son participantes que solo reciben `IDbTransaction`.
- Separar atomicidad de base de datos de efectos en disco, índices o servicios externos.

#### P5-02 — Eliminar documento

- Inventario relacionado: MIG-036.
- Incluir lookup, write, relación workflow y compensación.
- No tratar `BEGIN/ROLLBACK` como recuperación suficiente ante eliminación física.
- Exigir idempotencia, estado recuperable, compensación y pruebas de fallo en cada transición.

## 4. Orden ejecutivo resultante

| Orden | Prompt futuro | Prioridad | Se puede ejecutar |
|---:|---|---|---|
| 1 | Contrato UoW y estados V2 | P0 | Antes de H1 |
| 2 | Matriz física de transacciones | P0 | Antes de H1 |
| 3 | Piloto atómico | P0 | Antes de H1 |
| 4 | Workflow/Terminar — convergencia SCRUM-377 | P1 | Después de H1 |
| 5 | Registro tarea workflow | P2 | Después de H1 |
| 6 | Consulta Previa — acciones | P2 | Después de H1 |
| 7 | Permisos visor PDF | P2 | Después de H1 |
| 8 | Editor — guardado completo | P3 | Después de estabilizar P2 |
| 9 | Editor — plantillas | P3 | Después de estabilizar P2 |
| 10 | Editor — limpieza/compensación | P3 | Después de definir efectos externos |
| 11 | Registrar radicación entrante | P4 | Después de registro tarea workflow |
| 12 | Almacenamiento documental | P5 | Después de patrón de compensación |
| 13 | Eliminar documento | P5 | Última frontera irreversible |

## 5. Contrato obligatorio de cada prompt atómico

Cada prompt debe exigir, como mínimo:

1. diagrama de secuencia del camino feliz y de cada punto de fallo;
2. tabla de participantes y ownership de conexión/transacción;
3. lista de escrituras en orden y sus invariantes;
4. comportamiento previo caracterizado antes de implementar;
5. una única UoW V2 por frontera;
6. commit exclusivamente en el orquestador/dueño;
7. participantes incapaces de confirmar una transacción externa;
8. rollback garantizado ante error, cancelación o resultado funcional fallido que lo requiera;
9. idempotencia o prohibición explícita de reintento;
10. aislamiento y estrategia ante deadlock/concurrencia;
11. pruebas de inyección de fallo después de cada escritura;
12. pruebas físicas en MySQL 5.1, MySQL 8 y SQL Server 2022;
13. observabilidad de operación, etapa, duración y resultado sin SQL ni datos sensibles;
14. coexistencia reversible con V1 durante estabilización;
15. evidencia de que no se mezclaron conexiones ni motores.

## 6. Matriz mínima de pruebas atómicas

| Escenario | Resultado obligatorio |
|---|---|
| Todas las escrituras exitosas | Un commit; estado completo visible |
| Fallo antes de la primera escritura | Sin commit; sin cambios |
| Fallo después de cada escritura intermedia | Rollback total |
| Resultado funcional inválido | Semántica caracterizada; rollback cuando corresponda |
| Cancelación | Rollback con token independiente si es necesario |
| Excepción durante rollback | Preservar causa primaria y registrar fallo secundario sanitizado |
| Doble commit | Rechazo determinista |
| Rollback después de commit | Rechazo/no-op definido por contrato |
| Dispose sin commit | Rollback o cierre seguro definido |
| Deadlock | Error neutral e idempotencia/reintento controlado |
| Pérdida de conexión | Estado indeterminado tratado explícitamente; no afirmar rollback sin evidencia |
| Participante con transacción externa | No abre conexión, no inicia ni confirma otra transacción |

## 7. Ajuste al inventario general

Esta priorización introduce una vista transversal sobre `09-Inventario-Quirurgico-Migracion-Legacy-A-V2.md`. Las olas generales siguen siendo útiles para CRUD no transaccional, pero todo prompt que toque un archivo dueño de `BEGIN` debe seguir primero el orden P0–P5 de este documento.

No se debe mover `DapperCrudEngine.cs` al inicio por contener métodos `*BeginTrans*`: es infraestructura compartida y su retiro continúa en MIG-041, después de eliminar sus consumidores.
