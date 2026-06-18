# SCRUM-285 Pruebas

## Comandos Ejecutados

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter PdfPageReplacementServiceTests
```

Resultado:

```text
13 passed, 0 failed, 0 skipped
```

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter PdfPageReplacementServiceTests --no-restore
```

Resultado:

```text
13 passed, 0 failed, 0 skipped
```

## Cobertura Agregada

- Preserva `MediaBox` de la pagina original.
- Preserva `CropBox` de la pagina original.
- Preserva `GetRotation()` de la pagina original.
- Preserva `GetPageSizeWithRotation()`.
- Cubre rotacion `90`.
- Cubre rotacion `270`.
- Cubre reemplazo multipagina con orientaciones distintas.
- Confirma que la cantidad de paginas no cambia.
- Mantiene pruebas existentes de PDF temporal multipagina, corrupto, pagina fuera de rango, duplicados, password y paginas no modificadas.

## Pruebas No Ejecutadas

No se ejecuto E2E real con CORRESPO:8871 en esta sesion. Motivo: requiere fixture/documento real y entorno API con datos funcionales. La cobertura unitaria valida el comportamiento determinista de iText sobre metadata y geometria PDF.

## Warnings

El comando muestra warnings preexistentes de nulabilidad y `NU1900` por bloqueo de acceso a `api.nuget.org` para datos de vulnerabilidad. No bloquean la ejecucion focal.
