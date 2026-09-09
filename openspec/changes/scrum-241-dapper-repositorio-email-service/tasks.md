## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-241 y confirmar alcance.
- [x] 1.2 Confirmar repos impactados y rutas destino antes de crear Controllers/DTOs/Models/funciones.
- [x] 1.3 Confirmar que no se requiere nuevo modelo ni nueva estructura de tabla.

## 2. Validacion Arquitectonica Inicial

- [x] 2.1 Leer Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md.
- [x] 2.2 Confirmar repos impactados y responsabilidad por repo.
- [x] 2.3 Confirmar rutas destino antes de crear archivos.
- [x] 2.4 Confirmar alcance final: Repository Layer y servicio de registro atomico (ampliacion 10), sin API nueva ni entrega externa.
- [x] 2.5 Confirmar ruta de documentacion tecnica esperada Docs/EmailDispatch/SCRUMCORE-EMAIL-02/.

## 3. Especificacion

- [x] 3.1 Completar specs/jira-scrum-241/spec.md con requisitos finales.
- [x] 3.2 Incluir referencia explicita a openspec/context/OPSXJ_BACKEND_RULES.md.
- [x] 3.3 Verificar escenarios testables por requisito.

## 4. Implementacion Por Repo

- [x] 4.1 No crear Controller/API salvo ampliacion explicita del alcance.
- [x] 4.2 DTOs solo en MiApp.DTOs si se detecta brecha contractual real.
- [x] 4.3 Models actualizados en MiApp.Models por brecha real contra el DDL canonico de `Docs/DataModel/StorageEngine-Tables.md`.
- [x] 4.4 Implementar IServicioCorreo/ServicioCorreo conforme a la ampliacion autorizada de la seccion 10.
- [x] 4.5 Repositories solo en MiApp.Repository usando DapperCrudEngine + QueryOptions.
- [x] 4.6 DI nuevo en extension method del modulo, nunca directamente en Program.cs.

## 5. Documentacion Tecnica

- [x] 5.1 Crear/actualizar documentacion en Docs/EmailDispatch/SCRUMCORE-EMAIL-02/.
- [x] 5.2 Si es FIX, ubicar y actualizar documentacion existente antes de crear documentacion nueva.
- [x] 5.3 Si es API/end-to-end, crear modelo de requerimientos, contratos API, documento frontend y diagramas.
- [x] 5.4 Documentar funciones, parametros, retornos, rutas, errores, pruebas y riesgos.

## 6. Pruebas

- [x] 6.1 Ejecutar build.
- [x] 6.2 Agregar suite focal tests/EmailRepository.Tests con pruebas unitarias y MySQL real; evidencia en 05-Pruebas.md.
- [x] 6.3 Incluir EmailContractsTests en la suite focal; no se agrega contrato HTTP.
- [x] 6.4 Validar DI mediante pruebas focales de resolucion y registro duplicado, ademas de build API.
- [x] 6.5 E2E no aplica: no se implemento flujo end-to-end, controller, worker, queue ni proveedor externo.

## 7. Revision Arquitectonica Antes De Publish

- [x] 7.1 Ejecutar revision contra backend-architecture-review.
- [x] 7.2 Registrar evidencia de revision ligada al commit HEAD en architecture-review.json.
- [x] 7.3 Corregir hallazgos bloqueantes antes de orchestrate:publish.

## 8. Publicacion

- [x] 8.1 Ejecutar opsxj:orchestrate:publish solo con revision arquitectonica aprobada y vigente. Ejecutado con `npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-241 -NonInteractive -ForceIncompleteTasks` por dependencia circular de cierre.
- [x] 8.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.

## 9. Correccion de idempotencia solicitada por el usuario
- [x] 9.1 Validar y normalizar consultas e inserciones; consultar claves inactivas.
- [x] 9.2 Convertir duplicados MySQL en conflicto estructurado conservando UNIQUE.
- [x] 9.3 Compilar, ejecutar pruebas focales y documentar limitaciones de integracion.
- [x] 9.4 Ejecutar prueba real de concurrencia en MySQL 8.0.45 aislado: 23 aprobadas, 0 fallidas, 0 omitidas; proceso detenido.

## 10. Registro atomico y servicio autorizado por el usuario
- [x] 10.1 Agregar escritura transaccional outbox/idempotencia y verificar InnoDB/UNIQUE en la conexion utilizada.
- [x] 10.2 Orquestar registro y recuperacion del envio original desde servicio y registrar DI.
- [x] 10.3 Probar rollback, concurrencia, reintentos y esquema incorrecto en MySQL real.
- [x] 10.4 Compilar API y actualizar documentacion y OpenSpec.

## 11. Cierre de inconsistencias (2026-09-07)
- [x] 11.1 Alinear propuesta, alcance, arquitectura y dependencias con el servicio y registro atomico existentes.
- [x] 11.2 Revisar consumidores y documentar RegistrarEnvioAsync como entrada del registro completo. Solo hay llamadas individuales desde pruebas.
- [x] 11.3 Reejecutar pruebas focales con MySQL temporal y build API; registrar evidencia y limites del ambiente. 29/29, sin omisiones; API sin errores.
- [x] 11.4 Validar OpenSpec estricto y diff; separar cierre local de publicacion y verificacion de base desplegada. OpenSpec valido y git diff --check sin errores.
