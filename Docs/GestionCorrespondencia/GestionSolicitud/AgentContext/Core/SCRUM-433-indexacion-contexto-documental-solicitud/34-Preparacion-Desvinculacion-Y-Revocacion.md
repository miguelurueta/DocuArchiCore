# Preparación de desvinculación y revocación reales

Estado: **inspección de código y SQL de solo lectura completada; alcance corregido por indicación del usuario**. SCRUM-433 y sus pruebas no dependen de una URL, sesión ni servicio del sistema legacy. Los dos E2E pendientes deben reutilizar el runner, los servicios, repositorios y workers .NET de este desarrollo, con datos reales. Esta continuación no modificó documentos, relaciones ni permisos y no añadió endpoints.

Continúa la [matriz de aceptación](28-Plan-Aceptacion-Invalidaciones-Reales.md). [Reemplazo y borrado reales](33-Plan-Invalidacion-Real-CORRESPO-10077.md), eventos duplicados/tardíos y CAS ya están acreditados. Se mantienen **57/65 tareas**.

## Hallazgos comprobados

Se consultaron las asociaciones de CORRESPO con fragmentos `ready/partial` en los contextos existentes 1–44, con límite de 80 filas. Resultaron 19 asociaciones. Todas las que conservan documento tienen `CORRESPO.ENLASE` igual al radicado del contexto: no se localizó una desvinculación anterior acreditada para probarla sin provocar un cambio nuevo. Este resultado no representa un barrido de todos los gabinetes o usuarios.

| Actor de Gestión | Usuario DA | Radicador | Gestión de respuesta actual | Observación |
|---|---|---|---|---|
| 136 | 8 | 30 | 1 | Actor de los E2E anteriores; no se ha acreditado como cuenta exclusiva |
| 141 | 4 | 27 | 1 en las dos filas encontradas | Operador anterior; no se oculta esa multiplicidad ni se usa como cuenta exclusiva |
| 194 | 55 | 76 | 0 | No permite acreditar el escenario inicial autorizado por esta vía |
| 196 | 57 | 78 | 0 | No permite acreditar el escenario inicial autorizado por esta vía |

Los usuarios DA 4 y 8 pertenecen al grupo 4. Para CORRESPO no apareció permiso de ese grupo y ambos tienen permiso individual de consulta `1`. Para CONTABIL el permiso del grupo es `1`, aunque el individual del usuario DA 8 es `0`. El repositorio da precedencia al permiso de grupo cuando existe: cambiar solo ese permiso individual de CONTABIL no demostraría revocación efectiva. Las cuentas 194/196 no tienen filas de estos permisos para CORRESPO/CONTABIL en la selección realizada; no se inventa una concesión inicial para considerarlas aptas.

Los contextos 39, 42 y 43 mantienen seguimiento durable pendiente y referencias OCR. El 39 contiene CORRESPO 9701/9702; los contextos 42 y 43 contienen 8258/8259, enlazados a `1800466703200`, con dos fragmentos por documento. Son datos localizados para evaluar el caso, **no autorización para cambiar sus metadatos**. CORRESPO/10077 ya fue eliminado por el caso 33 y no sirve como baseline para estos casos.

## Recorrido y puntos reales de decisión

| Capa | Archivo / método | Decisión relevante |
|---|---|---|
| Consulta del contexto | `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextService.cs`: `ConsultarContextoSolicitudAsync`, validación y revalidación internas | Conserva autorización y contexto de origen; revalida gabinete antes de devolver datos |
| Permiso documental | `MiApp.Repository/Repositorio/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/StorageProcessingReadAuthorizationRepository.cs`: `ConsultarGabineteVisibleAsync` | Metadatos válidos; relación de grupo no ambigua; permiso de grupo y, si no existe, permiso individual; requiere `CONSULTA_IMAGEN=1` |
| Cuenta actual del worker | `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/ActorIndexacionSolicitudRepository.cs`: `ConsultarActorVigenteAsync` | Consulta módulo/empresa, relaciones bidireccionales, estados y permiso legacy de Gestión de respuesta; no usa perfiles RBAC administrativos como sustituto |
| Reconciliación | `MiApp.Services/Service/GestionCorrespondencia/GestionSolicitud/AgentContext/Indexing/ReconciliacionIndexacionSolicitudService.cs`: `ReconciliarPendientesAsync` | Reserva seguimiento, reconstruye principal desde datos actuales y revalida; distingue códigos de rechazo de fallos técnicos |
| Retirada de referencias | `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalContextIndexRepository.cs`: `GuardarProyeccionAsync`, `ConsultarContextoAsync` | Inventario completo retira asociaciones omitidas; la consulta vigente filtra `Linked=false` |
| Rechazo durable | `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionSolicitud/AgentContext/SeguimientoIndexacionSolicitudRepository.cs`: `RegistrarFalloAsync` | La revocación acreditada invalida sin presentar un error upstream como inventario vacío |

