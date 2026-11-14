# Corrección de operador React — trabajo separado

El diagnóstico identificó un mapper que reemplaza equals por contains. La implementación experimental y su commit aislado fueron revertidos por instrucción explícita del usuario; los tres archivos principales recuperaron exactamente sus bytes anteriores y se preservaron 164 archivos ajenos.

La E2E 15/15, las pruebas focales y las capturas de ese experimento son históricas. No representan implementación autorizada ni aceptación vigente del frontend restaurado. No existe una entrega React pendiente de merge dentro de SCRUM-492.

[Prompt FE-06 preparado, sin ejecutar](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md). Debe asignarse e invocarse como trabajo frontend separado.

[Reversión verificada](Evidencias/reversion-react.json), [estado actual](Evidencias/aceptacion-selects-react.json), [fallo observado](Evidencias/aceptacion-selects-react-operador-incompatible.json) e [historial retirado](Evidencias/aceptacion-selects-react-retirada-historico.json). La modificación de alcance D-14/RQ-14 y sus tareas fueron retiradas de los artefactos backend.
