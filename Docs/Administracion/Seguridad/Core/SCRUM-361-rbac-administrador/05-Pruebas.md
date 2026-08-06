# Pruebas

- `dotnet build DocuArchi.Api/DocuArchi.Api.csproj --no-restore`: exitoso, sin errores.
- Prueba focal `RbacPermissionServiceTests`: superada, 2/2 pruebas. Se restauro una sobrecarga compatible de `EvaluarAsync` para las pruebas historicas de terceros.

La prueba agregada cubre delegacion del servicio y registro de DI. La validacion de esquema se realizo mediante consultas de solo lectura contra MySQL de desarrollo.

No aplican pruebas de contrato ni E2E: el incremento no publica controller, endpoint HTTP ni contrato JSON; expone exclusivamente contratos internos consumibles por futuras APIs.
