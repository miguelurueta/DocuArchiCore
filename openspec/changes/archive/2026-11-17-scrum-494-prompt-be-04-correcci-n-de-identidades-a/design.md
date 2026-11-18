## Context

El análisis de 16 fuentes y tres consumidores de sólo lectura está en la evidencia propia. El contexto multi-repo se regeneró desde los siete checkouts actuales y se conservó la captura anterior. La motivación y el alcance están en proposal.md; no hay código implementado ni aceptación runtime en este refinamiento.

## Context Reference

- openspec/context/multi-repo-context.md y openspec/context/OPSXJ_BACKEND_RULES.md.
- Docs/Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md (LEG-01..08), REGLA-VALIDACION-DOCUMENTAL-LOCAL.md (DOC-01..08), REGLA-DIAGNOSTICO-ERRORES-API.md (ERR-01..08) y Skills/backend-architecture-review-skill-draft.md bajo esa misma área Core.
- Antecedentes: SCRUM-391, SCRUM-485, SCRUM-491, SCRUM-492 y SCRUM-493. El último corrigió anexo/relación y dejó intacta la preparación de copia.
- Fuente íntegra y obligaciones de traspaso: Docs/Architecture/Radicacion/Core/SCRUM-494-identidades-copiar-datos/Traspaso-Implementacion.md.

## Goals / Non-Goals

Preparar referencias de dominio correcto y verificable, preservando el preview público. No cambiar contratos de detalle/alta, autorizar tablas del cliente, crear terceros, escribir documentos, invertir universalmente saliente ni implementar FE-04 dentro del checkout React.

## Decisions

### D-01 — Conservar contrato de preview y alcance de lectura

Mantener POST copiar-datos, DTOs/casing, agrega/remplaza, whitelist y confirmación de sobrescritura. La regla histórica exige tipos compatibles; no agregar TipoOrigen ni habilitar copia entre direcciones por inferencia. Alias/actor provienen de claims y se conserva la autorización actual, sin nueva política de propietario. Alternativa descartada: introducir una API o contrato nuevo para corregir la lectura.

### D-02 — Resolver identidad completa del origen

Reutilizar resolución global de SCRUM-491 y detalle SCRUM-492; acreditar plantilla, dirección, tabla, PK y consecutivo, contrastando los argumentos del preview. No filtrar por modalidad Tipo_radicado_plantilla ni elegir una fila por LIMIT 1. La tabla procede sólo de configuración validada; valores parametrizados. Alternativa descartada: sustituir únicamente rad_gestion por otra tabla fija.

### D-03 — Acreditar el mapeo con escritor, configuración y datos

Construir matriz por dirección/plantilla/rol antes de modificar SQL. El escritor entrante actual guarda destinatario interno en Destinatario_Externo_id_Dest_Ext y remitente externo en Remit_Dest_Interno_id_Remit_Dest_Int. Aplicar exclusivamente mapeos acreditados y representables en la whitelist vigente. Una dirección o variante histórica no acreditada produce sugerencia sin referencia; no se invierte saliente universalmente. La consulta real de esquema/datos es una tarea de comprobación pendiente, no un PASS implícito ni una autorización de seed.

### D-04 — Separar almacenamiento de clave lógica de destino

Para remitente externo conservar Rol=remitente, Tipo=tercero_externo y NombreCampoIdDestino=Destinatario_Externo_id_Dest_Ext. Para destinatario interno conservar Rol=destinatario, Tipo=remitente_interno y NombreCampoIdDestino=Remit_Dest_Interno_id_Remit_Dest_Int. Corregir sólo la procedencia de Referencia.Id. Estas claves las exige la whitelist de React; no equivalen a la columna física del documento origen. Alternativa descartada: cambiar claves para que coincidan con SQL y perder silenciosamente la referencia en el consumidor.

### D-05 — Acreditar estado y coherencia, no sólo existencia numérica

La identidad y el mapeo del escritor determinan el dominio antes de consultar el catálogo. Validar externo existente e interno existente/activo, acotados al alias; IDs públicos positivos dentro de int. Conservar contexto interno de origen y los valores documentales leídos junto a los IDs para detectar una preparación obsoleta respecto del detalle. Igualdad textual sólo es un contraste adicional de coherencia, nunca la prueba principal de identidad ni una búsqueda de ID por nombre. Si el catálogo consultado por ID contradice el nombre documental, conservar sugerencia sin buscar ni sustituir el ID; incluye cambios de nombre sin procedencia suficiente para aplicar automáticamente el par.

