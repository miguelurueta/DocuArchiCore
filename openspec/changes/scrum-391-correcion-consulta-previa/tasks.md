## 1. Descubrimiento y decisiones

- [x] 1.1 [S] Confirmar alcance contra BE-08, SCRUM-353 y el endpoint publicado. Área/archivos: `Docs/Architecture/Radicacion/ConsultaPrevia/`, `openspec/changes/archive/2026-07-29-scrum-353-api-copiar-datos-consulta-previa/`. Origen: D-01, RQ-01. Verificación: alcance y no-alcance trazados en `design.md`.
- [x] 1.2 [S] Confirmar pares técnicos con metadatos y conteos de la plantilla 67 de solo lectura. Área/archivos: `detalle_plantilla_radicado`, `rad_gestion`. Origen: D-02, RQ-02. Verificación: evidencia de las cuatro columnas y cobertura entrante/saliente registrada en `design.md`.
- [x] 1.3 [S] Clasificar capacidades reutilizables de terceros y usuarios internos. Área/archivos: `IRemitDestInternoR`, `ConsultaPreviaRadicadoActionRepository`, `TercerosPlantillaValidacionRepository`. Origen: D-03, RQ-03. Verificación: D-03 identifica reutilización y lectura mínima pendiente.
- [x] 1.4 [S] Refinar propuesta, diseño, requisitos y plan de trabajo. Área/archivos: `openspec/changes/scrum-391-correcion-consulta-previa/`. Origen: D-01 a D-04, RQ-01 a RQ-05. Verificación: `openspec validate scrum-391-correcion-consulta-previa --strict`.

## 2. Contratos y modelos

- [x] 2.1 [S] Agregar DTO público opcional de referencia especial y enlazarlo al campo copiable. Área/archivos: `MiApp.DTOs/DTOs/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoDtos.cs`. Origen: D-01, RQ-01. Verificación: serialización omite `referencia` cuando es nula y conserva propiedades existentes.
- [x] 2.2 [S] Agregar modelos internos para los IDs origen y la referencia resuelta. Área/archivos: `MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs`. Origen: D-02, D-03, RQ-02. Verificación: los modelos no incluyen IDs operativos del radicado.

## 3. Lecturas y caso de uso

- [x] 3.1 [M] Exponer lecturas parametrizadas de IDs especiales del origen y de existencia de tercero externo. Área/archivos: `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs`. Origen: D-03, RQ-03. Verificación: usa `DapperCrudEngine + QueryOptions`, alias autenticado y `CancellationToken`.
- [x] 3.2 [M] Centralizar la lista blanca y resolver referencia externa sin inferir desde texto. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs`. Origen: D-02, D-04, RQ-01 a RQ-04. Verificación: solo `remitente/tercero_externo` emite el campo técnico permitido con ID existente.
- [x] 3.3 [M] Reutilizar `IRemitDestInternoR` para validar el destinatario interno activo. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs`. Origen: D-03, RQ-02, RQ-03. Verificación: ID inexistente o `Estado_Usuario != 1` omite la referencia.
- [x] 3.4 [S] Mantener el contrato HTTP, DI y detalle sin cambios de responsabilidad. Área/archivos: `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`, `DocuArchi.Api/Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs`. Origen: D-01, D-03, RQ-04. Verificación: no hay diff funcional en API y la composición resuelve las dependencias existentes.
- [x] 3.5 [S] Registrar observabilidad agregada sin valor visible ni IDs de referencia. Área/archivos: `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionService.cs`. Origen: D-04, RQ-04. Verificación: logs contienen solo conteos, tipo, resultado y `requestId`.

## 4. Pruebas y evidencia

