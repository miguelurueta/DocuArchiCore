## ADDED Requirements

### Requirement: RQ-37 Dos alternativas SQL explícitas
El paquete SHALL contener00-prevalidacion.sql,01-resumen.html,02-ensayo.sql,02-aplicacion.sql,03-verificacion.sql y manifiesto.json. Ensayo SHALL terminar en ROLLBACK y aplicación definitiva en COMMIT. Ambos SHALL generar el mismo DML tipado y proteger la misma identidad de plan/revisión/fingerprint. SHALL NOT convertir SQL arbitrario mediante sustituciones ni ejecutar escrituras por HTTP.

#### Scenario: Ensayar y aplicar
- **WHEN** el DBA elige una alternativa del paquete
- **THEN** configura y ejecuta completa la alternativa autonoma elegida, que valida por si misma; ensayo revierte y aplicacion guarda si precondiciones1 y no hay errores

### Requirement: RQ-38 Prevalidación y auditoría preservadas
Ambas alternativas SHALL configurar personas, iniciar su propia transaccion y revalidar el estado actual del plan, sin depender de00 ni de marcas de otra ejecucion (D-16/RQ-46). Despues de ensayo, aplicacion SHALL poder ejecutarse directamente en otra conexion dedicada. Snapshot/estado, auditoría atómica/replay, aislamiento y confirmaciones existentes SHALL mantenerse. La herramienta SHALL explicar cliente que detiene al primer error y ROLLBACK sin continuar ante error/precondiciones0; no prometer atomicidad si el cliente ignora errores.

#### Scenario: Estado incompatible
- **WHEN** se ejecuta02-aplicacion y el destino ya no coincide con las expectativas del plan
- **THEN** no ejecuta DML, no inserta eventos y muestra precondiciones_ok0 con comprobaciones fallidas

### Requirement: RQ-39 Transporte aditivo y opciones comprensibles
La petición /local/paquetes SHALL conservar su contrato. La respuesta/manifiesto SHALL incluir el archivo aplicacion y su SHA256/bytes, version de plantilla4. La descarga autenticada SHALL aceptar fileId aplicacion conservando sesión/CSRF/origen/envelope/error/correlación y todos los IDs previos; archivo ausente SHALL responder404. Las tres interfaces y el informe offline SHALL distinguir ensayo que revierte y aplicación que guarda con configuracion editable de personas por archivo; paquetes antiguos inmutables se conservan.

#### Scenario: Elegir aplicación definitiva
- **WHEN** el operador abre el paquete generado
- **THEN** identifica qué archivo revierte y cuál guarda, puede descargar ambos y conserva acceso a verificación y prevalidación sin rutas arbitrarias
