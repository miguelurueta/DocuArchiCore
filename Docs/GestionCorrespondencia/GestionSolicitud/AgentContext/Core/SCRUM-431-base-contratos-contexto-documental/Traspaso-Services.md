# Traspaso de la entrega interna a MiApp.Services

Aplicar expresamente [AGENTS del coordinador](../../../../../../AGENTS.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md), [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). No se heredan automáticamente en el repo hermano. Conservar rutas, commits y evidencia de esta carpeta al continuar allí.

Alcance independiente autorizado por el prompt y D-03/D-07: `Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalConsultaAdapter.cs`. Interfaz y clase se conservan juntas según el patrón local; `ResultadoConsultaDocumentosSolicitud` es un resultado de aplicación, no un modelo de tabla. No requiere SQL, un nuevo modelo persistido ni nuevas dependencias de paquetes.

El adaptador recibe el `ContextoDocumentalRequest` interno existente, resuelve primero con `IContextoDocumentalRadicadoService` y solo después invoca `IListaDocumentosRadicadosRepository.SolicitaDocumentosRelacionadosAsync`. El request legacy se construye con los campos canónicos, paginación explícita y filtros estructurados vacíos. Las filas y totales siguen siendo candidatos internos; la futura API debe acreditar ACL, cobertura y presupuesto antes de exponerlos.

Preservar el resultado legacy completo y la causa original en memoria, con JsonIgnore. Mantener la cancelación como cancelación. Probar contextos rechazados/incompletos, diagnóstico fallido sin excepción, excepción con cadena y cancelaciones antes/después de dependencias. La firma legacy no recibe token: no prometer interrupción de una lectura DB ya iniciada.

Antes de aprobar la API completa, aplicar ERR-01..08 a su frontera HTTP serializada en Production, con sanitización previa al truncado, causa conocida/desconocida, correlación y compatibilidad. Registrar por requisito código/prueba/resultado, SHA256, comando y commits revisados en `architecture-review.json.apiErrorReview`; las pruebas internas de esta entrega no sustituyen esas pruebas HTTP. No se ordena una migración general de errores.

D-01 de identidad pública sigue pendiente. No convertir esta entrada interna en un request HTTP definitivo, registrar un controller paralelo ni anunciar un proveedor de contexto preparado terminado. El lector común inspeccionado abre originales para verificar vigencia, y esa dependencia debe resolverse respetando el alcance por fases.

Revisión LEG de cuatro miembros y resultados .NET en `Evidencias/Adaptador/`. Los commits revisados y hashes se registran allí tras completar esta entrega local. La publicación funcional y el cierre global permanecen sujetos a las tareas y controles del flujo.
