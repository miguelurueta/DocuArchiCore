## Purpose

Preparar un despliegue administrativo sobre el estado real de cada destino, conservando auditoría, equivalencias y revisión de impacto, con asignación de usuario opcional.

## ADDED Requirements

### Requirement: RQ-06 Resolver referencias e identidades del destino
La preparación SHALL leer una conexión previamente aprobada y resolver referencias por código lógico e identidades contra el destino. MUST exigir responsable existente y motivo, sin heredar IDs de otra base ni confundir la cuenta MySQL con el responsable de Gestión. Login ambiguo MUST generar conflicto sin elegir el primer registro. Los valores MUST cumplir esquema, longitudes y charset del destino.

#### Scenario: Mismos códigos con IDs distintos
- **WHEN** la plantilla se prepara en dos destinos donde los mismos menús, perfiles y responsables tienen distintos IDs
- **THEN** cada plan y SQL usan exclusivamente las identidades y referencias resueltas en su propio destino

#### Scenario: Responsable ausente o login ambiguo
- **WHEN** no existe responsable válido o la búsqueda exacta devuelve múltiples identidades
- **THEN** la preparación se bloquea con explicación y no genera SQL aplicable

#### Scenario: Texto incompatible con el destino
- **WHEN** un texto de plantilla no cabe en la columna o no puede representarse en su charset
- **THEN** se rechaza la preparación sin truncarlo ni cambiar silenciosamente el esquema

### Requirement: RQ-07 Asignación opcional y auditoría obligatoria
La preparación SHALL usar asignación nula de forma predeterminada y admitir destinatario solo mediante selección explícita en una base local de prueba habilitada en la configuración del servidor. Sin asignación MUST omitir cambios a adm_usuario_perfil, conservar el responsable en las auditorías disponibles y mostrar `no-solicitada` al verificar. Con asignación MUST conservar las reglas vigentes de revocación, motivo y confirmación de reactivación. El servidor MUST rechazar toda intención de asignación fuera de ese ámbito, incluso por rutas locales anteriores o solicitudes directas, y revalidar la habilitación antes de exportar. Localhost por sí solo MUST no considerarse prueba. La gestión productiva de asignaciones corresponde a una API futura independiente y MUST no implementarse como consecuencia implícita de instalar menús.

#### Scenario: Preparar solo configuración
- **WHEN** el operador elige responsable y motivo, dejando asignación desactivada
- **THEN** obtiene un plan de configuración sin destinatario ni DML de adm_usuario_perfil, con auditoría de las nuevas relaciones y sin promesa de acceso de un usuario

#### Scenario: Elegir destinatario en destino
- **WHEN** se activa asignación en una base local de prueba habilitada y se selecciona un usuario existente de ella
- **THEN** el plan incluye únicamente esa relación usuario-perfil y su auditoría con el responsable seleccionado

#### Scenario: Asignación revocada
- **WHEN** la relación del destinatario existe revocada en una base local de prueba habilitada
- **THEN** permanece revocada salvo intención y confirmación explícitas de reactivarla

#### Scenario: Intentar asignación fuera de pruebas
- **WHEN** se envía una asignación por HTTP a un destino no habilitado explícitamente como prueba local, aunque use localhost
- **THEN** el servidor rechaza la intención y no genera DML de adm_usuario_perfil; la creación de menús sin asignación permanece disponible

### Requirement: RQ-08 Equivalencia y dependencias
La preparación SHALL distinguir definiciones `definir` de dependencias `requerir`. MUST crear definiciones ausentes o reutilizar equivalentes activas y exigir dependencias activas únicas. MUST bloquear diferencias semánticas, duplicados o relaciones inactivas sin sobrescribir, reactivar o eliminar registros automáticamente. El padre administrativo y sus permisos base MUST validarse en el destino.

#### Scenario: Reutilizar configuración equivalente
- **WHEN** el destino ya contiene la definición activa con distintos IDs y auditoría histórica
- **THEN** el plan conserva esos registros y propone solo las relaciones o definiciones que falten

#### Scenario: Mismo código con otra ruta o permiso
- **WHEN** una definición existente tiene ruta, campos o relación incompatibles
- **THEN** se devuelve conflicto explicando la clase de discrepancia y no se reemplaza el registro

#### Scenario: Dependencia ausente
- **WHEN** falta un padre externo, nodo a reordenar o permiso requerido
- **THEN** se bloquea la preparación sin inventar registros de esa dependencia

### Requirement: RQ-09 Revisar permisos efectivos e impacto compartido
La preparación SHALL mostrar permisos declarados y efectivos del perfil, permisos que se agregan, total real de miembros activos y una muestra máxima de 200. Un perfil `definir` con permisos activos adicionales MUST generar conflicto. Un perfil `requerir` MUST conservarlos y exigir confirmación explícita cuando existan adicionales o miembros afectados. Esta revisión MUST mantenerse sin asignación de destinatario; no conceder permisos de APIs como efecto implícito del menú.

#### Scenario: Perfil compartido sin destinatario nuevo
- **WHEN** se añade un permiso a un perfil con 251 miembros y la asignación es nula
- **THEN** se advierte impacto sobre los 251, se muestra como máximo 200 y se exige confirmarlo

#### Scenario: Perfil definido más amplio en destino
- **WHEN** el perfil `definir` tiene permisos activos ajenos al conjunto declarado
- **THEN** se bloquea por falta de equivalencia sin eliminar esos permisos ni asignar ese perfil

