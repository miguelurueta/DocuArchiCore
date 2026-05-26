## 1. Discovery and Baseline

- [x] 1.1 Confirmar alcance funcional SCRUM-222 para `DA_CONSULTA_LIBRE`.
- [x] 1.2 Confirmar que no se alteran comportamientos de `GD_PRODUCCION` y `WORKFLOW`.
- [x] 1.3 Confirmar tablas fuente y columnas minimas:
  - `permisos_grupos_gabinetes`: `ELIMINAR_REGISTRO`, `MASTER_ELIMINAR_REGISTRO`
  - `permisos_usuarios_gabinetes`: `ELIMINAR_REGISTRO`, `MASTER_ELIMINAR_REGISTRO`
  - `relacion_usu_grup` para resolucion de grupo
- [x] 1.4 Confirmar fuente de identidad `IdUsuarioDa` en claims.

## 2. Spec and Design Refinement

- [x] 2.1 Refinar `design.md` con flujo final de autorizacion grupo->usuario (deny por defecto).
- [x] 2.2 Refinar `specs/jira-scrum-222/spec.md` con escenarios positivos/negativos y no-regresion.
- [x] 2.3 Verificar consistencia con `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.4 Definir `Order` de la nueva regla y justificar precedencia con reglas existentes.
- [x] 2.5 Documentar anti-ambiguedad: sin doble causal contradictoria entre reglas modulo-especificas.

## 3. Application Changes

- [x] 3.1 Actualizar `DeleteSourceModuleCatalog` para incluir `DA_CONSULTA_LIBRE`.
- [x] 3.2 Agregar `DeleteDocuarchiGabinetePermissionRule` en `MiApp.Services/.../Restriction/Rules/`.
- [x] 3.3 Extender `IStorageDeleteRestrictionDataProvider` con resolucion de `IdUsuarioDa`, grupo y permisos efectivos.
- [x] 3.4 Extender `IStorageDeleteLookupRepository` con consultas group/user permission (read-only, columnas minimas).
- [x] 3.5 Reutilizar `RelacionUsuGrupR` existente para resolver grupo DocuArchi.
- [x] 3.6 Registrar DI de nueva regla/dependencias en `DocuArchi.Api/Program.cs` sin romper reglas actuales.
- [x] 3.7 Verificar que controller/use case mantienen contratos HTTP/AppResponses sin ruptura.

## 4. Security and Compatibility Controls

- [x] 4.1 Validar `nombreGabinete` con regex `^[A-Za-z0-9_]+$` antes de uso dinamico.
- [x] 4.2 Asegurar uso de `DapperCrudEngine + QueryOptions` en nuevos accesos.
- [x] 4.3 Prohibir fallback a `allow` cuando no existen filas de permisos.
- [x] 4.4 Aplicar fallback estricto: usuario solo cuando no existe fila de grupo.
- [x] 4.5 Mantener mapeo de autorizacion existente (`DELETE_FORBIDDEN_OWNER` -> 403).
- [x] 4.6 Confirmar que `DeleteWorkflowStateRule` no cambia en este ticket.

## 5. Tests

- [x] 5.1 Crear `DeleteDocuarchiGabinetePermissionRuleTests.cs`.
- [x] 5.2 Cubrir casos minimos:
  - group master allow
  - group delete allow
  - group deny without user fallback
  - no group + user allow
  - no group + no user deny
  - missing `IdUsuarioDa` deny
  - non-regression GD_PRODUCCION
  - non-regression WORKFLOW
- [x] 5.3 Extender pruebas de pipeline para orden/precedencia efectiva (`Order`).
- [x] 5.4 Agregar prueba de anti-ambiguedad (una causa de bloqueo coherente por escenario).
- [x] 5.5 Ejecutar `dotnet build` y `dotnet test` (o documentar skipped con causa).

## 6. Technical Documentation Update

- [x] 6.1 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`.
- [x] 6.2 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`.
- [x] 6.3 Documentar modulo `DA_CONSULTA_LIBRE` y politica `group -> user` con deny por ausencia total.
- [x] 6.4 Documentar coexistencia con ownership/workflow/radicado/expediente/firma.
- [x] 6.5 Documentar orden vigente del pipeline y precedencia final de la nueva regla.
- [x] 6.6 Crear paquete SCRUM-222:
  - `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Implementacion-Validacion-Permisos-Gabinete-Delete-StorageEngine.md`
  - `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Pruebas-Validacion-Permisos-Gabinete-Delete-StorageEngine.md`
  - `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Observabilidad-Validacion-Permisos-Gabinete-Delete-StorageEngine.md`
  - `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-222-Metadata.md`

## 7. Validation and Closure

- [x] 7.1 Ejecutar `openspec.cmd validate scrum-222-implementacion-validar-permisos-eliminar --strict`.
- [x] 7.2 Corregir hallazgos hasta validacion OK.
- [x] 7.3 Dejar `proposal/design/spec/tasks/sync` consistentes para implementacion.
