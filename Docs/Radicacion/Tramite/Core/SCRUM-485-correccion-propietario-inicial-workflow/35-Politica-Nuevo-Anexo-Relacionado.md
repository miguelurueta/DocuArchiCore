# SCRUM-485 — Política de Nuevo, Anexo y Relacionado

Fecha: 2026-11-05. Estado: decisión aprobada y trabajo planificado, implementación pendiente. Trazabilidad: D-28 / RQ-28, tareas 30.1..30.16. Este documento no cambia el estado de aceptación de las evidencias históricas ni certifica la regla nueva mediante pruebas anteriores.

Actualización de retoma: backend implementado con pruebas focales/transaccionales; aceptación E2E por API real en curso. React no se modifica por instrucción expresa del usuario; sus cambios propios de esta sesión fueron retirados. La siguiente exploración conserva el diagnóstico anterior al parche y no describe por sí sola el código backend vigente. La configuración consultada pertenece al módulo funcional1/2/3/4; no a Nuevo/Anexo/Relacionado. Detalle y resultados nuevos en [implementación y E2E](41-Implementacion-Modalidad-Documental-Y-E2E-Nuevo.md). No se afirma aprobación global de RQ-28 ni actualización de la interfaz.

## Decisión del usuario

La clasificación Interna/Externa es independiente de la modalidad de relación documental. La modalidad se determina por vínculos efectivos validados, no por casillas manuales:

| Expediente | Radicados relacionados | Modalidad canónica | Presentación React |
|---|---|---|---|
| Ausente | Ninguno | Nuevo=1 | Nuevo |
| Validado | Ninguno | Anexo=2 | Anexo a expediente |
| Ausente | Uno o varios validados | Relacionado=3 | Relacionado |
| Validado | Uno o varios validados | Relacionado=3 | Relacionado con expediente |

El caso combinado conserva ambas relaciones y usa código positivo 3; no se crea una cuarta modalidad. La selección de expediente obligatorio sigue gobernada por `tipo_doc_entrante.obliga_exp_radicado`. Una identidad inválida o un texto incompleto se rechazan; no equivalen a ausencia válida ni permiten eludir obligatoriedad. Conservar el rechazo compatible existente de una petición explícita relacionado3 sin referencias; el formulario nuevo recalcula Nuevo al eliminar todas las relaciones y envía modalidad1.

## Evidencia del diagnóstico

Rutas React relativas a `D:/imagenesda/React/DocuArchiCore.react`:

- `src/modules/radicacion/components/RadicacionForm.tsx`: casillas `nuevoRadicado`/`relacionarRadicado` y `applyConsultaPreviaRelacion`; el formulario no implementa una modalidad derivada única.
- `src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.ts`: `buildRegistrarRadicacionEntranteRequest` duplica clasificación en `TipoPlantillaRadicado`; ignora las casillas.
- `src/modules/radicacion/adapters/radicacionRegistroRequest.mapper.test.ts`: FE-01 exige esa copia. El prompt histórico `Docs/Architecture/RadicacionSimplificadaMigration/PROMPT-FE-01-Conectar-Registro-Radicacion-Entrante.md` también la prescribe. RQ-28 sustituye esa instrucción, preservando su antecedente.

Rutas legado relativas a `D:/imagenesda/DocuachiNet/DocuArchiNet`:

- `js/gestion/WebFormGaGestionExpediente.js`, `asigna_expdiente_radicacion_entrante`: valida apertura y coloca la identidad del expediente en el formulario.
- `radicador/WebFormRadicacionEntrante.aspx.vb`, `Button_cierra_popup_expediente_Click`: marca Anexo y desmarca Nuevo/Relacionado al recibir la selección.
- `radicador/ClassRadicador.vb`: determina 1/2/3 desde las opciones y escribe expediente en el caso Anexo. El caso combinado aprobado en RQ-28 es una decisión explícita actual; no se atribuye al legado una persistencia combinada no demostrada.

Rutas backend relativas al coordinador:

