## Context

Ver la motivación en proposal.md. El cambio generado por OPSXJ contenía un esqueleto genérico: este refinamiento lo sustituye por contrato, decisiones y tareas ejecutables. No se ha implementado el endpoint ni se ha ejecutado su E2E.

## Context Reference

Contexto actual: `openspec/context/multi-repo-context.md`; baseline: `openspec/context/OPSXJ_BACKEND_RULES.md`. Las instrucciones actuales de AGENTS/LEG/ERR/DOC y del usuario prevalecen sobre menciones históricas de DI individual o Docker. No crear motores nuevos ni EF; reutilizar mecanismos existentes, SQL parametrizado y DI modular.

Fuentes y SHA de los siete checkouts: `Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/Evidencias/inspeccion-fuentes-planificacion.json`. BE-01/SCRUM-491 y BE-06/SCRUM-496 ya están integrados; no inventar dependencia de PR abierto. Consulta Previa SCRUM-492/493/494 aporta compatibilidad y precedentes, no la implementación de esta búsqueda.

## Goals / Non-Goals

**Goals:** endpoint completo v1, selección explícita segura, contexto fiel, errores observables y verificaciones reales antes de aceptación.

**Non-Goals:** editar React, cambiar detalle/alta/acciones o permisos, reparar configuración/datos, crear tablas/índices, arrancar Docker o desplegar IIS. Ningún permiso anterior de fixtures se traslada automáticamente.

## Decisions

### D-01 — Capacidad nueva y fronteras por capa

Controller propio en Controllers/Radicacion/Radicados/Autocomplete, contratos en DTOs/Radicacion/Radicados/Autocomplete, modelos en Models/Radicacion/Radicados/Autocomplete, servicio en Service/Radicacion/Radicados/Autocomplete y repositorio en Repositorio/Radicador/Radicados/Autocomplete. Controller delega al servicio; sólo Repository contiene SQL. No reutilizar el query ni autocomplete de campos de Consulta Previa: su filtro de consecutivo puede estar deshabilitado.

### D-02 — Request y binding locales

Fijar nombres JSON camelCase por atributo sólo en DTOs nuevos, sin cambiar PropertyNamingPolicy ni AppMeta/AppError. Adoptar el patrón existente de filtro local anterior a ModelStateInvalidFilter (Order=-3000), aplicado únicamente a esta acción; entregar su propio AppResponses y no copiar errores de Expedientes. Distinguir limite omitido=10 de null explícito inválido. Validar tipos sin convertir cadenas, fracciones o booleanos a números. idPlantilla positivo entero seguro de JavaScript; un ID válido fuera de int no se trunca ni desborda: al no existir en el catálogo int, devuelve 404. Error de binding asignable a un campo conocido conserva su código de campo; JSON ilegible/request ausente/tipo no atribuible usa SOLICITUD_INVALIDA.

### D-03 — Contexto y configuración operativa compartidos

Obtener defaulalias y usuarioid desde IClaimValidationService, con actor positivo compatible con int. Autenticación/autorización existentes mantienen 401/403, incluso cuerpo vacío. ResolverTablaPlantillaRadicacionAsync acredita selección explícita y tabla; ResolverPlantillaOperativaRadicacionAsync valida única activa por dirección antes de filtrar default. Llamar sin idPlantillaEsperada ni transacción de escritura y comparar el ID obtenido con la selección, nunca sustituirla. Falta de plantilla=404, dirección/selección incompatible=400 TIPO_INVALIDO; configuración ausente/duplicada/default incoherente=500 CONFIGURACION_INVALIDA. Mantener causa original del resolver al traducir al catálogo nuevo. No cambiar resolución histórica.

### D-04 — Fuente documental y contexto acreditados

Acreditar por configuración, escritor y metadatos la tabla permitida y columnas reales para PK documental, plantilla, consecutivo, asunto, nombre del remitente y fecha de radicación. Crear matriz por dirección, sin adivinar el rol a partir del nombre histórico. Ausencia opcional acreditada permite null; columna configurada inexistente o fallo de consulta es error. No aceptar tabla/alias/SQL del cliente. Conservar asunto completo y fecha civil persistida, sin conversión UTC ni fecha documental como sustituto.

### D-05 — Consulta propia literal y acotada

Usar DapperCrudEngine/QueryOptions para las lecturas compatibles. Identificadores SQL sólo desde configuración/metadata validados y delimitados por proveedor; valores y patrón parametrizados, escapando %, _ y escape del proveedor. Aplicar plantilla antes de ordenar y limitar; búsqueda exclusivamente sobre consecutivo, sin COUNT global ni búsquedas N+1. Contraste opcional con registro general acotado a la misma plantilla/candidatos; no iniciar desde índice global. Justificar una lectura directa sólo si el engine no expresa una garantía necesaria, preservando cancelación y parámetros.

