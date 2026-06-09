# PROMPT ARQUITECTONICO - Ticket BE

# SCRUMCORE-[ID] - API de procesamiento documental PDF/A y metadata

# (ENTERPRISE FINAL - API reutilizable + adaptadores desacoplados + validacion)

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## ROL ESPERADO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Actua como Arquitecto de Software Senior Backend .NET, especialista en:

- ASP.NET Core API
- procesamiento documental
- PDF/A
- metadata XMP/PDF
- Clean Architecture
- adaptadores desacoplados
- AppResponses<T>
- seguridad por claims
- pruebas unitarias, integracion y E2E

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTEXTO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Se requiere que la conversion PDF/A y la escritura de metadata embebida sean capacidades reutilizables, no exclusivas del almacenamiento documental.

Por tanto, debe existir una API independiente de procesamiento documental y servicios internos reutilizables por:

- API directa.
- Worker asincrono.
- Futuras integraciones.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## OBJETIVO

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear la base de API y servicios para:

- convertir PDF a PDF/A
- escribir metadata embebida
- convertir y escribir metadata en una sola operacion
- validar PDF/A

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## UBICACION DE CAMBIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

API:

- `DocuArchi.Api\Controllers\GestorDocumental\DocumentProcessing\DocumentProcessingController.cs`

Services:

- `MiApp.Services\Service\GestorDocumental\DocumentProcessing\`

Models/DTOs:

- `MiApp.DTOs\DTOs\GestorDocumental\DocumentProcessing\`
- `MiApp.Models\Models\GestorDocumental\DocumentProcessing\`

Tests:

- `tests\TramiteDiasVencimiento.Tests\`

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CONTRATOS OBLIGATORIOS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear:

```csharp
public interface IDocumentProcessingService
```

Crear:

```csharp
public interface IPdfAConverter
public interface IPdfMetadataEmbedder
public interface IPdfAValidator
```

Endpoints propuestos:

```text
POST /api/document-processing/pdfa/convert
POST /api/document-processing/metadata/embed
POST /api/document-processing/pdfa/convert-and-embed
POST /api/document-processing/pdfa/validate
```

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## REGLAS CRITICAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

PROHIBIDO:

- Acoplar la API a una libreria PDF concreta.
- Exponer rutas fisicas internas.
- Procesar archivos sin validar tamano, extension y contenido.
- Mezclar esta API con `AlmacenamientoDocumentalController`.

OBLIGATORIO:

- Usar `AppResponses<T>`.
- Responder errores con `AppError`.
- Validar claims/autorizacion segun patron actual.
- Registrar observabilidad por operacion.
- Mantener adaptadores desacoplados.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## PRUEBAS OBLIGATORIAS

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Casos:

1. Convertir PDF/A OK.
2. PDF invalido retorna error controlado.
3. Metadata valida se embebe correctamente.
4. Metadata invalida falla sin corromper archivo.
5. Validacion PDF/A OK.
6. Validacion PDF/A falla con codigo tecnico.
7. Controller usa AppResponses.
8. Servicio no depende de controller.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## DOCUMENTACION OBLIGATORIA

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Crear/actualizar:

- Contratos API.
- Ejemplos request/response.
- Errores.
- Seguridad.
- Limitaciones.
- Pruebas.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## CRITERIOS DE ACEPTACION

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

✔ API independiente creada.
✔ Servicios reutilizables creados.
✔ Adaptadores desacoplados.
✔ No se modifica almacenamiento actual.
✔ Pruebas cubren exito y falla.
✔ Documentacion completa.

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

## INSTRUCCION FINAL

━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━━

Implementar una API reutilizable de procesamiento documental para PDF/A y metadata embebida, manteniendo Clean Architecture y separacion total frente al controller de almacenamiento.

