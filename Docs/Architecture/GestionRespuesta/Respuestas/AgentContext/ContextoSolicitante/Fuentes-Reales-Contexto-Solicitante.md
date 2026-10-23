# Fuentes reales para ContextoSolicitante

Inspección de código local: 2026-10-22. No se ejecutaron consultas contra producción ni pruebas de los repos hermanos. Revalidar versiones y commits al implementar. Rutas relativas al repositorio coordinador.

| Fuente implementada | Evidencia | Uso posible | Límite comprobado |
|---|---|---|---|
| TercerosPlantillaValidacionRepository.SolicitaValoresRegistroAsync | ../MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs | Leer tercero en plantilla configurada con columnas acotadas. | Requiere resolver plantilla/PK y permisos; no implica identidad universal. |
| TercerosDuplicidadReglasRepository.BuscarCandidatosAsync | ../MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosDuplicidadReglasRepository.cs | Reutilizar validación de metadata/identificadores y normalización pertinente. | Consulta candidatos con campos no vacíos y límite 1.000; no es búsqueda paginada completa de antecedentes. |
| SolicitaPlantillasRadicacionConReferenciaAsync | TercerosPlantillaValidacionRepository.cs, método desde línea 654 en checkout inspeccionado | Descubrir plantillas vinculadas a un script/registro. | Retorna nombres y verifica existencia con Limit=1; filtra Destinatario_Externo_id_Dest_Ext, cuya semántica no es uniforme. |
| ExisteRelacionValidacionRadicacionAsync | Mismo repositorio; ra_relacion_pla_validacion_pla_radicacion | Verificar existencia de relación por plantilla y registro. | Solo booleano; no demuestra vínculo completo persona → todos sus casos. |
| RegistroPlantillaBuilder.Build | ../MiApp.Repository/Repositorio/Radicador/Tramite/RegistroPlantillaBuilder.cs | Evidencia del mapeo real escrito en radicación de entrada. | Destinatario_Externo_id_Dest_Ext recibe responsable interno; Remit_Dest_Interno_id_Remit_Dest_Int recibe remitente externo. |
| WorkflowVirtualDestinationRepository | ../MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowVirtualDestinationRepository.cs | Confirma lectura de responsable interno desde Destinatario_Externo_id_Dest_Ext. | Es resolución de destino workflow, no de solicitante. |
| ConsultaPreviaRadicadoActionRepository.GetReferenciasEspecialesOrigenAsync | ../MiApp.Repository/Repositorio/Radicador/ConsultaPrevia/Acciones/ConsultaPreviaRadicadoActionRepository.cs | Lee referencias por radicado/plantilla/tipo en rad_gestion. | Alias IdTerceroExterno/IdRemitenteInterno contrastan con el escritor anterior; resolver por modelo/origen antes de reutilizar. |
| RegistroSolicitudRespuestaBuilder + RegistrarRadicacionEntranteRepository Q06 | ../MiApp.Repository/Repositorio/Radicador/Tramite/ | Escribe ra_respuesta_radicado con RADICADO, plantilla y codigo_dest_externo desde request.Remitente.id_Dest_Ext o fallback. | Selecciona columnas existentes; confirmar esquema real. Es evidencia de escritura, no lector inverso por persona. No asumir que toda fila representa respuesta ya emitida. |
| SolicitaEstructuraRespuestaIdTareaAsync | ../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs | Lee ra_respuesta_radicado por ID_TAREA_WF. | Necesita tarea conocida; no encuentra todos los antecedentes de una persona. |
| RespuestaHistoricalBackfillSourceRepository | ../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalBackfillSourceRepository.cs | Lotes de respuestas y ResolveDocumentsAsync para documentos/anexos. | Flujo histórico; gabinetes main/related codificados y hashes de metadata no garantizan versión de bytes. Reutilizar piezas tras validar alcance, sin importar su polling/extracción. |
| SolicitaDocumentosAdjuntosRespuestaRadicadoAsync | ../MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs | Lee ra_anexos_respuesta por ra_respuesta_radicado_ID_RESPUESTA_RADICADO; retorna gabinete/imagen. | Relaciona documentos con respuesta, no autoriza a cada consumidor por sí mismo. |
| UsuarioTieneAccesoRespuestaRadicadoAsync | Mismo repositorio | Existencia de respuesta en base y validación de usuario positivo. | Consulta solo por ID_RESPUESTA_RADICADO y devuelve Any(); no acredita ACL por usuario. |

## Decisión de implementación

No conectar consultas por similitud de nombres de columnas. El proveedor de candidatos nuevo debe implementar lectura paginada de casos mediante mapeo validado de ámbito, origen/plantilla, rol y registro, y enlazar respuestas/tareas/documentos por claves reales.

La matriz de mapeo debe registrar: origen, tabla/vista, PK, discriminador de tipo, columna y rol real de persona, relación hacia caso, mecanismo de autorización, cursor estable y evidencia de escritor/lector/fixture. Para fuentes sin mapeo comprobable devolver cobertura incompleta y causa controlada; no fabricar joins.

No ejecutar el método de actualización ActualizaIdTareaWfPorRadicadoAsync para resolver una consulta: este contexto es de lectura. Relaciones entre radicados o expediente no prueban por sí mismas identidad de persona.

## Pruebas ya localizadas para inspeccionar

- tests/TramiteDiasVencimiento.Tests/RegistrarRadicacionEntranteRepositoryTransactionTests.cs: aserciones del mapeo histórico de columnas.
- tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowVirtualDestinationRepositoryTests.cs: responsable interno.
- Pruebas de backfill histórico y anexos: inventariar variantes reales en Tools/e2e-agent y tests antes de reutilizar.

Su existencia no demuestra ejecución ni cobertura de ContextoSolicitante. Añadir fixtures cruzados de rol interno/externo, plantilla, tipo de radicación y bases con el mismo ID.
