# SCRUM-358 - Bloqueo eliminar tercero radicado

SCRUM: SCRUM-358
Modulo: Radicacion / TercerosRemitentes
Objetivo: bloquear la eliminacion de un tercero/remitente externo cuando ya fue usado en una radicacion.
Repos impactados: MiApp.Repository, DocuArchiCore.
Endpoint: `DELETE /api/PlantillaRadicado/terceros/{idRegistro}`.
Rutas de codigo modificadas:
- `MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/TercerosPlantillaValidacionRepository.cs`
- `tests/TramiteDiasVencimiento.Tests/TercerosPlantillaValidacionRepositoryTests.cs`

## Problema

El delete de tercero ya validaba referencias contra plantillas de radicacion, pero buscaba el `idRegistro` en `remit_dest_interno_id_remit_dest_int`. Esa columna corresponde al destinatario interno. En el flujo de radicacion entrante, el remitente externo se guarda en `Destinatario_Externo_id_Dest_Ext`.

## Cambio

`SolicitaPlantillasRadicacionConReferenciaAsync` ahora consulta cada plantilla dinamica relacionada al `idScript` por:

```text
Destinatario_Externo_id_Dest_Ext = idRegistro
```

Si encuentra registros, el service mantiene el bloqueo existente y no ejecuta `EliminarRegistroAsync`.

## Documentacion Vigente Actualizada

Se actualizo `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-335-eliminar-tercero/04-Funciones.md` para corregir la columna documentada de la restriccion.

## Riesgo Residual

`ra_relacion_pla_validacion_pla_radicacion` se conserva como restriccion adicional. La fuente legacy visible no mostro su `INSERT`, por lo que puede depender de procesos externos o triggers de base de datos.
