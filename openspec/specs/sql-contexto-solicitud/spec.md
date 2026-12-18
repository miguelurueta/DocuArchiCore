# sql-contexto-solicitud Specification

## Purpose
TBD - created by archiving change scrum-432-agente-redactor-respuesta-persistencia. Update Purpose after archive.
## Requirements
### Requirement: Aplicacion manual de SQL de SCRUM-432
El cambio MUST entregar scripts revisables de inventario e instalacion nueva para las cinco tablas ra_contex_solic_. El agente prepara los archivos y el usuario aplica el SQL; no se aplican DDL o migraciones automaticamente durante esta entrega.

#### Scenario: Entrega de inventario
- **WHEN** se prepara la persistencia sin inventario confirmado del servidor
- **THEN** se entrega 001 con consultas de metadatos de solo lectura y sentencias SHOW CREATE como texto, sin afirmar que las tablas estan ausentes ni ejecutar SQL por el usuario

#### Scenario: Instalacion nueva confirmada por el usuario
- **WHEN** el inventario sobre una base seleccionada confirma que las cinco tablas estan ausentes
- **THEN** el usuario puede aplicar 002 con los cinco CREATE ordenados por dependencias y conservar el inventario posterior y la salida de aplicacion

#### Scenario: Objetos existentes
- **WHEN** el inventario encuentra cualquier objeto con los nombres de esta persistencia
- **THEN** se revisa su estructura real antes de preparar migracion aditiva y reversibilidad; 002 no se presenta como migracion ni se ejecutan modificaciones sobre columnas o datos supuestos

### Requirement: Evidencia de preparacion separada de ejecucion
La entrega MUST conservar SQL, procedencia y revision estatica dentro de la documentacion propia SCRUM-432, enlazando el antecedente SCRUM-431 y la propuesta compartida sin atribuir ejecucion de motor o E2E a la revision de archivos.

#### Scenario: Scripts preparados sin aplicacion
- **WHEN** solo se han inspeccionado y generado los archivos SQL
- **THEN** se registran hashes y comprobaciones estaticas, mientras inventario real, aplicacion, compatibilidad en motor y pruebas de persistencia permanecen pendientes

