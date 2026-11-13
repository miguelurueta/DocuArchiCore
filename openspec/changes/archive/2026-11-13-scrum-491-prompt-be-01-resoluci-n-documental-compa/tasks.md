# Tareas atómicas de SCRUM-491

Implementación aditiva con pruebas y evidencia local por tarea. La aceptación E2E del consumidor continúa pendiente de adopción en SCRUM-492..495; ninguna tarea de integración interna acredita ese recorrido. D-01..12 en design.md y RQ-01..12 en spec. Complejidad relativa, sin promesa de duración. Rutas nuevas son destinos previstos, no archivos ya implementados. Docs491 = Docs/Architecture/Radicacion/Core/SCRUM-491-resolucion-documental-compartida/.

## 1. Fuente y preparación

- [x] 1.1 [S] Registrar baseline de fuentes y estado de checkouts. Área/archivos: `refinement-source-review.json`. Origen: D-01, D-12, RQ-01, RQ-12. Verificación: 18 hashes y HEAD por catálogo; distinguir inspección estática de runtime.
- [x] 1.2 [S] Contrastar el contrato entregado por SCRUM-496. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/; Traspaso-BE01.md de SCRUM-496`. Origen: D-05, RQ-05. Verificación: firmas selector/revalidación, dirección y ausencia de CancellationToken verificadas en fuente.
- [x] 1.3 [S] Corregir responsabilidad y dependencias de implementación. Área/archivos: `sync.md; orchestration-state.json`. Origen: D-12, RQ-12. Verificación: Models→Repository→Services→API→Core; DTOs solo trazabilidad y configuraciones ajenas preservadas.
- [x] 1.4 [S] Preparar checkouts limpios para código afectado. Área/archivos: `implementation-checkouts.json; repositorios de D-01`. Origen: D-12, RQ-12. Verificación: ramas/base y cambios ajenos identificados sin incorporarlos al ticket.
- [x] 1.5 [S] Inventariar recorridos E2E existentes. Área/archivos: `Tools/e2e-agent; Docs491/Evidencias`. Origen: D-10, RQ-10. Verificación: inventario local guardado y decisión de reutilización sin ejecutar login ni arneses live.

## 2. Contratos internos Models

- [x] 2.1 [M] Definir entradas y resultados de tabla e identidad. Área/archivos: `../MiApp.Models/Models/Radicacion/ResolucionDocumental/`. Origen: D-01, RQ-01. Verificación: IDs, tabla física y consecutivo separados; sin referencias HTTP, SQL cliente o recursos serializables.
- [x] 2.2 [S] Definir motivos internos de resolución. Área/archivos: `../MiApp.Models/Models/Radicacion/ResolucionDocumental/`. Origen: D-03, D-08, RQ-03, RQ-08. Verificación: ausencia, ambigüedad, huérfana, inconsistencia y fallo técnico diferenciables.

## 3. Persistencia Repository

- [x] 3.1 [M] Consultar configuración de plantilla explícita. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/`. Origen: D-02, RQ-02. Verificación: el ID solicitado determina tabla configurada sin seleccionar default.
- [x] 3.2 [M] Validar pertenencia y esquema de tabla resuelta. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/`. Origen: D-02, D-07, RQ-02, RQ-07. Verificación: tabla ajena/malformada o columnas incompatibles rechazadas antes de consulta documental.
- [x] 3.3 [M] Consultar referencias del registro general. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/`. Origen: D-03, RQ-03. Verificación: hasta dos referencias por consecutivo completo con alternativas de columnas constantes acreditadas.
- [x] 3.4 [M] Contrastar la fila documental con su identidad. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/`. Origen: D-03, D-04, RQ-03, RQ-04. Verificación: plantilla/documento/consecutivo/tabla concuerdan y se conservan históricos inactivos válidos.
- [x] 3.5 [M] Preservar causa y secundarios en resultados fallidos. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/`. Origen: D-08, RQ-08. Verificación: Success=false sin excepción no termina como ausencia y limpieza no sustituye la causa.
- [x] 3.6 [M] Conservar recursos transaccionales del llamador. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/`. Origen: D-06, RQ-06. Verificación: misma conexión/transacción y bloqueo solicitado; ningún commit/rollback/dispose ajeno.
- [x] 3.7 [S] Aplicar cancelación observable en lecturas nuevas. Área/archivos: `../MiApp.Repository/Repositorio/Radicador/ResolucionDocumental/`. Origen: D-06, RQ-06. Verificación: cancelación antes/entre etapas y CommandDefinition cuando corresponda; límite sin token documentado.

## 4. Orquestación Services

- [x] 4.1 [M] Resolver tabla explícita sin acoplamiento al alta. Área/archivos: `../MiApp.Services/Service/Radicacion/ResolucionDocumental/`. Origen: D-01, D-02, RQ-01, RQ-02. Verificación: interfaz independiente, alias autenticado y ninguna consulta general obligatoria por sugerencia.
- [x] 4.2 [M] Resolver identidad existente con motivos tipados. Área/archivos: `../MiApp.Services/Service/Radicacion/ResolucionDocumental/`. Origen: D-03, D-04, RQ-03, RQ-04. Verificación: conserva identidad histórica y rechaza contradicciones sin sustituir IDs.
- [x] 4.3 [M] Delegar selección operativa al contrato de SCRUM-496. Área/archivos: `../MiApp.Services/Service/Radicacion/ResolucionDocumental/`. Origen: D-05, RQ-05. Verificación: selector único invocado con dirección interna y resultados propagados sin política duplicada.
- [x] 4.4 [M] Preparar proyección controlada de diagnóstico interno. Área/archivos: `../MiApp.Services/Service/Radicacion/ResolucionDocumental/Errors/`. Origen: D-08, RQ-08. Verificación: causa disponible separada del mensaje funcional; no copia concatenación legacy ni modifica fronteras sin evidencia.
- [x] 4.5 [S] Registrar eventos seguros correlacionados. Área/archivos: `../MiApp.Services/Service/Radicacion/ResolucionDocumental/`. Origen: D-08, RQ-08. Verificación: requestId/etapa/operación/código/estado/duración/actor pertinentes sin excepción cruda ni datos documentales.

## 5. Composición y traspaso

- [x] 5.1 [S] Registrar capacidad en extensión modular existente. Área/archivos: `../DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs`. Origen: D-09, RQ-09. Verificación: interfaces resueltas con motor existente sin endpoint ni registros individuales en Program.cs.
- [x] 5.2 [M] Entregar contrato y adopción a BE-02..05. Área/archivos: `Docs491/Traspaso-BE02-BE05.md`. Origen: D-09, D-11, RQ-09, RQ-11. Verificación: entradas/resultados/ownership/cancelación y normas AGENTS/LEG/ERR/DOC explícitos por repo hermano.

- [x] 5.3 [M] Verificar entrega local de desarrollo. Área/archivos: `opsxj:orchestrate:local-delivery -- SCRUM-491 -Stage development -NonInteractive`. Origen: D-12, RQ-12. Verificación: recibo vigente antes de probar API gestionada; repetir si cambian sus fuentes con cambios ajenos preservados.
## 6. Verificación funcional y compatibilidad

- [x] 6.1 [M] Probar tablas distintas y compartidas. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-02, D-10, RQ-02, RQ-10. Verificación: consulta destino y filtro de plantilla reales; rechazo de tabla fija por conveniencia.
- [x] 6.2 [M] Probar identidad ausente o contradictoria. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-03, D-10, RQ-03, RQ-10. Verificación: ausencia, huérfana, duplicidad e IDs cruzados tienen resultados distintos sin reparación.
- [x] 6.3 [S] Probar histórico de plantilla inactiva. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-04, RQ-04. Verificación: identidad persistida conservada sin permisos adicionales ni sustitución default.
- [x] 6.4 [M] Probar integración de direcciones con selector existente. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/; tests/PlantillaPredeterminadaDireccion.Tests/`. Origen: D-05, D-10, RQ-05, RQ-10. Verificación: activa por dirección y matriz inválida del diseño propagan resultados del selector.
- [x] 6.5 [M] Probar ownership y bloqueos con transacción. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-06, RQ-06. Verificación: recurso del llamador permanece utilizable y se conserva revalidación sin conexión independiente.
- [x] 6.6 [M] Ejecutar integración de esquema en MySQL local aislado. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/; fixtures autorizados`. Origen: D-10, RQ-10. Verificación: nombre/aislamiento, consulta destino y persistencia comprobados; sin Docker ni cambios en referencias compartidas.
- [x] 6.7 [M] Probar causa conocida, desconocida y secundaria. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-08, RQ-08. Verificación: fallos con/sin excepción y limpieza conservan clasificación y causa principal.
- [x] 6.8 [M] Probar alias y seguridad de identificadores. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-07, RQ-07. Verificación: mismo ID en alias diferentes no cruza datos y valores/documentos no forman SQL de identificadores.
- [x] 6.9 [S] Probar cancelación y su límite explícito. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-06, RQ-06. Verificación: pre/entre-etapas observables y ausencia de falsa garantía sobre dependencia sin token.
- [x] 6.10 [M] Observar contrato HTTP y diagnóstico en Production. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/; composición/host de integración`. Origen: D-08, RQ-08. Verificación: respuesta serializada compatible, sanitización antes de truncar y logs correlacionados; host controlado identificado como tal.
- [x] 6.11 [S] Verificar contenedor DI real. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/ResolucionDocumental/`. Origen: D-09, RQ-09. Verificación: resuelve servicio/repositorio sin controller ni repositorio concreto del alta como capacidad compartida.
- [x] 6.12 [M] Ejecutar regresión de Q01 y Q04 existentes. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Radicacion/Tramite/`. Origen: D-06, RQ-06. Verificación: orden/bloqueos/revalidación del alta permanecen sin migración incidental.
- [x] 6.13 [M] Registrar una lectura real por garantía aplicable. Área/archivos: `Docs491/Evidencias/Validacion-Datos-Reales/`. Origen: D-10, RQ-10. Verificación: datos locales existentes contrastados por lectura independiente; resultados/omisiones visibles y ninguna E2E fabricada.

