## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-279 y confirmar alcance.
- [x] 1.2 Leer el prompt fuente `PROMPT-02-repositorios-fuentes-radicacion.md`.
- [x] 1.3 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 1.4 Revisar referencias OPSXJ backend rules.
- [x] 1.5 Hacer busqueda focal de codigo moderno relacionado con Radicacion, gabinete, expediente, `DapperCrudEngine`, `QueryOptions` e `IStorageGabineteMetadataProvider`.
- [x] 1.6 Confirmar que el cambio es implementacion backend interna, no API nueva.

## 2. Especificacion

- [x] 2.1 Refinar `proposal.md` con alcance real, no-alcance y estrategia multi-repo.
- [x] 2.2 Refinar `design.md` con rutas canonicas, flujo, seguridad de tabla dinamica y PR plan.
- [x] 2.3 Completar `specs/jira-scrum-279/spec.md` con requisitos finales y escenarios testables.
- [x] 2.4 Incluir referencia explicita a `openspec/context/OPSXJ_BACKEND_RULES.md`.

## 3. Analisis De Implementacion Previo

- [ ] 3.1 Inventariar repositorios modernos existentes que puedan reutilizarse.
- [ ] 3.2 Inventariar modelos internos existentes para expediente, documento origen, gabinete y TRD.
- [ ] 3.3 Confirmar tablas/columnas reales antes de implementar lecturas nuevas.
- [ ] 3.4 Si no se conoce estructura real de expediente, detener e informar falta de estructura.
- [ ] 3.5 Definir matriz final de repositorios/adaptadores a crear, reutilizar o descartar.

## 4. Models

- [ ] 4.1 Crear modelos internos de resultados bajo `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/`.
- [ ] 4.2 Modelar `Found`, `NotFound`, warnings y technical error sin DTOs HTTP.
- [ ] 4.3 Modelar campos TRD heredables sin autoridad sobre tipo documental.
- [ ] 4.4 Validar que `MiApp.Models` no agregue dependencia nueva indebida.

## 5. Repository

- [ ] 5.1 Crear solo repositorios/adaptadores necesarios bajo ruta canonica decidida.
- [ ] 5.2 Usar `DapperCrudEngine + QueryOptions` en todo repository nuevo o ajustado.
- [ ] 5.3 Validar metadata antes de leer tablas dinamicas.
- [ ] 5.4 Parametrizar `IdImagen`, `Radicado`, `IdTareaWorkflow` y valores de entrada.
- [ ] 5.5 Diferenciar NotFound de error tecnico.
- [ ] 5.6 No retornar `AppResponses<T>` desde repositories.
- [ ] 5.7 No implementar reglas de precedencia en repositories.

## 6. Services

- [ ] 6.1 Crear servicio de fuentes RADICACION bajo `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/`.
- [ ] 6.2 Implementar prioridad expediente -> documento origen -> seed fallback permitido.
- [ ] 6.3 Validar que documento origen no sobrescriba `ID_TIPODOCUMENTO` ni `TIPODOCUMENTO`.
- [ ] 6.4 Agregar runtime validation para resultados inconsistentes.
- [ ] 6.5 Agregar warnings funcionales no bloqueantes.
- [ ] 6.6 Mantener provider futuro desacoplado de SQL/repositories.

## 7. Dependency Injection

- [ ] 7.1 Registrar servicios/repositorios nuevos en `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- [ ] 7.2 No agregar registros concretos nuevos directamente en `Program.cs`.
- [ ] 7.3 Agregar prueba de resolucion DI si se agregan interfaces nuevas.

## 8. Documentacion Tecnica

- [ ] 8.1 Crear documentacion en `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-279-fuentes-provider-radicacion/`.
- [ ] 8.2 Crear `01-Resumen.md`.
- [ ] 8.3 Crear `02-Cambios-Tecnicos.md`.
- [ ] 8.4 Crear `03-Funciones.md`.
- [ ] 8.5 Crear `04-Contratos.md`.
- [ ] 8.6 Crear `05-Pruebas.md`.
- [ ] 8.7 Crear `06-Observabilidad.md`.
- [ ] 8.8 Crear `07-Riesgos-SQL-Dinamico.md`.
- [ ] 8.9 Actualizar documentacion arquitectonica existente de Cabinet Index Providers si cambia una regla general.

## 9. Pruebas

- [ ] 9.1 Ejecutar `openspec.cmd validate scrum-279-implementacion-fuentes-provider-radicaci --strict`.
- [ ] 9.2 Ejecutar `dotnet build DocuArchiCore.sln`.
- [ ] 9.3 Ejecutar tests unitarios/focales de fuentes RADICACION.
- [ ] 9.4 Ejecutar tests de seguridad para tabla dinamica.
- [ ] 9.5 Ejecutar tests repository con fake/mock sin tocar DB real cuando aplique.
- [ ] 9.6 Ejecutar tests DI si se agregan registros nuevos.
- [ ] 9.7 Documentar E2E no ejecutado si el cambio se limita a fuentes internas; ejecutar E2E si se toca API o flujo StorageEngineV2 end-to-end.

## 10. Revision Arquitectonica Antes De Publish

- [ ] 10.1 Ejecutar revision contra backend-architecture-review.
- [ ] 10.2 Registrar evidencia ligada al commit HEAD en `architecture-review.json`.
- [ ] 10.3 Corregir hallazgos bloqueantes antes de `opsxj:orchestrate:publish`.

## 11. Publicacion

- [ ] 11.1 Ejecutar `opsxj:orchestrate:publish` solo con revision arquitectonica aprobada y vigente.
- [ ] 11.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