- [x] 4.1 [M] Cubrir remitente externo válido, inexistente y cero en pruebas unitarias. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs`. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: referencia solo para ID externo existente.
- [x] 4.2 [M] Cubrir destinatario interno activo, inactivo e inexistente en pruebas unitarias. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs`. Origen: D-02, D-03, RQ-02, RQ-03. Verificación: referencia solo para usuario activo.
- [x] 4.3 [S] Cubrir omisión opcional, no regresión de campos normales y no uso de `camposDestinoActuales` para IDs. Área/archivos: `tests/TramiteDiasVencimiento.Tests/ConsultaPreviaRadicadoServiceTests.cs`. Origen: D-04, RQ-01, RQ-04. Verificación: JSON/resultado conserva semántica SCRUM-353.
- [x] 4.4 [M] Ampliar el E2E de copiar datos con ambos pares y ausencia segura de referencia. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js`. Origen: D-02 a D-04, RQ-02 a RQ-05. Verificación: escenario real no persiste ni expone IDs operativos.
- [x] 4.5 [S] Ejecutar inventario E2E y registrar la ausencia de cobertura específica. Área/archivos: `Tools/e2e-agent/`. Origen: RQ-05. Verificación: `e2e:inventory --scope SCRUM-391 --format json` devuelve cero hallazgos y recomendación documentable.

## 5. Documentación existente

- [x] 5.1 [S] Actualizar alcance, reglas, criterios y decisión de SCRUM-353. Área/archivos: `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/00-Contexto-Del-Ticket/`. Origen: D-02 a D-04, RQ-05. Verificación: declara pares habilitados, omitidos y fuente de evidencia.
- [x] 5.2 [S] Actualizar resumen, cambios técnicos y funciones. Área/archivos: `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/{01-Resumen.md,02-Cambios-Tecnicos.md,03-Funciones.md}`. Origen: D-01 a D-04, RQ-05. Verificación: detalla parámetros, retornos, repos y no persistencia.
- [x] 5.3 [S] Actualizar contrato API y documento frontend. Área/archivos: `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/{05-Contratos-Api.md,06-Documento-Tecnico-Frontend.md}`. Origen: D-01, D-04, RQ-01, RQ-04. Verificación: muestra JSON con y sin referencia y aplicación atómica al borrador.
- [x] 5.4 [S] Actualizar pruebas, observabilidad y riesgos. Área/archivos: `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/{07-Pruebas.md,08-Observabilidad.md,09-Riesgos-Y-Compatibilidad.md}`. Origen: D-03, D-04, RQ-03 a RQ-05. Verificación: matriz de no regresión, evidencia E2E y riesgo residual explícito.
- [x] 5.5 [S] Actualizar diagramas de casos de uso, secuencia, estados y clases. Área/archivos: `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/Diagramas/`. Origen: D-01 a D-04, RQ-05. Verificación: Mermaid refleja la resolución interna sin alterar detalle.
- [x] 5.6 [S] Crear la bitácora propia de SCRUM-391 sin duplicar la documentación base. Área/archivos: `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-391-correcion-consulta-previa/`. Origen: RQ-05. Verificación: enlaza el flujo base, diseño, contrato, validación y documentos impactados.

## 6. Validación, revisión y publicación

- [x] 6.1 [M] Ejecutar build y pruebas focales de Consulta Previa. Área/archivos: `DocuArchiCore.sln`, `tests/TramiteDiasVencimiento.Tests`. Origen: RQ-01 a RQ-04. Verificación: `dotnet build DocuArchiCore.sln` y filtro `ConsultaPreviaRadicado` pasan.
- [x] 6.2 [M] Ejecutar el E2E real y registrar evidencia o bloqueo reproducible. Área/archivos: `Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js`. Origen: RQ-05. Verificación: aprobado el 2026-08-29 contra la API integrada local de SCRUM-391; evidencia: `Tools/e2e-agent/reports/consulta-previa-radicado-copiar-datos/evidence-2026-08-29T00-49-32-846Z.json`.
- [x] 6.3 [M] Ejecutar revisión arquitectónica y registrar `architecture-review.json` ligado al HEAD. Área/archivos: `openspec/changes/scrum-391-correcion-consulta-previa/architecture-review.json`. Origen: D-01 a D-04, RQ-01 a RQ-05. Verificación: revisión aprobada sin hallazgos bloqueantes; dictamen ligado a `83c9b85d40b790c5ee7f5cd374f31213a9b0c55b`.
- [x] 6.4 [S] Publicar solo después de revisión vigente y entregar trazabilidad por repositorio. Área/archivos: PRs coordinado y satélite. Origen: RQ-05. Verificación: publicación coordinada: MiApp.Models #116, MiApp.DTOs #150, MiApp.Repository #161 y MiApp.Services #266 fusionados; integración final DocuArchiCore #554 publicada después de integrar `main`. <!-- opsxj:post-publish -->
- [x] 6.5 [M] Regenerar el manifiesto inmutable de la integración final y revalidar la PR coordinadora. Área/archivos: `openspec/changes/scrum-391-correcion-consulta-previa/build-manifest.json`, CI multi-repo. Origen: RQ-05. Verificación: el manifiesto activo fija las siete cabeceras; `workspace:reconstruct`, `dotnet restore --locked-mode` y `dotnet build --configuration Release --no-restore` aprobaron con 0 errores, sin usar el manifiesto archivado de SCRUM-387.