### D-06 — Evitar texto nuevo con un ID anterior

Si falta una referencia válida o mapeo acreditado, omitir Referencia y marcar el campo especial Estrategia=sugerir. El adaptador existente omite esa estrategia en aplicación automática. Mantener nombre/valor visibles como sugerencia y probar que el par anterior del formulario no recibe texto nuevo con ID viejo. Los campos ordinarios siguen copiar; no devolver referencias incompletas ni renombrar columnas para ocultar datos. La modificación segura de estrategia debe tener pruebas de compatibilidad explícitas.

### D-07 — Distinguir ausencia de fallo técnico

Success=false del engine captura Cause, incluso nula, y falla con diagnóstico; no se convierte en referencia ausente. Reutilizar la sobrecarga ya existente de SolicitaEstructuraIdUsuarioGestion con DatabaseOperationDiagnostics para separar interno ausente/inactivo de fallo proveedor. Preservar causas del detalle/estructura en FromDependencyFailure. No migrar globalmente RemitDestInternoR ni crear otro catálogo de identidades.

### D-08 — Acotar errores nuevos a copiar-datos

Reutilizar ErrorCatalog/Descriptor/ResponseFactory y DatabaseOperationDiagnostics. Añadir proyección de copia scoped que conserva Code, UserMessage, message y HTTP; metadata técnica controlada y correlación normalizada en Production. No cambiar globalmente FromDescriptor ni el diagnóstico ya probado de cuatro lecturas o dos acciones SCRUM-493. Descartar ex.Message/log de excepción cruda como origen público; fallos de logging secundarios no sustituyen la causa ni convierten éxito en fallo.

### D-09 — Respetar capas y recursos de lectura

Modelos sólo internos; Repository usa DapperCrudEngine/QueryOptions con proyección acotada; Service prepara/valida/mapea; Controller delega con DTO y claims previos. No DML, DDL, transacciones de escritura ni creación de terceros en el endpoint. Propagar cancelación y documentar límite del motor previo sin token. DI permanece en extensión modular existente; modificar sólo si falta una capacidad, nunca agregar registros individuales a Program.cs.

### D-10 — Separar niveles de prueba y autorización

Inventario E2E ejecutado sólo como análisis. El runner SCRUM-391 descubre expectativas con los JOIN defectuosos: corregir oráculo antes de aceptación. Requerir login/JWT real, API completa Production y MySQL local, con SQL independiente del lector corregido y comparación antes/después. Probar IDs distintos y colisión recíproca, ausencia/inactividad/corrupción, otra tabla, esquema/configuración y errores HTTP. Si se necesitan fixtures nuevos, preparar alcance y autorización propia; no heredar escrituras ni exclusiones de otro SCRUM. No Docker, JWT sustituto ni reparar históricos.

### D-11 — Coordinar React mediante contrato y prompt separado

Inspección de tres consumidores en lectura con hashes. Comprobar el puente de la respuesta HTTP real a normalización/adaptador y request tipado sin enviar el alta. No presentar ejecución en memoria como interacción del selector ni E2E visual. Entregar prompt FE-04 autocontenido y muestras sanitizadas; cualquier recorrido UI real usa entorno/cuenta disponibles y conserva límites y resultados propios, sin editar React o terminar radicaciones ajenas para conseguir un PASS.

### D-12 — Cerrar con evidencia y unidad compatible

Carpeta propia Docs/Architecture/Radicacion/Core/SCRUM-494-identidades-copiar-datos y antecedentes 391/485/491/492/493. DOC local, LEG por miembro/hash y ERR por ocho requisitos con ejecución real; revisión inicial permanece pending. Secuencia Models→Repository→Services→API→Core, DTOs traceability_only y Abstractions/Web no_code_change. Fijar siete repos y snapshotKind functional_commit, CI y entrega local; ventana pública temporal sólo al publicar/validar y restaurar privacidad según autorización vigente. No PRs vacíos ni aceptación por metadatos.

## Contrato y puntos de pérdida de causa

Tipo: API existente, existing_api_errors sólo para copiar-datos. Mantener AppResponses y DTOs, ausencia de Referencia vía JsonIgnore, semántica OK, catálogo de validación/ausencia/conflicto y resolución HTTP existentes. Exigir claims positivos de alias/actor sin introducir permisos de escritura ni propiedad por fila.

