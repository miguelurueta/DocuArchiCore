# Pruebas SCRUM-453

Estado: 264 pruebas StorageProcessing y5 de regresión histórica correctas, sin fallos ni omisiones; once casos E2E y tres flujos correctos con API/DB/proveedores reales. [Batería264](Evidencias/backend-264.json), [adaptador histórico](Evidencias/agentcontext-5.json), [E2E por caso](Evidencias/E2E/resultado.json) y [legibilidad126 miembros](Evidencias/legibilidad-backend.json). Reconstrucción y controles finales de publicación se registran por separado.

## Cobertura E2E aprobada

El usuario aprobó cobertura trazable de los 11 endpoints en tres flujos reales: política/pausa (3), operaciones durables (6) y almacenamiento → extracción → consulta autorizada (2). [Matriz por endpoint](Pruebas/Matriz-E2E.md): E2E-01..11, resultados esperados, alternativas, controles comunes y evidencia exigida. Los once casos y los tres flujos se ejecutaron y aprobaron; la aprobación del diseño se conserva separada de este resultado runtime.

La evidencia inicial `Evidencias/refinamiento.json` conserva el estado histórico anterior a esta aprobación. La ampliación de cobertura y el nuevo desglose de tareas se registran por separado en `Evidencias/aprobacion-plan-e2e.json`; ninguna de las dos constituye un resultado runtime de las APIs pendientes.

## Inventario y decisión

Se ejecutó e2e:inventory con scope DocumentProcessing: 305 hallazgos, 10 referencias live_e2e. Es un inventario de fuentes, no pruebas aprobadas. Resultado y hashes: [refinamiento](Evidencias/refinamiento.json).

Se reutilizó y amplió el recorrido de Tools/e2e-agent/run-scrum452-live.cjs en run-scrum453-live.cjs: host real Production, JWT, almacenamiento, MySQL y proveedores OCR/Office reales con fixtures y bases aisladas. Se agregaron consulta HTTP autorizada, revocación, cruce de bases/gabinetes, frescura con OCR apagado y workers detenidos. El runner451 escribe en la base configurada; no ejecutarlo sin aislamiento. El llamado E2E308 ejecuta pruebas focales/inspección de código; no sustituye recorrido vivo. Los tests focales identifican sus dobles; no se confunden con integración real.

## Baseline previo

Antes del inicio se ejecutó SCRUM-452: 3/3 (PDF escaneado, PDF textual y DOCX), originales intactos, sin jobs duplicados y base propia eliminada. Esa ejecución no incluye las nuevas consultas453. Recibo local: .tmp/ocr-baseline/baseline-20261128204131643-da2386/execution.json.

## Verificación de planificación ejecutada

- OpenSpec strict: válido.
- PR Composition Strategy: válida; multi_repo_compatible_sequence, seis repos y full_reconstruct final.
- Prompt-review: exit0, sin blockers, con LEG_SCOPE_REVIEW_REQUIRED revisado manualmente como alcance C# productivo. Solo revisión textual.
- Jira: criterio de salida del núcleo y LEG sincronizados conservando descripción; hash de fuente en evidencia.

## Verificación final registrada

La batería de269 pruebas incluye contratos, dobles focales, integración MySQL5.1, archivos reales de prueba, Kestrel/JWT/serialización Production y regresión de jobs/almacenamiento/AgentContext. Tras ajustar el mensaje de validación por operación se reejecutaron [34 pruebas HTTP](Evidencias/http-final-34.json), incluidas nueve de compatibilidad histórica, todas correctas; esta repetición no se suma como cobertura distinta. Los niveles se identifican en cada test y no sustituyen el E2E externo. Una ejecución conjunta anterior presentó un fallo histórico por base temporal eliminada; se conservó el resultado local y se reejecutaron las cinco pruebas del adaptador en un proceso separado, todas correctas. No se presentó un skipped como éxito.

