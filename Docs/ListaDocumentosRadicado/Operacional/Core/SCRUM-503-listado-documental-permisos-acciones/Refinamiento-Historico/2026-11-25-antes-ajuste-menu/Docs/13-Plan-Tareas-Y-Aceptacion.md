# SCRUM-503 — Plan de tareas y aceptación

Estado: refinamiento y planificación adelantados por instrucción del usuario. La propuesta de contrato se incorpora como base técnica para las tareas; no se registra aprobación funcional nueva por silencio, implementación ni aceptación runtime. Continúa la instrucción de explorar sin código. No se ha ejecutado ninguna prueba funcional/E2E en esta preparación.

Fuentes: [diseño y D-01..12](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/design.md), [RQ-01..17](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/specs/jira-scrum-503/spec.md), [tareas](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/tasks.md), [contrato 12](12-Propuesta-Contrato-Listado-Segun-Frontend.md), [fuentes 018](Evidencias/018-fuentes-propuesta-contrato-frontend.json), [validación de planificación 019](Evidencias/019-planificacion-contrato-tareas.json). Antecedentes y decisiones Q-01..05 permanecen en [refinement](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/refinement.md).

## Responsabilidad y orden

| Repo/área | Entregable acotado | Dependencias |
|---|---|---|
| Models | Perfiles con nueve campos ya existentes en BD; catálogo/referencias del contexto ampliado. | Estructuras 015/016 y entrada canónica 1.2. Sin tablas nuevas. |
| DTOs | Negociación opcional y contratos localizados del listado/preparación. Meta y AppMeta.Metadata existentes transportan la ampliación; no ampliar tabla genérica sin necesidad. | Documento 12 y referencias de 1.2. |
| Repository | Predicado confiable y lecturas de perfiles/contexto/propiedad. | Models/DTOs correspondientes; DapperCrudEngine/QueryOptions. Sin escritores nuevos. |
| Services | Claims/metadata, resolutores propios, evaluación por acción, puertos y composición Dynamic UI. | Lectores y contratos anteriores; políticas existentes reutilizadas. |
| API | Fronteras existentes, contrato HTTP y DI modular. | Services/DTOs/Models y catálogo de errores existente. |
| Core | Pruebas, documentación, evidencias y orquestación. | Commits de dependencias probadas; sin atribuir cobertura por PRs vacíos. |
| React, entrega separada | Tipos, mappers, handlers, flujos y pruebas descritos en [06](06-Documento-Tecnico-Frontend.md). | Contrato backend observado y paquete de traspaso; no se edita React en SCRUM-503 backend. |

Las rutas existentes están inventariadas en [01](01-Resumen.md) y las fuentes revisadas en 018/019. No se crean nuevos archivos de producción en esta fase; antes de crearlos, 2.3 fija nombre/ruta y normas en cada traspaso. La secuencia es de dependencias técnicas, no una promesa de PRs/merges ya ejecutados. El PR Plan y estado nativo aún requieren reconciliación en 1.3, sin ejecutar publicación ahora.

## Criterios y trazabilidad

Todos los resultados de esta tabla están **pendientes de ejecución**. Cada fila exige evidencia propia del commit/entorno revisado; el resultado puede ser PASS/FAIL/pendiente. Fixtures/dobles no acreditan APIs reales.

