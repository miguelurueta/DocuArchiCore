Plan de SCRUM-495. Complejidad relativa S/M; las tareas del bloque 1 corresponden a inspección/refinamiento. La implementación y sus verificaciones se acreditan por separado. Rutas de repos hermanos se expresan por nombre de repo; documentos/Evidencias relativos corresponden a la carpeta propia SCRUM-495.

## 1. Fuentes y decisiones verificadas

- [x] 1.1 [S] Registrar contexto y fuentes actuales. Área/archivos: `Evidencias/inspeccion-fuentes-planificacion.json`. Origen: D-01, D-03, D-10, RQ-01, RQ-03, RQ-12. Verificación: Siete HEAD y hashes de fuentes reproducibles, sin inferir aceptación runtime.
- [x] 1.2 [S] Concretar responsabilidades y nombres propuestos. Área/archivos: `Convencion-Nombres.md; sync.md`. Origen: D-01, D-13, RQ-14. Verificación: Rutas/nombres concretos y separación explícita entre LEG mecánico y revisión manual de tipos.
- [x] 1.3 [S] Registrar contrato y mapa de aceptación de planificación. Área/archivos: `design.md; specs/jira-scrum-495/spec.md; Plan-E2E.md`. Origen: D-02, D-07, D-11, D-12, D-14, RQ-02, RQ-08, RQ-13, RQ-14. Verificación: D/RQ enlazados a tareas; controles runtime siguen pendientes.

## 2. Acreditación previa a código

- [x] 2.1 [M] Acreditar columnas físicas de contexto por dirección. Área/archivos: `Repository: configuración/escritor/metadata; matriz de fuentes en Docs SCRUM-495`. Origen: D-04, RQ-04, RQ-07. Verificación: Matriz de PK/plantilla/consecutivo/asunto/remitente/fecha con fuente verificable y ausencia opcional justificada.
- [x] 2.2 [M] Localizar candidatos reales sin escribir. Área/archivos: `Tools/e2e-agent; MySQL local; Evidencias/candidatos-reales.json`. Origen: D-03, D-12, RQ-03, RQ-13. Verificación: Casos entrante/saliente identificados y huecos explícitos sin revelar PII ni crear fixtures.
- [ ] 2.3 [M] Acreditar compatibilidad de consecutivos con detalle. Área/archivos: `Service/Radicacion/ConsultaPrevia/Detalle; resolver; matriz de compatibilidad`. Origen: D-06, RQ-06, RQ-12. Verificación: Longitud/identidad comprobadas; discrepancias impiden aceptación sin truncar ni cambiar contrato.
- [x] 2.4 [S] Preparar checkouts aislados y traspasos por repositorio. Área/archivos: `orchestration-state.json; Traspaso-Implementacion.md`. Origen: D-10, D-14, RQ-12, RQ-14. Verificación: Bases/HEAD registrados y cambios ajenos preservados con normas enlazadas expresamente.

## 3. Contratos y modelos nuevos

