# Reglas De Validacion

Actualización SCRUM-425: consultar la [fuente normativa de diagnóstico API](../../REGLA-DIAGNOSTICO-ERRORES-API.md) y la [evidencia](../../../Opsxj/Core/SCRUM-425-regla-tranversal-error-controlado/05-Pruebas.md). Las reglas históricas siguientes se conservan salvo consolidación de sanitización cuando aplica ERR-04. PASS textual no certifica runtime.

## Estructura Enterprise

Valida secciones obligatorias:

```text
ROL ESPERADO
OBJETIVO
RESTRICCIONES CRITICAS
CRITERIOS DE ACEPTACION
```

Faltantes bloquean el prompt.

## Documentacion

Exige ruta tecnica:

```text
Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/
```

Para tooling OPSXJ permite ruta bajo:

```text
Docs/Architecture/Core/Opsxj/
```

## API / Controller

Cuando detecta API/controller exige:

```text
DocuArchi.Api/Controllers/<Dominio>/<Componente>/
[ApiController]
[Authorize]
AppResponses<T>
Swagger/OpenAPI
```

## Repositories

Cuando detecta repositorios exige:

```text
DapperCrudEngine
QueryOptions
```

## DI

Cuando detecta DI exige:

```text
DocuArchi.Api/Infrastructure/DependencyInjection/<Modulo>ServiceCollectionExtensions.cs
builder.Services.Add<Modulo>(builder.Configuration)
```

## E2E

Para implementacion grande o end-to-end exige:

```text
Tools/e2e-agent/
```

o justificacion formal.
