# SCRUM-485 — Corrección de la fecha de auditoría del alta

Retoma autorizada después del [diagnóstico de registros y consumidores](14-Auditoria-Tablas-Legacy-Vs-Moderno.md). Este documento describe únicamente la corrección de auditoría; el marcador Workflow conserva una dependencia separada en [16-Dependencia-Marcador-Con-Terminacion.md](16-Dependencia-Marcador-Con-Terminacion.md). No sustituye los resultados históricos por resultados de código posterior.

## Problema y comportamiento corregido

`ra_log_respuesta_radicado.HORA_REGISTRO` es varchar. El legado guarda fecha y hora completas y sus métodos `Lista_gestion_solicitud` / `Retorna_log_respuesta_radicado` seleccionan directamente ese campo como `FECHA` / `FECHA_REGISTRO`. El builder moderno escribía únicamente `HH:mm:ss`; disponer de la fecha en DATE_TRANS no reparaba la proyección del listado.

`RegistroLogRespuestalBuilder.ConstruirAuditoriaInicialRespuesta` ahora convierte el instante operativo ya recibido a `yyyy-MM-dd HH:mm:ss`, con `CultureInfo.InvariantCulture`. No obtiene otro reloj para esa columna ni cambia el significado de DATE_TRANS, la identidad del actor, desc_op o CAMPOS. Se conserva el fallback existente para construcciones aisladas sin fecha recibida. No se actualizan auditorías anteriores.

| Repositorio | Ruta relativa | Miembro | Cambio |
|---|---|---|---|
| MiApp.Repository | Repositorio/Radicador/Tramite/RegistroLogRespuestalBuilder.cs | ConstruirAuditoriaInicialRespuesta | Fecha y hora completas en HORA_REGISTRO; XML de interfaz e implementación actualizado. |
| DocuArchiCore | tests/TramiteDiasVencimiento.Tests/Radicacion/Tramite/AltaRadicacionDatosInicialesTests.cs | AuditoriaConservaFechaCompletaEnLaColumnaQueElLegadoProyectaComoFecha | Interpreta la columna directamente, sin reconstruir otras columnas; tres casos próximos a medianoche y cambio de año. |
| DocuArchiCore | Tools/e2e-agent/run-scrum485-audit-date.cjs | verificarRegistro / ejecutarAltaComparable | Nueva versión del arnés: conserva el anterior y verifica fecha completa y la proyección SQL directa de auditoría. |

## Pruebas ejecutadas

La nueva prueba se ejecutó antes de corregir producción: tres casos fallidos, cero aprobados y cero omitidos. Fallaban al interpretar directamente las horas sin fecha.

Después de aplicar el cambio se reconstruyeron los proyectos y se ejecutó la selección de `AltaRadicacionDatosInicialesTests`, `RegistrarRadicacionEntranteRepositoryTransactionTests` y `WorkflowTerminationPreparationResolverTests`: **59 aprobadas, cero fallidas y cero omitidas**. Se verifican además rollback, registros y la dependencia actual de terminación. No se suman las pruebas de ejecuciones anteriores como si fueran nuevas.

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "(FullyQualifiedName~AltaRadicacionDatosInicialesTests|FullyQualifiedName~RegistrarRadicacionEntranteRepositoryTransactionTests|FullyQualifiedName~WorkflowTerminationPreparationResolverTests)" --logger "trx;LogFileName=auditoria-fecha-verde.trx" --results-directory .tmp/scrum485-auditoria-correccion/test-results
```

El primer intento de reconstrucción quedó impedido por escritura restringida de la DLL del repositorio hermano; se repitió con permiso fuera del sandbox. Ese intento no se clasifica como fallo funcional de la corrección.

## E2E real de la corrección

```powershell
node Tools/e2e-agent/run-scrum485-audit-date.cjs --live --current-test-db --positive --release-previous-owned-fixture
```

El arnés utiliza API completa Production, login/JWT y DA/WF actuales, sin Docker. Reutiliza la entrada comparable ya documentada. Antes de liberar el contexto, exige que el único activo sea nuestro fixture 0102 (estado 276/tarea 1093) y que sus ocho grupos de filas coincidan con la captura privada anterior; si cambió, se detiene. La transición a pendiente ocurre exclusivamente mediante el endpoint existente autorizado. No libera un histórico ni otro activo para crear un caso.

La comprobación nueva ejecuta `SELECT HORA_REGISTRO AS FECHA_REGISTRO` de la auditoría de la alta recién creada y exige fecha y hora completas iguales al instante operativo de su plantilla. El resultado original de 0101/0102 se conserva como antecedente anterior a la corrección. El intento inicial bajo sandbox no arrancó correctamente la API y no creó registros; la evidencia de la repetición se registra separadamente al finalizar.

El arnés sigue haciendo explícito el hallazgo abierto del marcador de Radicación. Verificar su valor actual no certifica su compatibilidad con ENLASE ni la terminación futura.

## Contratos, reglas y entrega

No cambia endpoint, DTO, serialización HTTP ni manejo de errores. Se conserva la revisión ERR-01..08 de los caminos existentes únicamente donde sus fuentes, pruebas y resultados sigan coincidiendo por hash; no se atribuye a esta corrección una nueva migración de errores. La cadena de errores, el rollback y la sanitización no se modifican.

Se aplica LEG-01..08 al miembro productivo y a su declaración de interfaz. La firma pública se conserva; el nombre español y los parámetros XML describen el mismo contrato, y la revisión semántica observa el formato completo y el uso del instante compartido. El inventario conserva 370 símbolos y cuatro diagramas con firmas intactas. DOC-01..08 se vuelve a ejecutar localmente; no se añaden tareas a CI ni se declara fidelidad completa por el PASS estructural.

El marcador inicial no está corregido por este cambio. La aprobación integral, publicación y merge permanecen detenidos hasta resolver y probar su dependencia con terminación y los demás pendientes del SCRUM.


## Resultado real registrado

La E2E creó **2600456700103**, registro 996, estado DA 277 y tarea 1094, conservado activo (estado 0). Se aprobaron **20 comprobaciones**, cero fallidas. La proyección directa HORA_REGISTRO AS FECHA_REGISTRO devolvió **2026-11-02 18:35:39**, igual al instante operativo de plantilla. Otro POST quedó rechazado por activo existente.

El fixture propio 0102 pasó de activo a pendiente mediante API después de verificar que no cambió desde su captura anterior; 0101 continúa como antecedente pendiente. El hash de las ocho tablas del histórico 0100 coincide antes/después. No se modificaron sus registros ni las auditorías anteriores. Persisten siete diferencias residuales clasificadas y el hallazgo funcional de marcador; el estado del arnés conserva passed_core_checks_with_comparison_differences.

Evidencias: [corrección y pruebas](Evidencias/correccion-fecha-auditoria-2026-11-02.json), [E2E real](Evidencias/e2e-fecha-auditoria-completa-2026-11-02.json) y [revisión LEG](Evidencias/legibilidad-fecha-auditoria-2026-11-02.json). La lectura comparativa exhaustiva cubre el nuevo registro contra 0100 con ocho grupos/171 columnas. No se declara el marcador resuelto ni el Prompt 18 implementado.
