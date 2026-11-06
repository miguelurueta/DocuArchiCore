# SCRUM-485 — Modalidad documental backend y primera E2E de RQ-28

Fecha: 2026-11-05. Estado: implementación backend y caso Nuevo verificados; aceptación del usuario y otros tres casos E2E pendientes. No acredita RQ-28 completo, implementación React, publicación ni merge.

Actualización posterior: el usuario autorizó individualmente Anexo después de enviar0135 a pendiente. La [segunda E2E](42-E2E-Anexo-Expediente-647.md) creó2600456700136/DA308/tarea1121, expediente647 y modalidad2, con36controles aprobados. Quedan Relacionado y Ambos sin ejecutar; las capturas y el estado de la primera ejecución se conservan como evidencia histórica.

Tercera ejecución autorizada: [Relacionado](43-E2E-Relacionado-Radicado-0082.md),2600456700137/DA309/tarea1122, relación5 hacia2600576700082 y modalidad3 sin expediente;37controles aprobados. Solo Ambos sigue sin ejecutar. Las autorizaciones, revisiones y capturas de cada caso permanecen separadas.

Cuarta ejecución autorizada: [Ambos y matriz backend](44-E2E-Ambos-Vinculos-Y-Matriz-Backend.md),2600456700138/DA310/tarea1123, expediente647 y relación6 hacia2600576700082 conservados simultáneamente en modalidad3;38controles aprobados. Las cuatro altas de la matriz tienen resultado automático correcto; la aceptación del último registro y revisión integral permanecen pendientes.

## Alcance y antecedentes

Esta retoma desarrolla la [decisión35](35-Politica-Nuevo-Anexo-Relacionado.md) y las tareas30 de `openspec/changes/scrum-485-radicacion-coreecion-propietario-workflo/tasks.md`. Conserva como antecedentes la [radicación relacionada](32-Implementacion-Y-E2E-Radicacion-Relacionada.md) y la [ronda anterior](33-Regresion-Final-E2E-Una-A-Una.md); sus resultados no sustituyen la aceptación de la regla nueva.

El usuario restringió React a consulta y prompts de traspaso. Se retiraron exactamente las cinco ediciones y la prueba nueva introducidas por el agente, verificando que coincidían con sus cambios propios. React no se modifica en la ejecución actual. Su interfaz, casillas y normalización quedan pendientes en el traspaso frontend. El prompt de continuidad Workflow, rótulo y limpieza es independiente y sigue sin implementarse.

Las pruebas de aceptación actuales se realizan con login real, JWT, API completa en Production, DI original y DA/WF del equipo. Son E2E de API/persistencia; no se presentan como navegador, comprobación visual ni impresión. No se incorpora CI ni Docker.

## Corrección implementada

| Expediente validado | Radicados relacionados validados | Modalidad persistida |
|---|---|---|
| No | No | Nuevo1 |
| Sí | No | Anexo2 |
| No | Sí | Relacionado3 |
| Sí | Sí | Relacionado3, conservando ambos vínculos |

La resolución ocurre después de validar identidades, obligatoriedad y coherencia, sobre la copia canónica del request. Interna/Externa mantiene su dato independiente. Se conserva el rechazo compatible `RADICACION_RELACION_REQUIRED` cuando se pide explícitamente Relacionado3 sin referencias; el formulario futuro deberá recalcular la modalidad al retirar los vínculos.

El contraste de la tabla real encontró que `ra_rad_config_plantilla_radicacion.Tipo_radicacion_plantilla` distingue módulos funcionales:1/RADICACION,2/RADICACION SIMPLIFICADA,3/RADICACION INTERNA y4/RADICACION PUBLICA. La consulta del alta usa ahora `requestCanonico.tipoModuloRadicacion`; Nuevo/Anexo/Relacionado queda en `TipoPlantillaRadicado` y `RAD_GESTION.Tipo_radicado_plantilla`. No se migraron filas de configuración.

