# SCRUM-493 — Estados

[Inventario](../04-Funciones.md) y [casos](../02-Modelo-De-Requerimientos.md). Alcance definido en documentation-local.json.

```mermaid
flowchart TD
code_repo["ConsultaPreviaRadicadoActionRepository [code]"]
concept_entrada["Solicitud autenticada [concept]"]
concept_preparada["Identidades preparadas [concept]"]
concept_preview["Preview sin escritura [concept]"]
concept_revalidada["Contexto revalidado y bloqueado [concept]"]
concept_escrita["Estado final coherente [concept]"]
concept_confirmada["Commit observado [concept]"]
concept_fallo["Causa y secundarios preservados [concept]"]
concept_incierta["Commit incierto [concept]"]
concept_cancelada["Cancelación propagada [concept]"]
code_repo --> concept_entrada
concept_entrada --> concept_preparada
concept_preparada --> concept_preview
concept_preparada --> concept_revalidada
concept_revalidada --> concept_escrita
concept_escrita --> concept_confirmada
concept_escrita --> concept_incierta
concept_entrada --> concept_fallo
concept_revalidada --> concept_fallo
concept_escrita --> concept_fallo
concept_revalidada --> concept_cancelada
```