- [x] 3.1 [M] Crear request con nombres JSON explícitos. Área/archivos: `MiApp.DTOs/DTOs/Radicacion/Radicados/Autocomplete/SolicitudSugerenciasRadicadosDto.cs`. Origen: D-02, RQ-02. Verificación: Request preserva omitido/null y tipos/rangos sin tocar serialización global.
- [x] 3.2 [M] Crear DTO de item documental. Área/archivos: `MiApp.DTOs/DTOs/Radicacion/Radicados/Autocomplete/SugerenciaRadicadoDto.cs`. Origen: D-07, RQ-06, RQ-07. Verificación: Ocho campos presentes, identidad numérica segura y tres contextos nullable.
- [x] 3.3 [S] Crear data de sugerencias. Área/archivos: `MiApp.DTOs/DTOs/Radicacion/Radicados/Autocomplete/ResultadoSugerenciasRadicadosDto.cs`. Origen: D-07, RQ-08. Verificación: JSON contiene items y hasMore explícitos con colección vacía válida.
- [x] 3.4 [S] Crear criterios internos de búsqueda. Área/archivos: `MiApp.Models/Models/Radicacion/Radicados/Autocomplete/CriteriosBusquedaRadicados.cs`. Origen: D-01, D-04, RQ-04. Verificación: Criterios representan la selección y búsqueda acreditadas sin recibir SQL del cliente.
- [x] 3.5 [S] Crear proyección documental interna de sugerencia. Área/archivos: `MiApp.Models/Models/Radicacion/Radicados/Autocomplete/SugerenciaDocumentalRadicado.cs`. Origen: D-04, RQ-06, RQ-07. Verificación: Identidad y contexto se distinguen de campos públicos y del ID del índice.
- [x] 3.6 [S] Crear resultado interno del lote documental. Área/archivos: `MiApp.Models/Models/Radicacion/Radicados/Autocomplete/ResultadoBusquedaRadicados.cs`. Origen: D-01, D-08, RQ-06, RQ-10. Verificación: Resultado distingue coincidencias válidas de motivo de fallo sin exponer causa cruda por JSON.

## 4. Lectura documental propia

- [x] 4.1 [S] Definir contrato de lectura por lote. Área/archivos: `MiApp.Repository/Repositorio/Radicador/Radicados/Autocomplete/IBusquedaRadicadosRepository.cs`. Origen: D-01, D-05, RQ-04, RQ-05. Verificación: Firma expresa criterios/diagnóstico/cancelación y XML real sin conexión de escritura obligatoria.
- [x] 4.2 [M] Acreditar fuente y proyección documental. Área/archivos: `MiApp.Repository/Repositorio/Radicador/Radicados/Autocomplete/BusquedaRadicadosRepository.cs`. Origen: D-04, D-05, RQ-04, RQ-07. Verificación: Tabla/columnas permitidas validadas; ausencia opcional y esquema inválido se diferencian.
- [x] 4.3 [M] Construir búsqueda literal parametrizada. Área/archivos: `MiApp.Repository/Repositorio/Radicador/Radicados/Autocomplete/BusquedaRadicadosRepository.cs`. Origen: D-05, RQ-04, RQ-05. Verificación: Filtro de plantilla precede límite; %, _ y escape son literales; engine o excepción técnica justificada.
- [x] 4.4 [M] Detectar contradicciones dentro del lote candidato. Área/archivos: `MiApp.Repository/Repositorio/Radicador/Radicados/Autocomplete/BusquedaRadicadosRepository.cs`. Origen: D-06, RQ-06. Verificación: Identidades válidas/únicas o motivo inconsistente sin consultas por item ni búsqueda global.
- [x] 4.5 [M] Ordenar y acotar la lectura documental. Área/archivos: `MiApp.Repository/Repositorio/Radicador/Radicados/Autocomplete/BusquedaRadicadosRepository.cs`. Origen: D-06, RQ-06. Verificación: Orden consecutivo/plantilla/PK y lectura limite+1 acreditada sin COUNT global.
- [x] 4.6 [M] Preservar diagnóstico y cancelación del repositorio. Área/archivos: `MiApp.Repository/Repositorio/Radicador/Radicados/Autocomplete/BusquedaRadicadosRepository.cs`. Origen: D-08, D-09, RQ-10, RQ-11. Verificación: Fallo con/sin excepción preserva causa y liberación secundaria no sustituye principal.

## 5. Servicio y errores de búsqueda

