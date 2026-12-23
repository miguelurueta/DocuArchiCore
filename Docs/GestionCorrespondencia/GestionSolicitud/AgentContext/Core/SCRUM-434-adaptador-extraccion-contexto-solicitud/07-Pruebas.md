# Pruebas ejecutadas SCRUM-434

Regresión final: **201 aprobadas, 0 fallidas, 1 omitida**. La omitida es la guarda de integración MySQL genérica, que no se acredita como aprobada. El subconjunto nuevo tiene **34 aprobadas** y está incluido en la regresión; no sumar conteos. TRX en [Pruebas-Locales](Evidencias/Pruebas-Locales/resultados.json).

## E2E real reutilizada

Comando ejecutado:

```text
node Tools/e2e-agent/run-scrum434-existing-results.cjs --live --authorized-existing-data --revocacion-reversible --authorized-reversible-source-changes
```

Corrida final: [resultado real](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/resultado.json). Se reutilizan login/cliente SQL/fixtures/composición/frame existentes de SCRUM-433 y runners 495/509; no hay mocks ni JWT sintético. API local en Production acredita contexto por login normal; la lectura preparada se ejecuta en la composición productiva .NET contra MySQL real. No se acredita integración HTTP preparada futura.

| Escenario real | Resultado | Documentos | Fragmentos | Caracteres | Estado | Jobs nuevos |
|---|---|---|---|---|---|---|
| office | passed | 1 | 1 | 2717 | ready | 0 |
| ocr-multipagina | passed | 2 | 5 | 10906 | ready | 0 |
| multiarchivo | passed | 2 | 4 | 1051 | partial | 0 |
| office-fallido | passed | 1 | 0 | 0 | failed | 0 |
| resultado-ausente-excluido | passed | 2 | 0 | 0 | partial | 0 |

OCR: documentos 9701/9702, 1+4 páginas; cinco fragmentos y 10906 caracteres completos según oráculo. Multiarchivo: documentos 8258/8259, cuatro fragmentos/1051 caracteres, partial por cobertura común incompleta. Office: documento8019. Los escenarios fallido/excluido conservan cero fragmentos y no inician extracción.

Workflow contexto39 y Gestión de Respuesta contexto46 compartieron versión, extracción, IDs y texto de los cinco fragmentos OCR. Evidencia: [resultado OCR](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/resultado.json), [segunda salida](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/salida-contexto-compartido.json). Cada entrada se autorizó por separado; la segunda incluye idRespuestaRadicado613 y WF9/tarea832 con workflowAccessMode null.

Se provocó una revisión concurrente mediante el indexador productivo: SOLICITUD_CONTEXTO_REVISION_CONFLICTO descartó la salida. Una referencia de otro documento se rechazó con STORAGE_PROCESSING_PREPARED_REFERENCE_INVALID. En multiarchivo se revocó temporalmente CONSULTA_IMAGEN de DA8/CORRESPO de1 a0: SOL_CTX_FORBIDDEN; finally restauró1 y se verificó. [Restitución real](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/multiarchivo/restitucion-permiso.json). No se cambiaron permisos para hacer pasar una prueba positiva.

## Entradas, salidas y tablas comprobables

- [Entrada real del adaptador OCR y segundo contexto](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/entrada-adaptador.json).
- [Salida real OCR, copia publicable](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/salida-adaptador.json).
- [Oráculo SQL por fragmento: página, longitud, texto íntegro y SHA256](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/oraculo-fragmentos.json).
- [Proyección antes](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/proyeccion-antes.json) y [después](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/proyeccion-despues.json).
- [Documentos, permiso e intenciones antes](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/base-datos-antes.json) y [después](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/ocr-multipagina/base-datos-despues.json).
- [Intercambios HTTP reales](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/intercambios-http.json) y [comando/alcance](Evidencias/E2E-Resultados-Existentes/scrum434-read-0a69979e09d641308f286889ea40ab13/commands.json).

Cada escenario conserva los mismos archivos. Las cinco tablas modificadas por el indexador son ra_contex_solic_context_index, ra_contex_solic_document_index, ra_contex_solic_document_fragment, ra_contex_solic_document_event y ra_contex_solic_checkpoint. Se registran consultas y filas reales; la lectura pura conserva la revisión y no escribe. CORRESPO, intenciones, dispatch y jobs comunes se contrastaron sin cambios. No hubo DDL ni nuevo OCR/Office; el texto permanece autoritativo en ra_ocr_text_chunk/ra_office_text_chunk.