#### Scenario: Perfil requerido con permisos adicionales
- **WHEN** el perfil `requerir` tiene permisos no declarados
- **THEN** se muestran y conservan con confirmación explícita antes de exportar

### Requirement: RQ-10 Reservas y revisión fiel
Los IDs de nodos nuevos SHALL reservarse por el procedimiento vigente en el destino, sin MAX+1 ni escrituras desde el asistente. Sin reservas válidas MUST quedar un borrador no exportable. Nodos equivalentes existentes MUST reutilizar sus IDs reales. Árbol, diff, informe y SQL MUST reflejar el mismo orden final, incluidos los cambios sobre nodos existentes.

#### Scenario: Falta una reserva
- **WHEN** falta un ID reservado para un nodo nuevo
- **THEN** se puede revisar el borrador pero no descargar SQL aplicable

#### Scenario: Reserva colisiona
- **WHEN** una reserva está ocupada por otro nodo o se repite entre nodos nuevos
- **THEN** el plan no se vuelve aplicable

#### Scenario: Reordenar el menú OCR
- **WHEN** la preparación cambia los órdenes de Histórico y Terceros
- **THEN** la vista previa ya muestra el orden propuesto que aparecerá en SQL e informe

### Requirement: RQ-11 Paquete ligado al destino y vigente
El paquete SHALL generarse desde un plan ligado a sesión, revisión, definición, actores, reservas, conexión y snapshot del destino, con vigencia de 15 minutos y revalidación antes de exportar. MUST conservar protecciones de base/versión/esquema/filas, ensayo con ROLLBACK, publicación atómica de cuatro archivos, replay y ejecución externa por DBA. El manifiesto MUST identificar el hash de plantilla y alcance sin incorporar información privada del origen.

#### Scenario: Cambia el destino tras revisar
- **WHEN** el snapshot ya no coincide al exportar
- **THEN** se devuelve HTTP 409 y se requiere regenerar el plan

#### Scenario: Ensayo y aplicación posterior
- **WHEN** el DBA ejecuta el ensayo completo
- **THEN** termina en ROLLBACK sin persistir cambios y la aplicación posterior requiere la copia de aplicación revisada según el procedimiento documentado

#### Scenario: Plan de otra sesión o vencido
- **WHEN** se intenta exportar un plan ajeno o fuera de vigencia
- **THEN** se rechaza con los estados y diagnóstico vigentes sin revelar su contenido

### Requirement: RQ-12 Verificación de configuración sin atribuir acceso
La verificación SHALL comparar filas y relaciones realmente aplicadas y devolver pendiente, coincidente o divergente para la configuración, distinguiendo la asignación `no-solicitada` de una asignación concedida o revocada. MUST evitar afirmar que un usuario ingresó a React o que quedó autorizado para las APIs OCR basándose solo en registros.

#### Scenario: Configuración aplicada sin usuario
- **WHEN** el DBA aplicó la configuración y el plan no solicitaba asignación
- **THEN** la verificación devuelve configuración coincidente y asignación no-solicitada

#### Scenario: Cambio manual incompatible
- **WHEN** las filas posteriores difieren del resultado esperado
- **THEN** la verificación informa divergencia sin certificar acceso

### Requirement: RQ-13 HTTP compatible y diagnóstico observable
POST /local/despliegues/planes SHALL crear el plan con HTTP 201 y protección local vigente. Las rutas previas, sus códigos/estados y el significado de message MUST conservar compatibilidad. El diagnóstico MUST separar mensaje funcional, código y contexto técnico seguro; preservar causa conocida/desconocida y fallos sin excepción, sanitizar antes de truncar y correlacionar respuesta/log por requestId. MUST seguir visible en Production, sin SQL, secretos, rutas ni datos personales. Fallos secundarios MUST no sustituir la causa principal.

#### Scenario: Error real en Production
- **WHEN** falla una consulta o una validación durante la preparación
- **THEN** la respuesta HTTP serializada y su log correlacionado permiten identificar etapa y operación con causa segura disponible, sin exponer datos privados

#### Scenario: Recorridos locales anteriores
- **WHEN** se reutilizan casos de menú, consulta y asignación del asistente anterior
- **THEN** se conserva la semántica de navegación, consulta y diagnóstico, adaptando la asignación a la restricción de pruebas de RQ-07; no se exige conservar recorridos locales provisionales incompatibles con esa restricción

### Requirement: RQ-14 Árbol administrativo prioritario
El asistente SHALL preparar y verificar Administrador con las opciones Contexto Histórico, Terceros con Índice de homonimia y Procesamiento documental con OCR de almacenamiento. MUST reutilizar los nodos existentes por código lógico, crear los dos nodos nuevos cuando falten y declarar sus permisos de navegación y relaciones necesarias para RBAC sin asignar personas. Si faltan las bases administrativas requeridas MUST informar el prerrequisito, sin inventar padres ni duplicarlos. Instalar navegación MUST no conceder implícitamente permisos de las APIs OCR.

#### Scenario: Ampliar el árbol existente sin usuario
- **WHEN** existen Administrador, Contexto Histórico, Terceros e Índice de homonimia y faltan los dos nodos de procesamiento
- **THEN** el plan crea Procesamiento documental bajo Administrador y OCR de almacenamiento bajo Procesamiento documental, conserva los demás nodos y no exige destinatario

#### Scenario: Repetir la preparación
- **WHEN** los seis nodos y sus relaciones equivalentes ya existen
- **THEN** se reutilizan sin duplicación ni nueva asignación de usuarios
