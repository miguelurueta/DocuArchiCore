## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-394 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que esta fase reutiliza `expediente_archivo` y no requiere crear un nuevo modelo de tabla.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas `GestorDocumental/Expedientes` para API, DTOs, Services y Repository antes de crear archivos.
- [x] 2.4 Confirmar que el cambio es una API nueva end-to-end de consulta y seleccion, sin crear ni editar expedientes.
- [x] 2.5 Confirmar ruta `Docs/GestorDocumental/Expedientes/Core/SCRUM-394-seleccion-consulta-expediente/`.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-394/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 Cuatro controllers por capacidad implementados en `DocuArchi.Api/Controllers/GestorDocumental/Expedientes/`.
- [x] 4.2 DTOs implementados en `MiApp.DTOs/DTOs/GestorDocumental/Expedientes/` y validados con build del repo.
- [x] 4.3 No se requiere nuevo Model; la tabla existente se proyecta a DTOs normalizados.
- [x] 4.4 Caso de uso implementado en `MiApp.Services/Service/GestorDocumental/Expedientes/`.
- [x] 4.5 Repository implementado con DapperCrudEngine, QueryOptions, whitelist y parametros.
- [x] 4.6 DI registrado mediante extension modular y llamada de alto nivel en Program.cs.
- [x] 4.7 AppResponses, Code, UserMessage, requestId y mensajes sanitizados implementados.

## 5. Documentacion Tecnica

- [x] 5.1 Documentacion creada en `Docs/GestorDocumental/Expedientes/Core/SCRUM-394-seleccion-consulta-expediente/`.
- [x] 5.2 No aplica regla FIX: SCRUM-394 implementa un componente/API nuevo; se reviso la documentacion existente del dominio antes de definir la ruta canonica.
- [x] 5.3 Modelo de requerimientos, contratos API, documento frontend y cuatro diagramas Mermaid creados.
- [x] 5.4 Funciones, parametros, retornos, rutas, errores, pruebas y riesgos documentados; `docs-review` PASS.

## 6. Pruebas

- [x] 6.1 `dotnet build DocuArchiCore.sln --no-restore`: PASS, 0 errores.
- [x] 6.2 Tests focales ejecutados: 6/6 PASS en `ExpedientesApiTests`.
- [x] 6.3 Contrato DTO/JSON camelCase y ausencia de nombres legacy verificados en tests focales y E2E real.
- [x] 6.4 Registros DI scoped verificados por test focal.
- [x] 6.5 Inventario ejecutado y runner live reutilizado; E2E real PASS con busqueda `9097`, JWT, API y MySQL reales, con evidencia JSON.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Revision ejecutada contra backend-architecture-review: sin hallazgos bloqueantes.
- [x] 7.2 Evidencia registrada en `architecture-review.json`, ligada al commit de implementacion y seguida por un commit exclusivo de evidencia.
- [x] 7.3 Sin hallazgos bloqueantes pendientes; OpenSpec strict y docs-review pasan.

## 8. Publicacion

- [x] 8.1 Publicacion habilitada con revision arquitectonica aprobada y vigente; ejecucion controlada a continuacion. <!-- opsxj:post-publish -->
- [x] 8.2 Entrega consolidada en documentacion, pruebas, E2E y evidencia arquitectonica. <!-- opsxj:post-publish -->

## 9. Compatibilidad Controles Frontend

- [x] 9.1 Actualizar la documentacion tecnica existente de SCRUM-394 antes de publicar, incluyendo el hallazgo de compatibilidad con `AppInputTags`, `AppInput`, `AppInputSelect` y `AppInputSearch`.
- [x] 9.2 Ampliar de forma aditiva el resultado de busqueda con `id`, `value`, `label` y `disabled`, conservando los campos de dominio existentes.
- [x] 9.3 Ajustar `AppInputTags` de forma retrocompatible para conservar la opcion seleccionada, renderizar su `label` y soportar `allowCustomValue=false`.
- [x] 9.4 Exponer `onSelectOption` sin retirar `onAddTag` y validar que el identificador unico del expediente se conserve.
- [x] 9.5 Verificar compatibilidad estructural con controles normales `AppInput`, `AppInputSelect` y `AppInputSearch`.
- [x] 9.6 Agregar pruebas backend/frontend para proyeccion UI, codigos duplicados, etiqueta visible y rechazo de texto libre.
- [x] 9.7 Repetir E2E real con busqueda `9097` y validar el contrato UI retornado.
- [x] 9.8 Actualizar `03-Cambios-Tecnicos.md`, `04-Funciones.md`, `05-Contratos-Api.md`, `06-Documento-Tecnico-Frontend.md`, `07-Pruebas.md` y `09-Riesgos-Y-Compatibilidad.md`.
- [x] 9.9 Ejecutar `opsxj:docs-review SCRUM-394 -NonInteractive`, OpenSpec strict y renovar la revision arquitectonica.
- [x] 9.10 Sincronizar el flujo multi-repo de SCRUM-394 y publicar los PRs incrementales en orden DTO, frontend y Core.

## 10. Profundizacion Documental

- [x] 10.1 Completar contratos API campo por campo, valores permitidos, dependencias entre campos y ejemplos reales de request/response.
- [x] 10.2 Convertir el inventario de funciones en una matriz completa con capa, firma, ruta física, objetivo, entradas, salida, errores y pruebas.
- [x] 10.3 Detallar los diagramas de casos de uso, secuencia, estados y clases incluyendo seguridad, validaciones, errores y consumo frontend.
- [x] 10.4 Ejecutar `opsxj:docs-review SCRUM-394 -NonInteractive` y OpenSpec strict.
