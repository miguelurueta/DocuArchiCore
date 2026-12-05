# Contrato y operación de dos scripts

## API existente

POST /local/paquetes conserva cuerpo planId/revision/fingerprint/confirmaciones y status 201/envelope. Extiende files[] de cuatro a cinco entradas añadiendo fileId=prevalidacion, nombre=00-prevalidacion.sql, mediaType=text/plain, sha256 y bytes. Los IDs resumen/ensayo/verificacion/manifiesto y sus URLs permanecen. manifiesto.templateVersion pasa a 2 y contiene cuatro descriptores de datos; el manifiesto se añade como quinta descarga a la respuesta pública.

GET /local/paquetes/{packageId}/archivos/prevalidacion reutiliza el selector cerrado existente, misma sesión propietaria y hash de bytes. Anónimo: 401; paquete inexistente: 404; archivo alterado: 409 ADMIN_ASSISTANT_CONFLICT. No se abre acceso arbitrario a rutas ni SQL enviado por HTTP. Confirmaciones, Origin/Host/CSRF, TTL y exportación atómica permanecen. Las respuestas/causas usan Diagnostico.ps1 existente, sin ex.Message/SQL/rutas/secretos crudos y con requestId correlacionado en Production.

ERR-01..08 aplican porque se extiende el contrato de archivos/selector y sus consumidores. Consumidores revisados: mostrarArchivos/pintarArchivos, dispatcher, exportador e informe. Iteran archivos recibidos y no fijan cuatro en runtime; se actualizan instrucciones y pruebas. Clientes que asumían exactamente cuatro deben usar la lista declarada y regenerar: no se promete compatibilidad de la forma de ejecutar el archivo 02 anterior. No hay endpoint para aplicar SQL.

## Protocolo SQL

Obtener-IdentidadEjecucionSqlRbac(plan) compone plan.id:revision:fingerprint. 00 hace START TRANSACTION, reinicia @asistente_aplicar y @asistente_plan_validado, evalúa las condiciones existentes y guarda identidad solo si aprueba. 02 comprueba aprobación/identidad en esa conexión; no repite el START (podría cerrar la transacción previa), ejecuta DML gated por @asistente_aplicar y limpia variables antes de ROLLBACK. Si falta contexto o pertenece a otro paquete, devuelve precondiciones_ok=0 y no escribe. El vínculo es de sesión SQL, no depende de la sesión HTTP después de descargar.

Las verificaciones técnicas completas siguen acotadas al cambio, con conjuntos de relaciones/miembros y estados previos/posteriores equivalentes. Separarlas no elimina la protección. Los INSERT omiten la PK AUTO_INCREMENT y resuelven padres/permisos por ValueNode. Comillas ASCII/hex seguro, idempotencia y auditoría se conservan. 03 ya contiene consultas de resultado: no se duplican dentro del principal.

## Casos

| Caso | Actor/precondición | Principal | Alternativa/error | Resultado |
|---|---|---|---|---|
| UC-01 Descargar | Operador, plan vigente y confirmado | Exportar cinco archivos y comprobar manifiesto | Sesión/hash/plan inválido: mismo diagnóstico HTTP | Archivos privados y coherentes |
| UC-02 Ensayar | DBA, misma conexión dedicada | 00 aprueba, 02 crea y revierte | Otro paquete/conexión o falta 00: no DML | Ensayo seguro, transacción finalizada |
| UC-03 Aplicar | DBA revisó copia COMMIT | Ejecutar 00 + copia 02; repetir si equivalente | Error: abortar/ROLLBACK; no ignorarlo | Sin duplicados ni auditoría reemplazada |
| UC-04 Verificar | Operador/DBA | 03 o API de lectura posterior | Ausencias/divergencia se informan | No acredita login/React/API de negocio |

## Flujo

```mermaid
flowchart TD
 code_exportar["Exportar-PaqueteRbac [code]"] --> code_pre["Crear-SqlPrevalidacionRbac [code]"]
 code_exportar --> code_principal["Crear-SqlEnsayoRbac [code]"]
 code_pre --> external_dba["DBA ejecuta 00 en conexión dedicada [external]"]
 external_dba --> concept_aprobado{"¿Aprobado para ese paquete? [concept]"}
 concept_aprobado -->|Sí, misma conexión| concept_main["Ejecutar 02: DML solicitado [concept]"]
 concept_aprobado -->|No| concept_detener["Detener y ROLLBACK [concept]"]
 concept_main --> concept_final["ROLLBACK ensayo o COMMIT de copia revisada [concept]"]
```

## Secuencia de exportación y descarga

```mermaid
sequenceDiagram
 actor external_operador as Operador [external]
 participant code_http as Resolver-PeticionAsistente [code]
 participant code_exportar as Exportar-PaqueteRbac [code]
 participant code_pre as Crear-SqlPrevalidacionRbac [code]
 participant code_principal as Crear-SqlEnsayoRbac [code]
 external_operador->>code_http: POST /local/paquetes existente
 code_http->>code_exportar: Exportar-PaqueteRbac($Estado, $Sesion, $Solicitud)
 code_exportar->>code_pre: Crear-SqlPrevalidacionRbac($Plan)
 code_exportar->>code_principal: Crear-SqlEnsayoRbac($Plan)
 code_exportar-->>external_operador: 201 files[] con cinco entradas
 external_operador->>code_http: GET archivo prevalidacion
 Note over code_http: Sesión propietaria y SHA256 existentes
 code_http-->>external_operador: Bytes de 00 o error compatible
```

## Componentes

```mermaid
flowchart LR
 code_exportar["Exportar-PaqueteRbac [code]"] --> code_pre["Crear-SqlPrevalidacionRbac [code]"]
 code_exportar --> code_main["Crear-SqlEnsayoRbac [code]"]
 code_pre --> code_identidad["Obtener-IdentidadEjecucionSqlRbac [code]"]
 code_main --> code_identidad
 code_pre --> code_guard["Crear-CondicionesSnapshotSql [code]"]
 code_main --> code_formato["Formatear-ListaSqlRbac [code]"]
 code_exportar --> code_informe["Crear-InformeHtmlRbac [code]"]
```

## Estados

```mermaid
flowchart LR
 concept_sin["Sin prevalidación en la conexión [concept]"] -->|00 aprobado| concept_validado["Identidad de paquete aprobada [concept]"]
 concept_sin -->|02| concept_sin
 concept_validado -->|02 de otro paquete| concept_limpiar["Sin DML, limpiar y ROLLBACK [concept]"]
 concept_validado -->|02 correspondiente| concept_ensayo["DML solicitado [concept]"]
 concept_ensayo --> concept_limpio["Limpiar aprobación y finalizar transacción [concept]"]
 concept_limpio --> concept_sin
```

Cuatro vistas manuales requeridas. code resuelve símbolos reales; external son actor/navegador/DBA fuera de la función; concept son estados, no clases. No certificación Roslyn/DOC v1.
