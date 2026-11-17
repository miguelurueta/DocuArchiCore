## Context

Jira SCRUM-493, BE-03. Las fuentes actuales y sus hashes están en `Docs/Architecture/Radicacion/Core/SCRUM-493-anexar-expediente-relacionar-radicados/Evidencias/inspeccion-fuentes-planificacion.json`. Ver proposal.md para motivación.

Las dos rutas ya existen bajo `[ApiController]` y `[Authorize]`. Los DTOs contienen consecutivos, Modo, Confirmar e IdRadicacionTemporal; no incluyen tabla/ID documental explícito. `PropertyNamingPolicy=null` se conserva. Se preserva el catálogo observado: origen ausente 404, destino inválido 400, expediente ausente/duplicado catalogado 409, permiso 403 y fallos técnicos 500. El hecho nuevo de detectar referencia ambigua/inconsistente falla cerrado con el catálogo técnico existente y motivo seguro, sin elegir una fila ni crear códigos HTTP por conjetura.

GetRadicadoAsync fija rad_gestion y LIMIT 1; AnexarExpedienteAsync actualiza por consecutivo y sólo rechaza cero filas; RelacionarRadicadosAsync comprueba duplicados antes de BeginTransaction. Ambas capturas silencian errores de rollback. Los consumidores y DTOs no se modifican al planificar.

## Context Reference

<!-- code-readability-policy: v1 -->
<!-- documentation-local-policy: v1 -->

- `openspec/context/multi-repo-context.md` y `openspec/context/OPSXJ_BACKEND_RULES.md`; inventario vigente del ticket en su evidencia propia.
- `Docs/Architecture/Radicacion/Core/AutocompleteRadicadosYDetalleDocumental/prompt/Backend/BE-03-anexar-y-relacionar.md` y exploración 5.4/6.2.
- Antecedentes de acciones `openspec/specs/jira-scrum-354/spec.md`, resolución SCRUM-491 y lecturas SCRUM-492. Sus resultados históricos no son aceptación de SCRUM-493.
- `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`, `REGLA-LEGIBILIDAD-METODOS.md`, `REGLA-VALIDACION-DOCUMENTAL-LOCAL.md` y `AGENTS.md` del coordinador, transportados explícitamente en cada traspaso.

## Goals / Non-Goals

Garantizar identidad completa, atomicidad y compatibilidad de los dos POST existentes. Los contratos normativos están en specs/jira-scrum-493/spec.md; no se agregan endpoints, DTOs públicos, reglas de propietario, llamadas automáticas de React ni infraestructura de base de datos compartida. El alcance de persistencia es documentos reales, no activar radicación temporal hoy rechazada.

## Decisions

### D-01 Contrato público y alcance

Corregir sólo los dos POST existentes; conservar DTOs, envelope, casing, claims y literales agrega/remplaza. El destino temporal sin radicado real sigue rechazado. No crear rutas ni activar persistencia desde selección React.

Alternativa descartada: Agregar IDs/tabla al request rompería consumidores y no es necesario para resolver el índice backend.

### D-02 Resolvedor compartido por ambas identidades

Acciones reutiliza IResolucionDocumentoRadicacionRepository para resolver consecutivo completo, índice, plantilla, tabla e ID documental. Reutilizar también la vía conexion/transaccion/bloquear existente; no duplicar otro resolvedor ni invocar servicios desde persistencia.

Alternativa descartada: Mantener GetRadicadoAsync limitado a rad_gestion o usar LIMIT 1 ocultaría otras tablas y referencias ambiguas.

### D-03 Contexto interno aditivo

Extender únicamente los modelos internos de acción existentes para conservar identidad de origen/destino y alias autenticado entre validación y escritura. Usar IdentidadDocumentalRadicacion; los datos físicos provienen del resolvedor. El contrato DTO no recibe tablas ni columnas.

Alternativa descartada: Resolver de nuevo sin comparar contra la identidad preparada permitiría retargeting entre preview y transacción.

### D-04 Transacción propietaria y revalidación

El repositorio de acción posee conexión/transacción; bajo esos mismos recursos revalida origen, destino y expediente antes de escribir. El resolvedor recibe recursos prestados y nunca confirma/libera los del llamador. Ordenar bloqueos por identidad estable para reducir interbloqueos.

Alternativa descartada: La validación fuera de transacción y una comprobación mock de Commit no protegen frente a cambios concurrentes.

