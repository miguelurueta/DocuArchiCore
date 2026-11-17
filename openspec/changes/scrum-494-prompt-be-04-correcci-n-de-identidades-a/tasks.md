Docs494 = `Docs/Architecture/Radicacion/Core/SCRUM-494-identidades-copiar-datos`. S/M/L expresan complejidad relativa. Las tareas marcadas tienen evidencia propia de inspección, baseline, implementación y pruebas controladas. La aceptación E2E, revisión arquitectónica y cierre siguen pendientes.

## 1. Inspección inicial

- [x] 1.1 [S] Registrar fuentes y contexto multi-repo actuales. Área/archivos: `Evidencias/inspeccion-fuentes-planificacion.json; openspec/context/multi-repo-context.md`. Origen: D-02, D-03, D-12, RQ-02, RQ-03, RQ-12. Verificación: HEAD/hashes y captura previa conservados; análisis estático sin aceptación runtime.

- [x] 1.2 [S] Contrastar contrato y claves lógicas del consumidor. Área/archivos: `DTOs, Controller y tres consumidores React de lectura`. Origen: D-01, D-04, D-06, D-11, RQ-01, RQ-04, RQ-06. Verificación: Whitelist y omisión de sugerir acreditadas en código; React sin edición ni ejecución.

- [x] 1.3 [S] Inventariar runners y sesgo del oráculo histórico. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js; inventario propio`. Origen: D-10, RQ-03, RQ-11. Verificación: Inventario local ejecutado y JOIN defectuoso identificado; runner live no ejecutado.

- [x] 1.4 [M] Acreditar matriz semántica contra esquema y datos. Área/archivos: `RegistroPlantillaBuilder; CamposRadicacionRequestMap; SQL de sólo lectura`. Origen: D-03, D-05, RQ-03, RQ-05, RQ-07. Verificación: Columnas/plantillas/direcciones y roles contrastados sin modificar datos ni asumir inversión saliente.


## 2. Baseline y entorno

- [x] 2.1 [M] Preparar checkouts aislados del ticket. Área/archivos: `implementation-checkouts.json; cuatro repos de implementación`. Origen: D-09, D-12, RQ-10, RQ-13. Verificación: Bases/HEAD y cambios ajenos preservados; DTO/React sin implementación.

- [x] 2.2 [M] Verificar checkpoint development de siete repos. Área/archivos: `opsxj:orchestrate:local-delivery SCRUM-494 -Stage development`. Origen: D-12, RQ-13. Verificación: Recibo y build reales antes de API gestionada.

- [x] 2.3 [M] Capturar baseline HTTP y SQL independiente. Área/archivos: `API Production completa; MySQL local; evidencia propia`. Origen: D-01, D-03, D-10, RQ-01, RQ-03, RQ-11. Verificación: Login real, respuesta y discrepancias sin mutación; baseline no cuenta como aceptación.

- [x] 2.4 [M] Delimitar datos y autorización de la aceptación. Área/archivos: `Plan-E2E.md y manifiesto candidato si se necesita seed`. Origen: D-10, D-11, RQ-11. Verificación: Priorizar lecturas reales; escrituras nuevas sólo con alcance aprobado; no heredar autorización 493.


## 3. Implementación por responsabilidad

- [x] 3.1 [M] Añadir contexto interno de referencias de origen. Área/archivos: `MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs`. Origen: D-02, D-05, D-09, RQ-02, RQ-07. Verificación: Identidad/valores preparados internos sin nuevos campos públicos.

- [x] 3.2 [M] Resolver y proyectar referencias de la fila acreditada. Área/archivos: `MiApp.Repository/.../Acciones/ConsultaPreviaRadicadoActionRepository.cs y parcial acotado`. Origen: D-02, D-03, D-09, RQ-02, RQ-03, RQ-08. Verificación: WHERE de identidad completa, tabla validada, sin filtro de modalidad ni SQL del cliente.

- [x] 3.3 [M] Aplicar el mapeo semántico acreditado por contexto. Área/archivos: `Repositorio de referencias y matriz propia`. Origen: D-03, D-05, RQ-03, RQ-05. Verificación: Dos roles correctos con IDs distintos y colisión recíproca; variante no acreditada no inventa referencia.

- [x] 3.4 [M] Preservar causa y ausencia en consulta externa. Área/archivos: `TerceroExternoExistsAsync y lecturas de referencias`. Origen: D-07, D-09, RQ-05, RQ-09. Verificación: Success=false conserva Cause incluso nula; éxito sin filas conserva ausencia; cancelación propagada.

- [x] 3.5 [M] Consultar referencia interna con diagnóstico existente. Área/archivos: `EnrichReferenciasEspecialesAsync; IRemitDestInternoR con DatabaseOperationDiagnostics`. Origen: D-05, D-07, RQ-05, RQ-09. Verificación: Ausente/inactivo se distingue de proveedor fallido sin migrar el repositorio global.

- [x] 3.6 [M] Preparar pares públicos de referencia compatibles. Área/archivos: `MiApp.Services/.../Acciones/ConsultaPreviaRadicadoActionService.cs`. Origen: D-04, D-05, RQ-03, RQ-04. Verificación: ID del dominio correcto con rol/tipo/clave lógica previos; no checked overflow accidental.

- [x] 3.7 [M] Preparar sugerencia segura cuando falta referencia. Área/archivos: `Preparación de campos especiales y BuildCampoMapping`. Origen: D-06, RQ-01, RQ-06. Verificación: Referencia omitida y sugerir; campos ordinarios y sobrescritura compatibles.

- [x] 3.8 [M] Rechazar preparación documental incoherente. Área/archivos: `Contexto de detalle y referencias en ActionService`. Origen: D-02, D-05, RQ-02, RQ-07. Verificación: No adjunta ID de otro estado del origen; nombre no se usa para buscar identidad.

- [x] 3.9 [M] Conservar causa de dependencias del preview. Área/archivos: `FromDependencyFailure y fábrica scoped de Consulta Previa`. Origen: D-07, D-08, RQ-09, RQ-10. Verificación: Cause/secondary del detalle y estructura sobreviven al mapeo compatible de códigos.

- [x] 3.10 [M] Proyectar diagnóstico seguro acotado a copiar datos. Área/archivos: `MiApp.Services/.../Errors/ConsultaPreviaRadicadoErrorResponseFactory y parcial de copia`. Origen: D-08, RQ-09, RQ-10. Verificación: Metadata/correlación y logger seguros; FromDescriptor global, lecturas y acciones previas conservados.

- [x] 3.11 [M] Integrar la frontera HTTP de copiar datos. Área/archivos: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`. Origen: D-01, D-08, D-09, RQ-01, RQ-08, RQ-09. Verificación: Ruta/status/claims/DTO compatibles, sin causa cruda; actor desconocido no inventado.

