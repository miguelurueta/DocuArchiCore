## Context

- Jira issue key: SCRUM-420
- Jira summary: TERMINAR-TAREA-CORRECION-LIMITE
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-420

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md

## Problem Statement

Prompt 12 — Corrección del límite artificial de conectores en ejecución CONTEXTO El comando moderno de terminación Workflow vuelve a resolver en backend los conectores autorizados antes de ejecutar una transición. Esta revalidación es correcta y debe preservarse: el idConector enviado por el cliente no constituye autorización. Sin embargo, las dos consultas utilizadas por la ejecución aplican actualmente Limit = 2 : TransitionConnectorRepository.GetRouteConnectorsAsync . TransitionConnectorRepository.GetFlowConnectorsAsync . Ese límite no representa una regla funcional del dominio. Una actividad puede tener tres o más conectores válidos. Como consecuencia, un conector autorizado puede no entrar en los dos registros recuperados y ser rechazado por el comando, aunque exista y corresponda a la tarea. El preview de conectores no impone ese límite funcional. Este cambio corrige exclusivamente la recuperación completa de conectores durante la ejecución y protege mediante regresión el comportamiento ya probado del POST de terminación. ROL ESPERADO Actúa como desarrollador backend senior .NET 10 especializado en Workflow, Dapper, pruebas de regresión y cambios de bajo riesgo. Antes de modificar código: Inspecciona la implementación y pruebas actuales. Confirma las rutas físicas reales de los repositorios satélite. Identifica todos los usos de Limit = 2 dentro de Workflow/Terminar. Distingue los límites de detección de duplicidad de los límites aplicados a colecciones funcionales. No refactorices el motor de terminación ni cambies reglas adicionales dentro de este ticket. OBJETIVO Eliminar el límite artificial de dos conectores en la resolución utilizada por la ejecución para que: Ruta recupere todos los conectores configurados para la ruta y actividad origen efectivas. Flujo recupere todos los conectores configurados para el flujo, actividad origen y usuario fuente efectivos. El resolvedor pueda comprobar el ConnectorSource + IdConector seleccionado contra el conjunto completo. El POST conserve sus validaciones, autorización, idempotencia, concurrencia y comportamiento transaccional actuales. DECISIÓN FUNCIONAL No existe un máximo funcional de dos conectores. Conectores autorizados configurados = conectores recuperados para revalidación No sustituir Limit = 2 por un número mayor arbitrario. La consulta debe quedar sin paginación ni tope funcional para este catálogo acotado por ruta/actividad o flujo/actividad/usuario. La ejecución continúa siendo autoritativa y debe volver a resolver los conectores al recibir el comando. Este cambio no autoriza confiar en la lista enviada por el frontend ni en el preview como prueba suficiente de permiso. EVIDENCIA ACTUAL OBLIGATORIA Revisar como mínimo: D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/
  Repositorio/Workflow/Terminar/TransitionConnectorRepository.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/
  Service/Workflow/Terminar/TransitionConnectorResolver.cs

D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/
  tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/
    TransitionConnectorResolutionServiceTests.cs
    WorkflowPreviewRepositoryTests.cs En TransitionConnectorRepository.cs la situación actual es: GetRouteConnectorsAsync -> QueryOptions.Limit = 2
