# RQ-28 — Rechazo real de expediente obligatorio ausente

Retoma de SCRUM-485 del 2026-11-06, posterior a la [revisión backend](45-Revision-Final-Backend-RQ28.md) y a las [cuatro altas positivas](44-E2E-Ambos-Vinculos-Y-Matriz-Backend.md). La instrucción «continua» habilitó el siguiente rechazo individual; no se ejecutaron solicitudes válidas de alta ni se modificó React.

## Entrada y comportamiento contrastado

El arnés reutiliza la entrada privada del caso Ambos, comprobando su hash, y omite únicamente el expediente647, además de asignar un asunto técnico único. Conserva la referencia válida2600576700082 y el trámite295, cuya configuración backend exige expediente. `ValidarExpedienteRelacionadoAntesDelAltaAsync` rechaza antes de validar relacionados, resolver modalidad documental o persistir. Este caso no acredita las otras ramas de rechazo.

La API completa se ejecutó en Production con autenticación real y las bases DA/WF de pruebas existentes. Se inspeccionaron el controller, servicio, catálogo de expediente y resolvedor de modalidad; no se modificó código productivo. El controller conserva HTTP400 para `success=false`; la factory mantiene `message` igual al mensaje funcional, `data=null`, código público, diagnóstico permitido y RequestId.

```powershell
node Tools/e2e-agent/run-scrum485-modalidad-negatives.cjs --case expediente-obligatorio-ausente --current-test-db --live --authorize-one-rejection
```

## Resultado observado

| Comprobación | Resultado |
|---|---|
| POST de radicación | Un intento; HTTP400, `RADICACION_EXPEDIENTE_REQUIRED` |
| Mensaje funcional | El trámite exige seleccionar un expediente relacionado. |
| Diagnóstico Production | Stage=`validation`, Operation=`validar-expediente-radicacion`, código/detalle controlados |
| Correlación | RequestId idéntico en respuesta y log; duración56ms, actor Gestión141 |
| Persistencia | Cero altas encontradas por marcador; consecutivos intactos y mismo hash de capturas DA/WF antes/después |
| Captura | Conteos de seis tablas DA y tres WF; filas de referencias, expediente647 y registros0135–0138; tres grupos de filas WF |
| Fixtures anteriores | DA307–310 conservan estado1 y tareas1120–1123 |
| Comprobaciones automáticas | 16 aprobadas; cero fallidas |
| Reenvío | Guarda `COMPLETED`; invocación posterior rechazada antes de consultas/login/POST, con cero intentos |

Los informes sanitizados y hashes están en [el resumen de la ejecución](Evidencias/rq28-e2e-negativa-expediente-resumen.json). Se conserva también el preflight de ocho controles. El primer intento live falló antes del POST: el proveedor Windows EventLog produjo acceso denegado al atender el sondeo de Kestrel. Se repitió fuera del sandbox con autorización de ejecución y sin alterar código/configuración de aplicación. El intento fallido no se declara aprobado. No se publican request/respuesta privados, credenciales ni logs crudos.

## Alcance de la evidencia y pendientes

Este rechazo complementa ERR-01/02/04/05/06/07/08 del alcance del alta. No inyecta fallos de proveedor ni demuestra propagación de causa o rollback secundario; esas pruebas tienen evidencia propia en45. Los hashes de las ocho entradas vigentes de `apiErrorReview` se comprobaron sin diferencias. Los ensamblados de Services/Repository coinciden entre API, repositorios y proyecto de pruebas; se registran hashes de fuentes y HEAD, sin afirmar que todo el árbol de trabajo esté confirmado en commits.

La revalidación LEG de esta retoma detectó133 miembros y dos hallazgos sobre un miembro adicional: `RadicationCompletionPolicyService.Fail93ure` en `MiApp.Services/Service/Radicacion/Terminar/RadicationCompletionPolicyService.cs`. El diff local cambia solo la declaración histórica `Failure`, mientras trece llamadas conservan `Failure`. Faltan XML y revisión semántica; el resultado global es `failed`. No se modificó ese archivo ajeno al alta. La E2E utilizó DLL existentes, no una reconstrucción desde ese cambio local; no acredita compilación del árbol actual. Los132 miembros anteriores no presentan hallazgos en esta ejecución. El [reporte de revisión de la retoma](Evidencias/rq28-revision-retoma-negativa.json) conserva el fallo y la validación DOC posterior; la evidencia histórica de45 permanece intacta.

La tarea30.13 conserva pendientes los demás negativos RQ-28 y la aceptación/interfaz que corresponda. Las tareas30.8–30.11 siguen detenidas por la restricción de no modificar React. La revisión incremental30.16, la integración20.5 y publicación/entrega10.5–10.6 continúan pendientes. No se repiten las cuatro altas positivas ni se mueven sus estados. La validación DOC posterior se registra separadamente; su PASS es estructural y local.

## Corrección posterior del error de nombre

Tras la solicitud del usuario de revisar `RadicationCompletionPolicyService.cs`, se restauró únicamente la declaración `Fail93ure` a su nombre original `Failure`, coincidente con sus trece llamadas. La comprobación `git diff --exit-code` del archivo queda sin diferencias respecto a HEAD de Services. No se cambió la factory ni el contrato de errores. Al quedar restaurado el archivo histórico, no se incorpora un nuevo miembro productivo ni se exige renombrar el código intacto.

`dotnet test` con filtro `FullyQualifiedName~RadicationCompletionPolicyTests`, sin restore y con compilación, terminó con13aprobadas, cero fallidas y cero omitidas. LEG `-Verify` volvió a pasar con132miembros y cero hallazgos. El reporte fallido anterior permanece como captura histórica; el estado vigente se registra en [corrección del nombre](Evidencias/rq28-correccion-failure.json), con resultados y hashes. Esta corrección no completa las nueve tareas pendientes ni publica el cambio.
