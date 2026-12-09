# jira-scrum-504 Specification

## Purpose
TBD - created by archiving change scrum-504-rbac-01-base-segura-y-consultas-administ. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Ámbito e identidad de Gestión
El sistema MUST cumplir D-02 de design.md y acepta contexto autenticado coherente y explícitamente aislado; rechaza alias inyectado y coincidencias de IDs entre dos bases.

#### Scenario: Verificación de RQ-01
- **WHEN** se ejecuta el caso de aceptación de ámbito e identidad de gestión
- **THEN** acepta contexto autenticado coherente y explícitamente aislado; rechaza alias inyectado y coincidencias de IDs entre dos bases

### Requirement: RQ-02 Autorización vigente
El sistema MUST cumplir D-03 de design.md y deniega 403 tras revocación con JWT previo; devuelve 503 ante fuente caída; no revela un recurso antes de autorizar.

#### Scenario: Verificación de RQ-02
- **WHEN** se ejecuta el caso de aceptación de autorización vigente
- **THEN** deniega 403 tras revocación con JWT previo; devuelve 503 ante fuente caída; no revela un recurso antes de autorizar

### Requirement: RQ-03 Contrato R01 perfiles
El sistema MUST cumplir D-05 de design.md y GET perfiles busca/filtra/pagina con total real, orden estable y lista vacía válida.

#### Scenario: Verificación de RQ-03
- **WHEN** se ejecuta el caso de aceptación de contrato r01 perfiles
- **THEN** GET perfiles busca/filtra/pagina con total real, orden estable y lista vacía válida

### Requirement: RQ-04 Contrato R02 detalle
El sistema MUST cumplir D-05 de design.md y GET perfil devuelve proyección propia y 404 solo después de autorizar.

#### Scenario: Verificación de RQ-04
- **WHEN** se ejecuta el caso de aceptación de contrato r02 detalle
- **THEN** GET perfil devuelve proyección propia y 404 solo después de autorizar

### Requirement: RQ-05 Contrato R03 permisos
El sistema MUST cumplir D-05 de design.md y GET permisos filtra catálogo existente por búsqueda/módulo/activo sin alta de permisos.

#### Scenario: Verificación de RQ-05
- **WHEN** se ejecuta el caso de aceptación de contrato r03 permisos
- **THEN** GET permisos filtra catálogo existente por búsqueda/módulo/activo sin alta de permisos

### Requirement: RQ-06 Contrato R04 permisos de perfil
El sistema MUST cumplir D-05 de design.md y GET permisos del perfil separa estados de perfil, permiso y relación.

#### Scenario: Verificación de RQ-06
- **WHEN** se ejecuta el caso de aceptación de contrato r04 permisos de perfil
- **THEN** GET permisos del perfil separa estados de perfil, permiso y relación

### Requirement: RQ-07 Contrato R05 miembros
El sistema MUST cumplir D-05 de design.md y GET miembros pagina personas/asignaciones y separa sus estados/autoría con exposición mínima.

#### Scenario: Verificación de RQ-07
- **WHEN** se ejecuta el caso de aceptación de contrato r05 miembros
- **THEN** GET miembros pagina personas/asignaciones y separa sus estados/autoría con exposición mínima

### Requirement: RQ-08 Contrato R06 perfiles del usuario
El sistema MUST cumplir D-05 de design.md y GET perfiles del usuario conserva múltiples asignaciones y distingue estados.

#### Scenario: Verificación de RQ-08
- **WHEN** se ejecuta el caso de aceptación de contrato r06 perfiles del usuario
- **THEN** GET perfiles del usuario conserva múltiples asignaciones y distingue estados

### Requirement: RQ-09 Contrato R07 permisos efectivos
El sistema MUST cumplir D-11 de design.md y GET efectivos une ADM activos, deduplica y conserva perfiles de origen sin emitir token; una vía revocada no elimina otra activa.

