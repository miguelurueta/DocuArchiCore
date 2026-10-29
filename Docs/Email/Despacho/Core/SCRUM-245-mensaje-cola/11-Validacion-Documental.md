# Validación documental SCRUM-245 — 2026-10-28

Se revisó la implementación existente antes de documentarla. Alcance: seis repositorios, 63 tipos y 607 símbolos explícitos; ocho diagramas Mermaid y diez casos de uso. La ampliación textual descrita al final agrega un noveno archivo requerido. La cobertura funcional está delimitada en [09-Alcance-y-Casos-De-Uso.md](09-Alcance-y-Casos-De-Uso.md); los modelos de frontera y métodos ajenos al flujo no se declaran funcionalmente cubiertos.

## Archivos de documentación y discrepancias corregidas

| Archivo / conjunto | Cambio |
|---|---|
| 01-Resumen.md, 02-Cambios-Tecnicos.md, 03-Arquitectura.md | Sustituyen la descripción del Worker futuro y broker externo pendiente por las implementaciones local/Azure, consumidor, handler, recuperación y proveedores existentes. Corrigen el enlace .txt que apuntaba a un archivo ausente. |
| 06-Observabilidad.md, 07-Metadata.md, 08-Azure-Integracion.md | Distinguen etiqueta de telemetría, nombre lógico y cola física; documentan DLQ estándar, parámetros utilizados y opciones sin efecto. Precisan ACK tras persistencia, credenciales, remitente del Outbox y limitación de aceptación ACS. |
| 07-Inventario-Tecnico.md | Tablas de endpoint, clases/interfaces, servicios/repositorios, métodos, constructores, funciones locales y propiedades; DTOs con nulabilidad, required y validaciones. Rutas relativas por repositorio. |
| 09-Alcance-y-Casos-De-Uso.md | Actores, precondiciones, flujos, alternativas, errores, resultados y métodos de UC-01 a UC-10; convención de símbolos; exclusiones y límites. |
| review-scope.json | Inventario explícito de fuentes/tipos incluidos y nivel de revisión. |
| diagram-contract.json | Firmas esperadas, identidades CLR completas, relaciones y referencias de cada diagrama. No se regenera automáticamente al validar. |
| Diagramas/01-Casos-De-Uso.md a 08-Configuracion.md | Trazabilidad a archivos, participantes clasificados, llamadas con firmas exactas, condiciones de error, replay, reserva, recuperación, cuarentena y settlement. |
| 05-Pruebas.md | Añade esta ejecución documental y conserva las evidencias funcionales anteriores como historial. |

Otras precisiones verificadas: ENVIANDO en la respuesta HTTP inicial no sustituye PUBLICADO persistido; PUBLICADO no participa en recuperación; ENVIANDO vencido pasa a ENVIO_INCIERTO sin republicar. El registro legado conserva su propio contrato sin cola ni selección empresarial. La consulta interna no es un GET y no aplica la misma restricción de alias que el despacho. ACS no traslada los nombres visibles persistidos al EmailMessage actual. Certimail sigue bloqueado. QueueHealthCheck no sondea red ni tiene un endpoint registrado en este módulo. EMAIL_PROCESS_NOT_FOUND sigue mapeándose a 500; se documenta, sin alterar lógica.

Los informes de revisión funcional anteriores no se reescriben como si hubieran inspeccionado este nuevo conjunto documental. Esta revisión no aprueba publicación ni modifica el estado de los tres Outbox históricos pendientes de disposición operativa.

## Prueba automática y criterio de fallo

Se reutilizó `tests/EmailRepository.Tests/Scrum244DocumentationContractTests.cs`: su nombre conserva el origen histórico, pero la teoría Required_diagrams_match_compiled_symbols_and_mermaid_grammar valida tanto SCRUM-244 como SCRUM-245. La prueba anterior de SCRUM-242 también se conserva dentro del filtro de documentación.

El contrato de SCRUM-245 compara los 596 símbolos esperados con metadatos de los proyectos reales; el controlador y el módulo DI se compilan como fuentes vinculadas en el proyecto de pruebas. Roslyn verifica declaraciones/namespace, archivos de partials y funciones locales. Las firmas legibles incluyen parámetros, tipos, orden, retorno, nulabilidad, genéricos, ref/out y opcionalidad. Para métodos, constructores y propiedades se conserva además identidad CLR con nombres completos: dos tipos homónimos de namespaces distintos no se consideran equivalentes. Hay una regresión específica para esta distinción, además de pruebas de propietario, parámetro, retorno, método inexistente y sobrecargas.

