# SCRUM-208 Pruebas

## Unit tests agregados
- `FirmaElectronicaDocumentoControllerTests`
- `FirmaElectronicaDocumentoServiceTests`
- `FirmaElectronicaDocumentoRepositoryTests`

## Cobertura funcional
- Claim faltante (`defaulalias`).
- Validaciones `idArchivo`/`nombreGabinete`.
- Caso firmado y no firmado.
- QueryOptions parametrizado (`filters/order/limit`).
- Error controlado cuando falla repository.

## Ejecutable
`dotnet test tests/TramiteDiasVencimiento.Tests --filter "FullyQualifiedName~FirmaElectronicaDocumento"`

## Escenarios integrados con ReemplazoPdf (SCRUM-211)
- Documento firmado:
  - esperado: reemplazo bloqueado.
  - esperado: no se consulta ruta fisica final para overwrite.
  - esperado: no se inserta auditoria de reemplazo.
- Documento no firmado:
  - esperado: flujo de reemplazo continua y finaliza con exito.
- Error en consulta de firma:
  - esperado: respuesta controlada de validacion/error sin stacktrace al cliente.