### D-06 — Identidades, orden y paginación

Proyectar PK documental y selección explícita, validar enteros seguros positivos y consecutivo completo. Orden por consecutivo del proveedor, idPlantilla e idRadicado asc. Obtener limite+1 identidades únicas válidas, devolver hasta limite y hasMore. No deduplicar silenciosamente contradicciones ni filtrar inválidos para fabricar una página: ambigüedad/inconsistencia implica 409. Resolver validación de duplicados con consultas acotadas por lote/agrupación, nunca resolver compartido por item. El detalle actual limita a 60: acreditar ida sugerencia→detalle, conservando ruta/códigos. Si aparecen consecutivos incompatibles o ambigüedad que el detalle rechaza, registrar discrepancia bloqueante y resolver explícitamente antes de aceptar; no truncar ni ampliar detalle incidentalmente.

### D-07 — Contrato HTTP completo

Items con idRadicado, idPlantilla, radicado, label idéntico a radicado, tipo normalizado, asunto, remitente y fechaRadicacion; todos presentes, tres últimos nullable. data contiene items/hasMore; vacío=200. Mensaje de éxito Consulta de radicados realizada. AppMeta PascalCase: Total devuelto, Page=1, PageSize efectivo, Status=ok, RequestId correlacionado, ResponseVersion=1.0, RetryAfterMs/Metadata=null en éxito. No exponer tabla en nombre visible ni IDs del índice como documental.

### D-08 — Catálogo y preservación de causa

Crear catálogo y proyección propios RADICADOS_AUTOCOMPLETE_* con los once códigos v1; no modificar fábricas de Consulta Previa, detalle, alta o resolver. Reutilizar DatabaseOperationDiagnostics y correlación; el resultado fallido sin excepción conserva motivo/causa disponible. No clasificar toda excepción como 503: sólo indisponibilidad transitoria acreditada; resto consulta/mapeo=500 CONSULTA_FALLIDA. Fallos de liberación no sustituyen causa principal. data=null, mensaje funcional y AppError Message=UserMessage, Type/Code/Field exactos, contadores=0. meta.Metadata Stage/Operation/TechnicalCode/TechnicalDetail segura en Production; si no existe causa precisa, TechnicalCode=null y detalle explícito de indisponibilidad de causa, sin inventarla. RetryAfterMs sólo conocido.

### D-09 — Observabilidad y cancelación

Sanitizar antes de truncar, preferir proyecciones y descripciones controladas, prohibir SQL/rutas/stack/secrets/PII/contenido documental en respuestas y logs. Correlacionar requestId, etapa/operación/código/status/duración/actor resuelto. Observar CancellationToken entre etapas y en engine compatible; si una dependencia heredada no soporta cancelación, comprobar antes/después sin afirmar interrupción interna. La cancelación no debe convertirse en éxito vacío ni falsa indisponibilidad. No transacciones de escritura ni compensaciones nuevas.

### D-10 — Composición y publicación compatibles

Extensión modular BusquedaRadicadosServiceCollectionExtensions en Infrastructure/DependencyInjection; Program sólo llamada AddBusquedaRadicados(builder.Configuration), con excepción nominal justificada de extensión/framework y XML útil. Resolver compartido se reutiliza vía composición existente. OpenAPI describe cuerpos/estados reales. PR Composition Strategy: multi_repo_compatible_sequence; Topology Template: none. DTOs→Models (ProjectReference existente)→Repository→Services→API→Core, con rama/PR sólo donde hay diff. Abstractions/Web sin código. No vaciar PR #785 ni generar PR de trazabilidad.

### D-11 — Pruebas controladas y regresión

HTTP serializado Production cubre binding, todos los errores, causas conocidas/desconocidas/nulas, limpieza secundaria, sanitización previa al truncado con sensibilidad tardía y logs correlacionados. Pruebas SQL/controladas cubren tablas distintas/compartidas, configuración inválida, literalidad, unicidad/limite+1, contexto y cancelación. No provocar fallos ni duplicar activas en base compartida. Regresión focal de SCRUM-491/496 y contratos existentes de SCRUM-492/493/494; comparar semántica/códigos/HTTP reales, no usar sólo compilación.

### D-12 — E2E real y coste antes de aceptar

Precisación de BE-02 para la tarea 8.5: la exploración pide cambiar de usuario o contexto autenticado y comprobar la fuente correcta sin reutilizar datos de otra sesión. No exige otra empresa ni datos distintos para usuarios con igual habilitación. El runner propio ejecuta A→B→consulta de A bajo B→A, contrasta cada respuesta con SQL de su fuente y verifica el actor de los eventos correlacionados. Mantiene la misma habilitación de Consulta Previa, sin filtros de propietario nuevos. Perfiles equivalentes no acreditan un cambio real; renovar únicamente el token del mismo contexto tampoco completa el caso.

