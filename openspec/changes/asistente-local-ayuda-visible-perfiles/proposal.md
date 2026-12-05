## Why

Una persona con poco conocimiento técnico necesita entender los campos mientras construye un menú y un perfil. La ayuda actual queda parcialmente oculta y el manual de conversación no es un archivo consultable.

## What Changes

- Manual HTML local, imprimible y consultable sin sesión ni conexión a datos.
- Ayuda visible por campo del recorrido de plantillas, con ejemplos, obligatoriedad y resultado de botones; asociación accesible al control.
- Misma fuente de contenido para manual y ayudas, ejemplos guiados de perfil OCR, módulo nuevo con contenedor/pantalla/perfil y ampliación de un contenedor existente con pantallas/subgrupos, y distinción responsable/destinatario.
- Enlace al manual desde el formulario. Sin alterar decisiones, solicitudes, permisos ni SQL.

## Capabilities

### New Capabilities
- `asistente-local-ayuda-visible-perfiles`: documentación consultable durante el diligenciamiento y manual autónomo.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

- Repositorio afectado: DocuArchiCore, Tools/administracion-local y documentación propia SCRUM pendiente.
- Recursos HTML/JS estáticos con lista explícita en servidor local existente; sin nuevas APIs de negocio ni cambios al contrato/manejo de errores.
- Sin C#, React, dependencias externas, bases de datos, CI ni publicación. No code changes in executor repositories.
- Antecedente: asistente-local-sql-prevalidacion-separada y asistente-local-plantillas-portables-rbac.
