## Context

- Jira issue key: SCRUM-413
- Jira summary: ACTUALIZACION-CONTRATO-GUARDAR-EDITOR
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-413

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

PROMPT BACKEND - Corrección del contrato Resolve / Full Save del editor ROL ESPERADO Actúa como arquitecto y desarrollador backend .NET senior. Implementa, verifica y documenta completamente la corrección del ciclo de vida del documento del editor Tiptap. No entregues únicamente análisis, pseudocódigo o propuesta. La solución debe conservar el patrón vigente Controller -> Service -> Repository , AppResponses<T> , autenticación JWT, aislamiento por empresa mediante defaulalias , Dapper y la transacción atómica de full-save . CONTEXTO Y FUENTE DE VERDAD Antes de modificar código, inspecciona las firmas y pruebas vigentes en: DocuArchi.Api/Controllers/GestorDocumental/Editor/
  ResolveEditorDocumentController.cs
  FullSaveEditorDocumentController.cs
MiApp.DTOs/DTOs/GestorDocumental/Editor/
  EditorResolveDocumentResponseDto.cs
  EditorInitialContentResponseDto.cs
  FullSaveEditorDocumentRequestDto.cs
MiApp.Models/Models/GestorDocumental/Editor/
  RaEditorDocument.cs
MiApp.Services/Service/GestorDocumental/Editor/
  ServiceResolveEditorDocument.cs
  ServiceInitialContentEditor.cs
  ServiceFullSaveEditorDocument.cs
MiApp.Repository/Repositorio/GestorDocumental/Editor/
  GuardaEditorDocumentRepository.cs
  SolicitaEditorDocumentByContextRepository.cs
DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
DocuArchiCore/Docs/GestorDocumental/Editor/ Hechos verificados en el código actual: GET /api/gestor-documental/editor/document/resolve devuelve templateDefinitionId , pero no devuelve templateVersion . En modo initial , EditorInitialContentResponseDto sí conoce TemplateVersion , pero ServiceResolveEditorDocument la descarta al construir la respuesta. En modo existing , el documento persistido ya contiene TemplateId y TemplateVersion , pero resolve sólo propaga el primero. templateDefinitionId está modelado como long y puede terminar representando ausencia mediante 0 ; el frontend no debe inferir ni asumir 1 . POST /api/gestor-documental/editor/document/full-save recibe CreatedBy y UpdatedBy desde el body y los persiste sin sustituirlos por la identidad autenticada. defaulalias es el alias de base de datos/empresa. No representa al usuario y no debe almacenarse como CreatedBy o UpdatedBy . El repositorio de guardado actualiza siempre TemplateId y TemplateVersion ; enviar null durante una actualización puede borrar metadatos existentes. En un full-save exitoso, el servicio valida que RaEditorDocument.DocumentId sea positivo antes del COMMIT y retorna el documento persistido. Si el código vigente difiere, localiza el equivalente real, documenta la diferencia y adapta la solución sin crear implementaciones paralelas. PROBLEMA El frontend no puede construir de forma segura el request de full-save porque: no siempre recibe un templateDefinitionId válido; nunca recibe templateVersion desde resolve ; no debe inventar valores de plantilla; no debe poder suplantar CreatedBy o UpdatedBy ; una recarga posterior debe conservar documentId , plantilla, versión, HTML e imágenes del documento guardado. La corrección debe cubrir el ciclo completo: resolve initial
  -> full-save create
  -> recibe documentId positivo
  -> resolve existing por contextCode + entityId
  -> full-save update con el mismo documentId
  -> resolve existing conserva plantilla, versión, HTML e imágenes OBJETIVO Corregir el contrato y la implementación para que: resolve entregue templateDefinitionId y templateVersion reales en los modos initial y existing . La ausencia de una plantilla resoluble se represente como null o produzca un error funcional explícito; nunca como un ID fabricado ni como el valor por defecto 1 . full-save obtenga el actor de auditoría desde claims confiables del JWT y no confíe en createdBy / updatedBy enviados por el cliente. Una actualización no borre accidentalmente TemplateId , TemplateVersion ni CreatedBy . La respuesta exitosa de full-save mantenga data.documentId > 0 y permita reutilizarlo en guardados posteriores. La recarga mediante resolve devuelva el mismo documento persistido y todos los metadatos necesarios para el siguiente guardado. RUTAS CANÓNICAS Y CAPAS AFECTADAS Respetar las rutas físicas del monorepo/multirrepositorio: Controller: DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DTO:        MiApp.DTOs/DTOs/<Dominio>/<Componente>/
