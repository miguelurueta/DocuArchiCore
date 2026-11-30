# Estados y decisiones — GET /api/document-processing/storage/search

Autorizar y comprobar versión antes de total/página. %, _ y ! se escapan literalmente. Rechazar presupuesto completo sin total parcial. total cuenta fragmentos, no documentos; diagnostics puede coexistir con total0.

Representa estados/decisiones observables de esta solicitud. Una lectura no ejecuta las transiciones durables del recurso que consulta.

[Contrato individual](../../11-GET-Busqueda-Texto.md) · [Índice local](README.md).

```mermaid
flowchart TD
  concept_Recibida["Literal gabinete y filtros [concept]"]
  concept_Autorizada["Gabinete permitido actualmente [concept]"]
  concept_Candidatas["Conjunto de ultimas intenciones acotado [concept]"]
  concept_Leidas["Permiso version y chunks por candidato [concept]"]
  concept_Filtradas["Resultados revalidados antes del conteo [concept]"]
  concept_Contada["Total exacto de fragmentos permitidos [concept]"]
  concept_Paginada["HTTP200 items total y diagnosticos [concept]"]
  concept_Vacia["HTTP200 total0 con diagnostico si existe [concept]"]
  concept_Presupuesto["HTTP400 sin total parcial [concept]"]
  concept_Invisible["HTTP404 gabinete no acreditado [concept]"]
  concept_Recibida -->|Literal efectivo3 a200 y permiso| concept_Autorizada
  concept_Autorizada -->|Limite de candidatos| concept_Candidatas
  concept_Candidatas -->|Dentro de presupuesto| concept_Leidas
  concept_Candidatas -->|Demasiados documentos| concept_Presupuesto
  concept_Leidas -->|Excluir denegados y versiones sustituidas| concept_Filtradas
  concept_Leidas -->|Bytes chunks o tiempo excedidos| concept_Presupuesto
  concept_Filtradas -->|Revalidar tambien gabinete| concept_Contada
  concept_Contada -->|Hay coincidencias| concept_Paginada
  concept_Contada -->|No hay coincidencias| concept_Vacia
  concept_Filtradas -->|Gabinete revocado| concept_Invisible
```

## Interpretación y límites

Disponibilidad de documento: pending/excluded/processing/ready/partial/failed/unsupported/obsolete. La clasificación no cambia HTTP200 en error de transporte. La vigencia puede hacer retirar texto viejo; no se modifica intención durante GET. Presupuesto agotado produce400 sin total/página parcial.

401 puede ocurrir antes del action; otros rechazos y500 se proyectan por catálogo/filtro. El gráfico prioriza decisiones de negocio y no enumera todos los fallos posibles. Contrato y E2E-11 conservan alternativas/pruebas completas.