### D-05 Semántica de relaciones y claves completas

Conservar tipos relacionado/antecedente/respuesta/otro y literal remplaza. Derivar la tabla de vínculos de la whitelist actual. Lecturas, duplicados, reemplazo y conteos usan el ámbito completo de plantilla/ID/consecutivo del hijo y padre cuando corresponde. No borrar documentos ni convertir remplaza en una operación global.

Alternativa descartada: Filtrar sólo consecutivo puede afectar vínculos de otra identidad; no se impone DELETE/INSERT universal sin contrastar constraints y consumidor de alta.

### D-06 Causa principal y secundarios

Reutilizar DatabaseOperationDiagnostics y su excepción diagnóstica. Capturar causa de lecturas fallidas sin excepción, escritura/commit como principal; rollback, dispose y logging como secundarios. Añadir proyección de acciones en la fábrica existente, sin cambiar globalmente la proyección de otras operaciones.

Alternativa descartada: El catch vacío de rollback y registrar ex.Message o la excepción completa no acreditan ERR ni diagnóstico seguro.

### D-07 Seguridad y cancelación compatibles

Mantener Authorize, defaulalias/usuarioid y permisos actuales, incluido ra.radicado.editar compatible. Verificar alias/recursos del mismo contexto, no añadir propiedad por registro. Propagar cancelación y asegurar rollback/limpieza antes de abandonar una escritura confirmada.

Alternativa descartada: Aceptar alias/tablas HTTP o deducir dirección desde modalidad cambia seguridad o significado de la operación.

### D-08 Pruebas reales con fixtures delimitados

Usar MySQL local existente y API completa Production con login/JWT real. Preparar un plan de fixtures propios y limpieza por identidad/propietario; ninguna escritura histórica. Retirar del recorrido aceptado el fallback JWT firmado y la selección/DELETE sobre pares históricos del arnés actual. Inventario no equivale a ejecución.

Alternativa descartada: No usar Docker por defecto, autenticación sintética ni esquemas/datos ajenos para declarar E2E real.

### D-09 Consumidores y aislamiento de trabajos

Inspeccionar React sólo como consumidor. Mantener separado el borrador de formulario y sus comandos persistentes; no editar React. El acceso a referencias especiales de copiar-datos pertenece a SCRUM-494 y conserva sus fuentes intactas, con regresión por compartir clase/repositorio.

Alternativa descartada: Una modificación de constructor o del repositorio común no autoriza extender el ticket a FE-06, copia o autocomplete nuevo.

### D-10 Esquema y filas afectadas

Levantar catálogo, PK, índices, FKs y semántica affected/matched rows del proveedor antes de modificar SQL. Anexo actualiza una única identidad acreditada y su vínculo en la misma transacción; distinguir operación idempotente de cero filas por documento desaparecido. Una cardinalidad inesperada falla y revierte.

Alternativa descartada: Suponer índices o rechazar todo cero filas sin contrastar MySQL puede romper repeticiones válidas o aceptar modificaciones múltiples.

### D-11 Evidencia y documentación propias

Aplicar DOC-01..08, LEG-01..08 y ERR-01..08. Mantener documentos/contratos/cuatro diagramas en Docs493, enlazando SCRUM-354/491/492; revisión por miembro y evidencia HTTP/Production por requisito. La aprobación textual y las exclusiones de SCRUM-492 no certifican este ticket.

Alternativa descartada: Reutilizar carpetas de otro SCRUM, hashes viejos o PASS de mocks como prueba real pierde trazabilidad.

### D-12 Publicación por dependencias

Secuencia compatible Models → Repository → Services → API → Core. DTOs queda en trazabilidad sin PR vacío; Abstractions y Web sin código. La integración final reconstruye siete repositorios fijados. CI y revisión preceden al merge, y el cierre exige entrega local y restauración privada si se usa la ventana autorizada.

Alternativa descartada: El detector inicial clasificó un prompt como trazabilidad; esa clasificación no representa los cambios productivos requeridos por BE-03.

## Contrato de errores y compatibilidad

Tipo: API existente; alcance `existing_api_errors` para anexar-expediente y relacionar. El controller conserva resolución de status y delegación; no accede a SQL. La fábrica existente mantiene el significado técnico de message y Code/UserMessage estables. El nuevo detalle seguro se añade en meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail, con meta.RequestId correlacionado, sin inventar información. No cambiar globalmente FromDescriptor ni el diagnóstico de lecturas SCRUM-492 o de copiar-datos.