| Criterio | Resultado observable exigido | D / RQ | Tareas primarias y comprobación |
|---|---|---|---|
| CA-01 Ámbito | StructuredFilters/casing/aliases no sustituyen el predicado; filas y total concuerdan para dos radicados del mismo gabinete. | D-02; RQ-01 | 4.8; MySQL aislado 6.6 y E2E-03 6.9. |
| CA-02 Orígenes | WF/RA/Consulta compatibles; resolutores PR/DA/MIG acreditan sus referencias y acceso. Alias histórico no cambia; MIG no necesita radicado ficticio ni creador como ACL. | D-02/D-11; RQ-09/13 | 1.2, 4.9–4.12; 6.6/6.9. |
| CA-03 Identidad | Cada fila conserva ID/gabinete/origen y contexto aplicable con CanDelete=false, sin confundir inventario/editor/versión. | D-03; RQ-02/04 | 4.13; HTTP 6.3 y E2E-04 6.10. |
| CA-04 Compatibilidad | Ausente/1 no recibe acciones v2; 2 entrega ampliación; no soportada retorna validación antes de consulta. Tabla directa, aliases, solo filas y vacío conservan contrato/versionado. | D-01; RQ-04/16 | 4.7; 6.3/6.10. |
| CA-05 Menú | Documento no eliminable sigue mostrando otras opciones autorizadas. Unión de descriptores se filtra por fila; bloqueo/pending conserva estructura sin habilitar ejecución. | D-04/D-05; RQ-03/04/17 | 4.15–4.21; 6.2/6.3/6.10. FE-02/03 del documento 06. |
| CA-06 Permisos | Nueve campos aprobados y flags existentes se leen/emiten sin herencia entre ámbitos. Agregados compatibles no se usan para conceder acciones nuevas. | D-06; RQ-05/09/14 | 2.2, 4.1–4.6; 6.16 y login/JWT E2E-02 6.8. |
| CA-07 Propiedad | Maestros generales separados de normales/excepciones WF; maestro general de reemplazo admite ajeno sin normal pero no concede otras acciones. | D-07; RQ-06/15 | 4.5/4.17–4.19; 6.2/6.8/6.15. |
| CA-08 Tipología | Evaluación pura y adaptación al PATCH exacto. Cambio/no-op/null/error coinciden con persistencia y tarea; GR y otros módulos no obtienen escritura por inferencia. | D-08; RQ-07/08 | 4.14; 6.2/6.11/6.17 y FE-04. |
| CA-09 Puertos | Firma/historial/reemplazo/versiones tienen selección/preparación/resultados/errores definidos. No anuncian ejecución pendiente como éxito ni publican URLs inexistentes. Agregar deja de simular alta. | D-09; RQ-10/12 | 4.20.1–4.20.4/4.22; 6.2/6.17 y FE-05. |
| CA-10 Versiones | Identidad decimal exacta, pertenencia gabinete/documento/versión, versión activa y permisos independientes. Historial vacío no crea registros. | D-07/D-09; RQ-14/15 | 4.16/4.18–4.20.4; 6.15. |
| CA-11 Errores | HTTP/status/Code/message compatibles, causa disponible sanitizada, correlación y diagnóstico seguro en Production, con ERR-01..08 observados. | D-10; RQ-11 | 4.23; 6.13 y revisión 7.3. |
| CA-12 Lectura | Listar/evaluar no invoca PATCH/preparadores/SQL-XML/archivo/auditoría de mutación ni precarga archivos/certificados/historial completo. | D-04/D-08/D-09; RQ-07/10/12/15 | 6.17, observación y contraste de estado. |
| CA-13 Integración FE | Paquete describe handlers/payloads/errores/refresco y configuración, sin fallback genérico nuevo ni reconciliación de otra tarea. Evidencia HTTP backend separada de navegador. | D-05/D-12; RQ-08/16/17 | 5.3, 6.3/6.10; FE-01..08 en documento 06. |
| CA-14 Cierre | Código, diagramas/casos, traspasos y revisiones LEG/DOC/ERR concuerdan con commits/evidencias. E2E reales supervisadas con esperado/obtenido propio, sin PASS por omisión. | D-11/D-12; RQ-12 | 2.3, 5.1–5.4, 6.7/6.14, 7.1–7.5 antes de 8.1. |

## Dependencias técnicas que siguen abiertas

- Entrada exacta de los tres nuevos orígenes dentro del request compartido (1.2): usar referencias verificadas del documento 11. Es trabajo técnico del flujo, no otra pregunta sobre construir módulos completos.
- Trazar los lectores/login para cada permiso y maestro (2.2). Q-03/Q-05 y columnas ya están aprobadas; no reabrir tablas ni pedir repetir SQL.
- Los contratos internos de puertos necesitan completar sus datos reales en 4.20.1–4.20.4 antes de implementar/traspasar flujos. La ejecución externa puede seguir pendiente y se declara explícitamente. No presentar falta de fuente de autorización como simple transporte pendiente.
- H03 de reemplazo PDF sigue fuera de este cambio de listado. Sin evidencia del ejecutor corregido no se conecta su escritura real.
- React actual conserva Meta pero no negocia ni interpreta las nuevas capacidades. Sus cambios son una entrega separada; el backend no acredita E2E de navegador por responder JSON.

Ninguna de estas dependencias exige modificar almacenamiento, DELETE ni administración RBAC. Tampoco exige nuevas concesiones reales para adelantar diseño, especificación y tareas.

## Reglas de traspaso a repos hermanos

Cada traspaso lleva enlaces explícitos a [AGENTS.md](../../../../../AGENTS.md), [LEG-01..08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [ERR-01..08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [DOC-01..08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [OPSXJ_BACKEND_RULES](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md). No se presupone herencia automática de AGENTS entre repos.

Incluir: tareas asignadas, archivos/consumidores existentes, contrato, dependencias/commits revisados, límites y rutas de evidencia. Para errores: causa disponible, diagnóstico seguro, sanitización antes de truncar, correlación/Production y compatibilidad HTTP serializada; registrar resultados por ERR en apiErrorReview. Para C#: nombres/XML útiles y revisión semántica por miembro/hash en codeReadabilityReview. No declarar PASS por prompt-review/build ni modificar políticas históricas intactas. La validación documental final es local y no agrega CI.

## Registro de esta fase

Se pueden cerrar las tareas documentales 3.1–3.3 al validar su trazabilidad/estructura. Las tareas de código, build, unit/contract/SQL, E2E, revisión arquitectónica y publicación permanecen abiertas. La evidencia 019 conserva recuento y hashes de esta preparación; no sustituye una revisión arquitectónica de implementación ni los controles DOC al cierre.
