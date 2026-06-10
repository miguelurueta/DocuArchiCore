# PROMPT-03 - Provider RADICACION y prioridad TRD

## Rol

Actua como ingeniero senior .NET. Implementa `RadicacionCabinetIndexProvider` como primer provider real de indices de gabinete.

## Contexto

La arquitectura aprobada define `IStorageCabinetIndexProvider` y salida estandar `StorageCabinetIndexResolution`. RADICACION debe usar seed del frontend, completar datos desde expediente o documento origen, y producir campos efectivos para gabinete.

## Tarea

Implementa el provider RADICACION con esta secuencia:

1. Recibir contexto de almacenamiento y `RequestIndexSeed`.
2. Validar que existan los datos minimos para RADICACION:
   - gabinete destino;
   - radicado o identificador de radicacion;
   - seed TRD con `IdTipoDocumento` y `NombreTipoDocumento` cuando sean obligatorios para el gabinete.
3. Intentar resolver expediente relacionado.
4. Si existe expediente:
   - traer TRD heredable desde expediente;
   - llenar `IdArea`, `IdSerie`, `IdSubSerie`, `NombreArea`, `NombreSerie`, `NombreSubSerie`.
5. Si no existe expediente:
   - intentar resolver documento/radicado origen;
   - traer TRD heredable desde el indice del documento origen;
   - llenar solo los campos heredables permitidos.
6. Aplicar seed frontend para:
   - `IdTipoDocumento`;
   - `NombreTipoDocumento`;
   - campos faltantes que la politica permita.
7. Construir `StorageCabinetIndexResolution.Fields` con trazabilidad de fuente:
   - `EXPEDIENTE`
   - `DOCUMENTO_ORIGEN`
   - `REQUEST_SEED`
   - `RADICACION`
8. Retornar warnings cuando:
   - no haya expediente;
   - no haya documento origen;
   - un campo heredable quede sin fuente pero no sea obligatorio.

## Regla critica

```text
El provider RADICACION nunca debe sobrescribir IdTipoDocumento ni NombreTipoDocumento enviados por frontend.
```

Si el documento origen trae otro `ID_TIPODOCUMENTO` o `TIPODOCUMENTO`, debe ignorarse para el resultado final y opcionalmente registrarse como warning/debug metadata.

## Restricciones

- No abrir transacciones.
- No persistir.
- No decidir HTTP.
- No mutar `Command.CamposIndexacion`; producir salida estandar.
- No consultar API externa.

## Criterios de aceptacion

- Con expediente: TRD heredable viene de expediente y tipo documental del frontend.
- Sin expediente y con documento origen: TRD heredable viene del documento origen y tipo documental del frontend.
- Sin expediente ni documento origen: usa seed y falla solo si faltan obligatorios.
- La salida puede mapearse a `EffectiveCamposIndexacion`.