- [x] 6.14 [M] Registrar decisión de cierre sin E2E HTTP y sin adelantar SCRUM-492. Área/archivos: Docs491/Evidencias/decision-cierre-sin-e2e.json y Validacion-Datos-Reales/. Origen: D-09, D-10, RQ-09, RQ-10. Verificación: decisión del usuario conservada; baseline real de 5 HTTP/20 comprobaciones separado de la aceptación del resolvedor, cuya E2E no se ejecutó ni se declara PASS.

## 7. Documentación y revisión

- [x] 7.1 [S] Redactar resumen y cambios propios del ticket. Área/archivos: `Docs491/01-Resumen.md; 02-Cambios-Tecnicos.md`. Origen: D-11, RQ-11. Verificación: enlaces a antecedentes de exploración/SCRUM-496 sin mezclar evidencia histórica.
- [x] 7.2 [M] Exportar inventario desde símbolos implementados. Área/archivos: `Docs491/04-Funciones.md; documentation-local.json; diagram-contract.json`. Origen: D-11, RQ-11. Verificación: firmas/parámetros/retornos/propietarios corresponden al código real, no a nombres propuestos.
- [x] 7.3 [M] Documentar casos de uso de resolución. Área/archivos: `Docs491/02-Modelo-De-Requerimientos.md`. Origen: D-11, RQ-11. Verificación: actores/precondiciones/alternativas/resultados enlazados a símbolos del alcance.
- [x] 7.4 [M] Construir cuatro diagramas canónicos desde código. Área/archivos: `Docs491/Diagramas/`. Origen: D-11, RQ-11. Verificación: casos, secuencia, estados y clases usan símbolos reales y distinción code/external/concept.
- [x] 7.5 [S] Documentar compatibilidad HTTP y frontend. Área/archivos: `Docs491/05-Contratos-Api.md; 06-Documento-Tecnico-Frontend.md`. Origen: D-08, D-09, RQ-08, RQ-09. Verificación: contratos existentes conservados y consumidores BE-02..05 pendientes identificados.
- [x] 7.6 [M] Ejecutar validación DOC local vigente. Área/archivos: `Docs491/documentation-local.json; local-documentation.json`. Origen: D-11, RQ-11. Verificación: DOC-01..08 con hashes actuales y reporte fuera del árbol documental; sin jobs CI nuevos.
- [x] 7.7 [M] Revisar legibilidad por miembro afectado. Área/archivos: `architecture-review.json.codeReadabilityReview`. Origen: D-11, RQ-11. Verificación: LEG-01..08 y significado/XML reales por id/sourceHash; excepciones justificadas por miembro.
- [x] 7.8 [M] Cerrar aplicabilidad y evidencia ERR por delta real. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-08, RQ-08. Verificación: scope justificado, evidencia aplicable por ERR-01..08 y ningún PASS con ejecución pendiente.
- [x] 7.9 [M] Revisar arquitectura contra commits probados. Área/archivos: `architecture-review.json; design.md; sync.md`. Origen: D-12, RQ-12. Verificación: fuentes/contratos/causa/tests/docs vigentes y pendientes explícitos antes de publicar implementación.

