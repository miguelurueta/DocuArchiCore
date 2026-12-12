# Identidad, persistencia y concurrencia

## Propietario canónico

La tabla real de usuarios de Gestión es `docuarchi.remit_dest_interno` en el entorno inspeccionado. Su PK es `id_Remit_Dest_Int INT UNSIGNED`. La tabla usa InnoDB y contiene empresa, estado y fecha límite de acceso.

| Identidad de entrada | Resolución propuesta |
|---|---|
| Gestión | PK del usuario autenticado en `remit_dest_interno` |
| Workflow principal | `workflowtconta.usuario_workflow.idU_suario` → `Relacion_Gestion` |
| Workflow extendido | `workflowdocument.usuario_workflow.idU_suario` → `Relacion_Gestion` |
| DocuArchi | `docuarchi.usuarios_da.Clave_Usuario` → `Relacion_Gestion` |
| Radicación | `docuarchi.usuario_radicador.id_usuario` → `Relacion_Gestion` |

Los nombres de bases describen este entorno local. En implementación, obtener las conexiones del catálogo/configuración autorizados del servidor. No codificarlos como selección universal ni aceptar una base o propietario enviados por el cliente.

`TokenService.CrearToken` emite `uid`/`usuarioid` según la identidad del módulo. No sustituir la resolución anterior por tratar siempre `uid` como la PK de Gestión. Reutilizar `ICurrentUserService` para lectura de claims cuando corresponda y resolver la relación canónica en la capa adecuada. El servicio existente no demuestra por sí solo validación de estado, unicidad de claims, propósito del token ni pertenencia al módulo.

Validar empresa/módulo, conexión autorizada, usuario fuente y propietario existente, estado y vigencia aplicables. Rechazar tokens de recuperación (`pur=RECOVERY`) en estas APIs; no basta comprobar la firma o usar únicamente Authorize. El acceso a preferencias propias no debe exigir permisos administrativos.

~~~mermaid
flowchart LR
    external_cliente["Cliente autenticado [external]"] --> concept_identidad["Validar identidad, módulo y empresa [concept]"]
    concept_identidad --> concept_origen["Resolver usuario del módulo y Relacion_Gestion [concept]"]
    concept_origen --> external_propietario["remit_dest_interno existente [external]"]
    external_propietario --> concept_preferencia["ra_usuario_preferencia_sidebar propuesta [concept]"]
~~~

El cliente es un actor externo. La tabla de Gestión es un recurso de base de datos existente, no un símbolo C#. Los otros nodos son responsabilidades propuestas; el gráfico no acredita clases ni llamadas implementadas.

## Evidencia local y excepciones

Fuente preservada: [exploracion-bd-sanitizada.json](Evidencias/exploracion-bd-sanitizada.json). Son consultas agregadas realizadas en momentos sucesivos, no una instantánea transaccional conjunta.

| Origen | Observación |
|---|---|
| Gestión | 78 usuarios; 75 con estado 1, 3 con estado 0; una empresa distinta |
| Workflow principal | 65 usuarios, 62 activos; dos activos apuntan a propietario inexistente |
| DocuArchi | 69 usuarios, todos con vínculo existente y recíproco; sin duplicidad directa de propietario en activos |
| Workflow extendido | 96 activos: 79 sin vínculo, 17 con propietario existente; de estos, 3 con propietario inactivo y 7 sin reciprocidad inversa |
| Radicación | 68 con vínculo existente y recíproco; 3 propietarios inactivos; ninguna discrepancia de empresa observada |

Las incidencias pueden solaparse. En DocuArchi existen `EstadoUsuario` y `Estado_Usuario`: el servicio de acceso inspeccionado usa `EstadoUsuario`. No concluir inactividad mirando únicamente la segunda columna.

Se detectaron duplicados en relaciones inversas de Gestión y un grupo de multiplicidad directa entre activos de Workflow extendido. Compartir propietario entre varias cuentas de un módulo no prueba por sí solo un error; hay que interpretar esa relación. La búsqueda inversa con LIMIT 1 sí puede escoger una identidad equivocada.

Por ello, la nueva resolución debe seguir el vínculo directo y no reutilizar ciegamente `SolicitaRelacionUsuarioDocuarchiGestion`, que filtra por `RELACION_DA` con Limit 1. Las relaciones sin propietario o contradictorias deben producir rechazo controlado o diagnóstico según el contrato acordado. No se escogerá la primera coincidencia ni se repararán datos al consultar preferencias. Falta de vínculo no equivale a falta de preferencia.

## Tabla propuesta

Nombre aprobado: `ra_usuario_preferencia_sidebar`. Ubicación: base canónica de Gestión; `docuarchi` en este entorno. Motor propuesto: InnoDB.

| Columna | Tipo propuesto | Nulabilidad y regla |
|---|---|---|
| `usuario_gestion_id` | `INT UNSIGNED` | NOT NULL; PK y FK a `remit_dest_interno.id_Remit_Dest_Int`; una fila por propietario |
| `sidebar_color` | `VARCHAR(16)` | NOT NULL; identificador exacto del catálogo |
| `sidebar_pattern` | `VARCHAR(16)` | NOT NULL; identificador exacto del catálogo |
| `revision` | `INT` | NOT NULL; 1..2147483647; asignada por backend |
| `created_at` | `DATETIME` | NOT NULL; UTC de primera persistencia |
| `updated_at` | `DATETIME` | NOT NULL; UTC del último cambio real |