- [x] 3.12 [S] Verificar composición y responsabilidades. Área/archivos: `Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs`. Origen: D-09, RQ-08, RQ-10. Verificación: DI real resuelve capacidades; cambiar extensión sólo si es necesario; Program sin registros individuales.


## 4. Pruebas controladas

- [x] 4.1 [M] Probar proyección e identidad de repositorio. Área/archivos: `Pruebas focales C# de referencias SCRUM-494`. Origen: D-02, D-03, D-07, RQ-02, RQ-03, RQ-05. Verificación: Otra tabla, ausencia, ambigüedad, corrupción, esquema y Cause sin excepción contrastados.

- [x] 4.2 [M] Probar preparación de ambos roles y estrategia segura. Área/archivos: `ConsultaPreviaRadicadoServiceTests y casos SCRUM-494`. Origen: D-04, D-05, D-06, RQ-03, RQ-04, RQ-05, RQ-06. Verificación: IDs distintos/colisionados, ausente/inactivo, límite int, sugerir y mapeo ordinario observados.

- [x] 4.3 [M] Probar coherencia y cancelación entre lecturas. Área/archivos: `Pruebas focales de contexto de copia`. Origen: D-05, D-07, D-09, RQ-07, RQ-08, RQ-09. Verificación: Cambio de origen no mezcla texto/ID y cancelación no se convierte en éxito/fallo de proveedor.

- [x] 4.4 [M] Probar errores HTTP serializados en Production. Área/archivos: `Pruebas HTTP de copiar-datos SCRUM-494`. Origen: D-08, RQ-01, RQ-08, RQ-09. Verificación: Conocida/desconocida/nula, logging secundario, secreto al final de texto largo, correlación y catálogo compatibles.

- [x] 4.5 [M] Ejecutar regresión del componente compartido. Área/archivos: `Pruebas ConsultaPrevia, resolución y acciones SCRUM-493`. Origen: D-09, D-12, RQ-10. Verificación: Lecturas, DI, anexo/relación y DTO públicos conservados; no sustituir fixtures defectuosos por PASS.


## 5. Aceptación real y consumidor