Las copias versionables sustituyen text por una marca explícita para no publicar contenido documental, y ocultan JWT/credenciales. **La salida original completa con texto real** permanece local en [salida OCR original](../../../../../../.tmp/p434/6889ea40ab13/ocr-multipagina/driver/salida-adaptador.json), [Office original](../../../../../../.tmp/p434/6889ea40ab13/office/driver/salida-adaptador.json) y [multiarchivo original](../../../../../../.tmp/p434/6889ea40ab13/multiarchivo/driver/salida-adaptador.json). No se trata de ejemplos. La ruta privada y el vínculo de la corrida están en resultados.json; el oráculo publicable permite verificar contenido por hash sin difundirlo.

## Regresión y aceptación

```text
dotnet test Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --configuration Debug --filter "FullyQualifiedName~StorageProcessingPreparedTextReadServiceTests|FullyQualifiedName~SolicitudDocumentalExtractionServiceTests|FullyQualifiedName~SolicitudDocumental|FullyQualifiedName~SolicitudContextoPersistencia|FullyQualifiedName~DisponibilidadPersistida|FullyQualifiedName~StorageProcessingTextQueryServiceTests|FullyQualifiedName~StorageProcessingTextVersionServiceTests|FullyQualifiedName~SolicitudRespuestaCamposValidos" --logger "trx;LogFileName=scrum434-regresion-final.trx" --results-directory .tmp/scrum434-pruebas
```

Las pruebas focales verifican ACL antes/después, referencia ajena/duplicada/rota, versión/extracción y artefacto, revisión/inventario concurrentes, cancelación, causa técnica sin excepción, logs sin secretos, límites/Unicode/4000 tokens estimados, texto vacío/blanco, summary null, página nullable, estados y ausencia de preparación online. Las pruebas HTTP existentes observan JSON/estados/Production; la composición DI registra ambos servicios scoped sin duplicados.

Se conservan intentos reales previos fallidos: Gestión de Respuesta con modo inválido400 y referencias Office sin pertenencia403; resolución RA sin estado404. Se corrigió la entrada de la prueba y se eligió la referencia OCR acreditada, sin debilitar validadores ni inventar datos. No se presenta un intento fallido como PASS.

CI de los repos con código y reconstrucción final de Core se registran al publicar; sus resultados no se sustituyen por estas pruebas locales.

## Integración de repositorios satélite

Services #353 y Api #280 integrados con CI nativo aprobado. Sus árboles son idénticos a los commits validados; no se reutiliza un PASS para código distinto. [Evidencia Services](Evidencias/CI/services-ci.json) y [evidencia Api, incluida la revisión real de Services compilada](Evidencias/CI/api-ci.json). La reconstrucción final de Core se ejecuta con esos SHA de merge en build-manifest.json; no se declara aprobada antes de conservar su atestación.

## Reconstrucción final aprobada

[CI Core 51385133763](https://github.com/miguelurueta/DocuArchiCore/actions/runs/51385133763): PASS en backend, docs y e2e-node. La [atestación descargada](Evidencias/CI/core-final-attestation.json) acredita los siete SHA materializados, incluyendo Services89fb7c9 y Apifbce7a2. Los cambios posteriores de cierre son documentación y estado; los gates del HEAD final deben permanecer aprobados.

Entrega: cuatro archivos de producción de Services y una extensión DI de Api, pruebas en Core y documentación01..09 propia de SCRUM-434 con inventario, contratos, flujo textual, visor y evidencias. Regresión201 aprobadas/0 fallidas/1 omitida; cinco casos E2E reales aprobados. Riesgos y límites: lectura interna preparada, integración HTTP/tool pendiente de SCRUM-435; límites de tokens estimados; texto fuente permanece en repositorios OCR/Office comunes. No se requiere SQL nuevo.

## Snapshot con todas las tareas cerradas

[CI 51402599202](https://github.com/miguelurueta/DocuArchiCore/actions/runs/51402599202) aprobó la reconstrucción completa posterior al cierre de49/49 tareas. [Atestación final](Evidencias/CI/completed-snapshot-attestation.json). El gate previo51401574619 rechazó tasks.md posterior al snapshot; se creó uno nuevo y se repitió la CI completa, sin modificar validadores ni código de producción.
