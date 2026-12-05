## Why

Prioridad confirmada: construir y extender el árbol administrativo y sus opciones. La asignación de usuarios en producción corresponde a una API independiente futura; el asistente solo admite asignación opcional en una base local de prueba configurada. Esta separación prevalece sobre la asignación opcional general del diseño inicial.

El asistente actual genera paquetes SQL ligados a una base, su snapshot y los IDs del responsable y destinatario. Transportarlos a otra instalación cambiando esos IDs o el nombre de la base no garantiza equivalencia ni conserva correctamente la auditoría. Se necesita reutilizar la configuración administrativa y resolver las identidades y condiciones reales en cada destino.

## What Changes

- Exportar/importar una plantilla JSON declarativa y versionada de menús, permisos, perfiles opcionales y relaciones mediante códigos lógicos, sin usuarios, IDs de origen, credenciales ni snapshot.
- Separar autoría de configuración, preparación contra un destino y asignación opcional de usuario solo para pruebas locales. La autoría no requiere responsable; la preparación de SQL sí requiere un responsable existente en el destino y un motivo. El destinatario no forma parte del catálogo.
- Validar dependencias, equivalencias, permisos adicionales del perfil, auditoría, reservas de ID, charset e impacto sobre usuarios que ya tienen el perfil.
- Generar un paquete SQL nuevo, ligado al destino y con las protecciones actuales, sin ejecutar cambios desde el asistente.
- Incorporar dos rutas HTTP locales y extender las proyecciones, informes y verificaciones para admitir una preparación sin asignación. Reutilizar casos de comportamiento y restringir la asignación histórica a conexiones de prueba.
- Documentar y probar el recorrido entre dos bases con IDs distintos; la asignación es opcional, pero ampliar un perfil compartido sigue requiriendo revisión de impacto.
- Verificar el árbol Administrador → Contexto Histórico; Terceros → Índice de homonimia; Procesamiento documental → OCR de almacenamiento. Los dos últimos nodos de procesamiento son la ampliación nueva; los existentes se validan y reutilizan sin duplicarlos.

## Capabilities

### New Capabilities

- `plantillas-portables-rbac`: definición, validación, normalización y transporte de configuración administrativa independiente de usuarios y bases.
- `preparacion-rbac-destino`: resolución contra el destino, auditoría, asignación opcional, generación protegida y verificación de configuración.

### Modified Capabilities

Ninguna especificación publicada se modifica. Se extiende el componente definido en `openspec/changes/asistente-local-administracion-html-powershell/`; sus 48 tareas completadas y evidencias se conservan.

## Impact

- Repositorio afectado: **DocuArchiCore**, exclusivamente `Tools/administracion-local`, este cambio OpenSpec y su documentación propia.
- Dos rutas locales nuevas; se reutilizan los contratos de sesión, consultas, paquetes, diagnósticos y verificación. No hay cambios en DocuArchi.Api ni repositorios ejecutores hermanos.
- PowerShell 5.1 y HTML/JavaScript sin framework. No incorporar React, dependencias de ejecución Node, migraciones de esquema ni compilación con la API principal.
- Documentación propia: `Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-plantillas-portables-rbac/`, hasta disponer de un SCRUM real. No se inventa una incidencia Jira.
- Esta entrega implementa y verifica localmente la extensión con evidencia propia; conserva la evidencia histórica como antecedente y no reutiliza sus hashes para certificar código cambiado.
- Fuera del alcance de este cambio: implementar la API productiva de asignación/revocación de perfiles. Se registra como necesidad separada, sin inventar rutas, contratos ni SCRUM.

Alcance de implementación confirmado: catálogo genérico por colecciones, OCR por datos y reservas DBA por destino. Snapshot completo y validación conservadora permanecen como límites explícitos; historial de despliegues y migraciones de versiones no son requisitos de esta entrega. La API BE-04 se ejecutará después mediante otro ticket.
