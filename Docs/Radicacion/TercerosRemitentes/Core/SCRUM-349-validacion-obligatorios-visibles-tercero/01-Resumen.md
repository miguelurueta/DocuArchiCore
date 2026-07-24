# Resumen

## Objetivo

SCRUM-349 corrige la validacion de campos obligatorios en creacion y actualizacion de terceros/remitentes para que un campo dinamico solo sea obligatorio efectivo cuando:

- `Visible_Campo == 1`
- `Obligatorio_Campo == 1`
- no corresponde a la llave primaria

## Problema

El servicio moderno validaba `Obligatorio_Campo == 1` sin filtrar por `Visible_Campo == 1`. Como resultado, un campo configurado como obligatorio pero no visible podia bloquear `POST /api/PlantillaRadicado/terceros` o `PUT /api/PlantillaRadicado/terceros/{idRegistro}` aunque el usuario no pudiera diligenciarlo desde el formulario.

## Alcance

- Cambio productivo en `MiApp.Services/Service/Radicacion/PlantillaValidacion/TercerosPlantillaValidacionService.cs`.
- Pruebas focales en `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionServiceTests.cs`.
- Sin cambio de controller, DTOs, repository, models, DI ni contrato publico.

## Endpoint

- `POST /api/PlantillaRadicado/terceros`
- `PUT /api/PlantillaRadicado/terceros/{idRegistro}`

## Evidencia Legacy

Rutas revisadas:

- `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb`
- `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb`
- `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Publico\ClassPqrs.vb`

Se conserva la regla funcional, no la implementacion legacy. No se migran `FindControl`, `UpdatePanel`, `Hidden`, `DropDownList`, `drowlist`, WebForms, ASMX ni construccion de HTML en backend.
