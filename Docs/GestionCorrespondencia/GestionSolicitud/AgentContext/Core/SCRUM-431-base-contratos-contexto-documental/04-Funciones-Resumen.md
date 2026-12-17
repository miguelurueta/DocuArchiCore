# Resumen de funciones — alcance implementado

| Repo | Ruta | Función | Responsabilidad |
|---|---|---|---|
| MiApp.Services | Service/GestionCorrespondencia/GestionSolicitud/AgentContext/SolicitudDocumentalConsultaAdapter.cs | ResultadoConsultaDocumentosSolicitud(...) | Conservar resultado y diagnóstico interno sin serializar datos/cause. |
| MiApp.Services | Misma ruta | ISolicitudDocumentalConsultaAdapter.ConsultarDocumentosRelacionadosSolicitudAsync(...) | Contrato interno de consulta con paginación y cancelación. |
| MiApp.Services | Misma ruta | SolicitudDocumentalConsultaAdapter(...) | Inyectar resolutor existente y listado legacy. |
| MiApp.Services | Misma ruta | SolicitudDocumentalConsultaAdapter.ConsultarDocumentosRelacionadosSolicitudAsync(...) | Resolver y autorizar contexto, construir DTO canónico y conservar fallos/cancelación. |

[Firmas, parámetros y retornos](04-Funciones.md), [revisión por miembro/hash](Evidencias/Adaptador/revision-semantica-leg.json). El código de API y otros componentes de la entrega global aún no forma parte de este inventario implementado.
