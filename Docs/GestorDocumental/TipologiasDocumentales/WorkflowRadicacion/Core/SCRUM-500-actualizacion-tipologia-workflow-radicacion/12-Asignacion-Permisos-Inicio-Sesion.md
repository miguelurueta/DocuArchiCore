# Asignación de permisos al iniciar sesión — SCRUM-500

Actualización vigente: [33 — cierre de persistencia y asignación de permisos](33-Cierre-Permisos-Inicio-Sesion.md) reconcilia 4.28 con la aclaración expresa del usuario y la evidencia ejecutada de persistencia/relectura en MySQL. Las referencias 26/52 y 28/52 de este documento conservan sus estados históricos; el avance vigente se consulta en tasks.md.

## Corrección de contexto

El usuario aclaró que la asignación a revisar es la que realizan este repositorio y sus hermanos al iniciar sesión. Se confundió ese recorrido con la configuración persistente de los perfiles y se buscó innecesariamente una dependencia de administración externa. El informe 11 y la evidencia 76 se conservan como investigación histórica; **no condicionan SCRUM-500 a modificar Docuadministracion ni a agregar otro repositorio al flujo**.

## Recorrido real de autenticación JWT

Las rutas siguientes son relativas a cada repositorio. La [evidencia 77](Evidencias/77-contexto-asignacion-inicio-sesion.json) registra fuentes, hashes y líneas contrastadas.

| Paso | Repositorio / archivo | Símbolo y comportamiento comprobado |
|---|---|---|
| Inicio | MiApp.Services / `Service/Account/InicioSesionL.cs` | `InicioSesion` llama a `InicioModuloGestorL.IniciaModuloGestorToken`; devuelve los valores de los claims de permisos como lista de strings |
| Perfiles de usuario | MiApp.Services / `Service/GestorDocumental/Inicio/InicioModuloGestorL.cs` | `IniciaModuloGestorToken` lee GD por `Id_Remit_Dest_Int`, WF por `Relacion_Workflow` y alias WF resuelto, y RA por `Relacion_Id_Usuario_Radicacion` y alias de Gestión. No intercambia sus identidades |
| Lectura GD | MiApp.Repository / `Repositorio/GestorDocumental/usuario/RemitDestInternoPerfilProduccionR.cs` | `SolicitaRemitDestInternoPerfilProduccion` consulta `remit_dest_interno_perfil_produccion` y devuelve el perfil tipado |
| Lectura WF | MiApp.Repository / `Repositorio/Workflow/usuario/PermisosUsuarioWorkflowR.cs` | `SolicitaPermisosPerfilUsuarioWorkflow` consulta `permisos_usuario_workflow` y devuelve el perfil tipado |
| Lectura RA | MiApp.Repository / `Repositorio/Radicador/Usuario/PerfilarUsuarioRadicadorR.cs` | `AsignaPermisosPerfilUsuarioRadicador`, pese a su nombre, consulta `perfilar_usuario_radicador` y devuelve el perfil tipado para este recorrido |
| Asignación de capacidades | MiApp.Services / `Service/Seguridad/Autorizacion/Constructoras/PermissionClaimsOrchestrator.cs` | `BuildAsync` combina los constructores de perfiles; `Build` invoca GD/WF/RA y deduplica los claims. El proveedor administrativo es adicional y no sustituye estos constructores |
| Emisión | MiApp.Services / `Service/Account/AutenticacionApplicationService.cs` y `Service/Autenticacion/TokenService.cs` | La autenticación recibe la lista de `InicioSesion`, la asigna a `usuario.permisos` y llama a `CrearToken`. Este añade cada permiso distinto como claim `perm` |

Los tres modelos contienen los campos nuevos y los tres constructores ya los consumen en el código instalado de SCRUM-500:

| Modelo/campo | Constructor | Claim asignado únicamente con valor 1 |
|---|---|---|
| `PermisosUsuarioWorkflow.UTIL_WF_UPDATE_TIPOLOGIA` | `WorkflowClaimsBuilder.Build` | `wf.documentos.cambiar-tipologia` |
| `PerfilarUsuarioRadicador.UTIL_RA_UPDATE_TIPOLOGIA` | `RadicacionClaimsBuilder.Build` | `ra.documentos.cambiar-tipologia` |
| `RemitDestInternoPerfilProduccion.UTIL_PR_UPDATE_TIPOLOGIA` | `GestionDocumentalClaimsBuilder.Build` | `gd.produccion.documentos.cambiar-tipologia` |

`GestionDocumentalClaimsBuilder` conserva aparte `UTIL_MIGRA_UPDATE_TIPOLOGIA` → `gd.mig.update.tipologia`. Un flag de un módulo no concede el de otro. El inicio directo de Workflow también existe: `IncioModuloWorkflowL.IniciaModuloWorkflowToken` lee WF/diagramador y llama a `PermissionClaimsOrchestrator.Build` con GD/RA nulos.

## Asignaciones explícitas a sesión del servidor

También existe un recorrido que escribe propiedades de `ISesionWorkflow`, `ISesionRadicacion` e `ISesionGestionDocumental`. Sus puntos concretos son:

- `IncioModuloWorkflowL.IniciaModuloWorkflow` → `PermisosUsuarioWorkflowR.AsignaPermisosPerfilUsuarioWorkflow` → asignaciones `_sesion.*`.
- `InicioModuloRadicacionL.IniciaAplicacionRadicacion` → `PerfilarUsuarioRadicadorR.SolicitaPerfilUsuarioRadicador` → asignaciones `_sesion.RA_*`.
- `InicioModuloGestorL.IniciaModuloGestor` → `RemitDestInternoPerfilProduccionR.AsignaPermisosPerfilUsuarioGestion` → asignaciones `_sesion.*`.

Las implementaciones `SesionActual` están tanto en `DocuArchiCore/Infrastructure/Security/` como en `DocuArchi.Api/Infrastructure/Security/`, con contratos en `DocuArchiCore.Abstractions/Security/`. **Los tres flags nuevos todavía no están declarados ni mapeados en esas propiedades de sesión.** La conexión ya existente en los constructores JWT no acredita ese otro recorrido. No se agregan propiedades o dependencias por suposición durante esta investigación: debe concretarse qué consumidor las requiere y verificarse el recorrido correspondiente.

## Estado verificable

La revisión del código confirma el mecanismo de asignación dentro del conjunto de repositorios. Las pruebas focales de permisos ya registradas en el checkpoint 75 verifican constructores/catálogos, valores 0/1/inválidos e independencia entre Producción y Migración. No equivalen a ejecutar el login completo, una reemisión JWT ni las asignaciones a `ISesion*`.

Se mantienen 26/52 tareas y 4.28/4.29 pendientes de su comprobación completa. Se retira como bloqueo la búsqueda o modificación de una aplicación externa. Esta corrección no modifica fuentes productivas, bases de negocio, almacenamiento ni el contrato HTTP de actualización de tipología. No declara aceptación integral DOC/LEG/ERR ni una nueva ejecución de las pruebas funcionales previas.

Actualización posterior: la [evidencia 88](Evidencias/88-checkpoint-escritor-auditorias-y-permisos.json) verifica el recorrido real del inicio de módulo hasta un JWT firmado/validado y su consumo mediante CurrentUserService. Se completa 4.29 y el progreso pasa a 28/52. El estado 26/52 y los pendientes descritos arriba corresponden al momento de la revisión estática 77; no se exige agregar propiedades ISesion* para una API JWT sin un consumidor concreto.
