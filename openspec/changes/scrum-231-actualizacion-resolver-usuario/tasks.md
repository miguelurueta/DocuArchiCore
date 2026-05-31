## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-231 y confirmar alcance `ACTUALIZACION-RESOLVER-USUARIO`.
- [x] 1.2 Revisar claims emitidos por `TokenService.CrearToken`.
- [x] 1.3 Revisar `CurrentUserService`, `ClaimValidationService` y registro DI actual.
- [x] 1.4 Revisar `AlmacenamientoDocumentalController` y `ReemplazoPdfController`.
- [x] 1.5 Confirmar que no se requieren nuevos modelos, tablas, repositorios ni cambios frontend.

## 2. Specs

- [x] 2.1 Completar `specs/jira-scrum-231/spec.md` con requisitos finales.
- [x] 2.2 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.3 Verificar escenarios testables por requisito.

## 3. Application

- [ ] 3.1 Extender `ICurrentUserService` de forma backward-compatible para exponer login, usuario id, alias y resolvers `Resolve*OrThrow`.
- [ ] 3.2 Implementar resolucion JWT en `CurrentUserService` usando `login` como source-of-truth principal.
- [ ] 3.3 Implementar validacion runtime controlada para login, usuario id y alias.
- [ ] 3.4 Actualizar `AlmacenamientoDocumentalController` para consumir `ICurrentUserService` y eliminar resolucion privada duplicada.
- [ ] 3.5 Actualizar `ReemplazoPdfController` para consumir `ICurrentUserService` y eliminar resolucion privada duplicada.
- [ ] 3.6 Confirmar que `Program.cs` conserva registro DI correcto o agregar registro si falta.
- [ ] 3.7 Crear documentacion tecnica en `Docs/Architecture/CurrentUserResolver/SCRUM-231-Resolver-Usuario-JWT.md`.

## 4. Test

- [ ] 4.1 Agregar/actualizar tests de `CurrentUserService` para claims `login`, `usuarioid`, `uid`, `ClaimTypes.NameIdentifier`, `defaulalias` y fallas controladas.
- [ ] 4.2 Actualizar tests de `AlmacenamientoDocumentalController` para verificar que el login real llega al use case.
- [ ] 4.3 Actualizar tests de `ReemplazoPdfController` para verificar que el login real llega al servicio.
- [ ] 4.4 Verificar que con `login=LUZ.AGUILERA` no se use `usuario_autenticado`.
- [ ] 4.5 Ejecutar tests focales de `TramiteDiasVencimiento.Tests`.
- [ ] 4.6 Ejecutar `dotnet build` / `dotnet test` o documentar bloqueo si el entorno no permite ejecutarlos.
- [ ] 4.7 Ejecutar `openspec.cmd validate scrum-231-actualizacion-resolver-usuario`.

## 5. Delivery

- [ ] 5.1 Publicar cambios en la rama `scrum-231-actualizacion-resolver-usuario`.
- [ ] 5.2 Dejar PR #302 actualizado.
- [ ] 5.3 Reportar archivos modificados, pruebas, compatibilidad y riesgos residuales.
