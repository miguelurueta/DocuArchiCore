# Funciones

## TercerosPlantillaValidacionRepository.SolicitaPlantillasRadicacionConReferenciaAsync

Nombre: `SolicitaPlantillasRadicacionConReferenciaAsync`
Ruta: `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`
Repo: MiApp.Repository
Namespace: `MiApp.Repository.Repositorio.Radicador.PlantillaValidacion`
Clase: `TercerosPlantillaValidacionRepository`
Firma: `Task<AppResponse<List<string>>> SolicitaPlantillasRadicacionConReferenciaAsync(int idScript, int idRegistro, string defaultDbAlias)`

Responsabilidad:
- Resolver plantillas de radicacion desde `ra_script_actividades`.
- Consultar cada tabla dinamica por `Destinatario_Externo_id_Dest_Ext = idRegistro`.
- Retornar nombres de plantillas con referencia para que el service bloquee la eliminacion.

Parametros:
- `idScript`: script de validacion asociado al formulario de tercero.
- `idRegistro`: primary key del tercero/remitente externo.
- `defaultDbAlias`: alias de conexion resuelto desde claim `defaulalias`.

Retorno:
- `Success=true`, `Data=[]` si no hay referencias.
- `Success=true`, `Data=[plantillas]` si existen referencias.
- `Success=false` si falla la consulta de plantillas o de referencias.

Errores:
- Argumentos invalidos para `idScript` o `idRegistro`.
- Error de persistencia de `DapperCrudEngine`, sanitizado luego por service/factory.

Dependencias:
- `IDapperCrudEngine`.
- `QueryOptions`.
- `AppMetaBuilder`.
- Tabla `ra_script_actividades`.
- Tablas dinamicas de radicacion resueltas por `NOMBRE_PLANTILLA`.

Observabilidad:
- El repository no registra logs directos.
- El service superior agrega `requestId`, `usuarioId`, `idScript`, `idRegistro`, `durationMs` y `meta.Status`.
- Los errores se propagan como `AppResponse<List<string>>` para sanitizacion en `TercerosPlantillaValidacionErrorResponseFactory`.

Validaciones:
- `idScript > 0`.
- `idRegistro > 0`.
- nombre de plantilla validado como identificador seguro.

Pruebas:
- `TercerosPlantillaValidacionRepositoryTests.SolicitaPlantillasRadicacionConReferenciaAsync_RetornaPlantillasConRelacion`.

Notas:
- `Destinatario_Externo_id_Dest_Ext` es la columna obligatoria para tercero/remitente externo.
- `remit_dest_interno_id_remit_dest_int` no se usa como criterio principal porque representa destinatario interno.
