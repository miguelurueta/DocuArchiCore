# Corrección de operador React — trabajo separado

El diagnóstico identificó un mapper que reemplaza equals por contains. La implementación experimental y su commit aislado fueron revertidos por instrucción explícita del usuario; los tres archivos principales recuperaron exactamente sus bytes anteriores y se preservaron 164 archivos ajenos.

La E2E 15/15, las pruebas focales y las capturas de ese experimento son históricas. No representan implementación autorizada ni aceptación vigente del frontend restaurado. No existe una entrega React pendiente de merge dentro de SCRUM-492.

[Prompt FE-06 publicado, sin ejecutar](../AutocompleteRadicadosYDetalleDocumental/prompt/Frontend/FE-06-operadores-seleccion-consulta-previa.md). Su entrega documental quedó mergeada mediante [PR #777](https://github.com/miguelurueta/DocuArchiCore/pull/777). Debe asignarse e invocarse como trabajo frontend separado.

[Reversión verificada](Evidencias/reversion-react.json), [estado actual](Evidencias/aceptacion-selects-react.json), [fallo observado](Evidencias/aceptacion-selects-react-operador-incompatible.json) e [historial retirado](Evidencias/aceptacion-selects-react-retirada-historico.json). La modificación de alcance D-14/RQ-14 y sus tareas fueron retiradas de los artefactos backend.

El usuario reiteró que se descarte la implementación React. La [decisión de alcance](Evidencias/decision-alcance-react.json) conserva la tarea 7.10 anterior y su sustitución por entrega documental del prompt. Se completa ese traspaso, sin declarar aprobada la interacción UI ni exigir implementarla para cerrar el trabajo backend. La tabla compartida no aplica al dominio por aclaración posterior del usuario; el caso real de histórico inactivo fue excluido posteriormente del cierre por autorización expresa del usuario, sin declararlo ejecutado.

La [evidencia del merge](Evidencias/integracion-prompt-fe06.json) registra la ventana pública de DocuArchiCore, el merge SHA y la restauración verificada a privado. Sólo se cambió la visibilidad del repositorio que contenía ese PR documental. Para publicar/mergear la implementación cuando supere sus gates se usará `-TemporaryPublicRepos` en el flujo nativo y el comando `opsxj:repo-visibility` con repos explícitos, conservando siempre la verificación de restauración privada. La autorización de visibilidad no omite pruebas ni equivale a cerrar SCRUM-492.