| Repo | Archivo relativo | Función y firma | Cambio |
|---|---|---|---|
| MiApp.Services | `Service/Radicacion/Tramite/ModalidadDocumentalRadicacionService.cs` | `RegistrarRadicacionEntranteService.ResolverModalidadDocumentalDesdeRelacionesValidadas(int idExpedienteValidado, bool tieneRadicadosRelacionadosValidados) : TipoPlantillaRadicadoDto` | Nuevo método privado puro; resuelve1/2/3/3 sin usar Interna/Externa. |
| MiApp.Services | `Service/Radicacion/Tramite/RegistrarRadicacionEntranteService.cs` | `RegistrarRadicacionEntranteService.RegistrarRadicacionEntranteAsync(RegistrarRadicacionEntranteRequestDto request, int idUsuarioGestion, string defaultDbAlias, string ipUsuario, int tipoModuloRadicacion) : Task<AppResponses<RegistrarRadicacionEntranteResponseDto>>` | Aplica la modalidad después de ambas validaciones y separa la clave del módulo funcional para consultar configuración. |
| MiApp.Services | `Service/Radicacion/Tramite/ValidacionRadicadosRelacionadosService.cs` | `RegistrarRadicacionEntranteService.ValidarRadicadosRelacionadosAntesDelAltaAsync(RegistrarRadicacionEntranteRequestDto solicitud, string aliasDa, int actor) : Task<AppResponses<RegistrarRadicacionEntranteResponseDto>?>` | Mantiene validación/deduplicación y deja la decisión de modalidad al resolvedor común posterior. |
| MiApp.Repository | `Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs` y Q04 de `RegistrarRadicacionEntranteRepository.cs` | Construcción y persistencia existentes; sin diff nuevo en esta retoma | La prueba combinada acredita que ya conservan expediente y relaciones conjuntamente bajo transacción DA. |

## Pruebas automatizadas

- Matriz nueva:16 combinaciones de expediente/relacionados, clasificación1/2 y modalidad recibida1/2; una prueba adicional verifica que Relacionado3 no selecciona la configuración funcional3 si el módulo es2. Nueva ejecución antes de la E2E:17 aprobadas, sin omisiones.
- Regresión focal del alta:168 aprobadas,11 omitidas condicionadas y cero fallidas en la ejecución final. Se excluyó explícitamente el caso Docker después de que el selector inicial demasiado amplio lo invocara sin éxito; ese intento no se cuenta como aprobado ni acredita un entorno Docker. No se creó un contenedor como sustituto de la base local.
- MySQL local separado:30 aprobadas y cero omitidas/fallidas, usando esquemas efímeros propios. Incluye las dos variantes del nuevo caso combinado: éxito con expediente90 y dos hijos únicos, y fallo inducido de Q04 con rollback de documento, estado, registro general, relaciones y consecutivos. No se alteraron radicados históricos ni el expediente maestro de negocio.
- Marcador22.4:60 pruebas de preparación/rechazos aprobadas y evidencias anteriores0131/0132 con marcador inicial1 y cierre coordinado DA0→2/marcadorWF0. Se cierra esa dependencia técnica; no la matriz global4.3/4.5 de SCRUM-487.

Los conteos de ejecuciones diferentes no se suman como pruebas únicas. Los intentos rojos y los ajustes de fixtures se conservan diferenciados de los resultados finales. El primer selector del marcador produjo cero casos y tampoco se cuenta como aprobación.

