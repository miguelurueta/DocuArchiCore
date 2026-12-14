# Plan de implementación — SCRUM-508

Un único encargo backend; cada tarea tiene un resultado y una verificación principal. Los puntos marcados corresponden a resultados ya comprobados; las evidencias distinguen pruebas de contrato, integración y verificaciones pendientes. El usuario creó la tabla operativa y el E2E autorizado sobre cuentas existentes aprobó 9/9 pasos con entradas, salidas y filas SQL registradas. Los 38 pendientes genéricos del generador se sustituyen por este mapa; no había tareas completadas que preservar.

## 1. Contexto y precondiciones

- [x] 1.1 [S] Consolidar el alcance aprobado, fuentes y contexto local de ocho repositorios. Área/archivos: proposal.md, design.md, openspec/context/multi-repo-context.md y Evidencias/contexto-inicial-repos.json. Origen: D-01, D-03, D-09; RQ-02, RQ-17. Verificación: prompt original conserva su SHA y los ProjectReference justifican DTOs → Models → Repository → Services → API → Core.
- [x] 1.2 [S] Definir contrato observable, errores y transiciones de revisión. Área/archivos: design.md y specs/account-sidebar-preferences/spec.md. Origen: D-01, D-02, D-05, D-07; RQ-01..RQ-18. Verificación: OpenSpec estricto valida requisitos con escenarios y la revisión máxima tiene resultado explícito.
- [x] 1.3 [M] Comprobar acceso de lectura con el conector y fábrica efectivos contra el motor objetivo. Área/archivos: MiApp.Repository/Repositorio/DataAccess y tests/MiApp.Repository.Tests. Origen: D-04, D-05; RQ-06, RQ-11. Verificación: consulta real de versión/metadatos funciona con la dependencia actual o registra incompatibilidad concreta sin degradación global.
- [x] 1.4 [S] Acreditar un entorno aislado y autorizado para los fixtures de integración. Área/archivos: MiApp.Repository/tests/MiApp.Repository.Tests y documentación SCRUM-508/Evidencias. Origen: D-04, D-10; RQ-18. Verificación: destino/versión/limpieza de fixtures quedan documentados sin credenciales ni uso de cuentas operativas.

## 2. Contratos y modelo

- [x] 2.1 [M] Crear la solicitud PUT con binding estricto. Área/archivos: MiApp.DTOs/DTOs/Account/Preferencias/Sidebar y tests/MiApp.DTOs.Tests. Origen: D-02; RQ-04, RQ-05. Verificación: pruebas rechazan omisiones, null, tipos, revisión inválida y campos extra/duplicados.
- [x] 2.2 [M] Crear la respuesta con nombres JSON y nulabilidad acordados. Área/archivos: MiApp.DTOs/DTOs/Account/Preferencias/Sidebar y tests/MiApp.DTOs.Tests. Origen: D-01, D-02, D-06; RQ-06, RQ-07. Verificación: serialización efectiva contiene sidebarColor/sidebarPattern/revision/updatedAt, incluida fecha null por ausencia.
- [x] 2.3 [M] Representar preferencia y resultados internos de persistencia. Área/archivos: MiApp.Models/Models/Account/Preferencias/Sidebar. Origen: D-04, D-05; RQ-08, RQ-09, RQ-12. Verificación: compila con clave compatible INT UNSIGNED, revisión y fechas, sin depender del resultado HTTP como contrato de persistencia.

## 3. Migración compatible

- [x] 3.1 [M] Versionar la creación de la única tabla nueva. Área/archivos: Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar/Sql. Origen: D-04; RQ-08, RQ-15. Verificación: script del motor objetivo crea PK/FK, tipos, nulabilidad y códigos binarios sin backfill ni tablas adicionales.
- [x] 3.2 [M] Verificar integridad y efecto de RESTRICT en fixtures. Área/archivos: MiApp.Repository/tests/MiApp.Repository.Tests. Origen: D-04; RQ-02, RQ-15. Verificación: una segunda fila por propietario y una FK inexistente fallan; desactivación conserva el dato y borrado físico queda controlado.
- [x] 3.3 [S] Documentar instalación y reversión que conserva preferencias. Área/archivos: documentación SCRUM-508/Sql y 02-Cambios-Tecnicos.md. Origen: D-04, D-10; RQ-15, RQ-18. Verificación: la reversión de aplicación preserva filas y cualquier DROP queda separado como operación destructiva autorizada.

