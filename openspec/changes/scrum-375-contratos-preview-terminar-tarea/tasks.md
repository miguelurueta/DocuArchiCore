## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-375 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que `TransitionKind` no proviene de las tablas técnicas Ruta/Flujo; reutilizar la política funcional legacy mediante un caso de uso backend equivalente.
- [x] 1.4 Confirmar que la matriz paralela `wf_transicion_clasificacion` y su SQL quedan fuera del alcance de SCRUM-375.
- [x] 1.5 Definir `WorkflowManagedDestination` como capacidad explícita validada por política, con destino resuelto por un resolver especializado; la ejecución del comando queda fuera de SCRUM-375 y no se copia la llamada legacy con `id_Tarea=0`.
- [x] 1.6 Levantar la procedencia de cada regla declarativa; bloquear reglas sin fuente verificable, incluida cualquier afirmación de anexo obligatorio. Decidir que SCRUM-375 no expone prioridad: `Prioridad_Actividad` del conector Ruta y `ESTADO_PRIORIDAD` de la tarea quedan fuera, sin sintetizar equivalencia con Flujo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar si el cambio es FIX, API nueva, actualizacion de API o proceso end to end.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/<Dominio>/<Componente>/Core/SCRUM-000-resumen-del-asunto/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-375/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.
- [x] 3.4 Actualizar el contrato final conforme a la decisión aprobada: política funcional existente, operación explícita y sin tabla paralela de clasificación.

## 4. Implementacion Por Repo

- [x] 4.1 Controller: N/A; SCRUM-375 queda como documentación/OpenSpec y no crea código en DocuArchi.Api.
- [x] 4.2 DTOs: N/A; no se modifica MiApp.DTOs.
- [x] 4.3 Models: N/A; no se modifica MiApp.Models.
- [x] 4.4 Services/UseCases: N/A; no se modifica MiApp.Services.
- [x] 4.5 Repositories: N/A; no se modifica MiApp.Repository.
- [x] 4.6 DI: N/A; no se agrega composición de servicios.
- [x] 4.7 Errores API: N/A para implementación; los contratos y catálogo quedan documentados.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentación canónica en Docs/Workflow/Terminar/Core/SCRUM-000-terminar-tarea-workflow/.
- [x] 5.2 N/A; no es un FIX de código y la documentación existente fue revisada.
- [x] 5.3 Documentar alcance, contratos y decisiones; la implementación API queda diferida.
- [x] 5.4 Documentar funciones, parámetros, retornos, rutas, errores, pruebas y riesgos en OpenSpec, prompts y resumen técnico.

## 6. Pruebas

- [x] 6.1 Build: N/A; no hay código fuente modificado.
- [x] 6.2 Tests unitarios/focales: N/A; no hay implementación.
- [x] 6.3 Contract tests: N/A; no se modifica API/DTO/JSON ejecutable.
- [x] 6.4 DI tests: N/A; no se modifica composición.
- [x] 6.5 N/A; el cambio es documental y no modifica ni ejecuta un flujo end-to-end.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revisión contra backend-architecture-review para el alcance docs_only.
- [x] 7.2 Registrar evidencia de revisión ligada al commit HEAD en architecture-review.json.
- [x] 7.3 No se identificaron hallazgos bloqueantes; no aplica corrección adicional.

## 8. Publicacion

- [ ] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. <!-- opsxj:post-publish -->
- [ ] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales. <!-- opsxj:post-publish -->