- [x] 5.1 [S] Definir contrato del caso de uso de sugerencias. Área/archivos: `MiApp.Services/Service/Radicacion/Radicados/Autocomplete/IBusquedaRadicadosService.cs`. Origen: D-01, RQ-01, RQ-02. Verificación: Firma delegable desde controller con AppResponses/cancelación y XML útil.
- [x] 5.2 [M] Validar y normalizar solicitud de búsqueda. Área/archivos: `MiApp.Services/Service/Radicacion/Radicados/Autocomplete/BusquedaRadicadosService.cs`. Origen: D-02, RQ-02. Verificación: Reglas 2..60, 1..20 y números seguros se aplican sin coerción/truncado.
- [x] 5.3 [M] Resolver selección y única plantilla operativa. Área/archivos: `MiApp.Services/Service/Radicacion/Radicados/Autocomplete/BusquedaRadicadosService.cs`. Origen: D-03, RQ-03, RQ-04. Verificación: Reutiliza resolver 491/496, contrasta ID y dirección, y no sustituye selección ni oculta configuración inválida.
- [x] 5.4 [M] Proyectar sugerencias y hasMore del resultado. Área/archivos: `MiApp.Services/Service/Radicacion/Radicados/Autocomplete/BusquedaRadicadosService.cs`. Origen: D-06, D-07, RQ-06, RQ-07, RQ-08. Verificación: Identidad/contexto fieles y envoltura v1, vacío 200 y metadatos correctos.
- [x] 5.5 [M] Definir catálogo estable de errores v1. Área/archivos: `MiApp.Services/Service/Radicacion/Radicados/Autocomplete/Errors/CatalogoErroresSugerenciasRadicados.cs`. Origen: D-08, RQ-09. Verificación: Once códigos con HTTP/Type/Field/mensaje funcional coinciden con contrato.
- [x] 5.6 [M] Proyectar fallos seguros y correlacionados. Área/archivos: `MiApp.Services/Service/Radicacion/Radicados/Autocomplete/Errors/ErroresSugerenciasRadicados.cs`. Origen: D-08, D-09, RQ-09, RQ-10. Verificación: Causa principal disponible conservada y metadata segura en Production; 503 sólo acreditado.
- [x] 5.7 [M] Registrar eventos seguros de la búsqueda. Área/archivos: `MiApp.Services/Service/Radicacion/Radicados/Autocomplete`. Origen: D-09, RQ-10, RQ-11. Verificación: requestId/etapa/operación/código/status/duración/actor correlacionan sin PII o SQL.

## 6. Frontera HTTP y composición

