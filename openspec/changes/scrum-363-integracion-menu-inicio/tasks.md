## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-363 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados: MiApp.DTOs, MiApp.Repository, MiApp.Services y DocuArchi.Api; sin cambio de React ni MiApp.Models.
- [x] 1.3 Confirmar el esquema existente `adm_menu_permiso`; no se crea un modelo persistente nuevo.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer la guia de revision arquitectonica aplicable.
- [x] 2.2 Confirmar responsabilidad por repo y secuencia compatible.
- [x] 2.3 Confirmar rutas MenuController, MenuL, RBAC repository/service y DTO interno.
- [x] 2.4 Clasificar como actualización de API/end-to-end sin cambio de shape.
- [x] 2.5 Confirmar documentación existente en `Docs/Administracion/Seguridad/Core` y `Docs/Architecture/Administracion`.

## 3. Especificacion

- [x] 3.1 Completar `specs/jira-scrum-363/spec.md` con requisitos declarativos y jerárquicos.
- [x] 3.2 Mantener referencia explícita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 3.3 Verificar escenarios OR, ancestros, legacy, fail-closed y N+1.

## 4. Implementacion Por Repo

- [x] 4.1 Controller actualizado solo en DocuArchi.Api; conserva contrato y agrega requestId sanitizado.
- [x] 4.2 DTO interno `MenuPermissionResolutionDto` agregado en MiApp.DTOs; no cambia el DTO HTTP.
- [x] 4.3 MiApp.Models no requiere cambios; el modelo de menu existente es suficiente.
- [x] 4.4 Services actualizado para resolver permisos declarativos y filtrar el árbol jerárquico.
- [x] 4.5 Repository actualizado con DapperCrudEngine + QueryOptions y dos consultas batch, sin N+1.
- [x] 4.6 No se agregó DI en Program.cs; las abstracciones existentes ya están registradas por extensión modular.
- [x] 4.7 Respuestas AppResponses<T> mantienen Code/UserMessage, requestId y sanitización sin ex.Message crudo.

## 5. Documentacion Tecnica

- [x] 5.1 Actualizar documentación existente en `Docs/Architecture/Administracion/Core/README.md`.
- [x] 5.2 Se actualizó la documentación existente; no se creó un duplicado.
- [x] 5.3 El contrato HTTP no cambia; se documentó el flujo API/end-to-end y la condición E2E del ambiente.
- [x] 5.4 Documentadas consultas, semántica OR, jerarquía, errores sanitizados, builds y riesgo E2E/DBA.

## 6. Pruebas

- [x] 6.1 Ejecutar build de DTOs, Repository, Services y API: PASS, 0 errores.
- [x] 6.2 Tests unitarios/focales: no existe proyecto de tests automatizados para MenuL; se deja explícito como riesgo residual.
- [x] 6.3 Contract test API/JSON: el shape HTTP no cambia; validado por compilación y revisión del controlador; ejecución contra consumidor queda como riesgo de ambiente.
- [x] 6.4 DI test: no existe harness dedicado; compilación de Services/API confirma composición y registros DI existentes.
- [x] 6.5 E2E: registrada como pendiente de ambiente con RBAC provisionado y JWT real; no se reemplaza por mock.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 No se detectaron hallazgos bloqueantes; la E2E/DBA queda como riesgo residual documentado.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish después de fusionar las PR dependientes.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentación actualizada y riesgos residuales en README/evidencia.
