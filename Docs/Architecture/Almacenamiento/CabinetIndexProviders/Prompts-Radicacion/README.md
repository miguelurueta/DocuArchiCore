# Prompts Enterprise - RADICACION Cabinet Index Provider

Estado: Pendiente de implementacion

Fecha: 2026-06-10

Alcance: primer servicio RADICACION para construccion de indices de gabinete con prioridad TRD expediente -> documento origen -> seed frontend.

## Proposito

Esta carpeta contiene prompts de implementacion en formato enterprise para guiar a un agente backend .NET en la construccion acotada del provider RADICACION.

La regla funcional aprobada es:

```text
Frontend envia campos como seed.
Si hay expediente relacionado, se hereda TRD archivistica desde expediente.
IdTipoDocumento y NombreTipoDocumento siempre vienen del frontend.
Si no hay expediente, el provider puede buscar TRD archivistica desde documento/radicado origen.
El provider no debe pisar IdTipoDocumento ni NombreTipoDocumento.
La salida final se normaliza en StorageContext.EffectiveCamposIndexacion.
La construccion ocurre antes del begin transaction.
```

## Secuencia de tickets

| Prompt | Ticket sugerido | Proposito |
| --- | --- | --- |
| `PROMPT-01-contrato-radicacion-seed-trd.md` | `SCRUMCORE-[ID]` | Contrato seed/TRD, ownership de campos y transporte en contexto. |
| `PROMPT-02-repositorios-fuentes-radicacion.md` | `SCRUMCORE-[ID]` | Fuentes internas para expediente, documento origen, plantilla/gabinete y estructura. |
| `PROMPT-03-provider-radicacion-prioridad-trd.md` | `SCRUMCORE-[ID]` | Provider RADICACION con prioridad TRD oficial. |
| `PROMPT-04-merge-validacion-campos-gobernados.md` | `SCRUMCORE-[ID]` | Merge de seed/provider, campos gobernados y validacion final. |
| `PROMPT-05-integracion-servicio-radicacion.md` | `SCRUMCORE-[ID]` | Integracion acotada del servicio RADICACION antes de invocar almacenamiento. |
| `PROMPT-06-pruebas-radicacion-provider.md` | `SCRUMCORE-[ID]` | Pruebas enterprise unitarias, integracion controlada y regresion. |
| `PROMPT-07-validacion-contra-legacy-y-documentacion.md` | `SCRUMCORE-[ID]` | Validacion contra legacy, ADR, diagramas y changelog. |

## Referencias arquitectura

Base:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/
```

Documentos base:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/
```

Tickets:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

## Referencias legacy relevantes

- `webservice/WebService_gestion_correspondencia.asmx.vb`: fachada ASMX, delega.
- `Gestion/Classgestionrespuesta.vb`: `Guardar_Documento_Respuesta`, `Retorna_parametros_almacenamiento_documento_permanente`.
- `workflow/ClassWorkflowDigitalizacion.vb`: `Obtiene_Valores_Campos_Documento_Enlazados`.
- `workflow/ClassAlmacenamiento.vb`: lectura de TRD desde tabla dinamica de gabinete.
- `Gestion/Class_Ra_gabexp_relacion_index_gabinete_expediente.vb`: relacion expediente -> gabinete.
- `Gestion/Class_ra_relacion_plantilla_gabinete.vb`: relacion plantilla radicado -> gabinete.

## Informacion que puede requerirse antes de implementar

Si el agente no encuentra estas piezas en el codigo actual, debe detenerse y pedirlas:

- estructura de tablas reales para expediente relacionado;
- fuente exacta de `IdImagen` o documento origen por radicado/tarea;
- mapping entre campos logicos TRD y columnas fisicas de gabinete;
- reglas de obligatoriedad por gabinete;
- nombres oficiales de campos fisicos para `ID_TIPODOCUMENTO` y `TIPODOCUMENTO`.
