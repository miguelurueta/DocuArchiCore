# Pruebas

- `dotnet build DocuArchi.Api/DocuArchi.Api.csproj --no-restore`: exitoso, sin errores.
- Prueba focal `RbacPermissionServiceTests`: superada, 2/2 pruebas. Se restauro una sobrecarga compatible de `EvaluarAsync` para las pruebas historicas de terceros.

La prueba agregada cubre delegacion del servicio y registro de DI. La validacion de esquema se realizo mediante consultas de solo lectura contra MySQL de desarrollo.

No aplican pruebas de contrato HTTP al incremento BE-01: no publica controller,
endpoint HTTP ni contrato JSON. SCRUM-362 agrega pruebas focales de la
disponibilidad de fuente, emision de claims, DI y autorizacion generica, y una
E2E de login JWT en su carpeta documental.