#### Scenario: Verificación de RQ-09
- **WHEN** se ejecuta el caso de aceptación de contrato r07 permisos efectivos
- **THEN** GET efectivos une ADM activos, deduplica y conserva perfiles de origen sin emitir token; una vía revocada no elimina otra activa

### Requirement: RQ-10 Contrato R16 auditoría
El sistema MUST cumplir D-07, D-11 de design.md y GET auditoría exige capacidad específica, pagina/filtra historia y eventos nuevos con identidad origen/id y motivo privado excluido.

#### Scenario: Verificación de RQ-10
- **WHEN** se ejecuta el caso de aceptación de contrato r16 auditoría
- **THEN** GET auditoría exige capacidad específica, pagina/filtra historia y eventos nuevos con identidad origen/id y motivo privado excluido

### Requirement: RQ-11 Capacidades y delegación compartidas
El sistema MUST cumplir D-03, D-04 de design.md y registra políticas reservadas y rechaza elevación directa/indirecta; administrar negocio no exige poseer acceso documental personal.

#### Scenario: Verificación de RQ-11
- **WHEN** se ejecuta el caso de aceptación de capacidades y delegación compartidas
- **THEN** registra políticas reservadas y rechaza elevación directa/indirecta; administrar negocio no exige poseer acceso documental personal

### Requirement: RQ-12 Unidad transaccional compartida
El sistema MUST cumplir D-06 de design.md y usa una conexión/alias/transacción para autoridad, recurso, cambio y evento; fallo de evento revierte y fallo secundario no reemplaza causa.

#### Scenario: Verificación de RQ-12
- **WHEN** se ejecuta el caso de aceptación de unidad transaccional compartida
- **THEN** usa una conexión/alias/transacción para autoridad, recurso, cambio y evento; fallo de evento revierte y fallo secundario no reemplaza causa

### Requirement: RQ-13 Auditoría e idempotencia compartidas
El sistema MUST cumplir D-07, D-08 de design.md y key global por base detecta huella distinta y replay autorizado entre familias; permite eventos sin permiso y concilia commit incierto.

#### Scenario: Verificación de RQ-13
- **WHEN** se ejecuta el caso de aceptación de auditoría e idempotencia compartidas
- **THEN** key global por base detecta huella distinta y replay autorizado entre familias; permite eventos sin permiso y concilia commit incierto

### Requirement: RQ-14 SQL manual incremental
El sistema MUST cumplir D-09 de design.md y entrega prevalidación, DDL, bootstrap y reversión sin ejecutar sobre bases reales ni startup; DDL no promete rollback.

#### Scenario: Verificación de RQ-14
- **WHEN** se ejecuta el caso de aceptación de sql manual incremental
- **THEN** entrega prevalidación, DDL, bootstrap y reversión sin ejecutar sobre bases reales ni startup; DDL no promete rollback

### Requirement: RQ-15 Errores HTTP y observabilidad
El sistema MUST cumplir D-10 de design.md y serializa AppResponses y diagnóstico seguro con requestId en Production; preserva causa conocida/desconocida y resultado fallido, sanitiza antes de truncar también logs.

#### Scenario: Verificación de RQ-15
- **WHEN** se ejecuta el caso de aceptación de errores http y observabilidad
- **THEN** serializa AppResponses y diagnóstico seguro con requestId en Production; preserva causa conocida/desconocida y resultado fallido, sanitiza antes de truncar también logs

### Requirement: RQ-16 Compatibilidad login claims menú
El sistema MUST cumplir D-01, D-12 de design.md y conserva contratos de login/menú; nuevo login Gestión emite ADM actuales mientras token previo no evita reautorización.

#### Scenario: Verificación de RQ-16
- **WHEN** se ejecuta el caso de aceptación de compatibilidad login claims menú
- **THEN** conserva contratos de login/menú; nuevo login Gestión emite ADM actuales mientras token previo no evita reautorización