- [ ] 5.1 [M] Adecuar el arnés real y su oráculo independiente. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js y runner propio`. Origen: D-03, D-10, RQ-03, RQ-11. Verificación: Expectativas desde escritor/datos autorizados; login real sin fallback; no live por defecto.

- [ ] 5.2 [M] Ejecutar preview real con procedencia acreditada. Área/archivos: `API Production completa y SQL de MySQL existente`. Origen: D-03, D-05, D-10, RQ-02, RQ-03, RQ-05, RQ-11. Verificación: Ambos roles, otra tabla y direcciones acreditadas coinciden con almacenamiento independiente.

- [ ] 5.3 [M] Acreditar colisiones y referencias no disponibles. Área/archivos: `Casos reales autorizados o fixtures propios delimitados`. Origen: D-05, D-06, D-10, RQ-03, RQ-05, RQ-06, RQ-11. Verificación: Colisión recíproca y ausencia/inactividad no asocian IDs cruzados; distinguir casos controlados y reales.

- [ ] 5.4 [M] Verificar integridad del alcance y limpieza propia. Área/archivos: `Oráculo antes/después y recursos del runner`. Origen: D-09, D-10, RQ-08, RQ-11. Verificación: Preview no modifica SQL; seed propio limpiado si lo hubo; hosts propios detenidos.

- [ ] 5.5 [M] Verificar puente de contrato con consumidores originales. Área/archivos: `Arnés del coordinador y React de lectura`. Origen: D-04, D-06, D-11, RQ-04, RQ-06, RQ-11. Verificación: Respuesta HTTP real llega coherente a normalización/adaptador/request sin enviar alta; no llamarlo E2E visual.


## 6. Documentación y revisión

- [ ] 6.1 [M] Redactar prompt FE-04 autocontenido y muestras. Área/archivos: `Docs494/Prompt-React-FE04.md y evidencia HTTP sanitizada`. Origen: D-04, D-11, RQ-04, RQ-11, RQ-12. Verificación: Contrato/límites/oráculo/IDs/ausencias disponibles sin editar ni requerir archivos backend en React.

- [ ] 6.2 [M] Actualizar documentación técnica propia y antecedentes. Área/archivos: `Docs494/01-Resumen.md; 02-Cambios-Tecnicos.md; 05-Pruebas.md; 05-Contratos-Api.md; 06-Documento-Tecnico-Frontend.md`. Origen: D-12, RQ-01, RQ-11, RQ-12. Verificación: Separar baseline, ejecución real, límites y commits; enlazar 391/485/491/492/493.

- [ ] 6.3 [M] Contrastar inventario y casos con código real. Área/archivos: `Docs494/04-Funciones.md; 02-Modelo-De-Requerimientos.md; diagram-contract.json`. Origen: D-09, D-12, RQ-08, RQ-10, RQ-12. Verificación: Símbolos/propiedades/DTOs/global auth/binding y siete endpoints del archivo compartido reflejados.

- [ ] 6.4 [M] Construir cuatro diagramas canónicos. Área/archivos: `Docs494/Diagramas/01-Casos-De-Uso.md; 02-Secuencia.md; 03-Estados.md; 04-Clases.md`. Origen: D-09, D-12, RQ-07, RQ-08, RQ-12. Verificación: Firmas y propietarios exactos; conceptos/externos justificados y archivos exigidos independientemente.

- [ ] 6.5 [M] Validar documentación local vigente. Área/archivos: `Docs494/documentation-local.json y local-documentation.json del cambio`. Origen: D-12, RQ-12. Verificación: DOC-01..08 PASS local con revisión semántica y hashes actuales; sin añadir CI ni certificar comportamiento.

- [x] 6.6 [M] Revisar legibilidad de los miembros afectados. Área/archivos: `architecture-review.json.codeReadabilityReview y reporte LEG`. Origen: D-09, D-12, RQ-12. Verificación: Nombres/XML/param/returns y excepciones por miembro revisados; Verify en hashes actuales.

- [ ] 6.7 [M] Registrar evidencia ejecutada por ERR-01..08. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-07, D-08, D-12, RQ-09, RQ-12. Verificación: Ocho requisitos con código/prueba/resultado/comando/commit y hash vigentes; sin PASS textual.

- [ ] 6.8 [M] Revisar aceptación arquitectónica del conjunto. Área/archivos: `architecture-review.json y evidencias del ticket`. Origen: D-12, RQ-10, RQ-11, RQ-12. Verificación: Revisión ligada al commit probado; faltantes/omisiones reales explícitos y bloqueantes corregidos.


## 7. Publicación e integración

- [ ] 7.1 [M] Fijar la unidad inmutable de siete repositorios. Área/archivos: `build-manifest.json e implementation-snapshots.json`. Origen: D-12, RQ-13. Verificación: snapshotKind functional_commit, commits compatibles y fuentes realmente revisadas.

- [ ] 7.2 [M] Publicar implementación y verificar CI por dependencias. Área/archivos: `opsxj:orchestrate:publish SCRUM-494 -NonInteractive`. Origen: D-12, RQ-12, RQ-13. Verificación: PRs de diff real y gates actuales; sin PRs vacíos <!-- opsxj:post-publish -->.

- [ ] 7.3 [M] Cerrar merges, entrega, archivo, Jira y privacidad. Área/archivos: `opsxj:orchestrate:archive y recibo final de siete repos`. Origen: D-12, RQ-11, RQ-12, RQ-13. Verificación: CI y archivo remoto verificados, Jira final y repos privados después de ventana autorizada <!-- opsxj:post-publish -->.