## 4. Resolución de propietario

- [x] 4.1 [M] Consultar proyecciones mínimas de identidad y relación directa por módulo. Área/archivos: MiApp.Repository/Repositorio/Account/Preferencias/Sidebar. Origen: D-03; RQ-02, RQ-03. Verificación: consultas parametrizadas encuentran el origen y Relacion_Gestion sin credenciales, búsquedas inversas LIMIT 1 ni campos de estado inventados.
- [x] 4.2 [M] Acreditar principal, ámbito y propietario con mecanismos existentes. Área/archivos: MiApp.Services/Service/Account/Preferencias/Sidebar. Origen: D-03, D-07; RQ-01, RQ-02, RQ-03. Verificación: claims/contexto se validan, RECOVERY se deniega y no existe fallback silencioso de alias.
- [x] 4.3 [M] Probar aislamiento y excepciones históricas del vínculo. Área/archivos: MiApp.Services/tests/MiApp.Services.Tests. Origen: D-03; RQ-01, RQ-02, RQ-03. Verificación: mismos propietarios comparten estado, ids iguales de módulos no se confunden y vínculos 0/inexistentes/contradictorios o cuentas sin vigencia fallan controladamente.

## 5. Persistencia y concurrencia

- [x] 5.1 [M] Implementar lectura que distingue ausencia y fallo. Área/archivos: MiApp.Repository/Repositorio/Account/Preferencias/Sidebar y tests/MiApp.Repository.Tests. Origen: D-04, D-05; RQ-06, RQ-07. Verificación: GET de persistencia no inserta y QueryResult fallido nunca se transforma en ausencia.
- [x] 5.2 [M] Implementar protocolo transaccional de guardado por propietario. Área/archivos: MiApp.Repository/Repositorio/Account/Preferencias/Sidebar. Origen: D-05, D-06; RQ-08, RQ-09, RQ-10, RQ-12, RQ-14. Verificación: misma conexión/transacción protege propietario y revisión, verifica filas y confirma el par antes de éxito.
- [x] 5.3 [M] Verificar las dos carreras de creación y modificación. Área/archivos: MiApp.Repository/tests/MiApp.Repository.Tests. Origen: D-05; RQ-11. Verificación: dos conexiones coordinadas producen un ganador y un 409 equivalente sin duplicados ni mezcla de valores.
- [x] 5.4 [M] Verificar fallos de resultado, rollback y confirmación incierta. Área/archivos: MiApp.Repository/tests/MiApp.Repository.Tests y DatabaseOperationDiagnostics. Origen: D-05, D-06, D-07; RQ-14, RQ-16. Verificación: cero filas no acredita éxito, Cause se conserva y fallos secundarios no sustituyen la causa principal.

## 6. Caso de uso y errores

- [x] 6.1 [M] Implementar consulta con defaults solo por ausencia real. Área/archivos: MiApp.Services/Service/Account/Preferencias/Sidebar y tests/MiApp.Services.Tests. Origen: D-02, D-03, D-06; RQ-05, RQ-06, RQ-07. Verificación: usuario válido sin fila recibe blue/none/0/null y la dependencia fallida mantiene un error.
- [x] 6.2 [M] Implementar guardado y restablecimiento del par. Área/archivos: MiApp.Services/Service/Account/Preferencias/Sidebar y tests/MiApp.Services.Tests. Origen: D-02, D-05, D-06; RQ-05, RQ-08, RQ-09, RQ-10, RQ-12, RQ-13, RQ-15. Verificación: se verifican 36 pares, cambio/no cambio, revisión obsoleta idéntica, máximo y reset con fechas coherentes.
- [x] 6.3 [M] Definir catálogo y proyección de errores de preferencias. Área/archivos: MiApp.Services/Service/Account/Preferencias/Sidebar. Origen: D-07; RQ-01, RQ-03, RQ-16. Verificación: los seis códigos/status del diseño producen mensajes funcionales y diagnóstico seguro con requestId.
- [x] 6.4 [M] Integrar mapping entre resultado interno y DTO público. Área/archivos: MiApp.Services/Service/Mapping y Account/Preferencias/Sidebar. Origen: D-01, D-06, D-08; RQ-07, RQ-13. Verificación: response refleja valores persistidos y UTC sin filtrar identidad, configuración privada ni causa cruda.

