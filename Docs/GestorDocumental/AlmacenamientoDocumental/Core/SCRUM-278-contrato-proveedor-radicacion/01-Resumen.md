# SCRUM-278 - Contrato Proveedor RADICACION

## Objetivo

Consolidar el contrato que permite a RADICACION enviar seed de indexacion hacia Cabinet Index Providers sin romper el flujo actual de almacenamiento documental.

## Alcance

- Validar transporte de `CabinetIndexSeed`.
- Validar transporte de `Trd`.
- Confirmar ownership de campos RADICACION.
- Confirmar mapping hacia modelos internos.
- Confirmar transporte en `StorageContext`.
- Confirmar pruebas focales existentes.

## Fuera De Alcance

- Crear controller o endpoint.
- Modificar Swagger.
- Crear provider RADICACION.
- Resolver TRD desde expediente o documento origen.
- Crear repositories, SQL o persistencia.
- Registrar DI nuevo.
- Modificar transacciones, upload temporal o almacenamiento fisico.

## Repos Impactados

| Repo | Impacto |
| --- | --- |
| `DocuArchiCore` | OpenSpec, documentacion y pruebas coordinadas. |
| `MiApp.DTOs` | Contrato existente revisado, sin cambio requerido. |
| `MiApp.Models` | Modelos internos existentes revisados, sin cambio requerido. |
| `MiApp.Services` | Mapping y validacion existentes revisados, sin cambio requerido. |
| `DocuArchi.Api` | Sin cambio. |
| `MiApp.Repository` | Sin cambio. |

## Resultado Esperado

El request puede transportar:

```text
CamposIndexacion
Trd
CabinetIndexSeed
```

y el flujo interno puede construir:

```text
AlmacenarDocumentoCommand
StorageContext
CabinetIndexProviderExecutionContext
StorageEffectiveCamposIndexacion
```

sin ejecutar aun el provider real de RADICACION.