### Requirement: RQ-17 Validación y documentación local
El sistema MUST cumplir D-12 de design.md y registra pruebas reales con motor/proveedor, evidencia ERR/LEG/DOC actual y pendientes explícitos; no certifica implementación con prompt-review.

#### Scenario: Verificación de RQ-17
- **WHEN** se ejecuta el caso de aceptación de validación y documentación local
- **THEN** registra pruebas reales con motor/proveedor, evidencia ERR/LEG/DOC actual y pendientes explícitos; no certifica implementación con prompt-review

### Requirement: Normas y trazabilidad
El cambio MUST mantener SCRUM-504 y openspec/context/multi-repo-context.md como referencias, cumplir openspec/context/OPSXJ_BACKEND_RULES.md con las rutas específicas del diseño y las normas ERR-01..08, LEG-01..08 y DOC-01..08.

#### Scenario: Revisión de entrega
- **WHEN** se prepara publicación
- **THEN** se inspeccionan código/pruebas/documentación y se exige evidencia vigente, sin declarar PASS de pendientes.

### Requirement: RQ-18 Catálogo contextual del perfil
El sistema MUST cumplir D-13, conservar los contratos previos y no modificar React. A activo/B revocado/C nunca vinculado produce tres estados; sin_asignar incluye B/C y el Total es del filtro antes de paginar.

#### Scenario: Aceptación de RQ-18
- **WHEN** se ejecutan las consultas ampliadas en un ámbito acreditado con datos sintéticos
- **THEN** A activo/B revocado/C nunca vinculado produce tres estados; sin_asignar incluye B/C y el Total es del filtro antes de paginar.

### Requirement: RQ-19 Conteos administrativos
El sistema MUST cumplir D-14, conservar los contratos previos y no modificar React. Los conteos distinguen vínculos y estados, no dependen de PageSize y no cambian por la inactividad del perfil; otros perfiles excluye únicamente al perfil actual.

#### Scenario: Aceptación de RQ-19
- **WHEN** se ejecutan las consultas ampliadas en un ámbito acreditado con datos sintéticos
- **THEN** Los conteos distinguen vínculos y estados, no dependen de PageSize y no cambian por la inactividad del perfil; otros perfiles excluye únicamente al perfil actual.

### Requirement: RQ-20 Selección mínima de usuarios
El sistema MUST cumplir D-15, conservar los contratos previos y no modificar React. La consulta incluye personas sin membresía, filtra por ID/login/estado y no expone nombre completo, área ni datos de otra base.

#### Scenario: Aceptación de RQ-20
- **WHEN** se ejecutan las consultas ampliadas en un ámbito acreditado con datos sintéticos
- **THEN** La consulta incluye personas sin membresía, filtra por ID/login/estado y no expone nombre completo, área ni datos de otra base.

### Requirement: RQ-21 Permisos efectivos descriptivos
El sistema MUST cumplir D-16, conservar los contratos previos y no modificar React. Codigo y PerfilesOrigen conservan su forma y significado; los nombres y todos los orígenes activos se obtienen sin consultas por fila.

#### Scenario: Aceptación de RQ-21
- **WHEN** se ejecutan las consultas ampliadas en un ámbito acreditado con datos sintéticos
- **THEN** Codigo y PerfilesOrigen conservan su forma y significado; los nombres y todos los orígenes activos se obtienen sin consultas por fila.

### Requirement: RQ-22 Identidad exacta de auditoría
El sistema MUST cumplir D-17, conservar los contratos previos y no modificar React. Id numérico se conserva y 9007199254740993 se serializa exactamente en IdExacto y ClaveEvento, con motivo privado excluido.

#### Scenario: Aceptación de RQ-22
- **WHEN** se ejecutan las consultas ampliadas en un ámbito acreditado con datos sintéticos
- **THEN** Id numérico se conserva y 9007199254740993 se serializa exactamente en IdExacto y ClaveEvento, con motivo privado excluido.

