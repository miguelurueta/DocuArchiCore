# Revisión de nombres de métodos SCRUM-504

Aplicación de [LEG-01 a LEG-08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) al código nuevo de esta entrega. Las interfaces propias y los consumidores se actualizan conjuntamente. Las rutas explícitas, verbos HTTP, parámetros, políticas y envelopes se conservan. No se renombra código histórico ajeno.

| Nombre anterior | Nombre descriptivo |
|---|---|
| `ConsultarPerfilesAsync` | `ConsultarCatalogoPerfilesRbacAsync` |
| `ConsultarPerfilAsync` | `ConsultarDetallePerfilRbacAsync` |
| `ConsultarPermisosAsync` | `ConsultarCatalogoPermisosRbacAsync` |
| `ConsultarPermisosPerfilAsync` | `ConsultarPermisosAsignadosAlPerfilRbacAsync` |
| `ConsultarUsuariosPerfilAsync` | `ConsultarUsuariosVinculadosAlPerfilRbacAsync` |
| `ConsultarPerfilesUsuarioAsync` | `ConsultarPerfilesAsignadosAlUsuarioRbacAsync` |
| `ConsultarPermisosEfectivosUsuarioAsync` | `ConsultarPermisosAdministrativosEfectivosUsuarioAsync` |
| `ConsultarAuditoriaAsync` | `ConsultarEventosAuditoriaRbacAsync` |
| `EjecutarConsultaAsync` | `ResponderConsultaAdministrativaRbacAsync` |
| `ConsultarAdministracionAsync` | `ConsultarProyeccionAdministrativaRbacAsync` |
| `ResolverContexto` | `ResolverContextoAcreditadoAdministracionRbac` |
| `ObtenerClaimUnico` | `ObtenerClaimUnicoIdentidadRbac` |
| `ValidarFiltros` | `ValidarFiltrosConsultaAdministrativaRbac` |
| `ValidarCambioPerfil` | `ValidarDelegacionCambioPerfilRbac` |
| `ValidarAsignacionUsuario` | `ValidarDelegacionPerfilAUsuarioRbac` |
| `EsPermisoDelegable` | `EsPermisoAdministrativoDelegable` |
| `CrearRespuesta` | `CrearRespuestaErrorAdministrativoRbac` |
| `ProcesarFronteraAsync` | `NormalizarRespuestaErrorHttpRbacAsync` |
| `EjecutarUnidadAsync` | `EjecutarTrabajoRbacConAutorizacionVigenteAsync` |
| `InsertarEventoAsync` | `RegistrarEventoAuditoriaComandoRbacAsync` |
| `ActualizarFilasAsync` | `ActualizarCamposRecursoRbacEnTransaccionAsync` |
| `ConsultarFilasAsync` | `ConsultarFilasRbacEnTransaccionAsync` |
| `CrearFalloResultado` | `CrearExcepcionRbacDesdeResultadoMotor` |
| `EjecutarComandoAsync` | `AplicarOReproducirComandoRbacAuditadoAsync` |
| `ValidarComando` | `ValidarContratoComandoAdministrativoRbac` |
| `ConsultarPaginaAsync` | `ConsultarPaginaAdministrativaRbacConTotalAsync` |
| `ExigirExistenciaAsync` | `ExigirExistenciaRecursoAdministrativoRbacAsync` |
| `ConstruirConsulta` | `ConstruirOpcionesConsultaAdministrativaRbac` |

Las acciones HTTP tienen XML específico para catálogo, detalle, permisos asignados, miembros, perfiles del usuario, permisos efectivos y auditoría. La composición común conserva métodos compartidos cuyo nombre identifica el objeto y la finalidad administrativa.

Excepciones justificadas por miembro: `IStartupFilter.Configure`, impuesto por ASP.NET; `AddAdministracion`, extensión pública existente consumida por `Program.cs`. No se usa la compatibilidad para conservar los nombres genéricos nuevos.

Evidencia: `evidencias/nombres-descriptivos.json`, inventario `04-Funciones.md` y revisión semántica vigente en `architecture-review.json.codeReadabilityReview` del cambio OpenSpec. Resultados ejecutados y límites de aceptación en `05-Pruebas.md`.
