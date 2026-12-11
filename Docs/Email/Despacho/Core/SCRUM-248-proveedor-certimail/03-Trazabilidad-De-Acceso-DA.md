# Trazabilidad del acceso previo a MySQL y revalidacion DA

## Resultado

El perfil privado existente sigue funcionando. Se revalido acceso de solo lectura a DA/docuarchi en el puerto 3306 con MySql.Data 9.5.0, el conector .NET utilizado previamente. El servidor devuelve 5.1.37-community. No se creo usuario ni se modificaron contrasenas, permisos o tablas.

## Como se accedio anteriormente

| Recorrido | Fuente privada | Tecnologia y destino | Evidencia local anterior |
|---|---|---|---|
| Pruebas locales SCRUM-246 | .local/email-tests/mysql-admin.cnf y email.local.json | mysql.exe 8.0.45 / MySQL local 8.0.45, puerto 33460, email_s246_local | schema-readiness-current.json y setup_local_email_mysql.py |
| Inventario real DA/WF de SCRUM-246 | .local/email-tests/sanitization/private-api/appsettings.Development.private.json; claves ConnectionStrings:MySqlConnection_DA y _WF | MySql.Data 9.5.0, MySqlConnectionStringBuilder, Pooling=false, OpenAsync | .local/email-tests/da-wf-readiness/runner/Program.cs e inventory.json: DA/docuarchi, MySQL 5.1.37-community, connectionVerified=true |
| Comprobacion operativa del Worker DA | Mismo perfil privado central, con overrides no sensibles para arranque controlado | API .NET y lector OperationalReadiness con MySql.Data; alias DA | .local/email-tests/worker-da/runtime-verification.json: passed=true, 2026-11-18T19:44:45Z |
| SCRUM-247 | Composicion publicada y suite de regresion; base local para pruebas correspondientes | No confundir las pruebas unitarias/regresion con una nueva consulta de DA | 11-Publicacion-Y-Cierre.md: 311 correctas y dos pruebas externas omitidas |

Las rutas .local y scripts .tmp son referencias operativas privadas conservadas; no se publican sus credenciales ni su contenido de negocio. La existencia de modos de migracion en el runner anterior no significa que se hayan ejecutado en esta revision: se creo un lector separado que solo admite SELECT/SHOW, sin invocar apply-da, cancel-legacy-otp o configure-sender.

## Diferencia con el intento inicial de SCRUM-248

El primer intento transformo la conexion del perfil a un archivo de opciones y llamo a mysql.exe 8.0.45; recibio 1045. Ese intento no reprodujo el conector .NET anterior. La revalidacion uso MySqlConnectionStringBuilder y MySqlConnection directamente, con el mismo perfil, sin copiar ni alterar las credenciales.

Se compararon en memoria servidor, puerto, base, usuario y contrasena de ambos caminos: los cinco coinciden. Solo se almacenaron booleanos de igualdad, nunca los valores. Una prueba adicional del CLI con charset utf8 tambien devolvio 1045. Por tanto, el rechazo observado pertenece al camino CLI; no demuestra credenciales vencidas ni falta de un usuario. El factor exacto de protocolo/autenticacion del CLI no quedo aislado, y no se atribuye a una incompatibilidad concreta sin evidencia.

La conclusion inicial de solicitar un nuevo perfil era prematura y queda corregida. Para continuar la inspeccion se reutiliza el conector de la aplicacion, que funciona.

## Revalidacion actual del esquema

- DA/docuarchi: MySQL 5.1.37-community, puerto 3306, alias configurado DA.
- ra_email_outbox, ra_email_evidencia_certificada, ra_email_idempotencia y ra_email_estado: InnoDB, utf8_general_ci. El servidor informa charset general latin1; no confundirlo con el charset de cada tabla.
- Aislamiento observado: REPEATABLE-READ, variable tx_isolation.
- Outbox: UNIQUE message_id. Idempotencia: UNIQUE idempotency_key.
- Evidencia: unica solo por PK; FK id_email_outbox nullable; destinatario_original y destinatario_certificado obligatorios; identificador remoto nullable. No hay columnas de rol, clave de destinatario o id_empresa en esas dos tablas.
- Conteos agregados actuales: 4 Outbox, 0 evidencias; 0 grupos duplicados de evidencia. Una tabla vacia no prueba concurrencia.

Se obtuvieron columnas, indices, FK, variables y SHOW CREATE TABLE de las cuatro tablas. Evidencia sanitizada: Evidencias/20261120-esquema-DA.json. Es inspeccion del esquema accesible mediante DA; no una afirmacion sobre otros ambientes o produccion.

## Efecto sobre el trabajo pendiente

El acceso DA y el contraste de estructura dejan de estar bloqueados. El diseno de persistencia se contrasta ahora con MySQL 5.1, ademas de la instancia de pruebas MySQL 8. No se ejecuta el cambio de esquema propuesto ni se acredita concurrencia por esa comparacion.

Siguen pendientes el contrato oficial Certimail, politica de identidad/roles, aprobacion de columnas/indice definitivos y pruebas de las futuras operaciones atomicas. El transporte sigue cerrado. No se envio correo, no se inicio Worker/API y no se modifico la base.
