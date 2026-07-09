# Funciones

## Controller legacy

Ruta esperada:

```txt
DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaDocumentosAdjuntosRespuestaRadicadoController.cs
```

Funcion:

```csharp
Get([FromQuery] long idRespuestaRadicado)
```

Responsabilidades:

- Validar claim `defaulalias`.
- Validar `idRespuestaRadicado > 0`.
- Delegar al servicio.
- Retornar `Ok(AppResponses<List<DocumentoAdjuntoRespuestaRadicadoDto>>)` sin transformar el DTO.

## Service

Ruta esperada:

```txt
MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaDocumentosAdjuntosRespuestaRadicado.cs
```

Funcion:

```csharp
SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(long idRespuestaRadicado, string defaultDbAlias)
```

Responsabilidades:

- Validar alias.
- Invocar repository.
- Deduplicar sin perder `NombreArchivo`.
- Mantener `AppResponses`.

## Repository

Ruta esperada:

```txt
MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaDocumentosAdjuntosRespuestaRadicadoRepository.cs
```

Funcion:

```csharp
SolicitaDocumentosAdjuntosRespuestaRadicadoAsync(long idRespuestaRadicado, string defaultDbAlias)
```

Responsabilidades:

- Consultar `ra_anexos_respuesta`.
- Filtrar por `ra_respuesta_radicado_ID_RESPUESTA_RADICADO`.
- Proyectar `nombre_archivo` hacia `NombreArchivo`.
- Parametrizar valores por `QueryOptions`/Dapper.

## DTO

Ruta esperada:

```txt
MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/Core/DocumentoAdjuntoRespuestaRadicadoDto.cs
```

Propiedad obligatoria:

```csharp
public string NombreArchivo { get; set; } = string.Empty;
```

