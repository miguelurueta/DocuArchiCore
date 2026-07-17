# SCRUM-339 - Configuracion de campos fijos de radicacion

## Objetivo

Permitir que los campos fijos `Asunto` y `Anexos_Cor` definan su longitud funcional desde configuracion externa, sin recompilar codigo, y que la creacion del formulario y la validacion backend usen la misma politica.

## Alcance

- Fuente de configuracion: `appsettings.json`, seccion `Radicacion:CamposFijos`.
- Campos iniciales: `Asunto` / `ASUNTO` y `Anexos_Cor` / `ANEXOS_COR`.
- Defaults seguros si falta configuracion: `Asunto = 60`, `Anexos_Cor = 60`.
- Contrato HTTP sin cambios.
- Sin tablas, repositorios, controllers ni endpoints nuevos.

## Repos Impactados

- `MiApp.Services`: politica de campos fijos, formulario y validacion.
- `DocuArchi.Api`: configuracion y registro DI modular.
- `DocuArchiCore`: pruebas y documentacion tecnica.
