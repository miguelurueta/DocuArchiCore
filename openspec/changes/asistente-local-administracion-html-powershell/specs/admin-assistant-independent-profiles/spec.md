## Purpose

Extender el asistente existente para preparar perfiles sin menús y mantener sus permisos existentes con revisión, auditoría y ejecución SQL exclusivamente externa.

## ADDED Requirements

### Requirement: RQ-26 Perfil sin menú
La aplicación SHALL crear propuestas de perfil con código/nombre/descripción y cero o varios permisos existentes elegidos, sin exigir nodos/raíz ni crear catálogo o asignaciones de usuarios. SHALL mantener el contrato previo de plantillas de menús.

#### Scenario: Perfil vacío
- **WHEN** se prepara un perfil válido sin permisos
- **THEN** el paquete propone únicamente el perfil con auditoría de creación

### Requirement: RQ-27 Transiciones explícitas
El asistente SHALL consultar perfiles y relaciones paginadas y admitir agregar, quitar o reactivar pares con estado esperado, bloqueando perfiles/permisos inactivos y capacidades reservadas. Quitar SHALL actualizar solo activo=0; no SHALL borrar datos ni desactivar globalmente permisos/perfiles.

#### Scenario: Retirada y reactivación
- **WHEN** se retira una relación activa o se reactiva explícitamente una inactiva
- **THEN** solo cambia el par elegido y se conserva su auditoría histórica

#### Scenario: Relación equivalente o expectativa distinta
- **WHEN** el estado ya coincide con la intención o cambió respecto del estado esperado
- **THEN** se conserva sin reiniciar auditoría o se bloquea por conflicto respectivamente

### Requirement: RQ-28 Auditoría persistente atómica
Los cambios reales de relación SHALL generar eventos append-only con responsable/motivo/estados/impacto/correlación y clave de replay por par, dentro de la misma transacción del DML. Esquema de auditoría ausente/incompatible SHALL bloquear exportación de cambios que lo requieren, sin instalar/reparar DDL.

#### Scenario: Error o repetición
- **WHEN** falla la escritura del evento o se repite un paquete equivalente
- **THEN** se revierte la transacción o se conservan relación y evento sin duplicar respectivamente

### Requirement: RQ-29 Impacto y vigencia
La revisión SHALL mostrar miembros potencialmente afectados y conservación por otros perfiles con totales completos/muestras acotadas, sin prometer invalidación inmediata de tokens. Snapshot/confirmaciones SHALL incluir relaciones y membresías relevantes y revalidarse al exportar.

#### Scenario: Usuario con otro perfil
- **WHEN** se retira un permiso que el usuario recibe por otro perfil activo
- **THEN** se distingue esa conservación de la pérdida efectiva en el próximo cálculo de permisos

### Requirement: RQ-30 Integración y diagnóstico
Perfiles y permisos SHALL integrarse en la misma aplicación HTML/PowerShell, iniciador, sesión, conexiones y paquetes. Sus rutas locales SHALL conservar seguridad, límites, diagnóstico ERR-01..08 y compatibilidad sin cambios de APIs productivas ni escritura desde HTTP.

#### Scenario: Recorrido local
- **WHEN** se crea/mantiene un perfil desde la sección integrada
- **THEN** el operador usa selectores, ayuda y revisión sin React/JSON obligatorio, con teclado y ancho 320px

### Requirement: RQ-31 Verificación y evidencia
La verificación SHALL distinguir filas/eventos pendientes, coincidentes o divergentes, sin certificar login/pantalla/API. El incremento SHALL conservar evidencia histórica y aportar resultados locales vigentes de componentes/HTTP/Docker/navegador y documentación propia.

#### Scenario: SQL aplicado externamente
- **WHEN** el DBA aplica el paquete revisado y se consulta su estado
- **THEN** se comparan perfil, pares y eventos y se mantiene asignación no solicitada
