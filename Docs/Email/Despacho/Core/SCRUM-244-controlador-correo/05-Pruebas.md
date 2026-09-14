# Pruebas

Comando focal:

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter FullyQualifiedName~ControladorCorreoTests --verbosity minimal
```

Resultado: 5 aprobadas, 0 fallidas, 0 omitidas. Cubre delegacion con alias y request id, claim ausente, request nulo, CRLF y sanitizacion de excepciones.

No existe E2E contra un entorno HTTP/broker en este cambio; la integracion real de EMAIL-05 queda fuera del Controller.
