# Contratos y consumidores protegidos

Evidencia levantada contra los SHA registrados en `baseline.md`, antes de modificar código productivo.

## DTO compartido

- `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteDtos.cs` define `ExpedienteDetalleDto`.
- `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/ExpedienteCreateDtos.cs` usa actualmente ese tipo en `ExpedienteEditModelDto.Expediente`.
- `MiApp.Repository/Repositorio/GestorDocumental/Expedientes/ExpedienteRepository.cs` construye el mismo tipo para el detalle general.
- `MiApp.Services/Service/GestorDocumental/Expedientes/ExpedienteService.cs` y `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/DetalleExpedientesController.cs` lo publican mediante `GET /api/gestion-expedientes/{idExpediente}`.
- `MiApp.Services/Service/GestorDocumental/Expedientes/EditarExpedienteUseCase.cs` también lo construye para `GET /api/gestion-expedientes/{idExpediente}/edit-model`.

Conclusión: `identificacionResponsable` no se debe agregar a `ExpedienteDetalleDto`. La corrección requiere una proyección específica de edición que conserve los nombres JSON existentes y agregue solo `identificacionResponsable` nullable en `edit-model`.

## Lookup compartido

- `IExpedienteWriteRepository.ResolveLookupAsync` es invocado por `CrearExpedienteUseCase` y `EditarExpedienteUseCase`.
- El contrato actual retorna `null` cuando falla cualquiera de las referencias, incluido el responsable.
- La creación traduce ese resultado según su precedencia y códigos vigentes.

Conclusión: no se modificará la semántica pública de `ResolveLookupAsync` para introducir el error de edición. `EXPEDIENTE_EDIT_RESPONSIBLE_INVALID` debe resolverse mediante validación o resultado tipado exclusivo del recorrido de edición, conservando intacto `POST /api/gestion-expedientes`.

## Contratos HTTP/JSON congelados

- `POST /api/gestion-expedientes`: ruta, request, códigos, wrapper y precedencia de errores actuales no cambian.
- `GET /api/gestion-expedientes/create-model`: contrato y ciclos no cambian.
- `GET /api/gestion-expedientes/{idExpediente}`: continúa usando `AppResponses<ExpedienteDetalleDto>` y no gana `identificacionResponsable`.
- `GET /api/gestion-expedientes/{idExpediente}/edit-model`: conserva la forma actual de `expediente` y añade `identificacionResponsable` nullable únicamente en esa proyección.
- `PUT /api/gestion-expedientes/{idExpediente}`: conserva ruta, cuerpo y `AppResponses<EditarExpedienteResponseDto>`; `rowVersion` sigue siendo obligatorio y opaco.
- Los ciclos conservan identidad `(idInstrumento, idCiclo)` y valores contextuales positivos de `idInstrumento`, `idTipoInstrumento` y `tipoInstrumento`.

## Baseline OpenAPI observado

- `GET edit-model` declara 200, 400, 403, 404, 409 y 500; falta declarar 422.
- `PUT` declara 200, 400, 401, 403, 404, 409, 422 y 500.
- La validación final debe comprobar el documento OpenAPI generado, no solo los atributos del controller.
