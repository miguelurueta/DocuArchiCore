# Tareas de SCRUM-244

Refinamiento: 2026-10-21. Las casillas completadas de la implementación original conservan trazabilidad histórica; no prueban por sí solas vigencia sobre los checkouts actuales. Los nuevos pendientes reflejan hallazgos y validaciones del refinamiento. No se modificó lógica productiva ni se publicó/archivó el cambio durante esta revisión.

## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-244 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 No se requiere tabla ni modelo nuevo; se reutilizan DTOs y servicio existentes.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Clasificar históricamente el cambio como API nueva; distinguir el E2E registrado después de la validación vigente pendiente.
- [x] 2.5 Confirmar ruta Docs/Email/Despacho/Core/SCRUM-244-controlador-correo/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-244/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.
- [x] 3.4 Refinar design/spec/tasks contra código y documentación actual; validar el cambio con OpenSpec en modo estricto.

## 4. Implementacion Por Repo

- [x] 4.1 Controller implementado solo en DocuArchi.Api.
- [x] 4.2 No se requieren DTOs nuevos; se reutilizan los existentes.
- [x] 4.3 No se requieren Models nuevos.
- [x] 4.4 Se consume IServiceDespachoCorreo existente.
- [x] 4.5 No se agregan repositorios; el Controller no accede a persistencia.
- [x] 4.6 DI existente se conserva en extension modular.
- [x] 4.7 Verificar respuestas generadas por el controlador con AppResponses<T>, Code, UserMessage y RequestId; registrar por separado las brechas de fábrica/catálogo y logging, sin afirmar sanitización completa de sinks.

## 5. Documentacion Tecnica

- [x] 5.1 Crear documentacion en la ruta canonica de SCRUM-244.
- [x] 5.2 No aplica como FIX; se verifico que no habia documentacion especifica previa.
- [x] 5.3 Crear contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.
- [x] 5.5 Contrastar documentación y cinco variantes de uso con los checkouts locales; corregir claims emp/defaulalias, MapStatus, correlación, remitente, idempotencia y publicación.
- [x] 5.6 Registrar alcance explícito de 32 tipos y 410 entradas, siete diagramas requeridos, convención code/external/concept y huellas de fuentes; sustituir el flujo ajeno de instrumentos archivísticos sin romper su ruta histórica.

## 6. Pruebas

- [x] 6.1 Conservar evidencia histórica de build de API con 0 errores; el refinamiento documental no repitió un build completo de la API.
- [x] 6.2 Conservar registro histórico de 9 tests focales; architecture-review.json registra posteriormente 10. No confundirlos con las 7 pruebas documentales actuales.
- [x] 6.3 Ejecutar contract tests aplicables: contratos incluidos en suite focal.
- [x] 6.4 Ejecutar DI tests aplicables: resolucion/regresion incluida en suite focal.
- [x] 6.5 Ejecutar inventario E2E local; findings documentales, sin cobertura especifica y sin afirmar E2E.
- [x] 6.6 Implementar prueba documental con metadatos compilados, Roslyn y parser Mermaid; validar propietarios, parámetros, retornos, nulabilidad, sobrecargas, DTOs y funciones locales.
- [x] 6.7 Ejecutar validación documental local: 7 xUnit y 7 Node aprobadas, incluidas pruebas negativas; registrar comandos, resultado y límites en 05-Pruebas.md.
- [x] 6.8 Integrar contratos documentales en los workflows existentes, incluida ruta sin validación pesada; comprobar sintaxis YAML y staging sin ocultar archivos eliminados. Integración preparada, ejecución remota no realizada.
- [x] 6.9 CI remoto aprobado para el head 329cea2646c000f500cbcfa73a4eb624fd17fb23: run 39672084983 reconstruyó dependencias, compiló backend y aprobó estructura documental, contratos de diagramas contra código y gate inmutable.
- [x] 6.10 Justificar formalmente no repetir E2E para una entrega solo documental/pruebas; conservar evidencia histórica ligada a su snapshot y documentar límites HTTP/DB/cola. No se modificó API/seguridad/persistencia.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revisión arquitectónica original; registrar que evolucionó de bloqueada a passed en la evidencia histórica del 2026-09-16.
- [x] 7.2 Conservar architecture-review.json como evidencia histórica ligada a su commit; no se renovó durante el refinamiento.
- [x] 7.3 Revisión arquitectónica renovada sobre el SHA final. Las brechas de ErrorCatalog/factory, logging de Exception, telemetría y composición DI quedan documentadas como brechas productivas fuera del alcance documental; no se certifican como resueltas.
- [x] 7.4 Comparar PR API #239 con #220/main: implementacion ya integrada por #220 y extendida en main; #239 cerrado como redundante. Seguimiento documental en PR Core #715.
- [x] 7.5 Reconciliar design, sync.md, orchestration-state.json y evidencias con API #220, API #239 cerrado, Core #715, run 39672084983 y merge 32bc831e; no se crearon PRs vacíos para repos de trazabilidad.

## 8. Publicacion

- [x] 8.1 Publicación completada mediante PR Core #715 con revisión vigente, CI remoto aprobado y merge verificable. <!-- opsxj:post-publish -->
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
- [x] 8.3 Archivar el cambio mediante el flujo OpenSpec aplicable después de completar validaciones/publicación y verificar que no queden requisitos sin resolver. <!-- opsxj:post-publish -->
- [x] 8.4 Sincronizar el cierre de Jira con publicación, integración y archivado verificables; evidencia final ligada a PR #715, run 39672084983 y merge 32bc831e. <!-- opsxj:post-publish -->

## Fuera del alcance de estas tareas

La implementación o revisión funcional completa de Worker, proveedores, recuperación, Webhooks, DLQ y almacenamiento de adjuntos se gestiona en sus tickets/cambios correspondientes. Su presencia en la DI o en un inventario estructural no acredita funcionamiento. Adjuntos no se incorporan al contrato actual mediante este refinamiento.

El bloqueo externo observado el 2026-10-21 se resolvió mediante una ventana temporal de visibilidad autorizada. El run 39672084983 finalizó en success, el PR #715 se fusionó y DocuArchiCore quedó nuevamente privado.
