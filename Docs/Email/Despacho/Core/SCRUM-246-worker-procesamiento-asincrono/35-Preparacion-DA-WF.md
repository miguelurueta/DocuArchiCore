# Preparación de DA y WF para Email

Fecha: 17 de noviembre de 2026. El usuario solicitó revisar y dejar listas DA y WF para Email. Esto amplía la preparación anterior, que utilizaba exclusivamente una base aislada.

## Estado comprobado

| Componente | Resultado real | Pendiente |
|---|---|---|
| Conexión DA | Conexión nueva correcta a MySQL 5.1.37, base `docuarchi` | Activación del flujo completo |
| Conexión WF | Conexión nueva correcta, base `workflowtconta` | Definir integración con el motor Email |
| DA: estructura Email | 12 tablas existentes InnoDB; se añadieron las dos columnas de manifiesto que faltaban | No equivale a habilitación de envío |
| WF: estructura Email | Sin tablas Email; no se modificó | Evitar duplicación antes de elegir arquitectura |
| Remitente DA | Una configuración activa para empresa 2 | No coincide con el remitente previamente verificado en ACS; falta conciliarlo |
| Outbox heredado DA | 4 registros: 3 EN_COLA y 1 PUBLICADO | Revisar su disposición antes de iniciar recuperación/consumidor |
| Configuración de despacho | Alias DA en desarrollo; consumidor y recuperación resuelven un único alias | Configuración operativa y validación de consumidores |

## Cambios aplicados en DA

Se añadieron a `ra_email_outbox`:

- `cantidad_adjuntos INT UNSIGNED NOT NULL DEFAULT 0`.
- `hash_manifiesto_adjuntos CHAR(64) CHARACTER SET ascii COLLATE ascii_bin DEFAULT NULL`.

No se recreó `ra_email_outbox_adjunto`, porque ya existe. La variante MySQL 8 no se ejecutó sobre el servidor 5.1. Las validaciones de contenido e integridad siguen en el código; este servidor no acredita restricciones CHECK impuestas por la base.

Se respaldaron de forma privada la estructura y filas de las 12 tablas Email y su tabla padre de empresa. El respaldo se volvió a leer, restaurar y comparar en una base temporal propia. La migración se ensayó allí antes de aplicarse en DA. Después se compararon todas las columnas originales y sus filas con el respaldo, sin diferencias, incluidos los estados de los cuatro correos heredados. La base temporal se eliminó.

El respaldo no es una copia completa de DA ni de WF. Está fuera de Git en `.local/email-tests/da-wf-readiness/email-private-backup.json`; puede contener datos de correo y empresa y no debe publicarse. No ejecutar una restauración destructiva sobre DA para deshacer estas columnas: detener primero los consumidores y evaluar los registros posteriores a la migración. No se ejecutó DML sobre datos habituales ni se enviaron correos.

## Qué significa preparar WF

`TokenService.CrearToken` establece `defaulalias` a partir del módulo. El inventario de `gestor_modulos` encontró cuatro módulos con DA, uno con WF y uno con WFR. No se reinterpretó una sesión WF como si fuera DA.

`ControladorCorreo.EnviarAsync` pasa el alias autenticado a `ServicioDespachoCorreo.SolicitarEnvioAsync`. Este último exige que coincida con `EmailDispatch.DefaultDbAlias`, antes de consultar los catálogos. `RepositorioCorreo` utiliza el alias recibido y no lo cambia silenciosamente. El consumidor y la recuperación utilizan el alias configurado para la instancia.

Por eso una solicitud autenticada con WF no está habilitada para enviar mediante una instancia configurada para DA. Agregar tablas a WF no resuelve esa discrepancia por sí solo.

Se recomienda centralizar Email en DA y mantener los datos de Workflow en WF, con un contrato explícito para la llamada desde Workflow. Antes de implementarlo se deben preservar la empresa y autorización autenticadas, definir el enrutamiento aceptado y probar el rechazo de alias no autorizados. No se cambian claims de sesión, empresas ni módulos para sortear la validación.

Se solicitó al usuario elegir entre esa centralización y una instalación de Email separada por base. Hasta resolverla, WF no se declara listo para envío. La conexión y metadatos sí están verificados. WFR no forma parte de esta preparación y su base configurada sigue ausente.

## Condiciones antes de activar

- Elegir la integración WF/Email e implementar sus pruebas de autorización y enrutamiento.
- Conciliar el remitente de DA con el dominio y remitente autorizados de ACS.
- Resolver el tratamiento de los cuatro correos heredados sin reenviarlos automáticamente.
- Configurar y verificar almacenamiento, scanner, credenciales privadas y consumidores para el perfil DA de destino; las pruebas aisladas anteriores no acreditan este despliegue.

La tarea 10.4 conserva pendiente la integración y verificación de todos los consumidores. La preparación estructural de DA no cierra 9.10 ni 10.7. No se declara activación ni prueba de recepción real desde DA/WF.

## Verificación posterior

Se ejecutó `EmailAttachmentOps --config <perfil-privado> --alias DA --run-isolated-native-tests` con la estructura actualizada: **23 comprobaciones aprobadas, 0 fallidas y 0 bloqueadas**. Incluye despacho con/sin adjuntos, rollback de la transacción, idempotencia, manifiesto, FK, límites, reintentos, autorización de referencias, archivos ausentes/alterados y API HTTP 200/401/403/409 hasta Worker.

La base de esta batería fue temporal, creada en el mismo servidor MySQL 5.1 a partir de la estructura Email de DA. El proveedor y scanner de la batería son simulados; no certifica entrega ACS ni escaneo real en DA. La API usó identidad sintética y claves efímeras; no probó inicio de sesión interactivo con un usuario real. Consumidores externos deshabilitados. La API propia se detuvo y la base temporal se eliminó. La huella estructural de DA se mantuvo idéntica durante la batería; el inventario antes/después confirma también la preservación de las estructuras ajenas a Email de DA y WF.

El primer intento obtuvo 14 aprobadas/2 fallidas. Se corrigió la inspección del diagnóstico de rollback para admitir la propiedad Cause pública, además de la no pública. Se añadieron códigos de diagnóstico permitidos y aislamiento explícito del perfil privado heredado en el proceso API de prueba, con secreto PermissionTest efímero. El siguiente intento aprobó 15 y falló únicamente el arranque HTTP en el entorno restringido. La ejecución fuera de ese entorno aprobó las 23 comprobaciones; no se suman resultados de intentos diferentes. Los intentos anteriores se conservaron privadamente.

Evidencias: [migración](Evidencias/da-wf-readiness/migration-report.json), [inventario resumido](Evidencias/da-wf-readiness/inventory-summary.json), [pruebas finales](Evidencias/da-wf-readiness/native-tests.json). Script equivalente de estructura: [002-manifiesto-mysql51.sql](Database/002-manifiesto-mysql51.sql).
