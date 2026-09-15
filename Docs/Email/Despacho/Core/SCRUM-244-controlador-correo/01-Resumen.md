# SCRUM-244 - Controlador de correo

## Objetivo

Implementar la frontera HTTP para solicitar un despacho de correo. El Controller valida el request y el claim `defaulalias`, propaga cancelacion y delega en `IServiceDespachoCorreo`. No envia correos ni ejecuta persistencia.

## Endpoint

`POST /api/correo/enviar`.

Repositorios: `DocuArchi.Api` (Controller), `MiApp.Services` (contrato consumido) y DTOs existentes de `MiApp.DTOs`. EMAIL-05/EMAIL-03 son dependencias externas a este cambio.