GetFlowConnectorsAsync  -> QueryOptions.Limit = 2 El resolvedor posteriormente normaliza, deduplica y ordena los registros. No cambiar esa semántica en este corte salvo que una prueba demuestre que es indispensable para retirar el límite. ALCANCE DE IMPLEMENTACIÓN 1. Consulta de Ruta En GetRouteConnectorsAsync : Conservar los filtros actuales por id_Ruta y Listado_Actividades_Workflow_Id_Actividad . Conservar columnas y mapeo actuales. Eliminar la asignación Limit = 2 . No reemplazarla por Limit = 100 , int.MaxValue ni otro tope artificial. Verificar que QueryOptions.Limit quede sin valor, según la convención real del motor. 2. Consulta de Flujo En GetFlowConnectorsAsync : Conservar los filtros actuales por flujo y actividad de flujo origen. Conservar la restricción actual de usuario fuente. Conservar columnas y mapeo actuales. Eliminar la asignación Limit = 2 . No reemplazarla por otro máximo arbitrario. Verificar que QueryOptions.Limit quede sin valor. 3. Resolución y ejecución Conservar TransitionConnectorResolver como autoridad para normalizar los resultados recuperados. Conservar la deduplicación por (ConnectorSource, IdConector) . Conservar el orden determinista ya aplicado por el resolvedor. No modificar el contrato HTTP del POST. No cambiar DTOs públicos. No cambiar el significado de idConector , ConnectorSource , tokenVersion o Idempotency-Key . No cambiar la transacción, creación de sucesora, cierre de tarea, auditoría, outbox ni notificaciones. LÍMITES QUE DEBEN PRESERVARSE No eliminar globalmente todos los Limit = 2 del módulo. Los límites utilizados para detectar una configuración no única deben permanecer cuando su propósito sea recuperar hasta dos filas y comprobar Count != 1 . Entre ellos pueden estar: Resolución de identidad Workflow por usuario de gestión. Búsqueda del único estado activo seleccionado de una tarea. Resolución de la única fuente Ruta/Flujo desde la tabla dinámica. Otras consultas de unicidad demostrable. Antes de conservarlos, confirmar en el consumidor que se usan realmente como centinela de duplicidad. Documentar la diferencia: Limit = 2 para detectar “debe existir exactamente uno” -> válido
Limit = 2 para recuperar una colección de conectores -> inválido RESTRICCIONES CRÍTICAS Cambio mínimo y localizado. No reescribir TransitionConnectorRepository completo. No sustituir DapperCrudEngine/QueryOptions. No agregar SQL concatenado. No aceptar ruta, actividad, usuario o alias desde el body como autoridad. No debilitar autorización ni pertenencia de la tarea. No eliminar la revalidación del conector en el POST. No cambiar filtros de grupo, ruta destino, usuario fuente o joins de Preview dentro de este ticket. No corregir en este mismo cambio la incompatibilidad de tokenVersion . No acoplar todavía Preview y ejecución mediante un refactor amplio. No modificar frontend. No introducir paginación de conectores en el contrato HTTP. Las diferencias restantes entre Preview y ejecución deben quedar registradas como deuda separada; no ampliarlas silenciosamente dentro de esta corrección focal. PRUEBAS OBLIGATORIAS Pruebas de repositorio Agregar pruebas que capturen el QueryOptions enviado a IDapperCrudEngine y verifiquen: Ruta conserva id_Ruta y actividad origen. Ruta no configura Limit . Flujo conserva identificador de flujo y actividad origen. Flujo conserva la restricción parametrizada del usuario fuente. Flujo no configura Limit . Alias y parámetros continúan viajando por mecanismos parametrizados. La aserción esperada debe usar la representación real de ausencia de límite, por ejemplo Assert.Null(options.Limit) , si QueryOptions.Limit es nullable. Pruebas del resolvedor Agregar o ampliar pruebas para demostrar: Ruta con al menos cuatro conectores recupera y resuelve los cuatro. Flujo con al menos cuatro conectores recupera y resuelve los cuatro. Se puede seleccionar conceptualmente el primero, uno intermedio y el último del conjunto. La deduplicación sólo elimina duplicados del mismo (ConnectorSource, IdConector) ; no elimina conectores diferentes. El orden determinista actual se conserva. La selección Ruta no consulta conectores de Flujo y viceversa. Regresión de ejecución Agregar una prueba focal del servicio de preparación/terminación que demuestre: Dada una tarea con cuatro conectores autorizados
cuando el request selecciona el cuarto conector
entonces el backend lo encuentra, lo revalida y continúa por el recorrido existente. También conservar pruebas para: Conector inexistente o ajeno: rechazado. Conector de otra ruta/flujo: rechazado por las reglas existentes. Tarea no autorizada o inactiva: rechazada. Reintento idempotente: no duplica la transición. Cancelación: propaga CancellationToken . No se requiere ejecutar una transición contra una base productiva. VERIFICACIÓN TÉCNICA Ejecutar como mínimo: dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~TransitionConnector" Agregar el filtro real de las pruebas del servicio de terminación afectadas y ejecutar el build focal de los proyectos modificados. Si el multi-repo impide un comando único, compilar en orden las dependencias satélite y el proyecto de pruebas. Reportar: Comandos exactos ejecutados. Número de pruebas aprobadas, fallidas y omitidas. Proyectos compilados. Cualquier limitación reproducible. DOCUMENTACIÓN Actualizar la documentación técnica existente de Workflow/Terminar donde se describa la resolución de conectores. Registrar explícitamente: Que las colecciones Ruta y Flujo no tienen máximo funcional de dos. Que la ausencia de Limit aplica solamente a consultas de conectores. Que otros Limit = 2 permanecen como estrategia para detectar duplicidad. Que ejecución continúa revalidando el conector de forma autoritativa. Que la paridad completa de filtros Preview/ejecución y tokenVersion pertenecen a correcciones separadas. No crear una segunda arquitectura paralela si ya existe documentación para el componente. CRITERIOS DE ACEPTACIÓN GetRouteConnectorsAsync no establece QueryOptions.Limit . GetFlowConnectorsAsync no establece QueryOptions.Limit . No se introduce ningún límite alternativo de cantidad. Tres, cuatro o más conectores diferentes llegan completos al resolvedor. El conector ubicado después de los dos primeros puede seleccionarse y revalidarse. Los filtros actuales de Ruta y Flujo se conservan sin debilitamiento. Los límites usados como centinela de unicidad permanecen intactos. El contrato público del POST no cambia. Autorización, concurrencia, idempotencia y transacción conservan su comportamiento. Build y pruebas focales finalizan correctamente. La documentación distingue límite de colección frente a límite de detección de duplicidad. FUERA DE ALCANCE Rediseñar Preview. Igualar todos los filtros de Preview y ejecución. Cambiar el contrato o tipo de tokenVersion . Modificar la política de Radicación. Implementar CloseRadication . Implementar Enviar a gestión. Cambiar reglas de Ruta o Flujo no relacionadas con cantidad. Cambiar frontend. Ejecutar pruebas contra producción. ENTREGABLE FINAL Entregar: Lista de archivos modificados por repositorio. Evidencia de que sólo desaparecieron los dos límites de colecciones de conectores. Evidencia de que los límites de unicidad permanecieron intactos. Pruebas de Ruta y Flujo con más de dos conectores. Prueba de ejecución seleccionando un conector posterior al segundo. Resultado de build y pruebas focales. Documentación técnica actualizada y riesgos residuales.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec claros y testeables.
- Aplicar restricciones de repositorio, arquitectura y pruebas de OPSXJ_BACKEND_RULES.
- Aplicar el estandar backend-architecture-review antes de implementar y antes de publish.
- Definir alcance y no-alcance antes de implementar.
- Validar con openspec.cmd validate scrum-420-terminar-tarea-correcion-limite.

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