- [x] 6.1 [M] Crear controller autenticado de sugerencias. Área/archivos: `DocuArchi.Api/Controllers/Radicacion/Radicados/Autocomplete/SugerenciasRadicadosController.cs`. Origen: D-01, D-03, RQ-01, RQ-03. Verificación: Ruta POST exacta, claims existentes y delegación sin SQL/repositorio directo.
- [x] 6.2 [M] Uniformar binding sólo para esta acción. Área/archivos: `DocuArchi.Api/Infrastructure/Filters/ValidacionSolicitudSugerenciasRadicadosAttribute.cs`. Origen: D-02, D-08, RQ-02, RQ-09, RQ-10. Verificación: Filtro local anticipa ApiController y entrega errores v1 sin alterar otros endpoints.
- [x] 6.3 [S] Registrar módulo de búsqueda en DI. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/BusquedaRadicadosServiceCollectionExtensions.cs; Program.cs`. Origen: D-10, RQ-01, RQ-12. Verificación: Resolución completa funciona; Program contiene sólo llamada modular de alto nivel.
- [x] 6.4 [S] Describir contrato efectivo en OpenAPI. Área/archivos: `DocuArchi.Api/Controllers/Radicacion/Radicados/Autocomplete/SugerenciasRadicadosController.cs`. Origen: D-07, D-10, RQ-08, RQ-09. Verificación: Documento generado describe request/respuesta/estados y no promete cuerpos uniformes 401/403.

## 7. Pruebas controladas del comportamiento

- [x] 7.1 [M] Probar binding y tipos por HTTP serializado. Área/archivos: `tests: SugerenciasRadicadosHttpProductionTests`. Origen: D-02, D-11, RQ-02, RQ-08, RQ-09. Verificación: Campos ausentes/null/fracciones/cadenas, límites y casing/nulls observados sobre HTTP Production.
- [x] 7.2 [M] Probar matriz de plantilla operativa. Área/archivos: `tests: configuración/servicio de sugerencias`. Origen: D-03, D-11, RQ-03. Verificación: Activa/default/duplicadas/dirección/selección entregan código esperado sin fallback.
- [x] 7.3 [M] Probar aislamiento y literalidad de la consulta. Área/archivos: `tests: Repository/Radicados/Autocomplete`. Origen: D-04, D-05, D-11, RQ-04, RQ-05. Verificación: Tablas distintas/compartidas, inicio/medio/final, ceros, %, _ y escape permanecen acotados.
- [x] 7.4 [M] Probar identidades y paginación. Área/archivos: `tests: SugerenciasRadicados de repositorio/servicio`. Origen: D-06, D-11, RQ-06. Verificación: 0/limite/limite+1 y ambigüedad/PK cruzada/rango seguro tienen resultado exacto.
- [x] 7.5 [M] Probar proyección de contexto documental. Área/archivos: `tests: SugerenciasRadicados de contrato/contexto`. Origen: D-04, D-07, D-11, RQ-07. Verificación: Asunto largo completo, remitente acreditado, fecha civil y ausencia opcional sin ocultar fallo de esquema.
- [x] 7.6 [M] Probar causa y liberación secundaria por HTTP. Área/archivos: `tests: SugerenciasRadicadosHttpProductionTests`. Origen: D-08, D-11, RQ-09, RQ-10. Verificación: Catálogo completo y causas conocidas/desconocidas/nulas preservadas; secundaria no eclipsa principal.
- [x] 7.7 [M] Probar sanitización y logs Production. Área/archivos: `tests: SugerenciasRadicadosHttpProductionTests`. Origen: D-09, D-11, RQ-10. Verificación: Sensibles antes/después de truncado no aparecen en respuesta/logs y RequestId coincide.
- [x] 7.8 [M] Probar cancelación y ausencia de mutación. Área/archivos: `tests: SugerenciasRadicados/cancelación`. Origen: D-09, D-11, RQ-11. Verificación: Cancelación antes/después/entre lecturas y repetición sin llamadas de escritura.
- [x] 7.9 [M] Ejecutar regresiones de contratos existentes. Área/archivos: `tests de resolver 491/selector 496 y ConsultaPrevia 492/493/494`. Origen: D-11, RQ-12. Verificación: Detalle/alta/acciones/copia conservan ruta/JSON/códigos/status y fuentes históricas inactivas.
- [x] 7.10 [S] Verificar composición DI real del host. Área/archivos: `tests: host API/SugerenciasRadicados`. Origen: D-10, D-11, RQ-01, RQ-12. Verificación: Host resuelve servicio/repositorio/filtro y falla si falta registro en lugar de usar doble inadvertido.

## 8. E2E real y rendimiento

- [x] 8.1 [M] Construir runner real de sugerencias. Área/archivos: `Tools/e2e-agent/run-scrum495-autocomplete-real.cjs`. Origen: D-12, RQ-01, RQ-13. Verificación: Runner usa login/API completa/MySQL local y oráculo independiente; no JWT inventado ni simulación live.
- [x] 8.2 [M] Ejecutar búsqueda real entrante. Área/archivos: `Tools/e2e-agent; Evidencias/e2e-real-entrante.json`. Origen: D-12, RQ-05, RQ-06, RQ-07, RQ-08, RQ-13. Verificación: HTTP de datos existentes coincide en identidad/contexto/orden/página con SQL independiente.
- [ ] 8.3 [M] Ejecutar búsqueda real saliente. Área/archivos: `Tools/e2e-agent; Evidencias/e2e-real-saliente.json`. Origen: D-12, RQ-03, RQ-05, RQ-07, RQ-13. Verificación: Selección saliente real válida devuelve sólo sus documentos con fuentes de contexto acreditadas.
- [ ] 8.4 [M] Contrastar sugerencia real con detalle vigente. Área/archivos: `Tools/e2e-agent; Evidencias/compatibilidad-detalle-real.json`. Origen: D-06, D-12, RQ-06, RQ-12, RQ-13. Verificación: Misma identidad recuperada por GET actual, sin truncar ni cambiar contrato; incompatibilidad queda bloqueante.
- [ ] 8.5 [M] Verificar aislamiento de contextos autenticados. Área/archivos: `Tools/e2e-agent; Evidencias/aislamiento-contexto.json`. Origen: D-03, D-12, RQ-01, RQ-03, RQ-04, RQ-13. Verificación: Credenciales/alias autorizados diferentes no comparten datos; disponibilidad insuficiente no se marca PASS.
- [x] 8.6 [M] Demostrar ausencia de escrituras en repetición real. Área/archivos: `Tools/e2e-agent; Evidencias/no-escrituras.json`. Origen: D-12, RQ-11, RQ-13. Verificación: Snapshot de documentos/relaciones/contadores antes y después no muestra cambios atribuibles; host propio cerrado.
- [x] 8.7 [M] Medir búsqueda real de dos caracteres. Área/archivos: `MySQL local; Evidencias/plan-coste-consulta.json`. Origen: D-05, D-12, RQ-05, RQ-13. Verificación: EXPLAIN, cardinalidad/índices y tiempos representativos registrados sin DDL y sin inferir coste por LIMIT.
- [ ] 8.8 [S] Completar trazabilidad de matriz BE/FE. Área/archivos: `Plan-E2E.md; Evidencias/aceptacion-e2e.json`. Origen: D-11, D-12, RQ-13. Verificación: BE-01..10/14..17 y FE-03/13 tienen evidencia según frontera; visual React no se da por ejecutado.

## 9. Revisión de nombres y documentación propia

- [x] 9.1 [M] Completar revisión LEG de miembros afectados. Área/archivos: `architecture-review.json.codeReadabilityReview; fuentes C# de cinco repos`. Origen: D-13, RQ-14. Verificación: Cada miembro/interfaz/constructor nuevo o modificado tiene XML y revisión semántica por hash; excepciones individuales.
- [x] 9.2 [M] Revisar nombres de todos los tipos y propiedades nuevos. Área/archivos: `Convencion-Nombres.md; Evidencias/revision-nombres-tipos.json`. Origen: D-13, RQ-14. Verificación: Inventario completo clase/interfaz/modelo/DTO/propiedad con rol/dominio/ruta/hash y decisión manual distinta de LEG v1.
- [x] 9.3 [S] Documentar resumen de la capacidad implementada. Área/archivos: `Docs SCRUM-495/01-Resumen.md`. Origen: D-14, RQ-12, RQ-14. Verificación: Alcance y antecedentes enlazados describen sólo lo entregado por este ticket.
- [x] 9.4 [M] Documentar cambios técnicos de la búsqueda. Área/archivos: `Docs SCRUM-495/03-Cambios-Tecnicos.md`. Origen: D-14, RQ-04, RQ-07, RQ-14. Verificación: Fuentes, decisiones de proyección y dependencias corresponden al código vigente.
- [x] 9.5 [M] Documentar contrato HTTP efectivo. Área/archivos: `Docs SCRUM-495/05-Contratos-Api.md`. Origen: D-07, D-08, D-14, RQ-08, RQ-09, RQ-14. Verificación: DTO, binding, autorización y errores se contrastan con respuestas serializadas reales.
- [x] 9.6 [M] Generar inventario exacto de símbolos afectados. Área/archivos: `Docs SCRUM-495/04-Funciones.md`. Origen: D-14, RQ-14. Verificación: Repo/tipo/ruta/propietario/firma/parámetros/retorno/atributos/dependencias contrastados contra código vigente.
- [x] 9.7 [S] Documentar diagrama de casos de uso. Área/archivos: `Docs SCRUM-495/Diagramas/01-Casos-De-Uso.md`. Origen: D-14, RQ-14. Verificación: Actores, precondiciones, alternativas y errores se vinculan a endpoints/símbolos existentes.
- [x] 9.8 [S] Documentar diagrama de secuencia. Área/archivos: `Docs SCRUM-495/Diagramas/02-Secuencia.md`. Origen: D-14, RQ-14. Verificación: Llamadas y firmas exactas corresponden a controller, servicio, resolver y lectura reales.
- [x] 9.9 [S] Documentar diagrama de estados de la consulta. Área/archivos: `Docs SCRUM-495/Diagramas/03-Estados.md`. Origen: D-14, RQ-14. Verificación: Estados de validación, consulta, cancelación y fallo reflejan comportamiento implementado sin inventar estados persistidos.
- [x] 9.10 [S] Documentar diagrama de clases. Área/archivos: `Docs SCRUM-495/Diagramas/04-Clases.md`. Origen: D-14, RQ-14. Verificación: Clases/interfaces/DTO y relaciones resuelven contra símbolos reales con clasificación code/external/concept justificada.
- [x] 9.11 [S] Entregar contrato de integración frontend separado. Área/archivos: `Docs SCRUM-495/06-Documento-Tecnico-Frontend.md`. Origen: D-07, D-14, RQ-08, RQ-12, RQ-13. Verificación: Muestras sanitizadas reales y reglas FE-01/02/05 entregadas sin editar React ni atribuir E2E visual.
- [x] 9.12 [M] Ejecutar validación documental local. Área/archivos: `local-documentation.json; documentation-local.json; evidencia DOC SCRUM-495`. Origen: D-14, RQ-14. Verificación: DOC-01..08 verifica alcance/casos/inventario/diagramas con hashes vigentes y sin añadir jobs de CI.
- [x] 9.13 [M] Completar revisión ERR con evidencia de ejecución. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-08, D-09, D-14, RQ-09, RQ-10, RQ-12, RQ-14. Verificación: Ocho ERR enlazan código/prueba/resultado/comando/hash y commits inspeccionados, sin PASS sólo textual.
- [x] 9.14 [S] Documentar resultados de pruebas ejecutadas. Área/archivos: `Docs SCRUM-495/07-Pruebas.md`. Origen: D-11, D-12, D-14, RQ-13, RQ-14. Verificación: Comandos, resultados, alcance y pendientes distinguen pruebas controladas, E2E real y puente de consumidor con enlaces a evidencia vigente.

