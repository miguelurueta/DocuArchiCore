## Why

La ampliación de un módulo existente exige escribir su ValueNode. Una persona que prepara menús necesita consultar los grupos del destino y elegir su ubicación con nombres y jerarquía.

## What Changes

- Selector de conexión y consulta explícita del menú desde la definición, usando consultas de lectura existentes.
- Elegir contenedor por nombre/ubicación, completar código padre y mostrar sus opciones actuales. Incluir contenedores aún propuestos.
- Invalidar catálogo al cambiar destino/fallar lectura; preservar códigos portables y revalidación backend.
- Actualizar ayudas/manual y comprobar flujo real, paginación, fallos y selección entre destinos.

## Capabilities

### New Capabilities
- `asistente-local-selector-padre-destino`: selección guiada de ubicación del menú con catálogo del destino.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

- Repositorio: DocuArchiCore, frontend nativo de Tools/administracion-local y documentación propia SCRUM pendiente.
- Consumir /local/conexiones y /local/consultas existentes; sin modificar contratos, errores ni autorización de API, SQL/DDL, C#, CI o repos hermanos.
- Antecedente: asistente-local-ayuda-visible-perfiles. No code changes in executor repositories.