La lista obligatoria de archivos está fijada en la prueba, independientemente de los diagramas encontrados: 01-Casos-De-Uso, 02-Secuencia, 03-Estados, 04-Clases, 05-Flujo-Tecnico-Completo, 06-Recuperacion, 07-Proveedores y 08-Configuracion, todos .md. El parser Node usa Mermaid 11.12.0 y JSDOM ya fijados en la infraestructura existente. Comprueba sintaxis real, AST, nodos implícitos, clasificaciones, firmas de llamadas y relaciones declaradas. No basta incluir una palabra `mermaid` o buscar nombres con expresiones regulares.

Los errores identifican diagrama/archivo, símbolo y motivo. La prueba falla por archivo ausente incluso si se borra su entrada del manifiesto; por sintaxis inválida; por símbolo inexistente o propietario/firma/relación inconsistente; y por símbolos implementados no inventariados dentro del alcance explícito. Solo actores externos y conceptos identificados según la convención quedan excluidos de resolución como código. Los estados VARCHAR son conceptos y sus transiciones requieren revisión de comportamiento manual; no se demuestra su semántica mediante el parser.

**La validación estructural no demuestra por sí sola la fidelidad completa del comportamiento ni la cobertura de todos los casos de uso.** Node comprueba diagramas contra el contrato; la prueba .NET comprueba el contrato contra el código. Ejecutar únicamente Node no sustituye la comprobación compilada.

## Comandos y resultados ejecutados