No se propone otro id autoincremental ni índice único redundante: la PK ya impide dos preferencias del mismo usuario. El cero de revisión es una representación de ausencia en API; no se persiste como versión de una fila.

Proponer `ascii_bin` en los códigos de catálogo y comparación ordinal en aplicación. El esquema observado usa habitualmente `latin1_swedish_ci`; no permite inferir validación sensible a mayúsculas. La integridad de catálogo no puede descansar exclusivamente en CHECK para el servidor observado. Rechazar valores fuera del catálogo, espacios y diferencias de mayúsculas en aplicación.

Política de ciclo de vida propuesta: FK con ON DELETE RESTRICT y ON UPDATE RESTRICT; desactivar una cuenta conserva su preferencia. Existen precedentes locales CASCADE, RESTRICT y NO ACTION, así que RESTRICT es una decisión propuesta, no una política única deducida del legado. Su efecto sobre procedimientos existentes de borrado debe revisarse antes de migrar.

~~~mermaid
flowchart LR
    external_usuario["remit_dest_interno: id_Remit_Dest_Int [external]"] -->|"un propietario; cero o una preferencia"| concept_sidebar["ra_usuario_preferencia_sidebar: usuario_gestion_id PK/FK [concept]"]
~~~

La relación hacia la nueva tabla es propuesta. No se afirma que esa FK exista hoy.

## Fechas

La base consultada es MySQL 5.1.37-community; su sesión usa SYSTEM y el desfase observado era UTC−5. Persistir UTC explícitamente. No asumir que NOW() produce UTC.

Al insertar, `created_at = updated_at`. Un cambio real conserva creación y modifica actualización; un PUT sin cambios con revisión vigente conserva ambas. GET, navegación, renovación de token y cierre de sesión no las modifican. El cliente no envía timestamps.

Usar precisión compatible con DATETIME del servidor observado. La respuesta debe reflejar exactamente la fecha persistida, evitando fracciones que luego desaparezcan al leer. El DTO expone `updatedAt` ISO 8601 UTC; `created_at` sigue siendo un dato interno de esta versión. La vigencia de acceso basada en DATE se evalúa con la semántica de negocio existente, independientemente de guardar preferencias en UTC.

## Lectura y escritura

GET resuelve y valida propietario, luego lee la preferencia. Una fila ausente devuelve defaults; no inserta ni necesita bloquear la fila para escribir. Una falla de lectura no se convierte en ausencia.

Estrategia PUT propuesta, pendiente de prueba con el runtime actual:

1. Validar el DTO completo y resolver la identidad autorizada.
2. Abrir una conexión a Gestión y una transacción InnoDB.
3. Bloquear la fila existente del propietario con FOR UPDATE y revisar el estado relevante del propietario bajo ese bloqueo.
4. Leer la preferencia del propietario en la misma conexión/transacción.
5. Comparar expectedRevision antes de comprobar si el contenido cambió.
6. Aplicar la transición correspondiente, sin guardar parcialmente el par.
7. Verificar el resultado y filas afectadas de la operación.
8. Confirmar commit; devolver el estado persistido.

Bloquear el propietario permite serializar dos primeras escrituras incluso cuando todavía no hay fila de preferencias. Mantener breve la transacción: ese bloqueo puede hacer esperar a otras operaciones sobre el mismo usuario. No se ejecutaron bloqueos en la exploración.

| Estado leído bajo protección | Petición | Resultado esperado |
|---|---|---|
| Sin fila | expectedRevision = 0 | Insertar revisión 1 y ambas fechas iguales |
| Sin fila | expectedRevision > 0 | 409 sin escritura |
| Con fila | Revisión distinta, incluso con contenido idéntico | 409 sin escritura |
| Con fila | Revisión vigente y contenido idéntico | Devolver fila; conservar revisión/fechas |
| Con fila | Revisión vigente y contenido diferente | Cambiar par, incrementar revisión y actualizar fecha |
| Revisión máxima | Revisión vigente y cambio real | Rechazo controlado sin overflow; acordar código/HTTP definitivo |

El contenido idéntico con revisión máxima sigue siendo una operación sin cambio. No envolver ni reiniciar la revisión. Los mecanismos de Dapper ya admiten una conexión/transacción y FOR UPDATE. Un resultado Success con cero filas afectadas no prueba que se haya actualizado la fila. Preservar Cause cuando exista.

Rollback no debe ocultar la causa principal. Si falla commit y no puede determinarse si persistió, informar el fallo de forma sanitizada y permitir reconciliación mediante GET; no prometer que nada se guardó ni repetir automáticamente la escritura.

## Migración y despliegue propuestos

Crear únicamente la nueva tabla, sin rellenarla para todos los usuarios. Verificar previamente tipos de FK, motor, collation, política de borrado y permisos del usuario de aplicación con el conector efectivo. Publicar backend antes de activar el formulario integrado.

La reversión de aplicación debe preservar filas. Eliminar la tabla sería una operación destructiva separada, con respaldo/retención y autorización correspondiente; no es un rollback automático sin pérdida. No se adjunta DDL ejecutable en esta exploración.
