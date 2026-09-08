# Funciones

## TercerosPlantillaValidacionController.Eliminar

Ruta: `DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/TercerosPlantillaValidacionController.cs`.
Firma: `Task<ActionResult<AppResponses<TerceroOperacionResponseDto>>> Eliminar(int idRegistro, TerceroEliminarRequestDto request)`.
Parametros: `idRegistro`, `request.IdScript`.
Retorno: `AppResponses<TerceroOperacionResponseDto>`.
Errores: `TERCEROS_ELIMINAR_CLAIM_REQUIRED`, `TERCEROS_ELIMINAR_FORBIDDEN`, `TERCEROS_ELIMINAR_UNEXPECTED`.
Dependencias: `IClaimValidationService`, `ICurrentUserService`, `ITercerosPlantillaValidacionService`.
Pruebas: `TercerosPlantillaValidacionControllerTests` cubre permiso faltante y respuesta `Ok` cuando el service retorna exito.

## TercerosPlantillaValidacionService.EliminarAsync

Ruta: `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`.
Firma: `Task<AppResponses<TerceroOperacionResponseDto>> EliminarAsync(int idRegistro, TerceroEliminarRequestDto request, string defaultDbAlias, string requestId, int? usuarioId = null)`.
Responsabilidad: caso de uso completo de eliminacion.
Validaciones: `idRegistro > 0`, `idScript > 0`, alias requerido, existencia unica del registro, guias de envio, referencias en plantillas de radicacion y relacion validacion-radicacion.
Observabilidad: log de exito/error con `requestId`, `usuarioId`, `idScript`, `idRegistro`, `durationMs`.
Pruebas: `TercerosPlantillaValidacionServiceTests` cubre validacion de `idScript`, registro inexistente, primary key duplicada, bloqueos legacy por guias, plantillas y relacion radicacion, y exito con `rowTom` previo al delete.

## TercerosPlantillaValidacionRepository.TieneGuiasEnvioAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`.
Firma: `Task<AppResponse<bool>> TieneGuiasEnvioAsync(int idRegistro, string defaultDbAlias)`.
Responsabilidad: verificar existencia en `ra_guia_interna` por `Destinatario_Ext = idRegistro`.
Retorno: `true` cuando hay al menos una guia relacionada y el service debe bloquear el delete.
Pruebas: `TercerosPlantillaValidacionRepositoryTests.TieneGuiasEnvioAsync_ConsultaRaGuiaInternaPorDestinatarioExt`.

## TercerosPlantillaValidacionRepository.SolicitaPlantillasRadicacionConReferenciaAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`.
Firma: `Task<AppResponse<List<string>>> SolicitaPlantillasRadicacionConReferenciaAsync(int idScript, int idRegistro, string defaultDbAlias)`.
Responsabilidad: resolver plantillas desde `ra_script_actividades` y verificar en cada tabla dinamica si existe `Destinatario_Externo_id_Dest_Ext = idRegistro`.
Retorno: nombres de plantillas con referencias, si existen.
Pruebas: `TercerosPlantillaValidacionRepositoryTests.SolicitaPlantillasRadicacionConReferenciaAsync_RetornaPlantillasConRelacion`.

Nota SCRUM-358: para tercero/remitente externo, `Destinatario_Externo_id_Dest_Ext` es la columna obligatoria y bloqueante. La columna `remit_dest_interno_id_remit_dest_int` pertenece al destinatario interno y no debe usarse como criterio principal para detectar uso del tercero externo en radicacion.

## TercerosPlantillaValidacionRepository.ExisteRelacionValidacionRadicacionAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`.
Firma: `Task<AppResponse<bool>> ExisteRelacionValidacionRadicacionAsync(int idPlantillaValidacion, int idRegistro, string defaultDbAlias)`.
Responsabilidad: verificar existencia en `ra_relacion_pla_validacion_pla_radicacion` por `id_plantilla_validacion` e `id_registro_plantilla_validacion`.
Retorno: `true` cuando existe relacion con radicados y el service debe bloquear el delete.
Pruebas: `TercerosPlantillaValidacionRepositoryTests.ExisteRelacionValidacionRadicacionAsync_ConsultaRelacionPorPlantillaYRegistro`.

## TercerosPlantillaValidacionRepository.EliminarRegistroAsync

Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`.
Firma: `Task<AppResponse<bool>> EliminarRegistroAsync(string nombrePlantillaValidacion, string campoPrimaryKey, int idRegistro, string defaultDbAlias)`.
Responsabilidad: ejecutar delete parametrizado por primary key mediante `QueryOptions`.
Errores: retorna `AppResponse<bool>` fallido con mensaje sanitizable por la capa de service/factory.
Pruebas: `TercerosPlantillaValidacionRepositoryTests.EliminarRegistroAsync_UsaFiltroPrimaryKeyConQueryOptions`.
