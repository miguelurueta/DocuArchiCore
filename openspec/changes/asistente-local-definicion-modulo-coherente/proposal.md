## Why

El selector «Un módulo nuevo» conservaba OCR hasta pulsar Cargar definición. Los campos personalizados sin incorporar también podían ignorarse al descargar o continuar, generando SQL ajeno a la intención visible.

## What Changes

- Cargar automáticamente el punto de partida seleccionado y distinguir importaciones.
- Avisar y bloquear descarga/avance mientras existan campos personalizados o de perfil pendientes de incorporar; permitir descartar expresamente el borrador de opción.
- Probar el recorrido personalizado hasta inspeccionar SQL generado y actualizar ayuda.

## Capabilities

### New Capabilities

- `asistente-local-definicion-coherente`: correspondencia entre selección, campos incorporados y definición exportada.

### Modified Capabilities

Ninguna especificación archivada cambia.

## Impact

- Repositorio: DocuArchiCore, Tools/administracion-local y documentación propia.
- Sin cambios de APIs, esquemas, generador SQL ni repositorios ejecutores; sin aplicar SQL.
