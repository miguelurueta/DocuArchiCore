# Prompts de implementacion - RADICACION Cabinet Index Provider

Estado: Pendiente de implementacion

Fecha: 2026-06-10

Alcance: primer servicio RADICACION para construccion de indices de gabinete.

## Objetivo

Implementar el primer provider real de indices para RADICACION respetando estas reglas aprobadas:

```text
Frontend envia campos como seed.
Si hay expediente relacionado, se hereda TRD archivistica desde expediente.
IdTipoDocumento y NombreTipoDocumento siempre vienen del frontend.
Si no hay expediente, el provider puede buscar TRD archivistica desde el documento/radicado origen.
El provider no debe pisar IdTipoDocumento ni NombreTipoDocumento.
La salida final se normaliza en StorageContext.EffectiveCamposIndexacion.
La construccion ocurre antes del begin transaction.
```

## Secuencia recomendada

| Prompt | Proposito |
| --- | --- |
| `PROMPT-01-contrato-radicacion-seed-trd.md` | Definir DTOs, seed y reglas frontend-owned/provider-owned para TRD. |
| `PROMPT-02-repositorios-fuentes-radicacion.md` | Crear repositorios/fuentes para expediente, documento origen, plantilla/gabinete y estructura. |
| `PROMPT-03-provider-radicacion-prioridad-trd.md` | Implementar `RadicacionCabinetIndexProvider` con prioridad expediente -> documento origen -> seed. |
| `PROMPT-04-merge-validacion-campos-gobernados.md` | Ajustar merge/validacion para que tipo documental del front no sea sobrescrito. |
| `PROMPT-05-integracion-orchestrator-radicacion.md` | Integrar provider en politica/resolver/orchestrator antes de la transaccion. |
| `PROMPT-06-pruebas-radicacion-provider.md` | Pruebas unitarias e integracion controlada del provider y precedencias. |
| `PROMPT-07-validacion-contra-legacy-y-documentacion.md` | Validar contra comportamiento legacy y actualizar documentacion. |

## Referencias legacy relevantes

- `webservice/WebService_gestion_correspondencia.asmx.vb`: fachada ASMX, delega.
- `Gestion/Classgestionrespuesta.vb`: `Guardar_Documento_Respuesta`, `Retorna_parametros_almacenamiento_documento_permanente`.
- `workflow/ClassWorkflowDigitalizacion.vb`: `Obtiene_Valores_Campos_Documento_Enlazados`.
- `workflow/ClassAlmacenamiento.vb`: lectura de TRD desde tabla dinamica de gabinete.
- `Gestion/Class_Ra_gabexp_relacion_index_gabinete_expediente.vb`: relacion expediente -> gabinete.
- `Gestion/Class_ra_relacion_plantilla_gabinete.vb`: relacion plantilla radicado -> gabinete.

