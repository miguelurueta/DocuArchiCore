# SCRUM-508 — Publicación de exploración y prompt

Unidad de validación para publicar la [exploración y el prompt de sidebar](../../../Docs/Architecture/PreferenciasUsuario/README.md). Este directorio fija la reconstrucción de CI; no representa la implementación funcional del backend ni declara tareas de SCRUM-508 terminadas.

El manifiesto referencia el commit documental `4dfe0e878f747b609163d59f9a224423a595eb46` y las dependencias de la base previamente validada. Tiene perfiles backend y docs para conservar las comprobaciones existentes. La selección explícita evita que el workflow use automáticamente un manifiesto histórico ajeno a esta entrega. No se modifican workflows ni se deshabilitan comprobaciones.

La [revisión](architecture-review.json) declara el alcance documental. La validación local preserva cuatro referencias SVG ausentes del contrato original como limitaciones documentadas; los bloques Mermaid originales siguen disponibles. La implementación futura deberá entregar su propia revisión runtime de errores, documentación y legibilidad, según el prompt.
