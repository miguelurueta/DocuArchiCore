# Persistencia y asignación de permisos al iniciar sesión — SCRUM-500

Actualización posterior a la solicitud «busca por mí»: [34](34-Busqueda-Candidatos-E2E-Workflow-Y-Permisos.md) y evidencia 297 localizan los candidatos documentales que faltaban para el cambio entre clasificaciones. No se ejecutó otro PATCH. La cuenta inequívoca para el negativo de permiso RA sigue sin localizarse en el alcance revisado. Las necesidades enumeradas al final corresponden al checkpoint de cierre 4.28 anterior a esa búsqueda.

La tarea 4.28 se cierra conforme a la aclaración del usuario: revisar la asignación de permisos durante el inicio de sesión en este conjunto de repositorios. La configuración persistente de los flags se realiza mediante el SQL manual acordado; los lectores existentes recuperan sus valores y los constructores asignan las capacidades JWT. No se requiere desarrollar otra API o pantalla administrativa. El texto anterior de la tarea se conserva en la [evidencia 285](Evidencias/285-reconciliacion-perfiles-inicio-sesion.json), junto con el criterio aclarado y su comprobación.

Este cierre continúa la [exploración del recorrido de sesión](12-Asignacion-Permisos-Inicio-Sesion.md) y la evidencia histórica 77. La investigación externa del [documento 11](11-Exploracion-Asignacion-Administrativa.md) conserva su trazabilidad, pero el usuario ya había retirado esa dependencia. Se distinguen la lectura de los flags persistidos (4.28) y la construcción/renovación de sus claims (4.29).

## Recorrido contrastado

| Módulo | Tabla y lector existente | Campo persistido | Capacidad asignada con valor 1 |
|---|---|---|---|
| Workflow | `permisos_usuario_workflow`; `SolicitaPermisosPerfilUsuarioWorkflow` | `UTIL_WF_UPDATE_TIPOLOGIA` | `wf.documentos.cambiar-tipologia` |
| Radicación | `perfilar_usuario_radicador`; `AsignaPermisosPerfilUsuarioRadicador` | `UTIL_RA_UPDATE_TIPOLOGIA` | `ra.documentos.cambiar-tipologia` |
| Producción | `remit_dest_interno_perfil_produccion`; `SolicitaRemitDestInternoPerfilProduccion` | `UTIL_PR_UPDATE_TIPOLOGIA` | `gd.produccion.documentos.cambiar-tipologia` |

Los tres métodos consultan perfiles tipados mediante `DapperCrudEngine.GetAllAsync`, con filtros de identidad y alias. El nombre `AsignaPermisosPerfilUsuarioRadicador` corresponde aquí a una consulta; no constituye un método de actualización del perfil. Las propiedades añadidas a los modelos permiten recuperar las columnas nuevas sin cambiar las firmas de estos lectores.

`InicioModuloGestorL.IniciaModuloGestorToken` consulta los perfiles GD/WF/RA, conserva sus identidades y aliases y entrega los resultados a `PermissionClaimsOrchestrator.BuildAsync`. Los constructores por módulo generan las capacidades; `TokenService.CrearToken` las emite y `CurrentUserService.HasPermission` las consume en el PATCH. La evidencia 285 verifica que los 16 archivos del recorrido inspeccionado en 77 conservan sus hashes y que las 61 fuentes de implementación fijadas en 278 siguen vigentes.

## Prueba ejecutada y alcance

Se reutiliza el resultado real de la suite automatizada 277, sin atribuirle una ejecución nueva. La prueba `TipologiasDocumentalesActualizacionInicioSesionMySqlTests.Perfiles_persistidos_se_releen_al_iniciar_modulo_y_JWT_reemitido_refleja_solo_los_flags_actuales` figura como `Passed` en el TRX de 345/345 pruebas. El código de prueba, el TRX y las fuentes fueron contrastados por hash en 285.

En MySQL 8.0.36 desechable, la prueba persiste y confirma las combinaciones WF/RA/PR `000`, `100`, `010`, `001`, `111` y `000`. Después de cada commit utiliza los lectores productivos y el inicio de módulo, emite y valida un JWT firmado y comprueba los permisos mediante `CurrentUserService`. Perfiles de otros usuarios con flags activos no conceden capacidades al actor. Se comprueban las identidades distintas GD/WF/RA, los aliases por módulo y la conservación del permiso independiente `gd.mig.update.tipologia`.

La revocación persistida se refleja al emitir otro JWT. Un token emitido antes conserva sus claims hasta su expiración; la prueba verifica expresamente ese comportamiento. No acredita revocación inmediata de tokens ya emitidos.

La prueba no valida credenciales mediante el login HTTP ni una interfaz administrativa de edición. Tampoco incorpora campos a `ISesion*`: el consumidor acreditado de esta API utiliza JWT. No se extienden esos contratos sin un consumidor concreto. Esta evidencia automatizada no completa las E2E reales supervisadas de 6.14/6.15.

## Continuación del flujo

La exploración real de solo lectura [284](Evidencias/284-exploracion-siguiente-e2e-workflow-solo-lectura.json) mantiene el documento CONTABIL/19263 del radicado `2600496700167` en Factura 44, expediente 575 abierto y sin bloqueos observados. Las seis reglas del trámite Workflow 307 pertenecen a la misma clasificación; no permiten cubrir con ese caso el cambio entre series/subseries. No se envió otro PATCH.

Para los siguientes casos supervisados faltan un documento/tarea Workflow con una regla permitida de otra clasificación y una cuenta real con permiso Workflow pero sin capacidad de Radicación. Los restantes huecos de la matriz se conservan en [14](14-E2E-Real-Supervisado.md). No se modifican reglas, permisos o documentos para fabricar candidatos.

La integración final 7.13 sigue pendiente de los commits de entrega y de la composición indicada en el PR Plan; los hashes de fuentes locales no sustituyen esos commits. Las tareas de publicación y entrega 8.10/8.11 permanecen abiertas. Se conservan las revisiones LEG/ERR del checkpoint 282; cualquier cambio de fuentes exige revalidar su alcance. Este documento se incorpora al control local [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), sin tareas nuevas de CI. No hay cambios productivos, de almacenamiento o de datos reales en este cierre.
