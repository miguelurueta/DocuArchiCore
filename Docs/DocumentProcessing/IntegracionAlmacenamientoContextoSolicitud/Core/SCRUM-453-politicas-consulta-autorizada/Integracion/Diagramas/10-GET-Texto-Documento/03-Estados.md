# Estados y decisiones — GET /api/document-processing/storage/documents/{documentId}/text

GET no crea jobs/copias/enlaces ni marca obsolete. Revalida permiso y versión antes de entrega. availability describe extracción, no éxito del almacenamiento; failed puede ser respuesta200.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../10-GET-Texto-Documento.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Gabinete documento y pagina [concept]"]
  concept_Autorizada["Permiso actual y existencia [concept]"]
  concept_Candidata["Ultima intencion seleccionada [concept]"]
  concept_SinIntencion["Documento visible sin intencion [concept]"]
  concept_Vigente["Conjunto fisico comprobado [concept]"]
  concept_Obsoleta["HTTP200 obsolete sin texto viejo [concept]"]
  concept_Inspeccionada["Archivos artefactos y chunks inspeccionados [concept]"]
  concept_Revalidada["Permiso y version revalidados [concept]"]
  concept_Devuelta["HTTP200 disponibilidad y pagina [concept]"]
  concept_Invisible["HTTP404 sin contenido ajeno [concept]"]
  concept_Presupuesto["HTTP400 sin pagina parcial [concept]"]
  concept_Lista["availability ready [concept]"]
  concept_Parcial["availability partial [concept]"]
  concept_Fallida["availability failed [concept]"]
  concept_Procesando["availability processing [concept]"]
  concept_NoSoportada["availability unsupported [concept]"]
  concept_Pendiente["availability pending [concept]"]
  concept_Excluida["availability excluded [concept]"]
  concept_Recibida -->|IdUsuarioDa y gabinete permitidos| concept_Autorizada
  concept_Autorizada -->|Leer candidato| concept_Candidata
  concept_Candidata -->|No hay intencion| concept_SinIntencion
  concept_Candidata -->|Manifiesto existente| concept_Vigente
  concept_Vigente -->|Fisico o ultima version cambiaron| concept_Obsoleta
  concept_Vigente -->|Version acreditada| concept_Inspeccionada
  concept_Inspeccionada -->|Sin publicar enlaces| concept_Revalidada
  concept_Revalidada -->|Permiso revocado| concept_Invisible
  concept_Inspeccionada -->|Bytes chunks o tiempo excedidos| concept_Presupuesto
  concept_Autorizada -->|Acceso no acreditado| concept_Invisible
  concept_SinIntencion -->|Politica habilitada| concept_Pendiente
  concept_SinIntencion -->|Politica deshabilitada| concept_Excluida
  concept_Candidata -->|Confirmacion pendiente sin fallo| concept_Pendiente
  concept_Candidata -->|Cancelada obsoleta o fallida sin manifiesto vigente| concept_Obsoleta
  concept_Revalidada -->|Version cambia antes de entregar| concept_Obsoleta
  concept_Obsoleta -->|availability obsolete y cero texto viejo| concept_Devuelta
  concept_Revalidada -->|Agregacion determina ready| concept_Lista
  concept_Revalidada -->|Agregacion determina partial| concept_Parcial
  concept_Revalidada -->|Agregacion determina failed| concept_Fallida
  concept_Revalidada -->|Agregacion determina processing| concept_Procesando
  concept_Revalidada -->|Agregacion determina unsupported| concept_NoSoportada
  concept_Revalidada -->|Agregacion determina pending| concept_Pendiente
  concept_Lista -->|Estado de lectura en HTTP200| concept_Devuelta
  concept_Parcial -->|Estado de lectura en HTTP200| concept_Devuelta
  concept_Fallida -->|Estado de lectura en HTTP200| concept_Devuelta
  concept_Procesando -->|Estado de lectura en HTTP200| concept_Devuelta
  concept_NoSoportada -->|Estado de lectura en HTTP200| concept_Devuelta
  concept_Pendiente -->|Estado de lectura en HTTP200| concept_Devuelta
  concept_Excluida -->|Estado de lectura en HTTP200| concept_Devuelta
```

## Interpretación y límites

La agregación sigue la prioridad de LeerDocumentoAsync; el dibujo muestra las salidas, no una evaluación independiente de cada flecha:

| Prioridad | Condición observada | Disponibilidad interna |
|---|---|---|
| 1 | Intención failed y algún archivo ready | partial |
| 2 | Intención failed, ninguno ready y todos unsupported | unsupported |
| 3 | Intención failed y resto de casos | failed |
| 4 | Intención no failed, sin archivos inspeccionados | pending |
| 5 | Todos los archivos listos | ready |
| 6 | Algún archivo processing | processing |
| 7 | Algún archivo pending | pending |
| 8 | Algún ready o partial | partial |
| 9 | Todos unsupported | unsupported |
| 10 | Resto | failed |

Ready sin chunks solo se mantiene si longitud de texto conocida es0; en otro caso ese archivo pasa a partial. Antes de responder se vuelve a acreditar permiso; una disponibilidad distinta de pending/excluded/obsolete cuya versión ya no es vigente se convierte en obsolete. Una intención fallida sin manifiesto no acredita esa comprobación y no habilita texto viejo. No confundir disponibilidad interna antes de revalidar con la salida final.

Disponibilidad de documento: pending/excluded/processing/ready/partial/failed/unsupported/obsolete. La clasificación no cambia HTTP200 en error de transporte. La vigencia puede hacer retirar texto viejo; no se modifica intención durante GET. Presupuesto agotado produce400 sin total/página parcial.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-10 conservan alternativas/pruebas completas.
