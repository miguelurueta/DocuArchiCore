# Pruebas

Comandos ejecutados:

```powershell
dotnet build DocuArchiCore.sln --no-restore
```

Resultado: PASS. 0 errores, warnings existentes.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "OfficeExtractionServicesTests|OcrDependencyInjectionTests" --no-restore
```

Resultado: PASS. 15 pruebas superadas, 0 fallidas.

Cobertura:
- `output_document_mode = none` no genera PDF/PDF-A.
- PDF/A sin validador retorna `OFFICE_PDFA_UNAVAILABLE`.
- Converter no configurado retorna `converter_unavailable`.
- Retencion conserva logs de fallo.
- DI registra servicios Office nuevos.

E2E no ejecutado:
- Requiere LibreOffice instalado/configurado y base de datos con `ra_office_*`.
- El flujo queda cubierto por pruebas focales controladas hasta habilitar ambiente E2E.