Aplicar ERR-01..08 durante código y pruebas: preservar causa principal y fallos secundarios, también en Success=false sin excepción; sanitizar antes de truncar; no exponer ni registrar ex.Message, SQL, rutas, tokens, secretos o datos personales/documentales. Correlacionar requestId, stage, operation, errorCode, metaStatus, durationMs y usuarioId disponible. Mantener diagnóstico seguro en Production/Network. Probar HTTP serializado, compatibilidad de message/Code/status, causa conocida/desconocida, resultado fallido, rollback/dispose/logging fallidos, sanitización y correlación. Registrar evidencia por los ocho requisitos en architecture-review.json.apiErrorReview; sólo ejecución real acredita PASS.

## Rutas y restricciones de implementación

Usar las carpetas existentes: `MiApp.Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs`; `MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs`; `MiApp.Services/Service/Radicacion/ConsultaPrevia/Acciones/` y `Errors/`; `DocuArchi.Api/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs`. Interfaces y constructores afectados llevan XML útil con parámetros reales y retornos, y nombres españoles descriptivos para funciones nuevas. Justificar por miembro cualquier nombre compatible conservado; mantener Async y no renombrar histórico intacto. Revisar todos los consumidores antes de cambiar firmas.

Usar DapperCrudEngine/QueryOptions cuando expresan la lectura; las escrituras/bloqueos conservan Dapper con parámetros y conexión/transacción explícitas. No introducir EF, SQL del cliente ni registros individuales en Program.cs. La extensión DI existente registra ya el resolvedor; verificar el grafo real y ampliar sólo si es necesario. Prevalece la composición modular vigente sobre la instrucción genérica antigua de agregar registros en Program.cs. Para pruebas de este ticket usar MySQL local según la preferencia vigente del usuario; no iniciar Docker ni equiparar skip/inventario a integración aprobada.

## Risks / Trade-offs

- Esquema/PK/índices todavía no leídos en la base local → tarea explícita previa a SQL; no declarar constraints reales desde modelos ni generar migraciones.
- Duplicados concurrentes y bloqueos de origen/destino → revalidación y comprobación dentro de transacción, orden estable y pruebas de intercalado; revisar constraints/alta antes de elegir estrategia SQL de remplaza.
- Diferencia entre filas coincidentes y modificadas → probar idempotencia y desaparición con el proveedor real, sin dar éxito sobre otra identidad.
- Arnés live actual firma JWT si falla login y descubre/limpia datos preexistentes → no ejecutarlo sin corregir el recorrido; aislar fixtures y contrastar SQL antes/después.
- Contrato compartido por copiar-datos → mantener métodos ajenos y añadir regresión; SCRUM-494 conserva su responsabilidad.
- Cada configuración tiene su propia tabla en el dominio del usuario → los casos de tabla compartida son defensivos controlados, no escenarios reales ficticios. La matriz de aceptación distingue aplicabilidad por caso y no hereda dispensas de otro ticket.

## Migration Plan

Cambio compatible sin migración de datos ni nuevas dependencias. Capturar baseline y esquema, preparar checkouts propios, implementar y verificar por capa, ejecutar aceptación con fixtures autorizados y revisión vigente, publicar en la secuencia declarada. Un rollback de código revierte la unidad de commits compatible, no documentos ni vínculos históricos; conservar manifiesto/evidencias y comprobar la entrega local. No activar reglas nuevas de administración de plantilla ni modificar IIS como efecto de esta planificación.

## Verificaciones técnicas previas a la escritura

Se requiere levantar estructura/índices/FKs y semántica del proveedor, inventariar filas/vínculos de fixtures y acreditar credenciales/permisos reales. Son tareas de comprobación, no autorizaciones para variar el contrato. Si el baseline revela una decisión de producto distinta sobre remplaza, registrar el caso antes de alterar esa semántica. No hay datos ni E2E aprobados en este refinamiento.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Modelos internos aditivos y CI |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | Identidad, atomicidad y CI |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | Compatibilidad, errores y CI |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.Models, MiApp.Repository, MiApp.Services | HTTP Production, DI y CI |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | E2E real, ERR/LEG/DOC, unidad inmutable y entrega |
