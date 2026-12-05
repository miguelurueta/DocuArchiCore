## Purpose

Permitir instalar manualmente la navegación OCR con la misma definición acotada del asistente, conservando equivalentes y manteniendo perfiles y usuarios como decisiones separadas.

## ADDED Requirements

### Requirement: RQ-01 Creación mínima con IDs automáticos
El SQL SHALL preparar dos nodos OCR, un permiso y dos vínculos sin declarar IDs nuevos, perfiles, usuarios, cambios de orden ajenos ni dependencias de Histórico/Homonimia.

#### Scenario: Destino con solo base Administrador
- **WHEN** existe la raíz administrativa compatible y se aplica la pareja revisada
- **THEN** MySQL genera IDs, los vínculos apuntan a esos IDs y se conserva cualquier orden ajeno

### Requirement: RQ-02 Prevalidación independiente y ensayo seguro
La creación SHALL exigir prevalidación vigente de la misma conexión, versión, base y operador; el ensayo SHALL terminar en ROLLBACK y consumir su habilitación.

#### Scenario: Creación aislada o prevalidación fallida
- **WHEN** se ejecuta 02 sin 00 correcto o se reutiliza después de consumirse
- **THEN** no se crean registros

#### Scenario: Ensayo y aplicación revisada
- **WHEN** se ejecutan ambos pasos completos con ROLLBACK o COMMIT revisado
- **THEN** las filas se revierten o persisten respectivamente, y verificación consulta el resultado

### Requirement: RQ-03 Equivalencia e incompatibilidades
La prevalidación SHALL conservar IDs y auditoría de equivalentes y bloquear diferencias funcionales, revocaciones, duplicidades/rutas ocupadas o esquema incompatible comprobado, sin reparar automáticamente.

#### Scenario: Repetición o conflicto
- **WHEN** existen menús/permisos/vínculos equivalentes o distintos
- **THEN** se conservan los primeros y se bloquea la creación ante los segundos

### Requirement: RQ-04 Asignación opcional de perfil existente
El script individual SHALL requerir perfil seleccionado, usuario/responsable válidos, permisos mínimos activos y revisión explícita de permisos adicionales; no SHALL crear perfiles ni reactivar asignaciones sin opción explícita.

#### Scenario: Perfil elegido y consentimiento de alcance
- **WHEN** se prepara una asignación individual con perfil compatible
- **THEN** se conserva auditoría previa y otros usuarios; permisos adicionales sin confirmar bloquean la asignación

#### Scenario: Perfil omitido o revocado
- **WHEN** no se selecciona perfil existente activo o su asignación está revocada sin reactivación explícita
- **THEN** no se concede una asignación nueva activa
