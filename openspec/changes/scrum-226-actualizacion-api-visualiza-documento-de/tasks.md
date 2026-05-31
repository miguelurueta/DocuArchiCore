## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-226 y confirmar alcance funcional: visualizacion documental, detalle de errores, multiruta y compatibilidad frontend.
- [x] 1.2 Confirmar repos y archivos impactados:
  - `DocuArchi.Api/Controllers/GestorDocumental/Documentos/VisualizacionDocumentoController.cs`
  - `MiApp.Services/Service/GestorDocumental/Documentos/VisualizacionDocumento/IVisualizacionDocumentoService.cs`
  - `MiApp.Repository/Repositorio/GestorDocumental/AlmacenamientoDocumental/StorageRoute/StorageRouteRepository.cs`
  - `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/Physical/StorageRouteModel.cs`
  - `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/`
- [x] 1.3 Confirmar que no se requiere tabla nueva; se reutiliza `system1rut` con campos `gabinete`, `est_rut`, `tipo_rut`, `ruta_gabi`, `orden_rut`, `IDRUT`.
- [x] 1.4 Revisar dependencias actuales: `IReemplazoPdfDocumentLocationRepository`, `IStorageFolderLegacyPolicy`, `IStoragePathResolver`, `ITifToPdfConverterService`, `IMemoryCache`.

## 2. Specs

- [x] 2.1 Completar `specs/jira-scrum-226/spec.md` con requisitos finales.
- [x] 2.2 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.3 Verificar escenarios testables por requisito.
- [x] 2.4 Refinar `proposal.md` y `design.md` con alcance, no-alcance, riesgos y arquitectura real.

## 3. Repository

- [x] 3.1 Extender `StorageRouteModel` con `OrdenRuta` e `IdRuta` para mapear `orden_rut` e `IDRUT`.
- [x] 3.2 Agregar `IStorageRouteRepository.GetRoutesAsync(string nombreGabinete, string defaultDbAlias)`.
- [x] 3.3 Implementar `GetRoutesAsync` con `DapperCrudEngine`, `QueryOptions`, filtros `gabinete/tipo_rut/est_rut` y `OrderByFields` `orden_rut ASC`, `IDRUT ASC`.
- [x] 3.4 Mantener compatibilidad de `GetRouteAsync` para consumidores existentes.
- [x] 3.5 Cubrir error controlado cuando el engine retorna `Success=false`.

## 4. Service

- [x] 4.1 Actualizar `VisualizacionDocumentoService.ResolveAsync` para usar rutas activas ordenadas.
- [x] 4.2 Agregar validacion runtime de metadata (`DISC`, `IDEX`, `PAG`) antes de tocar filesystem.
- [x] 4.3 Deduplicar rutas por path canonico normalizado y registrar warning estructurado.
- [x] 4.4 Implementar fallback por ruta: carpeta faltante, archivo faltante, ruta invalida o inaccesible continua con la siguiente ruta.
- [x] 4.5 Retornar validation controlado cuando todas las rutas fallan.
- [x] 4.6 Preservar flujo PDF original, TIF/TIFF a PDF, token temporal, TTL y validacion por usuario.
- [x] 4.7 Normalizar split `message` tecnico sanitizado / `errors[].Message` usuario amigable.
- [x] 4.8 Agregar logs estructurados de inicio, intento, hit, warning y error sin exponer paths en response.

## 5. Controller

- [x] 5.1 Mantener endpoint `POST /api/gestor-documental/documentos/visualizacion/resolve`.
- [x] 5.2 Mantener endpoint `GET /api/gestor-documental/documentos/visualizacion/download/{token}`.
- [x] 5.3 Preservar validacion de claims `defaulalias` y `usuarioid`.
- [x] 5.4 Confirmar que `success=false` retorna `BadRequest` y que `UrlTemporalAbsoluta` se sigue construyendo cuando hay exito.
- [x] 5.5 Evitar que catch del controller exponga stacktrace o paths fisicos.

## 6. Tests

- [x] 6.1 Actualizar `StorageRouteRepositoryTests` para `GetRoutesAsync`, filtros y orden `orden_rut ASC`, `IDRUT ASC`.
- [x] 6.2 Agregar pruebas service: primera ruta falla/segunda exito.
- [x] 6.3 Agregar pruebas service: todas las rutas fallan.
- [x] 6.4 Agregar pruebas service: rutas duplicadas no se evaluan dos veces.
- [x] 6.5 Agregar pruebas service: metadata invalida no intenta filesystem.
- [x] 6.6 Agregar pruebas service: `ruta_gabi` vacia/path traversal controlado.
- [x] 6.7 Agregar pruebas contract controller: endpoint intacto, `meta.status`, split tecnico/usuario.
- [x] 6.8 Agregar/regresar pruebas de token download y TIF->PDF si el fixture lo permite.

## 7. Documentation

- [x] 7.1 Documentar arquitectura de visualizacion multiruta y estrategia `orden_rut`.
- [x] 7.2 Documentar matriz backend -> frontend toast.
- [x] 7.3 Documentar politica de mensajes y seguridad de paths.
- [x] 7.4 Documentar evidencias de pruebas/build y riesgos residuales.

## 8. Validation and Delivery

- [x] 8.1 Ejecutar `openspec.cmd validate scrum-226-actualizacion-api-visualiza-documento-de`.
- [x] 8.2 Ejecutar `dotnet build` en la solucion/proyectos impactados.
- [x] 8.3 Ejecutar `dotnet test` o justificar skipped explicito si hay bloqueo externo.
- [ ] 8.4 Actualizar `sync.md` con PRs/repos reales impactados.
- [ ] 8.5 Publicar cambios de refinamiento al PR coordinador.
- [ ] 8.6 Cuando el cambio quede implementado y validado, archivar con OpenSpec y cerrar Jira.