El E2E usa fixtures sintéticos reproducibles: PDF escaneado, PDF textual y contenedor DOCX de prueba extraído por el proveedor existente. No copia documentos, usuarios ni texto de la base de negocio. Cada caso conserva expected/observed, aserciones, actor/ámbito sintéticos, referencias HTTP/requestId, tiempos y comprobaciones durables. El resultado registra hashes de runner/helpers/código/ensamblados y originales. La base y el directorio temporal del almacenamiento se eliminaron en finally; los artefactos sintéticos y logs privados del host se conservan bajo .tmp como evidencia local y no se publican logs crudos.

F-01 verifica política/herencia/pausa, dos competidores HTTP con la misma revisión, una auditoría ganadora, perfil inválido sin escritura, autorización y ausencia de despacho bajo pausa. F-02 verifica intenciones, replay/conflictos, backfill pausado, checkpoint con avance tras reinicio y retry. F-03 verifica los tres formatos, paginación/total, comodines literales, revocación con el mismo JWT, otro gabinete/base, versión sustituida y lectura con todos los gates apagados.

E2E-06 provoca un timeout suspendiendo temporalmente un OCR hijo de la API aislada. CIM acredita PID/binario, excluye probes de versión y el helper libera la suspensión de forma acotada. No modifica estados ni snapshots para fabricar el fallo. Se observó CTX_HIST_OCR_TIMEOUT y el mismo job terminó ready en intento2 con el mismo selected_config_json. Un replay posterior a reemplazo físico conservó la operación original. [Correcciones encontradas por E2E](Evidencias/Correcciones-E2E.md).

Los tiempos corresponden al dataset aislado observado. Una búsqueda real con MaxDocuments=1 sobre tres candidatos devolvió400 sin página parcial. Los presupuestos por defecto son restricciones de diseño, no una medición de capacidad productiva.

Comandos de pruebas ejecutados:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~StorageProcessing --no-restore --artifacts-path .tmp/scrum453-implementation/artifacts -property:UseAppHost=false --logger "trx;LogFileName=contracts-and-migration.trx" --results-directory .tmp/scrum453-implementation/results -nologo -verbosity quiet
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~AgentContextHistoricalHttpTests --no-restore --no-build --artifacts-path .tmp/scrum453-implementation/artifacts -property:UseAppHost=false --logger "trx;LogFileName=contracts-and-migration.trx" --results-directory .tmp/scrum453-implementation/results -nologo -verbosity quiet
node Tools/e2e-agent/run-scrum453-live.cjs --live
```

Los tests SQL requieren SCRUM450_TEST_ADMIN_CONNECTION/SCRUM430_TEST_ADMIN_CONNECTION locales en memoria; no guardar credenciales en evidencia. El runner E2E toma una conexión localhost configurada y crea bases GUID propias. CIM requirió ejecutar fuera del sandbox; nunca se detuvo la API del usuario.

Para preparar referencias semánticas locales con ensamblados ya compilados y validar documentación:

```powershell
node Tools/documentation-tests/prepare-scrum453-references.cjs
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/documentation-local.json
```

Las DLL resuelven tipos compatibles; el inventario documenta completos los26 archivos fuente declarados. DOC acredita correspondencia estructural, no ejecución funcional. No se añaden jobs de CI. La reconstrucción final y revisión arquitectónica requieren evidencia propia antes de publicar.

## CI de los satélites

Los cinco PR de implementación pasaron sus checks reales y se integraron en orden de dependencias. [Resultados y merges](Evidencias/ci-satelites.json). Models y DTOs reutilizan ahora el acceso CI público existente con github.token tras detectar un secreto antiguo en checkout; [corrección y validación YAML](Evidencias/correccion-ci.json). No se añaden jobs. Los26 archivos C# y las pruebas/runners mantienen los bytes de la ejecución funcional aprobada. La integración final del coordinador se acredita con manifiesto propio de siete SHAs y su ejecución CI.

## Integración final del coordinador

[CI inmutable y merges](Evidencias/ci-final.json): backend, documentación y e2e-node correctos sobre siete commits fijados; el gate inmutable aprobó la unidad antes del merge de PR800. El job Email condicional no ejecutado se conserva como skipped. El seguimiento se realizó en solo lectura para mantener estable la rama durante la validación. Los repos se comprobaron privados al cerrar la integración; archivo/Jira/entrega final tienen verificación posterior.

## Cierre verificado

[Archivo remoto, Jira y entrega local](Evidencias/cierre-verificado.json) comprobados después de los merges. Las46 tareas se completaron; la confirmación terminal se registra después de ejecutar su acción. Los siete repos se verificaron privados. La entrega final se vuelve a comprobar sobre main tras incorporar este registro documental.

## Corrección documental posterior

La revisión posterior confirmó omisiones de contenido aunque el cierre anterior hubiera pasado el validador estructural. Se corrigieron contratos/guía frontend, fichas funcionales, persistencia/DI/despliegue y diagramas. [Hallazgos y límites](Evidencias/Correccion-Documental.md), [resultado nuevo](Evidencias/correccion-documental.json) y [tabla legible por endpoint E2E](Pruebas/Resultados-E2E.md).

Validaciones de la corrección: DOC local con Refresh sobre26 archivos/522 símbolos y seis diagramas, ejemplos JSON y correspondencia de campos de once DTOs de salida,126 fichas y enlaces relativos. El ejemplo cliente-storage.ts se comprueba con node --check (sintaxis, no compilación tsc ni UI). Los reportes actuales se conservan separados de los históricos. No se reejecuta la batería runtime por editar únicamente documentación y no se añaden jobs CI.

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/documentation-local.json -Refresh
node --check Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Contratos/cliente-storage.ts
node Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Evidencias/verificar-contenido.cjs
```