Model:      MiApp.Models/Models/<Dominio>/<Componente>/
Service:    MiApp.Services/Service/<Dominio>/<Componente>/
Repository: MiApp.Repository/Repositorio/<Dominio>/<Componente>/
DI:         DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
Tests:      DocuArchiCore/tests/TramiteDiasVencimiento.Tests/
Docs:       Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/ Para este cambio, <Dominio>/<Componente> corresponde a GestorDocumental/Editor . No crear controllers, DTOs, services o repositories duplicados si existe una pieza con la misma responsabilidad. RESTRICCIONES CRÍTICAS Realizar una corrección mínima y compatible; no hacer refactors masivos ni revertir cambios ajenos. No inventar templateId , templateVersion , usuario, alias, documento o contexto. No aceptar defaulalias , usuarioid , createdBy ni updatedBy del body como autoridad. No usar defaulalias como identidad de usuario. No exponer ni registrar JWT, tokens, passwords, connection strings, contenido documental, imágenes, SQL sensible o datos personales innecesarios. Prohibido devolver ex.Message crudo, stack trace, SQL, rutas físicas, detalles de conexión o secretos al frontend. No exponer ex.Message al frontend; usar un mensaje sanitizado y UserMessage . Usar ErrorCatalog , ErrorDescriptor , ErrorResponseFactory y Sanitizacion conforme al patrón vigente; cada error debe contener Code funcional, UserMessage seguro y requestId en metadata. Controller sin SQL y sin acceso directo a repositories: debe delegar a service/use case. No introducir Entity Framework. No concatenar entradas externas en SQL. Toda consulta especializada debe ser parametrizada. Para CRUD convencional usar DapperCrudEngine y QueryOptions . Si la operación compuesta requiere Dapper parametrizado para compartir la transacción existente, conservar el repository especializado y documentar por qué no corresponde al CRUD genérico. Conservar una única conexión y una única transacción para documento, contexto e imágenes. No hacer escrituras parciales ni confirmar antes de completar todas las validaciones y sincronizaciones. No cambiar rutas públicas ni casing JSON sin migración documentada y pruebas de contrato. Conservar [ApiController] , [Authorize] , AppResponses<T> y CancellationToken . Si se modifica DI, usar una extensión modular en DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs . Program.cs sólo puede contener una llamada de alto nivel como builder.Services.Add<Modulo>(builder.Configuration) ; quedan prohibidos registros concretos directos nuevos. No usar BuildServiceProvider , service locator ni dependencias nuevas sin justificación. DECISIONES DE CONTRATO OBLIGATORIAS Respuesta de resolve Extender el contrato equivalente a EditorResolveDocumentResponseDto : public sealed class EditorResolveDocumentResponseDto
{
    public string Mode { get; set; } = null!;
    public string ContextCode { get; set; } = null!;
    public long EntityId { get; set; }
    public long? DocumentId { get; set; }

    public long? TemplateDefinitionId { get; set; }
    public int? TemplateVersion { get; set; }
    public string? TemplateCode { get; set; }

    public string Html { get; set; } = null!;
    // Conservar Images y TokensResueltos según el contrato vigente.
} Reglas: mode=existing : documentId debe ser positivo; templateDefinitionId = documento.TemplateId ; templateVersion = documento.TemplateVersion ; no reemplazar valores persistidos por defaults; resolver templateCode únicamente cuando exista un TemplateId válido. mode=initial : documentId = null ; templateDefinitionId corresponde exactamente a la definición seleccionada por el inicializador; templateVersion corresponde exactamente a la versión usada para hidratar el HTML; si el inicializador produjo contenido basado en plantilla pero no puede resolverse su definición o versión positiva, devolver error funcional controlado; no devolver éxito con 0 , null incoherente ni asumir 1 . Cuando el contexto soporte legítimamente documentos sin plantilla, devolver ambos campos como null . No permitir combinaciones parciales como ID sin versión o versión sin ID. Request de full-save Conservar la compatibilidad JSON durante la transición, pero el backend debe dejar de confiar en: createdBy
updatedBy Esas propiedades pueden permanecer temporalmente en el DTO para no romper clientes desplegados, pero deben marcarse como obsoletas en documentación y ser ignoradas por la ejecución. No hacer un cambio de contrato binario innecesario en el mismo corte. templateId y templateVersion se reciben como pareja coherente: ambos positivos, o ambos null únicamente cuando el tipo de documento permita no usar plantilla; rechazar combinaciones parciales o valores <= 0 con error de validación; el frontend nunca debe asumir templateId=1 ni templateVersion=1 . Identidad y auditoría El controller autenticado debe validar por separado: defaulalias -> aislamiento y selección de base de datos
usuarioid   -> identidad estable del actor autenticado Usar usuarioid normalizado como actor de auditoría, salvo que exista en el repositorio un resolvedor tipado y probado que establezca otra identidad canónica. Si se usa login para presentación, no sustituir silenciosamente el identificador estable. Documentar la decisión final. Reglas: creación: CreatedBy = actor y UpdatedBy = actor ; actualización: conservar CreatedBy almacenado y establecer UpdatedBy = actor ; nunca aceptar que el body sobrescriba el actor; nunca usar defaulalias como usuario; no recibir alias de base de datos ni claims confiables desde el body; claim ausente o inválido debe impedir la escritura. COMPORTAMIENTO DE PERSISTENCIA Creación Cuando documentId sea null o no positivo: Validar contexto, entidad, HTML, imágenes y pareja de plantilla. Insertar el documento con plantilla y versión efectivamente resueltas. Asignar auditoría desde claims. Guardar contexto y sincronizar imágenes en la misma conexión/transacción. Recuperar el documento persistido. Verificar DocumentId > 0 antes de confirmar. Actualización Cuando documentId > 0 : Resolver el documento existente dentro de la operación autorizada. Verificar que corresponde al contextCode + entityId esperado; conocer un ID no debe permitir actualizar otro recurso. Conservar el CreatedBy existente. Asignar UpdatedBy desde el claim. No convertir TemplateId o TemplateVersion existentes a NULL por omisión accidental del frontend. Aplicar una política explícita para cambio de plantilla. Si no está autorizado por el caso de uso, preservar la pareja existente y rechazar una pareja diferente. Mantener documento, contexto e imágenes dentro de la transacción atómica vigente. No resolver plantilla, usuario ni contexto mediante valores mágicos. No usar COALESCE indiscriminadamente si oculta una solicitud contradictoria: distinguir omisión compatible de intento explícito de cambio según el contrato final. RESPUESTA DE FULL-SAVE Mantener: AppResponses<RaEditorDocument?> En éxito: {
  "success": true,
  "data": {
    "documentId": 123,
    "templateId": 45,
    "templateVersion": 3,
    "createdBy": "1001",
    "updatedBy": "1001"
  }
} Garantías: data no nulo; data.documentId > 0 ; data.templateId y data.templateVersion coinciden con lo confirmado en base de datos; auditoría devuelta coincide con el actor autenticado y el creador original; no devolver éxito si la lectura posterior al INSERT/UPDATE no recupera el documento. El frontend conserva data.documentId y lo reenvía en actualizaciones posteriores. entityId no sustituye a documentId . CARGA POSTERIOR DEL DOCUMENTO La solución debe verificar explícitamente la forma en que el documento vuelve al frontend: GET /api/gestor-documental/editor/document/resolve
  ?contextCode={contextCode}
  &entityId={entityId}
  &idTareaWf={idTareaWf} Después de un full-save exitoso, el mismo contextCode + entityId debe producir: {
  "mode": "existing",
  "documentId": 123,
  "templateDefinitionId": 45,
  "templateVersion": 3,
  "templateCode": "...",
  "html": "<p>...</p>",
  "images": []
} No crear una segunda fuente de carga. Corregir el resolve existente y reutilizar la consulta por contexto vigente. SEGURIDAD Y COMPATIBILIDAD Mantener [Authorize] y [ApiController] . Propagar CancellationToken por controller, service y repositories modificados. defaulalias sólo se obtiene del JWT y nunca del request. El actor sólo se obtiene de claims confiables. No exponer excepciones, SQL, rutas, conexiones o aliases internos. No registrar HTML, tokens, imágenes, JWT ni datos documentales completos. Sanitizar errores técnicos y logs: no registrar passwords, connection strings, contenido documental ni SQL sensible. No romper el casing JSON vigente: confirmar mediante prueba de serialización que el frontend recibe documentId , templateDefinitionId y templateVersion . No crear endpoints alternos, DTOs duplicados ni un segundo flujo de guardado. Conservar la atomicidad documento + contexto + imágenes. No corregir refactors ajenos al alcance, incluso si se detectan registros DI duplicados. ERRORES Y OBSERVABILIDAD Aplicar el patrón enterprise ErrorCatalog + ErrorDescriptor + ErrorResponseFactory + Sanitizacion , reutilizando catálogos existentes cuando cubran el caso. No responder con excepciones crudas. Cada fallo debe exponer de manera consistente: Code
UserMessage
requestId
metaStatus Registrar observabilidad estructurada sin payloads completos: requestId
usuarioId
fase/stage
durationMs
errorCode
metaStatus
documentId, contextCode y entityId sólo cuando no sean sensibles Fases mínimas sugeridas: Validate , ResolveTemplate , LoadExisting , SaveDocument , SaveContext , SyncImages , Commit , Rollback y Reload . Nunca registrar passwords, connection strings, contenido documental, SQL sensible, HTML, imágenes, tokens o headers de autorización. ERRORES ESPERADOS Usar el catálogo/patrón de errores vigente o crear descriptores equivalentes, sin mensajes técnicos crudos: Caso HTTP esperado Claim defaulalias ausente o inválido 401/403 según convención vigente Claim usuarioid ausente o inválido 401/403 según convención vigente HTML, contexto, entidad o pareja de plantilla inválida 400 Contexto o documento inexistente 404 documentId no corresponde a contextCode + entityId 403 o 409 según catálogo aprobado Múltiples documentos activos sin criterio determinístico 409 Plantilla/versión incoherente o cambió durante la operación 409/422 Falla inesperada/transaccional 500, con rollback PRUEBAS OBLIGATORIAS Agregar o actualizar pruebas unitarias, de controller, service, repository y una integración focal cuando la infraestructura lo permita. Resolve initial devuelve documentId=null , templateDefinitionId real y templateVersion real. existing devuelve el DocumentId , TemplateId y TemplateVersion persistidos. Definición o versión no resoluble no produce 0/1 inventado; devuelve null legítimo o error controlado según el contexto. Plantilla parcialmente resuelta se rechaza. Auditoría El controller obtiene defaulalias y usuarioid de claims diferentes. createdBy / updatedBy maliciosos enviados en el body no se persisten. Crear asigna actor a ambos campos. Actualizar preserva el creador y cambia únicamente el actualizador. Claim de actor ausente impide toda escritura. Full save y recarga Crear retorna success=true , data != null y documentId > 0 . Repetir el guardado con ese documentId actualiza la misma fila, no crea otra. Una actualización sin metadatos válidos no borra plantilla/versión existentes. Fallas en documento, catálogo, contexto o imágenes hacen rollback completo. full-save create -> resolve existing conserva ID, plantilla, versión, HTML e imágenes. full-save update -> resolve existing devuelve el mismo ID y los nuevos contenidos, conservando metadatos y creador. Dos documentos para un contexto único continúan produciendo conflicto controlado. Prueba de serialización confirma nombres JSON en camelCase. No reemplazar pruebas de integración por mocks cuando se pretenda demostrar el ciclo guardar/recargar. Si no existe infraestructura de base de datos, dejar el test reproducible con Skip explícito y documentar la limitación. DOCUMENTACIÓN TÉCNICA Antes de crear documentación nueva, ubicar documentación existente del Editor con rg , actualizar documentación existente y solicitar ruta al usuario si no se encuentra. No crear una segunda narrativa para resolve o full-save . La documentación enterprise usa como ruta canónica: Docs/<Dominio>/<Componente>/<Subcomponente>/Core/SCRUM-000-resumen-del-asunto/ Para un ticket asignado, reemplazar SCRUM-000-resumen-del-asunto por su clave y resumen reales. Si la información vigente está en documentos históricos planos, actualizarlos y enlazarlos desde la documentación canónica, sin duplicar contratos contradictorios. Documentos técnicos requeridos en la carpeta canónica, reutilizando o actualizando los equivalentes existentes: 01-Resumen.md
02-Modelo-De-Requerimientos.md
02-Cambios-Tecnicos.md
03-Cambios-Tecnicos.md
04-Funciones.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Frontend.md
07-Pruebas.md
08-Observabilidad.md
09-Riesgos-Y-Compatibilidad.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md Los diagramas deben usar Mermaid o PlantUML renderizable. 04-Funciones.md debe documentar por cada función pública modificada: parámetros, retorno, errores, autorización, lecturas, escrituras, transacción y rollback. Actualizar además las fuentes técnicas existentes directamente afectadas: Actualizar, sin crear documentación paralela innecesaria: Docs/GestorDocumental/Editor/SCRUM-148-Integracion-Frontend-FullSaveEditorDocument.md
Docs/GestorDocumental/Editor/SCRUM-148-Implementacion-Detallada-FullSaveEditorDocument.md
Docs/GestorDocumental/Editor/SCRUM-154-Integracion-Frontend-ResolveEditorDocument.md
Docs/GestorDocumental/Editor/SCRUM-154-Implementacion-Detallada-ResolveEditorDocument.md
Docs/Architecture/Editor/DIAGRAMA-Flujo-Editor-Tiptap.md La documentación frontend debe incluir: ejemplo de resolve initial ; request de creación; respuesta con documentId positivo; resolve existing posterior; request de actualización usando el mismo documentId ; advertencia explícita: no asumir IDs/versiones y no enviar auditoría como autoridad; estrategia de compatibilidad para clientes que aún envían createdBy / updatedBy . VERIFICACIÓN Ejecutar como mínimo: dotnet build de los proyectos impactados
dotnet test del proyecto de pruebas con filtros:
  ResolveEditorDocument
  FullSaveEditorDocument
  InitialContentEditor
  GuardaEditorDocument Reportar comandos reales, resultado, número de pruebas exitosas/fallidas/omitidas y cualquier limitación reproducible. CRITERIOS DE ACEPTACIÓN Frontend puede construir full-save usando únicamente datos reales entregados por backend. resolve devuelve la misma identidad y versión de plantilla usada o persistida. No existen defaults mágicos templateId=1 o templateVersion=1 . Auditoría proviene del actor autenticado, no del body ni de defaulalias . Actualizar no borra creador, plantilla ni versión por omisión accidental. full-save exitoso devuelve documentId positivo. Guardar, recargar y volver a guardar conserva un único documento coherente. Documento, contexto e imágenes continúan siendo atómicos. Contratos, OpenAPI, documentación y pruebas quedan alineados. ENTREGABLE FINAL Entregar: archivos creados/modificados por repositorio y responsabilidad; contrato HTTP final de resolve y full-save ; origen exacto de templateDefinitionId , templateVersion y actor; explicación de creación, actualización y recarga posterior; política de compatibilidad de createdBy / updatedBy ; evidencia de atomicidad y rollback; resultado de build y pruebas; riesgos o decisiones pendientes, sin ocultarlos mediante valores por defecto.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-413-actualizacion-contrato-guardar-editor.

## PR Composition Strategy

Strategy: pending

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: pending

Full reconstruct policy: pending

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | pending | pending | pending | pending | pending |