- `../MiApp.Services/Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs`, `ValidarExpedienteRelacionadoAntesDelAltaAsync`: valida expediente y código, pero no establece Anexo2. `RegistrarRadicacionEntranteAsync` consume después la modalidad para consultar configuración.
- `../MiApp.Services/Service/Radicacion/Tramite/ValidacionRadicadosRelacionadosService.cs`, `ValidarRadicadosRelacionadosAntesDelAltaAsync`: valida referencias y fuerza Relacionado3; sin referencias conserva el valor previo salvo el rechazo específico de3.
- `../MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs`: escribe expediente y `Tipo_radicado_plantilla` desde valores separados. Revisar todos los builders/validadores y Q04 antes de afirmar que el caso combinado queda persistido completo.
- `../MiApp.Repository/Repositorio/Radicador/Configuracion/ConfiguracionPlantillaRepository.cs`: filtra `ra_rad_config_plantilla_radicacion.Tipo_radicacion_plantilla` por el argumento actual. Este uso requiere contraste de consumidores y datos; el nombre similar no demuestra que todos los campos representen la misma clasificación.

El incidente `2600496700128` sirve como referencia de diagnóstico. No se autoriza su reparación ni la de otros históricos. La reproducción del mapper existente fue local y sintética, sin HTTP/base/navegador; prueba la copia actual, no el comportamiento futuro.

## Fronteras e invariantes

`TipoRadicado` conserva su ID/etiqueta de Interna/Externa. `TipoPlantillaRadicado` mantiene su estructura pública y pasa a representar correctamente Nuevo/Anexo/Relacionado. `IdPlantilla` conserva el ID real de plantilla; `tipoModuloRadicacion`, `util_tipo_modulo_envio` y `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado` conservan sus propios significados. No cambiar PLACA ni otros campos dinámicos por esta política.

Resolver identidades primero y modalidad canónica después, antes de usarla como clave de una configuración que efectivamente corresponda a esta modalidad. Auditar esa correspondencia y los consumidores antes de editar: no resolver una clasificación por el nombre de la columna ni migrar datos de configuración a ciegas. Normalizar en la copia canónica sin alterar el request original. Preservar validaciones y rechazo de referencias inválidas, alias autenticado y contraste de IDs positivos, sin depender del booleano UI.

Para ambos vínculos, la misma alta debe conservar expediente en las columnas documentales existentes y relaciones en Q04 dentro de la transacción DA existente. Un fallo de Q04 no debe dejar documento/consecutivo/vínculo parcial ni iniciar la creación Workflow posterior. No prometer transacción distribuida DA/WF. Propietario, fechas, nodo de flujo, marcadores/selección, respuesta efectiva y exclusión de activo conservan sus reglas previamente aceptadas.

React muestra una previsualización calculada y retira ambas casillas. La selección de una relación no borra la otra. El backend es autoritativo sobre identidad y modalidad; el contrato conserva el shape existente y no agrega endpoints/campos obligatorios. Revisar fallbacks de rótulo/contexto que hoy usan `IdTipoPlantillaRdicado` como `plantillaId` antes de modificar su semántica.

## Entregables y aceptación pendientes

- [Tareas 30.1..30.16](../../../../../openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/tasks.md): backend canónico, persistencia, React, compatibilidad, regresión y E2E real.
- [Prompt frontend](PromptFront/01-separar-clasificacion-y-modalidad-radicacion.md): traspaso detallado, todavía sin implementación React.
- [Antecedente de expediente](26-Expediente-Relacionado-Obligatorio-Y-Validado.md), [relacionados](32-Implementacion-Y-E2E-Radicacion-Relacionada.md) y [ronda E2E anterior](33-Regresion-Final-E2E-Una-A-Una.md): se conservan con sus límites; no acreditan RQ-28.

Exigir pruebas unitarias de la matriz, de independencia con Interna/Externa y de integridad del request. Probar contrato HTTP serializado Production y transacción del caso combinado, incluidos errores e invariantes anteriores. E2E reales con usuario/base/API actuales, una a una con autorización del usuario para cada escritura, sin Docker ni mover otro activo. Validar las cuatro combinaciones y registrar IDs, modalidad, expediente, relaciones y continuidad; negativos sin consumir consecutivos. No ejecutar altas durante esta planificación.

Aplican [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md) al contrato/errores backend afectados, [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) a miembros C# nuevos/modificados y [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) a documentación/validación local. Transportar estas normas a hermanos; incluir commits, hashes y resultados revisados. La revisión `apiErrorReview` y las evidencias anteriores no aprueban esta ampliación: registrar resultados nuevos por requisito y conservar pendientes hasta ejecutarlos. No agregar CI, publicar, fusionar ni cerrar las tareas por una validación textual del prompt.