## 10. Entrega y cierre del flujo

- [x] 10.1 [M] Validar reconstrucción local del conjunto. Área/archivos: `DocuArchiCore.sln; pruebas aplicables y local-delivery development`. Origen: D-10, D-14, RQ-12, RQ-14. Verificación: Build/checks focales y receipt del conjunto exacto vigentes, sin ignorar cambios ajenos ni usar Docker.
- [ ] 10.2 [M] Publicar PR por dependencia con checks aplicables. Área/archivos: `sync.md; orquestación; seis repos con implementación`. Origen: D-10, D-14, RQ-12, RQ-14. Verificación: Head revisados y CI requerido satisfactorio; ventana PUBLIC autorizada se restaura PRIVATE sin eludir checks.
- [ ] 10.3 [M] Integrar y verificar entrega final. Área/archivos: `orchestration-state.json; local-delivery final`. Origen: D-10, D-14, RQ-12, RQ-14. Verificación: Merges en orden compatible y hashes/equivalencia/receipt final sobre ramas principales actuales.
- [ ] 10.4 [S] Archivar cambio con evidencia de entrega. Área/archivos: `openspec/changes/archive; Docs SCRUM-495`. Origen: D-14, RQ-13, RQ-14. Verificación: Tareas de implementación/aceptación completas y archivo remoto verificado con trazabilidad al conjunto integrado.
- [ ] 10.5 [S] Cerrar Jira y verificar estado final. Área/archivos: `Jira SCRUM-495; orchestration-state.json`. Origen: D-14, RQ-13, RQ-14. Verificación: Estado Jira finalizado y privacidad final PRIVATE verificados con referencias al archivo y evidencia vigentes.
