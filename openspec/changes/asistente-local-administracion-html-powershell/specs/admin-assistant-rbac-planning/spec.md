## Purpose

Obtener datos administrativos reales mediante lecturas autorizadas y producir
planes coherentes de menú, perfiles y asignaciones que expliquen equivalencia,
conflictos, revocaciones e impacto antes de preparar SQL.

## ADDED Requirements

### Requirement: RQ-06 Conexión aprobada y aislamiento verificable
El asistente SHALL seleccionar conexiones por identificador de configuración
local autorizada y contrastar servidor/base esperados con la conexión real.
SHALL mostrar esos metadatos al operador sin volver a preguntar ambiente ni
aceptar DSN/secretos del navegador. SHALL bloquear bases compartidas cuyo alcance
de organización no esté demostrado.

#### Scenario: Conexión inequívoca
- **WHEN** se selecciona una conexión aprobada y coincide su base real
- **THEN** se informa servidor/base y se consultan únicamente sus datos permitidos.

#### Scenario: Base distinta o aislamiento desconocido
- **WHEN** la conexión resuelve otra base o no acredita el aislamiento requerido
- **THEN** se bloquea el plan sin permitir corregir el alcance enviando un alias desde el navegador.

### Requirement: RQ-07 Esquema compatible y fallo cerrado
El asistente SHALL comprobar las siete tablas, campos, tipos/claves relevantes,
motores y referencias necesarios para sus consultas y SQL. SHALL detectar
ValueNode duplicados y relaciones incompatibles. SHALL informar diferencias sin
crear, migrar, activar o reparar registros/tablas.

#### Scenario: Esquema válido
- **WHEN** las tablas y relaciones cumplen los requisitos de la plantilla
- **THEN** el operador puede continuar y conoce qué comprobaciones se realizaron.

#### Scenario: Tabla ausente, clave incompatible o código duplicado
- **WHEN** existe una diferencia bloqueante del esquema o de los identificadores
- **THEN** se reporta el problema y se impide generar un paquete aplicable.

### Requirement: RQ-08 Identidades de Gestión y motivo del cambio
El asistente SHALL resolver usuario y operador por coincidencia inequívoca en
remit_dest_interno, usar sus IDs de Gestión y requerir motivo 1..250 para cambios.
SHALL NOT crear usuarios, consultar passwords/hashes/firmas ni aceptar IDs de
otros módulos como equivalentes. Elegir una identidad SHALL NOT autenticarla.

#### Scenario: Identidades únicas
- **WHEN** ambos logins resuelven una persona inequívoca y el motivo es válido
- **THEN** el plan identifica sus IDs reales y el papel de cada uno.

#### Scenario: Identidad ambigua o ausente
- **WHEN** un login no existe o corresponde a varias filas
- **THEN** se bloquea la propuesta sin elegir silenciosamente la primera fila.

### Requirement: RQ-09 Alta de nodo administrativo personalizado
El asistente SHALL permitir proponer un nodo pantalla o contenedor bajo un
contenedor ADM existente/activo, con nombre hasta 70, ValueNode ADM- único hasta
70, icono permitido y orden entero 0..9999. Pantallas SHALL usar ruta interna
de Administración hasta 300; contenedores SHALL llevar ruta vacía. SHALL detectar
ciclos, padre inapropiado y ruta ya asociada a otra opción.

#### Scenario: Pantalla nueva
- **WHEN** el operador define un nodo válido con padre y ruta propios
- **THEN** el plan muestra exactamente su ubicación, identificadores, ruta, icono y orden sin crear la pantalla React.

#### Scenario: Contenedor o datos inválidos
- **WHEN** se elige contenedor, o se introduce URL externa, ruta duplicada o padre inválido
- **THEN** el contenedor se propone sin ruta, o los datos inválidos se rechazan antes de exportar.

### Requirement: RQ-10 Permisos y asociaciones explícitas
El asistente SHALL admitir un permiso existente activo o proponer un código nuevo
ADM_DOMINIO_CAPACIDAD hasta 120, validando existencia y significado declarado.
SHALL asociar un permiso de entrada por nodo nuevo y explicar OR en nodos que
ya tienen varios. SHALL NOT convertir un código nuevo en una promesa de
autorización de APIs ni sustituir permisos legacy por su nombre.

#### Scenario: Permiso de entrada reutilizado
- **WHEN** se elige un permiso activo del catálogo
- **THEN** se reutiliza su ID y se propone la asociación exacta al nodo, sin duplicarlo.

#### Scenario: Código nuevo o duplicado
- **WHEN** se propone un código nuevo válido o se intenta recrear uno existente
- **THEN** el nuevo queda identificado como capacidad propuesta, o el duplicado se rechaza indicando su reutilización controlada.

### Requirement: RQ-11 Composición e impacto del perfil
El asistente SHALL crear una propuesta de perfil nuevo con código hasta 80 o
reutilizar uno activo, mostrando sus permisos existentes y los añadidos. Una
ampliación compartida SHALL mostrar cantidad de usuarios afectados y exigir
confirmación ligada a la revisión del plan. SHALL NOT ampliar ADMINISTRADOR o
conceder gd.manager.configuracion automáticamente.

#### Scenario: Perfil nuevo acotado
- **WHEN** se propone un perfil nuevo para el menú
- **THEN** contiene el permiso de entrada y ADM_MENU_VER, sin eliminar accesos previos del usuario ni conceder acciones de APIs.

#### Scenario: Perfil compartido
- **WHEN** el permiso se agrega a un perfil que ya tiene usuarios
- **THEN** se muestra el impacto total y sin la confirmación de esa revisión no se exporta el cambio aplicable.

### Requirement: RQ-12 Asignaciones, equivalencia y revocaciones
El asistente SHALL distinguir una asignación nueva, activa o revocada para el
par usuario/perfil. SHALL conservar auditoría de una relación activa equivalente,
mantener revocaciones salvo propuesta explícita autorizada y exigir preservar
antecedentes al reactivar. SHALL NOT revocar otros perfiles ni asignar masivamente.

#### Scenario: Asignación activa repetida
- **WHEN** el usuario ya tiene el perfil activo equivalente
- **THEN** se propone conservarlo sin duplicar la relación ni renovar su fecha/responsable.

#### Scenario: Revocación del perfil elegido
- **WHEN** la relación está revocada y no se solicita reactivación explícita
- **THEN** el plan conserva la revocación y no prepara una concesión activa para ese usuario.

#### Scenario: Otro perfil tiene una revocación
- **WHEN** se propone un perfil nuevo y el usuario tiene revocado un perfil distinto
- **THEN** esa revocación no se atribuye a la nueva relación ni se modifica.

### Requirement: RQ-13 Revisión ligada al estado consultado
El asistente SHALL vincular planId, revisión, fingerprint y confirmaciones al
contenido relevante, conexión y sesión. SHALL releer las filas al exportar,
invalidar aprobación ante cambios y caducar planes a los 15 minutos. SHALL
diferenciar datos equivalentes de conflictos sin actualizar silenciosamente
ruta, padre, permisos o estados existentes.

#### Scenario: Datos cambian después de revisar
- **WHEN** una fila afectada cambia entre revisión y exportación
- **THEN** se rechaza la exportación con conflicto y se exige revisar un plan actualizado.

#### Scenario: Plan equivalente vigente
- **WHEN** no cambió el estado relevante y las confirmaciones corresponden al contenido
- **THEN** la exportación utiliza esa misma revisión sin mantener locks durante el cuestionario.