Comando nuevo ejecutado desde el coordinador:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~ModalidadDocumental_ --logger trx --results-directory .tmp/scrum485-rq28-e2e-compilacion --verbosity quiet
```

El TRX de17 casos está archivado en [rq28-matriz-backend-17-casos.trx](Evidencias/rq28-matriz-backend-17-casos.trx). El inventario y los demás resultados se relacionan en [resumen de evidencia](Evidencias/rq28-retoma-backend-resumen.json).

## Primera E2E real: Nuevo sin vínculos

Autorización: el usuario solicitó continuar el flujo después de acordar cuatro E2E por API, una por una y sin modificar React. Esta ejecución consume solo el caso Nuevo. No autoriza las otras tres altas, ni pendiente, toma, carga o terminación.

```powershell
node Tools/e2e-agent/run-scrum485-modalidad-documental.cjs --case nuevo --current-test-db --live --authorize-one-registration
```

Antes de la ejecución se comprobó: trámite3/TUTELAS habilitado, plantilla67, modalidad de envío2, respuesta configurada, expediente opcional, ruta9 sin flujo y cero activos del radicador27. El preflight propio no hizo POST. Se recompilaron las fuentes backend y el arnés comparó hashes de Services/Repository entre salida de API, proyectos y pruebas. Los hashes del código revisado y del arnés ejecutado quedan en el resultado.

La entrada usa una selección moderna INTERNA2 y una modalidad heredada ANEXO2, sin expediente ni relacionados. Ese desacuerdo es intencional: reproduce la separación pendiente del cliente anterior y comprueba que el backend determina Nuevo1. Se reutilizan datos del legacy0100, PLACA del fixture moderno previo y fechas actuales con vencimiento obtenido de la API; asunto único del ensayo. No se vincula PLACA con Interna/Externa ni se presenta esta entrada como una captura nueva del navegador.

| Dato observado | Resultado |
|---|---|
| Radicado | **2600456700135** |
| Documento en RAD_GESTION | **1028** |
| Estado de Radicación | **307**, asignado0 al radicador27 |
| Usuario Gestión / propietario Workflow | **141 / 137**, Luz |
| Tarea Workflow | **1120**, actividad inicial91, ruta9, sin flujo |
| Modalidad documental persistida | **Nuevo1** |
| Clasificación persistida | **INTERNA2** |
| Expediente / relaciones de radicados | Ausente / cero |
| Marcador inicial Workflow |1, selección presente y tarea abierta |
| Marcadores plantilla / general |7 /0 |
| GET vencimiento / POST alta |HTTP200 /HTTP200; un único POST de alta |
| Verificación automática |**35 comprobaciones aprobadas**, cero fallidas |
| Aceptación del usuario |Pendiente; se conserva asignado para revisión |

La verificación incluyó nueve grupos de tablas: documento, registro general, estado DA, solicitud/auditoría de respuesta, relaciones y cabecera/estado/datos dinámicos Workflow. Se contrastaron identidades cruzadas, remitente/destinatario independientes del propietario, fechas compartidas, datos del formulario, un incremento de consecutivos y ausencia de modificación de referencias y expediente maestro. Los datos completos del fixture permanecen en `.tmp`; el reporte versionable conserva controles y hashes sin publicar remitentes, identificaciones ni contenido documental.

El alta exitosa observada no incluyó `meta.RequestId` en el resumen de respuesta. No se inventa uno ni se utiliza este éxito como evidencia del contrato de errores;30.7 y la revisión ERR incremental permanecen pendientes.

Resultado: [rq28-e2e-01-nuevo.json](Evidencias/rq28-e2e-01-nuevo.json). Intención durable: [rq28-e2e-01-intencion-completada.json](Evidencias/rq28-e2e-01-intencion-completada.json). La copia del [arnés ejecutado](Evidencias/rq28-e2e-harness-ejecutado.cjs.txt) permite conservar los bytes revisados.

## Control de reenvíos

Antes del POST se crea una intención exclusiva con `flag: wx`. En éxito queda COMPLETED. Si ocurre timeout o fallo posterior se exige reconciliación y no se permite otra alta automática. No se elimina el guard para repetir una prueba de negocio.

Después del éxito se ejecutó nuevamente solo el comando de preflight del caso. Rechazó el caso ya intentado antes de abrir conexiones/login: `MOD485_CASO_YA_INTENTADO_NO_REPETIR_POST`, cero intentos de POST y ninguna operación HTTP. Ese exit1 es el resultado esperado del control; no sustituye el reporte exitoso original. Ver [bloqueo de reejecución](Evidencias/rq28-e2e-01-reenvio-bloqueado.json).

## Pendientes y límites

- Aceptación del usuario de0135 y autorización individual de la siguiente E2E. El usuario informó posteriormente «enviada a pendiente»: la verificación de solo lectura confirmó DA307en1, mismo documento1028/tarea1120 y cero activos del radicador27/plantilla67. Los ocho grupos documentales/Workflow tienen el mismo hash de la captura inicial; en DA solo cambió `estado`. Ocho controles aprobados en [verificación posterior](Evidencias/rq28-e2e-01-pendiente-verificado.json). El agente no ejecutó el envío a pendiente; se atribuye al usuario. La tabla y los reportes anteriores conservan el estado0 observado al crear el documento.
- Al cerrar la primera ejecución solo se había autorizado Nuevo. Posteriormente Anexo fue autorizado y ejecutado por separado, según documento42. Relacionado y ambos vínculos siguen pendientes de ejecución y autorización individual.
- React30.8..30.11: solo traspaso, sin implementación aquí. No se declara validada la experiencia de navegador ni se amplía el prompt de rótulo/continuidad Workflow.
- Revisión HTTP de errores30.7, regresión integral30.14, documentación completa/diagramas30.15 y revisión incremental ERR/LEG/DOC30.16: pendientes. Los métodos nuevos tienen nombres/XML; esto no reemplaza la revisión semántica con evidencia final.
- La revisión local de este documento verifica enlaces y consistencia básica de resultados. No certifica el gate documental completo, fidelidad total de comportamiento ni cobertura universal del catálogo.
- Publicación10.5, entrega10.6 y revisión20.5 siguen pendientes. No se ejecutaron commits, push, merge ni escrituras Jira en esta retoma.
