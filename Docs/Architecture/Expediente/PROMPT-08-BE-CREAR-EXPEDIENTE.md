# PROMPT-08-BE-CREAR-EXPEDIENTE

Ruta absoluta de este prompt:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Expediente\PROMPT-08-BE-CREAR-EXPEDIENTE.md
```

## Objetivo

Implementar el caso de uso backend para crear expediente completo en Gestion Expediente, preservando las reglas archivisticas del legacy y evitando una version simplificada que genere deuda tecnica.

Esta capacidad debe quedar reutilizable para cualquier modulo que necesite crear expediente en el futuro. Radicacion no debe contener esta logica.

## Rol Esperado

Actua como arquitecto backend senior .NET del ecosistema DocuArchiCore, especialista en transacciones, consistencia de dominio, reglas archivisticas TRD/TVD, DapperCrudEngine, QueryOptions, seguridad y pruebas enterprise.

## Evidencia Legacy A Preservar

Ruta raiz obligatoria del repo legacy viejo:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Lectura obligatoria:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\FormGaAgregarExpediente.aspx.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaExpediente.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\ClassGaGestionInstrumento.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Gestion\Class_series_documentales.vb
```

Funciones legacy obligatorias:

```text
FormGaAgregarExpediente.ButtonAceptar_Click
ClassGaExpediente.Registrar_Expediente_Conservacion
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_retencion
ClassGaExpediente.Retorna_tiempos_de_retencion_tablas_de_valoracion
```

Reglas legacy que deben quedar cubiertas o documentadas como brecha:

```text
permiso GA_REGISTRA_EXPEDIENTES o equivalente moderno
tipo expediente
tipo unidad documental
folios
unidad conservacion
instrumento archivistico
serie/subserie
ciclo
fondo
organigrama/area
responsable/propietario
fechas extremas
retencion TRD/TVD
consecutivo/codigo unico
indice XML inicial
logs
transaccion
```

## Endpoint Propuesto

```http
POST /api/gestion-expedientes
```

Wrapper obligatorio:

```text
AppResponses<CrearExpedienteResponseDto>
```

## Request Sugerido

```json
{
  "nombreExpediente": "Contrato Juan Perez",
  "aliasExpediente": "Contrato Juan Perez",
  "idTipoExpediente": 1,
  "idTipoUnidadDocumental": 2,
  "idInstrumento": 10,
  "idCiclo": 1,
  "idFondo": 3,
  "idOrganigrama": 1,
  "idArea": 12,
  "idSerie": 20,
  "idSubSerie": 30,
  "fechaExtremaInicial": "2026-07-28",
  "fechaExtremaFinal": null,
  "numeroFolios": 10,
  "idResponsable": 55,
  "idUnidadConservacion": 4
}
```

## DTOs Sugeridos

```csharp
public sealed class CrearExpedienteRequestDto
{
    public string NombreExpediente { get; set; } = string.Empty;
    public string? AliasExpediente { get; set; }
    public int IdTipoExpediente { get; set; }
    public int IdTipoUnidadDocumental { get; set; }
    public int IdInstrumento { get; set; }
    public int IdCiclo { get; set; }
    public int? IdFondo { get; set; }
    public int IdOrganigrama { get; set; }
    public int IdArea { get; set; }
    public int IdSerie { get; set; }
    public int? IdSubSerie { get; set; }
    public DateTime FechaExtremaInicial { get; set; }
    public DateTime? FechaExtremaFinal { get; set; }
    public int? NumeroFolios { get; set; }
    public int? IdResponsable { get; set; }
    public int? IdUnidadConservacion { get; set; }
}

public sealed class CrearExpedienteResponseDto
{
    public int IdExpediente { get; set; }
    public string CodigoUnico { get; set; } = string.Empty;
    public string? AliasExpediente { get; set; }
}
```

## Servicios Esperados

```text
ICrearExpedienteUseCase
CrearExpedienteUseCase
IExpedienteCreateValidator
ExpedienteCreateValidator
IExpedientePermissionPolicy
ExpedientePermissionPolicy
IExpedienteRetencionService
ExpedienteRetencionService
IExpedienteCodigoGenerator
ExpedienteCodigoGenerator
IExpedienteConsecutivoService
ExpedienteConsecutivoService
IExpedienteIndiceXmlInitializer
ExpedienteIndiceXmlInitializer
IExpedienteLogService
ExpedienteLogService
IExpedienteWriteRepository
ExpedienteWriteRepository
```

