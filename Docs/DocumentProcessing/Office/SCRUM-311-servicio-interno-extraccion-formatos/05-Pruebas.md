# Pruebas

## Comando ejecutado

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "OfficeExtractionServicesTests|OcrDependencyInjectionTests|OfficeConfigurationResolverTests" --no-restore
```

Resultado: 15 pruebas superadas, 0 fallos.

## Cobertura focal

- `.docx` extrae texto con `OpenXmlDirect`.
- `.xlsx` extrae texto con `ClosedXmlDirect` y reporta `SheetCount`.
- `.txt`, `.csv`, `.tsv` extraen texto con proveedor directo.
- `.doc` sin conversor retorna `converter_unavailable`.
- Texto vacio queda `OFFICE_TEXT_QUALITY_LOW`.
- Flujo exitoso guarda `plain_text.txt`, registra `ra_office_artifact` y crea chunks en `ra_office_text_chunk`.
- DI registra los servicios Office nuevos.

## E2E

No se ejecuto E2E real con base de datos. Para SCRUM-311 se cubrio el flujo con repositorios en memoria y archivos fisicos controlados. El E2E con `ra_office_*` real queda para la integracion Document Processing/Office.
