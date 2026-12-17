# Refinamiento SCRUM-509

Estado: propuesta, diseño, especificación y tareas concretados para revisión. No acredita autorización OpenSpec del responsable, SQL aplicado, implementación, build ni E2E.

## Sustitución del scaffolding

Se sustituye la propuesta genérica de tooling Jira por la capacidad storage-processing-administration-rbac sobre APIs existentes. El delta jira-scrum-509 se reemplaza por 24 requisitos funcionales/transversales y 24 escenarios. Las 42 tareas genéricas, todas pendientes, se desglosan en 81: 45 S y 36 M, ninguna L; 2 de refinamiento completadas y 79 pendientes. No había tareas completas anteriores que eliminar.

El usuario indicó «continua» después de identificar refinamiento/diseño/tareas como siguiente etapa. Se aplica openspec-plan-atomic-tasks dentro de este cambio, sin implementar producto ni aprobar el diseño en nombre del usuario.

## Trazabilidad de decisiones

| Decisión | Requisitos principales | Resultado |
|---|---|---|
| D-01 | RQ-04, RQ-05, RQ-24 | propiedad DocumentProcessing y lectores independientes |
| D-02 | RQ-01, RQ-02, RQ-16 | tres capacidades y guarda explícita por operación |
| D-03 | RQ-03, RQ-14, RQ-22 | admisión interna compatible y worker sin sesión HTTP |
| D-04 | RQ-06, RQ-07 | emisión activa y vigencia diferenciada |
| D-05 | RQ-08, RQ-09, RQ-10, RQ-11 | cinco entregables SQL y transición explícita |
| D-06 | RQ-12, RQ-13 | contrato HTTP y diagnóstico ERR compatible |
| D-07 | RQ-14, RQ-15 | regresión de comportamiento durable |
| D-08 | RQ-16 | matriz AC01..10 y solicitudes válidas |
| D-09 | RQ-17, RQ-18 | E2E-R reutilizado y cadena A con login real |
| D-10 | RQ-19, RQ-20 | datos existentes autorizados y evidencia efectiva |
| D-11 | RQ-21, RQ-22 | radiografía documental y legibilidad semántica |
| D-12 | RQ-23, RQ-24 | estrategia PR, entrega y trazabilidad |

## Decisiones de compatibilidad

- No ampliar filtros de delegación ADM_ ni reutilizar capacidades reservadas ADM_RBAC.
- No introducir políticas que cambien el rechazo previo al filtro; mantener guarda de servicio y frontera HTTP.
- Conservar SecurityException en la admisión interna histórica; el servicio HTTP mantiene StorageProcessingException.
- No renombrar firmas públicas a ciegas: LEG exige excepción de compatibilidad por miembro con consumidor/contrato concreto y XML real.
- Operar no implica consultar: statusUrl puede requerir una capacidad distinta a la de admisión.
- JWT administrativo previo conserva claims; ACL documental se revalida con el mismo token.
- No traducir la inicialización validada de OpenSpec a una aprobación funcional.

## Plan, estado y bases

PR 815 verificado abierto con head inicial 18e4699313deac4040c156288d529e3f9e6aafcf. Se corrige su referencia n/a inicial en estado/sync; no se declara fusionado ni CI aprobado.

Services -> API -> Core, con topology none y dependencias explícitas. Services/API permanecen traceability_only hasta diffs de implementación; el PR Plan describe su publicación futura. DTOs/Models/Repository/Abstractions no tendrán PR si permanecen intactos.

Se conserva flowRunId y la resolución previa vacía queda trazable en el commit inicial. Las bases de desarrollo verificadas son Services 45a32a4111aaad6cb56e200549100e3d12186a4b y API 20bc26338af01d62f86a56b35430f0f7b23abf2e. Son baselines, no implementación ni commits finales. El manifiesto final fijará siete SHA de integración.

## Precondiciones operativas pendientes