Desde la raíz de DocuArchiCore, con los repositorios hermanos y dependencias existentes disponibles:

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter FullyQualifiedName~DocumentationDiagramsContractTests --verbosity quiet --logger "trx;LogFileName=scrum245-documentation.trx" --results-directory .tmp/scrum245-documentation-results
npm.cmd --prefix Tools/documentation-tests test
node Tools/documentation-tests/validate-diagrams.mjs Docs/Email/Despacho/Core/SCRUM-245-mensaje-cola
```

| Ejecución | Resultado |
|---|---|
| Contratos compilados de documentación | 9 aprobadas, 0 fallidas, 0 omitidas. Incluyen los dos alcances de la teoría, regresiones estructurales y la prueba conservada de SCRUM-242. |
| Node: pruebas negativas y sintaxis YAML de workflows | 16 aprobadas, 0 fallidas, 0 omitidas. Incluyen nueve mutaciones de SCRUM-245. |
| Mermaid y clasificación de SCRUM-245 | 8 diagramas requeridos aprobados; también se ejecuta desde la prueba .NET. |
| Restricción de no modificar aplicación | 62 fuentes de aplicación del manifiesto funcional anterior conservan sus SHA-256. Los cambios actuales son documentales, de pruebas y de CI. |

La extracción previa con SCRUM245_EXPORT_SYMBOLS=1 fue **generación de inventario**, no validación: ese modo retorna antes de comprobar el contrato. Las ejecuciones aprobadas se hicieron sin esa variable. El último contraste compilado reutilizó el ensamblado previamente compilado mediante --no-build; se ejecutó después de regenerar el contrato. No se atribuye a esta revisión una nueva ejecución de la suite funcional completa ni pruebas externas de Azure/HTTP/ACS. Las advertencias NuGet preexistentes no se corrigieron cambiando dependencias en esta tarea.

Evidencia: [TRX](Evidencias/scrum245-documentation-2026-10-28.trx), [salida Node](Evidencias/scrum245-documentation-node-2026-10-28.log), [registro estructurado](Evidencias/scrum245-documentation-review-2026-10-28.json). Los resultados se refieren al árbol local, no a commits finales publicados.

## Integración en CI y reproducción

`.github/workflows/reusable-multirepo-backend-build.yml` ejecuta el paso de documentación para los perfiles backend/docs. `Tools/documentation-tests/test-reconstructed-workspace.ps1` ahora copia también el alcance SCRUM-245 al workspace reconstruido, instala las dependencias con npm ci, ejecuta las pruebas Node y el mismo filtro de contratos .NET en Release. De esta forma una eliminación en la documentación presentada no sobrevive como archivo viejo de una reconstrucción anterior.

Se modificaron únicamente ese nombre de paso, la inclusión del directorio SCRUM-245 en el staging y las pruebas/validador existentes. No se agregaron dependencias ni se reemplazó el pipeline. YAML fue validado por las pruebas Node. Para preparar otra máquina se requiere el SDK .NET del repositorio, Node y `npm.cmd --prefix Tools/documentation-tests ci`; ese comando de instalación no se presenta aquí como una ejecución de pruebas.

La ejecución remota del workflow y la reconstrucción integrada sobre SHA finales **no se ejecutaron en esta revisión local**. Siguen pendientes de los commits/manifiesto/PR finales. No hay aprobación de CI remota, push, merge, despliegue ni cierre Jira.

## Pendientes de validación

- Entrega final de ACS, autorización real de dominio/remitente e idempotencia del proveedor: no demostradas por las pruebas de documentación ni por mocks SDK.
- Certimail: falta contrato oficial; no se documenta como integración operativa.
- Webhooks, evidencias, administración/reproceso DLQ, autenticación global y motor SQL compartido: fuera de revisión funcional; sus miembros de frontera se identifican sin declarar cobertura completa.
- Revisión/CI remota sobre commits finales y disposición de los tres EN_COLA históricos antes de activar Workers: pendientes operativos/de entrega.

El E2E HTTP de otra empresa sigue excluido por decisión explícita del usuario y no es bloqueante. Heartbeat y exactly-once no están implementados ni se afirman como garantías.

## Ampliación: esquema técnico en texto — 2026-10-28

Se agregó [Diagramas/05-Flujo-Tecnico-Completo.txt](Diagramas/05-Flujo-Tecnico-Completo.txt), UTF-8 con BOM para lectura correcta de cajas y acentos en Windows PowerShell. Contiene 18 bloques principales del recorrido HTTP, decisiones SÍ/NO, validaciones, reglas por proceso, filtros, selección empresarial, replay, carrera por clave, transacción, publicación, respuesta y catálogo de salidas HTTP. Identifica cancelación, rechazos previos del host no verificados y continuación asíncrona aparte. No inventa decisiones por rol ni salidas 403/404 en el controlador.

El esquema añade 45 referencias a firmas existentes del mismo inventario compilado, sin ampliar los 61 tipos ni modificar lógica. Se inspeccionó adicionalmente el camino transaccional en DapperCrudEngine.Dispatch.cs y DapperCrudEngine.Transactions.cs; sus códigos internos se distinguen del mapeo HTTP. Esto no constituye revisión general del motor compartido.

El .txt es requerido tanto en el manifiesto como en las listas independientes de la prueba .NET y Node. Se comprueban su presencia, marcadores de cajas/decisiones y firmas textuales contra el contrato compilado; no se presenta esa comprobación como un parser formal de todos los flujos de texto. Dos regresiones adicionales rechazan archivo ausente y firma alterada. El mismo paso de CI existente ejecuta la ampliación.

Resultado posterior: **9 pruebas .NET y 18 pruebas Node aprobadas, 0 fallidas, 0 omitidas**. Nueve archivos requeridos: ocho Mermaid y un esquema textual. No se reejecutó la suite funcional ni CI remota.

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter FullyQualifiedName~DocumentationDiagramsContractTests --verbosity quiet --logger "trx;LogFileName=scrum245-technical-flow.trx" --results-directory .tmp/scrum245-technical-flow-results
npm.cmd --prefix Tools/documentation-tests test
```

Se compiló la prueba antes de ejecutar; el último contraste del texto con BOM reutilizó ese ensamblado con --no-build. Evidencia de esta ampliación: [TRX](Evidencias/scrum245-technical-flow-2026-10-28.trx), [Node](Evidencias/scrum245-technical-flow-node-2026-10-28.log), [registro y huellas](Evidencias/scrum245-technical-flow-2026-10-28.json). La evidencia anterior de 16 pruebas Node se conserva como ejecución inicial, no como el resultado más reciente.


Integracion de publicacion sobre main (2026-10-28): se preservan la sobrecarga obsoleta sin empresa (rechazada con empresa cero), el parametro opcional ct y EMAIL_COMPANY_REQUIRED como codigo publico existente. El motor transaccional es DapperCrudEngine.Dispatch.cs de main; los informes de la revision local previa conservan su snapshot historico. Inventario vigente: 63 tipos / 607 simbolos. Ver 12-Publicacion.md para el estado real de PR, CI y revision ERR-01..ERR-08.