## Rutas Canonicas Esperadas

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestionDocumental\Expedientes\GestionExpedientesController.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\ICrearExpedienteUseCase.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\CrearExpedienteUseCase.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Validation\IExpedienteCreateValidator.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Validation\ExpedienteCreateValidator.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Retencion\IExpedienteRetencionService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Retencion\ExpedienteRetencionService.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Identity\IExpedienteCodigoGenerator.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Identity\ExpedienteCodigoGenerator.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Xml\IExpedienteIndiceXmlInitializer.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestorDocumental\Expedientes\Xml\ExpedienteIndiceXmlInitializer.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\IExpedienteWriteRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestorDocumental\Expedientes\ExpedienteWriteRepository.cs
D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\DTOs\GestionDocumental\Expedientes\ExpedienteCreateDtos.cs
```

## Reglas Funcionales

- Validar permiso `gd.exp.registrar` o equivalente moderno.
- Validar tipo expediente y tipo unidad documental.
- Validar instrumento activo y permitido por scope.
- Validar serie/subserie compatible con instrumento y area.
- Validar ciclo compatible con tipo de instrumento.
- Validar fechas extremas.
- Validar folios segun regla legacy.
- Validar responsable si viene informado.
- Calcular retencion segun TRD/TVD.
- Generar consecutivo/codigo unico en backend.
- Inicializar indice XML si aplica en legacy.
- Registrar log funcional.
- Ejecutar toda escritura en transaccion.

## Repository

Separar lectura, escritura, consecutivo y logs. Usar parametros y transaccion.

Prohibiciones:

```text
SQL concatenado
SQL interpolado con entrada de usuario
controller llamando repository directo
codigo unico recibido desde frontend
scope global recibido desde frontend
```

## Pruebas Obligatorias

1. Sin permiso no crea.
2. Request invalido no crea.
3. Instrumento inactivo no crea.
4. Instrumento fuera de scope no crea.
5. Serie incompatible no crea.
6. Subserie incompatible no crea.
7. Ciclo incompatible no crea.
8. TRD calcula retencion gestion y central.
9. TVD calcula retencion segun legacy.
10. Codigo unico se genera en backend.
11. Escritura es transaccional.
12. Error al inicializar XML hace rollback.
13. Log se registra.
14. Respuesta usa nombres normalizados.
15. Error tecnico se sanitiza.

## RESTRICCIONES CRITICAS

- No crear expediente desde Radicacion.
- No aceptar `CodigoUnico` desde frontend.
- No aceptar scope global desde frontend.
- No omitir validaciones de serie/subserie/instrumento.
- No crear implementacion simplificada sin retencion, consecutivo, XML y logs.
- No consumir ASMX legacy.
- No usar Session legacy.

## Entregable Final

## ANEXO ENTERPRISE OBLIGATORIO

## CONTEXTO

Crear expediente consume seleccion, instrumentos, series, ciclos, retencion y catalogos ya definidos. Debe ubicar documentacion existente y actualizar documentacion existente; si no se encuentra, solicitar ruta al usuario.

## Contrato Del Controller

Ruta fisica canonica:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
DocuArchi.Api/Controllers/GestionDocumental/Expedientes/
```

Exigir `[ApiController]`, `[Authorize]`, `ActionResult<AppResponses<T>>`, Swagger/OpenAPI con request, response, codigos HTTP y `AppResponses<T>`. No SQL, no acceso directo a repositories, delegar a service/use case.

## Contrato De Errores

Usar ErrorCatalog, ErrorDescriptor, ErrorResponseFactory, Tests y Sanitizacion. Errores con `requestId`, `Code`, `UserMessage`, `metaStatus`. No exponer SQL, stack traces, rutas fisicas, tokens, passwords, connection strings, contenido documental ni SQL sensible.

## Repository

Repository debe usar `DapperCrudEngine`, `QueryOptions`, parametros y `DefaultAlias` desde backend/claim. Prohibido concatenar SQL.

## CRITERIOS DE ACEPTACION

- Crear expediente retorna `AppResponses<T>`.
- Controller usa `[ApiController]`, `[Authorize]` y Swagger/OpenAPI.
- Controller no contiene SQL ni repository directo.
- Repository usa `DapperCrudEngine` y `QueryOptions`.
- Errores incluyen `requestId`, `Code`, `UserMessage` y sanitizacion.
- Prueba unit y prueba focal pasan.
- Build pasa.
- Documentacion tecnica queda actualizada.

## DOCUMENTACION TECNICA

Ruta obligatoria:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
Docs/GestionDocumental/Expedientes/Core/SCRUM-000-crear-expediente/
```

Debe contener `01-Resumen.md`, `02-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Pruebas.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `Diagramas/01-Casos-De-Uso.md`, `Diagramas/02-Secuencia.md`, `Diagramas/03-Estados.md`, `Diagramas/04-Clases.md`. Documentar funciones, parametros, retorno y errores.

## Observabilidad

Registrar `requestId`, `usuarioId`, `fase/stage`, `durationMs`, `errorCode`, `metaStatus`. No registrar tokens, passwords, connection strings, contenido documental ni SQL sensible.

El cierre debe incluir endpoint, use case, validators, policies, repositories, transaccion, pruebas, build y documentacion de paridad legacy.