- Preflight real de esquema/motores/conector y asignaciones explícitas antes del corte.
- Cuentas/credenciales y conjuntos existentes aptos para E2E-D, con plan de ámbito/filas/comandos/límites/restauración autorizado.
- JWT fabricado solo acredita modo focal; login en otra base y fixture independiente no acreditan cadena A.
- Falta de casos aptos/permiso/entorno bloquea ese E2E y el cierre; no se reemplaza con fixtures ni se hereda autorización de Sidebar.
- En API se observaron cambios locales en DocuArchi.Api.csproj.user y appsettings.Development.json. Este refinamiento no los modifica, incorpora ni revierte; conservarlos y revisarlos al preparar la entrega local, sin publicar su contenido sensible.

## Validación de esta etapa

Ejecutar OpenSpec estricto, control oficial de PR Composition Strategy/estado/topología y auditoría de cobertura D/RQ/tareas. Comprobar rutas de fuentes y hashes locales. Registrar resultados de planificación en Evidencias/Refinamiento/, separados de evidencia de código productivo.

No crear architecture-review.json con requisitos ERR aprobados sin implementación ni pruebas. No activar flags de aprobación OpenSpec/arquitectónica por un PASS textual. Los SQL siguen como tareas de creación, no como migraciones aplicadas.

## Estructura SQL incorporada por indicación del usuario

Fuente: D:\imagenesda\GestorDocumental\Programa gestion documental\Documentacion Casos de uso\gestor documental\base de datos\bsd-base-modulo-admon-2026-08-06/sql-administracion-organizado. Se verificaron estáticamente sus 21 SQL/307 sentencias, hashes, 8 tablas, 20 FK, 17 permisos, 2 perfiles y 7 nodos; no se ejecutó SQL ni se modificó la carpeta externa. La evidencia histórica de MySQL de ese paquete no acredita SCRUM-509.

Se adapta D-05 y RQ-08..RQ-11 a sus carpetas/propiedad, parámetros explícitos, DML COMMIT/ensayo ROLLBACK y manifiesto/inventario. Los cinco entregables originales se conservan con las ubicaciones documentadas; la nueva tarea 2.7 registra el contrato del incremental. Total actualizado: 81 tareas, 2 de refinamiento y 79 pendientes; no se marca ejecutada ninguna tarea SQL.

ADM_OCR_ALMACENAMIENTO_CONSULTA ya está descrito como visibilidad de menú, módulo PROCESAMIENTO_DOCUMENTAL. No concede A01..A09 ni autoriza asignar automáticamente nuevas capacidades a ADMINISTRADOR. Se mantienen separados base, permisos, concesiones y membresías manuales.

El push del commit de refinamiento 166fe1af8 fue interrumpido: GitHub confirmó que PR 815 seguía en 18e4699313deac4040c156288d529e3f9e6aafcf durante esta revisión. No presentar el refinamiento local como publicado hasta verificar su actualización remota.

## Ajuste comprobado durante implementación (2026-12-15)

Program.cs no incorpora comentarios XML en Swagger. D-06 y tarea 4.1 se concretan con un IOperationFilter limitado a StorageProcessingController y ConfigureSwaggerGen en el módulo existente; no cambia la autorización runtime. Se usa el ejecutor Node/PowerShell reutilizable para el ensayo SQL real en vez de duplicarlo en una prueba C#; tarea 2.6 conserva la misma verificación. El refinamiento estático inicial permanece como evidencia histórica de planificación. Las marcas actuales se respaldan en preflight, pruebas focales/HTTP y los 19 casos SQL aislados de la carpeta SCRUM-509. No acreditan E2E ni despliegue compartido.

## Aprobación explícita del responsable — 2026-12-17

El usuario respondió «aprobada» a la solicitud explícita de aprobación OpenSpec y candidata de SCRUM-509 para continuar publicación e integración. Candidata funcional 96a353076dc57118b0729c157c8be9270bbc3b07 y revisión 9ff871146b29674ec662d801c3baa73f099cf2be. Se aceptan las tres observaciones documentadas; no se atribuyen merges, reconstrucción o cierre pendientes. Evidencia: Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-509-autorizacion-administrativa-rbac/Evidencias/aprobacion-openspec-20261217.json.