Inventariar runners Tools/e2e-agent y ejecutar recorrido nuevo login real→API completa→MySQL local con oráculo SQL independiente de implementación. Primero buscar candidatos existentes entrante/saliente; no heredar fixtures ni autorizaciones de SCRUM-494. Falta de datos no equivale a PASS: documentar hueco y requerir autorización delimitada para cualquier seed. Separar evidencia controlada, E2E real API/BD y eventual E2E visual; React sólo inspección sin cambios. Repetir lecturas y contrastar documentos/relaciones/contadores sin DML/DDL. Medir EXPLAIN/tiempos de contiene dos caracteres con datos representativos; LIMIT no demuestra coste bajo. No DDL ni índices especulativos.

### D-13 — Nombres de dominio y revisión semántica

Aplicar LEG-01..08 a métodos nuevos/modificados, interfaces, privados, constructores explícitos/primarios, XML real y excepciones individuales. Completar revisión manual adicional por clase/interfaz/modelo/DTO/propiedad nueva o modificada: nombre describe dominio y responsabilidad, sin Manager/Helper/Datos/Procesar genéricos. Sufijos Service/Repository/Controller/Dto y LayerRoot existentes son convenciones justificadas, no una obligación de renombrar histórico. LEG v1 no acredita nombres de tipos ni propiedades; revisar en manifiesto separado con rutas y hashes del código real. Nombres propuestos en Convencion-Nombres.md no son símbolos existentes.

### D-14 — Documentación y gates con evidencia propia

Carpeta Docs/Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados enlaza antecedentes 491/492/496 y el contrato BE-05. Entregar resúmenes, cambios, inventario exacto de funciones/propiedades/DTO, pruebas/contrato y traspaso Frontend, cuatro diagramas canónicos DOC, sin firmas inventadas. Validar DOC sólo local; no añadir CI. Antes de publicar, architecture-review.json exige ERR-01..08 con ejecución/código/prueba/resultado/hashes, LEG por miembro y revisión manual de tipos; durante refinamiento permanece pending. Verificar delivery local, CI aplicable, merges por dependencia y restauración PRIVATE en cada ventana PUBLIC ya autorizada; no eludir checks ni limitarse a prompt-review.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore #785

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | Contrato v1 y CI requerido satisfactorios |
| 2 | MiApp.Models | implementation | repo_build | MiApp.DTOs | Modelos internos revisados y dependencia integrada |
| 3 | MiApp.Repository | implementation | repo_build | MiApp.DTOs, MiApp.Models | Lectura acotada y CI requerido satisfactorios |
| 4 | MiApp.Services | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository | Reglas y errores HTTP revisados |
| 5 | DocuArchi.Api | implementation | repo_build | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services | Endpoint, binding, DI y contrato aceptados |
| 6 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | Conjunto exacto reconstruido, pruebas/E2E y LEG/ERR/DOC vigentes |

Cada fila es trabajo previsto. Salvo el PR coordinador #785, no hay PR satélite creado en este refinamiento. Los HEAD y resultados de validación se registran cuando existan, sin convertir los criterios de la tabla en PASS.

## Risks / Trade-offs

- Contiene dos caracteres puede escanear tabla aun con LIMIT → medir plan/tiempos reales antes de afirmar rendimiento.
- Fuentes de contexto y datos disponibles todavía no acreditados en esta ejecución → tareas iniciales de lectura, sin adivinar columnas ni fabricar fixture.
- Concurrencia entre lectura de configuración y consulta → cada request valida selección y unicidad observadas; no promete serialización ni congela mantenimiento de plantilla. No añadir bloqueos de escritura a la búsqueda.
- Ambigüedad global histórica del detalle y casos incompatibles → prueba de ida real al detalle como condición de aceptación, sin migración incidental ni ocultamiento de resultados.
- El validador LEG no cubre nombres de tipos → manifiesto y revisión manual diferenciados, sin claim automático de cobertura.

## Migration Plan

Cambios aditivos sin migración de datos. Validar/revisar cada head y publicar siguiendo sync.md; desplegar conjunto compatible sólo cuando se autorice su despliegue. Ante fallo, revertir el componente nuevo y su registro modular, sin tocar datos ni contratos históricos. El flujo Git del ticket continúa con sus checks; este refinamiento no fusiona ni despliega.

## Estado de verificación

`code-readability-policy: v1` y `documentation-local-policy: v1`. ERR aplica como `new_api`. Plan terminado no equivale a revisión arquitectónica aprobada: apiErrorReview y evidencia LEG/DOC/runtime permanecen pendientes hasta ejecutar las tareas.