Las rutas de esta tabla son relativas al repositorio indicado. Los hashes y fragmentos consultados se conservaron en [código consultado](Evidencias/Pendientes-Desvinculacion-Revocacion/codigo-consultado.json). No se modificó producción en esta continuación.

## Alcance del desarrollo y corrección de la exploración

En las carpetas activas revisadas de `DocuArchi.Api/Controllers` no se identificó una API específica para modificar `ENLASE` o los permisos legacy indicados. Las operaciones de `RbacGestionPerfilesController` y `RbacPermisosPerfilController` gestionan perfiles administrativos; utilizarlas no acreditaría una revocación de los permisos documentales que lee este indexador. La API de actualización de tipología conserva el radicado autorizado como condición; no se usa para simular un cambio de enlace.

La búsqueda posterior en VB/ASMX e IIS fue una desviación de la preparación de pruebas. Se conserva en la evidencia histórica, pero se descarta como dependencia o bloqueo de SCRUM-433. La URL encontrada y el estado HTTP de esos servicios no condicionan el funcionamiento ni la aceptación del indexador .NET.

La preparación debe definir un cambio real, explícito, acotado y reversible de la precondición que lee el repositorio .NET: relación documental para desvinculación y concesión efectiva para revocación. Después debe ejecutar la reconciliación productiva y contrastar la respuesta, el índice, el evento y el checkpoint. La modificación de una precondición no puede ocultarse ni sustituirse por un mock o una supuesta llamada a una API inexistente. No se requiere implementar administración legacy dentro de este SCRUM.

Una cuenta exclusiva es una medida posible de aislamiento de pruebas, no un requisito funcional del código. La selección del actor y el alcance de cualquier cambio sobre datos compartidos deben quedar concretados antes de ejecutarlo.

## Pruebas pendientes dentro de .NET

1. **Desvinculación:** acreditar documento/contexto/actor y referencias previas; registrar la operación de negocio existente que quite su relación sin borrar el archivo. Reconciliar el mismo contexto mediante el worker real. Comprobar que la asociación retirada no aparece en la consulta vigente y que desaparecen sus referencias, conservando los demás documentos. Contrastar evento, revisión y checkpoint; restituir la relación por el mismo canal y comprobar reutilización/coherencia. Conservar bytes/hashes originales, SQL antes/después y auditoría de ambas operaciones.
2. **Revocación:** acreditar una cuenta exclusiva y una consulta inicial permitida. Identificar la concesión efectiva, incluida precedencia de grupo. Revocarla por su canal existente; revalidar con el principal reconstruido, sin persistir el JWT como autoridad. Comprobar rechazo real, retirada de referencias y seguimiento durable; restituir exactamente la concesión y comprobar la consulta posterior. No confundir `stale` por agotamiento técnico o documento desaparecido con revocación de acceso.

La captura SQL está preparada con [consultas de solo lectura](Sql/consulta-pendientes-invalidaciones.sql). El [inspector ejecutado](Evidencias/Pendientes-Desvinculacion-Revocacion/inspeccionar-pendientes34.cjs) reutiliza el oráculo existente. El campo `payload_json` del seguimiento se proyecta localmente a IDs/origen/radicado/tarea; no se publica el sobre completo ni credenciales. El primer intento de lectura falló al incorporar funciones JSON en la consulta; se conserva el diagnóstico y se repitió con selección ordinaria y proyección local. No se interpreta como un fallo de autorización ni una prueba E2E.

## Resultado y pendiente concreto

[Inspección SQL real](Evidencias/Pendientes-Desvinculacion-Revocacion/inspeccion-sql.json), [resultado histórico de preparación](Evidencias/Pendientes-Desvinculacion-Revocacion/resultados.json) y [manifiesto histórico](Evidencias/Pendientes-Desvinculacion-Revocacion/manifest.json). El resultado histórico conserva el bloqueo legacy propuesto por error; lo sustituye la [corrección vigente de alcance](Evidencias/Pendientes-Desvinculacion-Revocacion/alcance-corregido.json). No hay E2E nuevo aprobado en esta continuación. Se retira la solicitud de URL legacy al usuario.

9.9 permanece abierta por estos dos casos; los controles de documentación final, commits, CI por repositorio y reconstrucción inmutable siguen pendientes. La inspección de solo lectura no sustituye esas pruebas ni permite publicar/cerrar el SCRUM.

## Resultado posterior que sustituye los pendientes de esta preparación

Los dos casos se ejecutaron y aprobaron en [35-Aceptacion-Desvinculacion-Y-Revocacion-DotNet.md](35-Aceptacion-Desvinculacion-Y-Revocacion-DotNet.md), con cambios SQL reales explícitos y reversibles, consumidor .NET productivo, seis HTTP, SQL independiente y restitución verificada.9.9completada;58/65tareas. La búsqueda legacy permanece únicamente como antecedente descartado.
