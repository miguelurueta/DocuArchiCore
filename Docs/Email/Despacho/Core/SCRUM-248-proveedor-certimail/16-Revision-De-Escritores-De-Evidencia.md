# Escritores de evidencia y limite de duplicados

Fecha: 2026-12-10. Revision de fuentes productivas Repository, Services y API; no se realizan escrituras en DA. El contrato de Certimail sigue pendiente.

| Camino | Tabla / operacion | Proteccion y limite |
|---|---|---|
| PrepararEnvioCertificadoAtomicoAsync -> PrepararEvidenciasCertificadasAtomicoAsync | UPDATE condicional de Outbox, EXISTS de reserva y lote INSERT de ra_email_evidencia_certificada en una transaccion | Serializa por estado/intento del padre entre quienes usan esta primitiva, exige instantanea y alias coherentes, rechaza evidencia previa incluso inactiva y revierte todo el lote si falla. No impide que otro escritor ignore el bloqueo. |
| RegistrarEvidenciaCertificadaAsync -> InsertAsync -> InsertDynamicWithValidationAsync | INSERT generico de una evidencia | No exige reclamacion certificada ni reserva existente; la tabla carece de restriccion unica por destinatario. Repetir o competir puede insertar duplicados. No debe usarse como flujo certificado nuevo. |
| ActualizarEvidenciaCertificadaAsync -> UpdateAsync | UPDATE por id_email_evidencia_certificada | No crea filas y no cambia padre/mensaje/destinatarios, pero no condiciona estado/intento y puede sobrescribir resultados/documentos. No es una operacion concurrente de consolidacion legal. |

La busqueda completa no encuentra llamadas productivas a los dos CRUD de evidencia desde Services/Service ni API/Controllers/Infrastructure. La preparacion nueva tampoco esta conectada al Worker. CertimailEmailProvider devuelve CERTIMAIL_INTEGRATION_BLOCKED. Las llamadas CRUD encontradas en tests son fixtures o caracterizaciones, no un transporte activo. Consultas de evidencia no se cuentan como escritores; SQL generico/operadores externos no quedan cubiertos por esta auditoria estatica.

Se agrega una guarda arquitectonica que rechaza nuevas invocaciones de esos CRUD o acceso directo a la tabla en Services/API antes de revisar el diseno. No es un permiso/autorizacion ni sustituye una restriccion de base. La prueba MySQL desechable conserva la carrera de dos procesos y agrega un caso que demuestra el bypass: despues de preparar un registro, dos INSERT CRUD identicos dejan tres filas. El UPDATE conserva el conteo y no repara duplicados. El resultado se registra al ejecutar la prueba; no se disfraza de garantia de unicidad.

Queda pendiente para habilitar Certimail: definir identidad/roles y normalizacion con el contrato; auditar cualquier nuevo caller; acordar restriccion/migracion compatible con MySQL 5.1 de DA; canalizar resultados por estado/intento y tratar incertidumbre sin reenvios. 4.5 y el bloqueo del proveedor permanecen abiertos. No se cambio el comportamiento de CRUD publicados ni se invento una clave externa o fecha/acuse juridico.