La ampliación de integración individual añade11 documentos y un índice trazado a acciones/DTOs/casos. El mismo verificador comprueba correspondencia uno a uno con las once rutas, sus firmas y campos de respuesta; el nuevo resultado DOC y de contenido se conservan en [integracion-por-endpoint.json](Evidencias/integracion-por-endpoint.json). No se modifica la evidencia runtime histórica.

La ampliación de diagramas exige cuatro vistas por cada ruta,44 en total, además de los seis generales. El índice de diagramas, diagram-contract.json y requiredDiagrams registran cada archivo de forma independiente. DOC con Refresh valida los50 Mermaid, sus nodos/categorías, firmas y relaciones de constructor/implementación. El verificador complementario exige cobertura11×4 y enlaces desde cada guía. [Matriz](Integracion/Diagramas/README.md) y [evidencia de esta ampliación](Evidencias/diagramas-por-endpoint.json). Los estados de lectura son proyecciones/respuestas, no transiciones durables ejecutadas por GET; los POST terminan en aceptación HTTP y separan el trabajo posterior del worker. No se ejecutan backend/E2E al añadir estos diagramas.

Se declaran PolicyRepository y PolicyResolver previos como fuentes de contexto para esa revisión, de modo que el digest también detecte cambios allí. Se exportó un inventario independiente y se contrastaron los522 símbolos: ninguna diferencia estructural respecto al alcance anterior. Exportar no constituye PASS; después se ejecuta DOC con Refresh sobre el conjunto final y el digest actualizado. La comparación de hashes confirma por separado que las26 fuentes documentadas no cambiaron.

## Maqueta React de administración de almacenamiento

La maqueta posterior se verifica con TypeScript estricto y recorridos de Chromium sobre HTML autónomo. Usa componentes reales AppButton/AppInputSelect/AppModal/AppTabs/AppDataTableMui del frontend, fixtures sintéticos y backend de demostración en memoria. Es verificación de diseño/interacción y responsive, no E2E del servidor ni seguridad real de permisos. Fuentes, dependencias, comandos, capturas y límites en [Maqueta/README](Maqueta/README.md) y [procedencia](Maqueta/Evidencias/procedencia-maqueta.json). No cambia las269 pruebas backend ni los once E2E históricos.

```powershell
node Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Maqueta/generar-maqueta.mjs
node Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Maqueta/verificar-maqueta.mjs
```
