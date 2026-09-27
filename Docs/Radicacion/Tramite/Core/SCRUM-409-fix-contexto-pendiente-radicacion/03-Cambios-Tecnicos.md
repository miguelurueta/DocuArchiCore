# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| MiApp.DTOs | `DTOs/Radicacion/Tramite/RadicacionPendienteEstadoActivoDto.cs` | `RadicacionPendienteContextoDocumentalDto` | Agrega campo publico `TipoPlantillaTramite` | No aplica | JSON aditivo | Contrato |
| MiApp.Services | `Service/Radicacion/Tramite/RadicacionPendienteEstadoActivoService.cs` | `MapTipoPlantillaTramite` | Convierte direccion persistida a texto canonico | `int? tipoPlantillaRadicado` | `string?` | Mapeo |
| MiApp.Services | misma ruta | `Map` | Asigna `ContextoDocumental.TipoPlantillaTramite` | `RadicacionPendienteEstadoActivoRow row`, `int? effectiveRoute` | `RadicacionPendienteEstadoActivoDto` | Negocio |
| MiApp.Repository | `Repositorio/Radicador/Tramite/RadicacionPendienteEstadoActivoRepository.cs` | `BuildQueryOptions` | Conserva columnas canonicas | `idPlantilla`, `idUsuarioRadicacion`, `defaultDbAlias` | `QueryOptions` | Persistencia |
| DocuArchiCore | `tests/TramiteDiasVencimiento.Tests` | Tests focales | Validan contrato, service y repository | No aplica | PASS/FAIL | Pruebas |
| DocuArchiCore | `Tools/e2e-agent/test/scrum319EstadoActivoRadicacion.live.e2e.test.js` | E2E live read-only | Certifica API contra BD cuando hay activo | API + conexion real | evidencia JSON | E2E |

## Reglas de Fuente

- `IdTipoTramite`: `ra_rad_estados_modulo_radicacion.tipo_doc_entrante_id_Tipo_Doc_Entrante -> tipo_doc_entrante.id_Tipo_Doc_Entrante -> tipo_doc_entrante.tipo_tramite`.
- `TipoPlantillaTramite`: `ra_rad_estados_modulo_radicacion.tipo_plantilla_radicado`.
- `system_plantilla_radicado.Tipo_Plantilla`: no aplica como fuente canonica de esta operacion.
