# Inventario inspeccionado y compatibilidad

Inspección estática local del 2026-10-24. Las rutas siguientes son relativas al repo de la columna; no certifican ejecución ni entorno Production.

| Repo | HEAD inspeccionado |
|---|---|
| DocuArchiCore | `0369b0f8f2b6d93652cb17bd97b58331db168e0a` |
| DocuArchi.Api | `99bf97c7c0270d71973aec1bb205918751e74e80` |
| MiApp.DTOs | `807b7ca44383053f16b792b7e0025aaa26a09c7e` |
| MiApp.Models | `c1e0f5d181938f11815872f3d8ff3eae2e0de373` |
| MiApp.Repository | `32fde76964e037ff226055604ba7610a05bb1d2b` |
| MiApp.Services | `70858df17e7189c7c3e52fb20db5cd0049b01177` |
| DocuArchiCore.Abstractions | `d3208150e16bdebeeddbbb50b018fedd77f0fd65` |
| React | `07f93dc22870695e639b45908774611c3fcef0be` |
| Legacy | `b2e93b726f221868cf2b82d43200a8e568871117` |

Satélites en `main`; no iniciar ediciones allí sin preparar ramas del ticket. `DocuArchi.Api.csproj.user` contiene un cambio local previo a esta planificación que se conserva fuera del alcance. No se localizaron AGENTS.md dentro de los cinco repos satélite mediante `rg --files -g AGENTS.md`; revalidar al implementar, incluyendo directorios superiores.

## Lecturas, consumidores y puntos de pérdida de causa

| Repo/archivo | Observación y decisión |
|---|---|
| Services `Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaEstructuraRespuesta.cs` | Fallback llama `ActualizaIdTareaWfPorRadicadoAsync`. No reutilizar este camino desde preparación. |
| Repository `Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs` | SELECT explícito no proyecta todos los campos de RaRespuestaRadicado; también contiene UPDATE separado. Aislar lectura pura, no inferir payload desde propiedades del modelo. Propaga texto de proveedor y ex.Message: nueva frontera debe conservar causa segura sin exponerlo. |
| API `Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs` | GET existente `/api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea`, `idTareaWf`, claim `defaulalias`. Preservar contrato y consumidor. |
| API `Controllers/GestionCorrespondencia/GestionRespuesta/DocumentosAdjuntosRespuestaController.cs` | Ruta aditiva `/api/gestion-correspondencia/respuestas/{idRespuestaRadicado}/documentos-adjuntos`; valida alias/usuario y delega servicio. Referencia de organización, no prueba de seguridad suficiente para preparación. |
| API `Infrastructure/DependencyInjection/GestionCorrespondenciaRespuestaServiceCollectionExtensions.cs` | Extensión modular existente scoped. Ampliarla; no agregar registros de módulo directamente a Program.cs. |
| Services `Service/GestionCorrespondencia/PlantillaValidacion/SolicitaCorreoElectronicoRemitente/ServiceSolicitaCorreoElectronicoRemitente.cs` | Exige plantilla/destinatario positivos; distingue success=false de vacío, pero solo dispone de la distinción que conserva el repo. |
| Repository `Repositorio/GestionCorrespondencia/PlantillaValidacion/SolicitaCorreoElectronicoRemitente/SolicitaCorreoElectronicoRemitenteRepository.cs` | Retorna el mismo vacío si faltan script, relación, campo, tabla o PK. Exige adaptación focal para diagnosticar configuración vs dato ausente. No copiar su mecanismo SQL dinámico a nuevas lecturas sin cumplir catálogo confiable y QueryOptions. |
| Services `Service/GestionCorrespondencia/Firmas/ServiceSolicitaFirmasDocumentoRespuestaOrquestado.cs` | Rechaza idSolicitudAprobacion <= 0; combina principal, autorizadas y permitidas. No sirve tal cual para el caso sin solicitud; no concede vigencia de aprobación por sí mismo. |
| Services `Service/GestionCorrespondencia/Firmas/ServiceSolicitaListaFirmasAutorizadasDocumento.cs` | Valida actor, concatena nombre/cargo a dropdown y trunca a 100. Conservar datos estructurados y evaluar límites sin inventar selección única. |
| Services `Service/GestionCorrespondencia/Firmas/ServiceSolicitaListaFirmasPermitidasSolicitudAprobacion.cs` | Exige solicitud positiva, agrupa y publica dropdown. No reconstruir nombre/cargo desde su texto. |
| Repository `Repositorio/GestionCorrespondencia/Firmas/SolicitaListaFirmasAutorizadasDocumentoRepository.cs` | Usa QueryOptions; ante fallo o Data=null devuelve `[]`, perdiendo distinción y causa. Nueva lectura necesita resultado distinguible. |
| Repository `Repositorio/GestionCorrespondencia/TiposRespuesta/SolicitaListaTiposRespuestaRepository.cs` | `ra_tipo_respuesta.estado=1`, orden y límite 500; fallo devuelve `[]`. No confundir vacío/error ni tipo con canal. |
| Repository `Repositorio/Workflow/Terminar/WorkflowManagedDestinationRepository.cs` | `HasPendingApprovalAsync` usa fecha NULL; no verifica aprobación positiva/versionada. Se inspeccionaron firma/proyección y condición mediante búsqueda focal; no se certifica toda la implementación. |
| Models `Models/Radicacion/TipoTramite/TipoDocEntrante.cs` | Campos canal, correo certificado y firma son int no nullable. No acredita tratamiento correcto de NULL requerido por política de firma. |
| React `src/modules/gestionCorrespondencia/services/solicitaEstructuraRespuestaIdTarea.service.ts` | Consume ruta existente con `idTareaWf`; helper admite casing success/Success y data/Data. Nueva API no debe cambiarla implícitamente. |
| Legacy `Gestion/Classgestionrespuesta.vb:1981,2103,7578` | Interfaz usa estado_tipo_respuesta; fuente real es resp_correo_fisico_electronico mediante plantilla-radicado y tipo_doc_entrante. Evidencia estática, no autorización para copiar SQL o todo valor no cero. |

## Compatibilidad a demostrar

Preservar ruta, casing, message, códigos, HTTP status y consumo de estructura/correo/firmas/tipos existentes al compartir lecturas. No basta compilar. Inspeccionar opciones JSON reales antes del nuevo contrato y ejecutar regresión del cliente existente. No se afirma revisión de archivos únicamente mencionados como trabajo futuro en los prompts.
