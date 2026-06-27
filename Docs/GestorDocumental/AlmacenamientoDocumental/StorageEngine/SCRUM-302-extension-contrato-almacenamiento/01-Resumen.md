# SCRUM-302 - Extension contrato almacenamiento

## Resumen

SCRUM-302 extiende la respuesta de `POST /api/gestor-documental/almacenamiento` a un contrato versionado `1.1` organizado por bloques. El request no cambia y el flujo funcional de almacenamiento tampoco cambia.

## Alcance

- Reestructura `data` en bloques `Documento`, `AnexoRespuesta`, `Indice` y `Workflow`.
- Agrega `meta.ResponseVersion = "1.1"` en respuestas exitosas de almacenamiento.
- Propaga datos ya existentes en el flujo: resultado documental, reporte de anexo respuesta, resolucion de indice y evidencia de log workflow.

## Fuera De Alcance

- No se cambia el request.
- No se agregan consultas, inserts ni repositorios.
- No se cambia el provider RADICACION.
- No se modifica DI ni controller.
- No se cambia la logica transaccional de almacenamiento.

## Repos Impactados

| Repo | Cambio |
|---|---|
| MiApp.DTOs | DTO de respuesta y meta versionado |
| MiApp.Models | Resultado interno y reporte de anexo respuesta |
| MiApp.Services | Mapeo de salida y propagacion de evidencia existente |
| DocuArchiCore | Pruebas y documentacion tecnica |

## Validacion

- `dotnet test ... --filter AlmacenarDocumentoUseCaseTests`: correcto, 15 pruebas superadas.
- `dotnet test ... --no-build`: compila y ejecuta, pero falla por 4 pruebas existentes no relacionadas.
