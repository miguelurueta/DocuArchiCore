## Why

El SQL manual OCR conserva reservas de IDs, perfil fijo de cuatro permisos, dependencias de Histórico/Homonimia y reordenación automática. El asistente vigente utiliza AUTO_INCREMENT, perfiles explícitos y alcance limitado al menú solicitado.

## What Changes

- **BREAKING**: 02 pasa a ser el paso de creación; requiere prevalidación 00 en la misma conexión.
- Crear solamente dos nodos OCR, un permiso y dos vínculos, conservando equivalentes y bloqueando conflictos/revocaciones.
- Separar consultas de verificación; adaptar asignación opcional 03 a un perfil existente seleccionado, sin crear perfiles.
- Actualizar procedimiento y manual; conservar evidencias históricas y generar evidencia propia mediante MySQL Docker aislado.

## Capabilities

### New Capabilities

- `admin-sql-ocr-acotado`: instalación manual OCR alineada al catálogo portable, con prevalidación y perfil independiente.

### Modified Capabilities

Ninguna especificación archivada cambia.

## Impact

- Repositorio afectado: DocuArchiCore, SQL/documentación de Administración y prueba SQL existente.
- Sin cambios de APIs, C#, asistente UI, generador PowerShell ni repositorios hermanos.
- El SQL se prueba únicamente en contenedor sintético desechable, sin aplicar sobre bases de aplicación.