## 8. Entrega y publicación

- [x] 8.1 [S] Fijar unidad propia por snapshots reales. Área/archivos: `implementation-snapshots.json; build-manifest.json`. Origen: D-12, RQ-12. Verificación: SHA del código probado y satélites correctos, sin fallback a otro SCRUM.
- [x] 8.3 [M] Publicar con medición después de aprobación vigente. Área/archivos: `opsxj:orchestrate:publish -- SCRUM-491 -NonInteractive -MeasurePublish`. Origen: D-12, RQ-12. Verificación: PRs con cambios reales, unidad validada y reporte de medición; publicación no autoriza merge. <!-- opsxj:post-publish -->
- [x] 8.4 [M] Verificar integración y entrega final al autorizar cierre. Área/archivos: `opsxj:orchestrate:archive; evidencias finales`. Origen: D-12, RQ-12. Verificación: merges/checks y recibo final reales antes de archivo/Jira; conservar datos y cambios ajenos. <!-- opsxj:post-publish -->

Estado de cierre observado: Models #142, Repository #225 y Services #335 integrados con CI aprobado. API #261 publicada pero su job no arrancó por facturación/límite de GitHub Actions; coordinador y archivo siguen pendientes. Evidencia: Docs491/Evidencias/publicacion-ci-parcial.json y medicion-publicacion.json. No se omitieron checks ni se cambió visibilidad.

Recuperación posterior: la ventana pública temporal fue autorizada por el usuario; API #261 aprobó CI y quedó integrada. Los cuatro satélites están mergeados y sus árboles coinciden con los commits revisados. API vuelve a privado; coordinador continúa temporalmente público para completar su CI y archivo. Evidencia: Docs491/Evidencias/integracion-satelites-ci.json.

Entrega previa al archivo verificada: los cinco PRs están mergeados con CI aprobado; el checkpoint final reconstruyó los siete repositorios y compiló la solución. Evidencia: evidencia-entrega-final.json. Este registro no anticipa el merge del PR de archivo ni el cierre de Jira; ambos se verifican mediante el flujo oficial posterior.
