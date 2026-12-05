## Why

La definición de perfil solo muestra crear/reutilizar aunque sea opcional. Se necesita una elección visible para preparar menús sin declarar perfiles y evitar interpretar los campos predeterminados como obligatorios.

## What Changes

- Opción No incluir perfil, predeterminada y visible, con campos de perfil ocultos/deshabilitados.
- Elegirla retira perfiles de la propuesta y asignación de prueba pendiente, sin revocar o modificar perfiles de DB.
- Importación conserva perfiles declarados y muestra su modo; crear/reutilizar siguen explícitos mediante Incluir perfil.
- Ayuda/manual, pruebas de paquete sin DML de perfiles y de transiciones/importación.

## Capabilities

### New Capabilities
- `asistente-local-perfil-opcional-explicito`: decisión explícita de incluir o no perfiles en la plantilla.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

- Repositorio afectado: DocuArchiCore, UI/ayudas nativas de Tools/administracion-local y carpeta documental propia SCRUM pendiente.
- Sin cambios a contrato API/SQL, DB/C#/CI ni repos hermanos. El modo ninguno es de UI y se representa mediante perfiles:[] ya admitido.
- Antecedentes: asistente-local-ayuda-visible-perfiles y asistente-local-selector-padre-destino. No code changes in executor repositories.