Puntos actuales: GetReferenciasEspecialesOrigenAsync y TerceroExternoExistsAsync recrean InvalidOperationException desde ErrorMessage; EnrichReferenciasEspecialesAsync interpreta respuesta interna fallida como ausencia; FromDependencyFailure pierde el portador; Service/Controller incorporan ex.Message o excepción cruda al log. Reutilizar mecanismos de diagnóstico existentes para conservar la causa y cadena, incluso Cause=null, y secundarios del logger.

Aplicar ERR-01..08 durante implementación y pruebas: separar Code/UserMessage/message/RequestId; meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail controlados y útiles, sin información inventada. Sanitizar antes de truncar; no exponer ni registrar SQL, rutas, secretos, tokens, contenido documental o Exception.Message/ToString crudos. Correlacionar logs por requestId, stage, operation, errorCode, metaStatus, durationMs y actor disponible; actor desconocido permanece nulo. Mantener diagnóstico seguro en Production/Network. Exigir HTTP serializado, compatibilidad, causa conocida/desconocida/no disponible, Success=false sin excepción, secundario de logging, datos sensibles al final de texto largo y correlación. Ocho requisitos con código/prueba/resultado/comando/hash y commits en architecture-review.json.apiErrorReview; no PASS por prompt-review/build.

## Rutas, legibilidad y composición

Models/Models/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoModels.cs; Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs y parcial acotado si facilita separar copia; Services/Service/Radicacion/ConsultaPrevia/Acciones y Errors; API/Controllers/Radicacion/ConsultaPrevia/ConsultaPreviaRadicadoController.cs y extensión Infrastructure/DependencyInjection/ConsultaPreviaRadicadoServiceCollectionExtensions.cs. Los prefijos corresponden al repositorio MiApp o DocuArchi.Api respectivo. No nuevos Controllers ni DTOs sin necesidad acreditada.

Aplicar LEG a funciones nuevas/modificadas, interfaces y constructores: nombres españoles con verbo/objeto, Async, XML útil encima del miembro, summary, param reales no vacíos y returns cuando corresponde. Justificar individualmente nombres públicos conservados por compatibilidad; no renombrar histórico intacto. Registrar revisión semántica por miembro/SHA256 y ejecutar Verify; transportar las normas y AGENTS.md explícitamente a los repos hermanos.

DOC exige inventario Roslyn/firmas/propiedades/atributos, casos, siete endpoints del controller compartido cuando se documenta ese archivo y cuatro diagramas canónicos independientes: casos, secuencia, estados y clases. Declarar fuentes/contexto, revisar autorización/binding/JSON globales y ejecutar validación sólo local. No crear jobs de CI ni atribuir fidelidad completa al PASS estructural.

## Risks / Trade-offs

- Fuente histórica o saliente no acreditada: devolver sugerencia sin inventar una identidad; la matriz real decide qué mapeos están probados, sin ampliar la whitelist.
- Nombre/ID obtenidos en lecturas distintas: conservar identidad y valores de la proyección para detectar preparación obsoleta; no usar nombre como oráculo de persona.
- Estrategia sugerir cambia la aplicación automática insegura: contrastar el consumidor actual y probar ausencia de texto nuevo con ID viejo.
- Runner histórico comparte el defecto: expectativas desde escritor y SQL independiente; conservar resultados históricos y no ejecutarlo live por defecto.
- Fixtures/cuenta/integración no disponibles: registrar pendiente concreto, no heredar aprobaciones de SCRUM-493 ni etiquetar simulación como E2E real.
- Archivos compartidos con lecturas/anexo/relación: regresión y cambios acotados; sin migración global de errores o nombres.

## Migration Plan

Sin migración de datos. Preparar checkouts propios preservando cambios ajenos, capturar baseline/esquema/matriz de lectura y checkpoint development antes de API gestionada, implementar y verificar por capa, aceptar con fuentes/fixtures autorizados y publicar la unidad compatible. Rollback revierte los commits de código compatibles; nunca reescribe documentos históricos o la regulación de plantillas. UI/IIS conservan sus recorridos separados.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | implementation | repo_build | none | Contexto interno aditivo y CI |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | Identidad, procedencia y causa preservadas; CI |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | Contrato y preparación segura; CI |
| 4 | DocuArchi.Api | implementation | repo_build | MiApp.Models, MiApp.Repository, MiApp.Services | HTTP Production, DI y CI |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | Pruebas reales, ERR/LEG/DOC, manifiesto y entrega |