## 7. Frontera HTTP y composición

- [x] 7.1 [M] Exponer GET y PUT con el contrato público. Área/archivos: DocuArchi.Api/Controllers/Account/Preferencias/Sidebar. Origen: D-01, D-02, D-07; RQ-01, RQ-04, RQ-07. Verificación: acciones autenticadas devuelven AppResponses/status efectivo/no-store y delegan exclusivamente al caso de uso.
- [x] 7.2 [M] Componer challenge/forbid y binding de la capacidad sin alterar otras rutas. Área/archivos: DocuArchi.Api/Infrastructure y tests/DocuArchi.Api.Tests. Origen: D-07, D-08; RQ-01, RQ-04, RQ-07, RQ-17. Verificación: host real conserva 401/403 de tipologías y entrega el sobre propio para sidebar y JSON inválido.
- [x] 7.3 [M] Registrar el componente en una extensión DI modular. Área/archivos: DocuArchi.Api/Infrastructure/DependencyInjection/PreferenciasUsuarioSidebarServiceCollectionExtensions.cs y Program.cs. Origen: D-08; RQ-17, RQ-18. Verificación: descriptores/lifetimes resuelven servicios, preservan la cadena de autorización y Program.cs solo agrega llamada de alto nivel.
- [x] 7.4 [M] Documentar las dos operaciones nuevas en Swagger. Área/archivos: DocuArchi.Api/Program.cs y Controllers/Account/Preferencias/Sidebar. Origen: D-01, D-08; RQ-07, RQ-17. Verificación: v1/transversal incluyen Cuenta.Preferencias con enums, nulabilidad y status acordados sin modificar contratos previos.
- [x] 7.5 [M] Completar entrega local de desarrollo antes de API gestionada. Área/archivos: estado OpenSpec SCRUM-508 y opsxj:orchestrate:local-delivery -Stage development. Origen: D-09; RQ-18. Verificación: entrega local queda confirmada para los commits de desarrollo y conserva respaldos/configuración ajena.

## 8. Validación integrada

- [x] 8.1 [M] Ejecutar contrato HTTP serializado en Production. Área/archivos: DocuArchi.Api/tests/DocuArchi.Api.Tests. Origen: D-01, D-02, D-07, D-08; RQ-01, RQ-04, RQ-07, RQ-17. Verificación: peticiones reales observan binding, nombres JSON, 200/400/401/403/409/500/503 y no-store.
- [x] 8.2 [M] Verificar aislamiento entre módulos y cuentas por HTTP. Área/archivos: DocuArchi.Api/tests/DocuArchi.Api.Tests con fixtures propios. Origen: D-03; RQ-02, RQ-03. Verificación: identidades autorizadas comparten solo su propietario; intentos ajenos y cuentas no vigentes no leen ni escriben.
- [x] 8.3 [M] Verificar carreras y T1–T5 desde la frontera HTTP. Área/archivos: DocuArchi.Api/tests/DocuArchi.Api.Tests y MiApp.Repository/tests/MiApp.Repository.Tests. Origen: D-05; RQ-08, RQ-09, RQ-10, RQ-11, RQ-12. Verificación: respuestas de dos solicitudes independientes concuerdan con una sola fila y revisión resultante, incluido límite.
- [x] 8.4 [M] Verificar UTC y durabilidad con reinicio de host/sesión. Área/archivos: DocuArchi.Api/tests/DocuArchi.Api.Tests y fixtures persistentes aislados. Origen: D-06; RQ-13, RQ-15. Verificación: otra sesión/host recupera el dato y PUT/GET muestran la misma fecha UTC persistida; logout conserva la fila.
- [x] 8.5 [M] Verificar propagación y sanitización de fallos en Production. Área/archivos: DocuArchi.Api/tests/DocuArchi.Api.Tests y MiApp.Services/tests/MiApp.Services.Tests. Origen: D-07, D-08; RQ-14, RQ-16. Verificación: causas conocidas/desconocidas, resultado fallido y rollback secundario se correlacionan sin SQL, secretos ni PII, sanitizando antes de truncar.
- [x] 8.6 [M] Comparar OpenAPI y autorización histórica antes/después. Área/archivos: DocuArchi.Api/tests/DocuArchi.Api.Tests y snapshots por commit. Origen: D-01, D-08; RQ-17. Verificación: aparecen solo dos operaciones nuevas y los contratos existentes, incluida tipología, conservan comportamiento.
- [x] 8.7 [S] Registrar inventario E2E y ejecutar únicamente el recorrido autorizado. Área/archivos: Tools/e2e-agent e informe SCRUM-508/05-Pruebas.md. Origen: D-10; RQ-18. Verificación: inventario local fundamenta escenario/runner o limitación; pruebas no ejecutadas quedan pendientes sin PASS ficticio.

## 9. Documentación y revisiones del código

- [x] 9.1 [M] Documentar la implementación real con contratos y cuatro diagramas. Área/archivos: Docs/Account/Preferencias/Sidebar/Core/SCRUM-508-preferencias-personales-sidebar. Origen: D-10; RQ-18. Verificación: resumen, cambios, funciones, contratos API/frontend, pruebas y diagramas representan símbolos/casos reales y enlazan antecedentes.
- [x] 9.2 [M] Revisar legibilidad semántica de todos los miembros productivos afectados. Área/archivos: repositorios afectados y architecture-review.json.codeReadabilityReview. Origen: D-10; RQ-18. Verificación: LEG-01..08 verifica español, Async, XML, parámetros/retorno y excepciones impuestas con hashes actuales.
- [x] 9.3 [M] Registrar la evidencia HTTP por ERR-01..ERR-08. Área/archivos: architecture-review.json.apiErrorReview y documentación SCRUM-508/Evidencias. Origen: D-07, D-10; RQ-16, RQ-18. Verificación: ocho entradas justificadas apuntan a código/prueba/resultado/comando/hash efectivos en Production.
- [x] 9.4 [M] Validar documentación local de la implementación. Área/archivos: documentation-local.json, diagram-contract.json y local-documentation.json del cambio. Origen: D-10; RQ-18. Verificación: DOC-01..08 pasa localmente con inventario Roslyn, firmas/diagramas/casos vigentes y sin tareas nuevas en CI.

## 10. Integración y cierre

- [x] 10.1 [M] Fijar la unidad candidata local de siete commits revisados. Área/archivos: build-manifest.json, dependencyResolution y sync.md de SCRUM-508. Origen: D-09; RQ-18. Verificación: los siete SHA corresponden a las fuentes revisadas y entregadas localmente, sin reutilizar unidad documental ajena; la unidad final con dependencias integradas se fija en 10.4.
- [x] 10.2 [M] Validar la reconstrucción local completa de la unidad candidata. Área/archivos: PR Core #813, manifiesto candidato y evidencia de reconstrucción local. Origen: D-09; RQ-17, RQ-18. Verificación: build de los siete repositorios y pruebas focales pasan para la misma unidad inmutable; la reconstrucción remota final sigue siendo obligatoria en 10.4.
- [x] 10.3 [S] Confirmar revisión OpenSpec y arquitectura sobre la candidata de publicación. Área/archivos: design.md, specs/account-sidebar-preferences/spec.md, tasks.md y architecture-review.json. Origen: D-09, D-10; RQ-18. Verificación: la confirmación está ligada al contenido revisado, sin flags ficticios ni incumplimientos pendientes.
- [ ] 10.4 [M] Publicar satélites e integración en orden del PR Plan cuando estén autorizados. Área/archivos: opsxj:orchestrate:publish y PRs DTOs/Models/Repository/Services/API/Core. Origen: D-09; RQ-18. Verificación: cada consumidor verifica dependencias; tras integrar satélites se fijan los siete SHA finales y el PR Core exige full_reconstruct de esa unidad antes de merge <!-- opsxj:post-publish -->.
- [ ] 10.5 [M] Confirmar entrega local final y cierre trazable de SCRUM-508. Área/archivos: opsxj:orchestrate:local-delivery -Stage final y evidencias de archive. Origen: D-09, D-10; RQ-15, RQ-18. Verificación: entrega final confirmada, PRs autorizados fusionados y evidencia vigente antes de cerrar Jira <!-- opsxj:post-publish -->.
