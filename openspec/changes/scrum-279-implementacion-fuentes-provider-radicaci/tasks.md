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

- [x] 3.1 Inventariar repositorios modernos existentes que puedan reutilizarse.
- [x] 3.2 Inventariar modelos internos existentes para expediente, documento origen, gabinete y TRD.
- [x] 3.3 Confirmar tablas/columnas reales antes de implementar lecturas nuevas.
- [x] 3.4 Si no se conoce estructura real de expediente, detener e informar falta de estructura.
- [x] 3.5 Definir matriz final de repositorios/adaptadores a crear, reutilizar o descartar.

## 4. Models

- [x] 4.1 Crear modelos internos de resultados bajo `MiApp.Models/Models/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/`.
- [x] 4.2 Modelar `Found`, `NotFound`, warnings y technical error sin DTOs HTTP.
- [x] 4.3 Modelar campos TRD heredables sin autoridad sobre tipo documental.
- [x] 4.4 Validar que `MiApp.Models` no agregue dependencia nueva indebida.

## 5. Repository

- [x] 5.1 Crear solo repositorios/adaptadores necesarios bajo ruta canonica decidida.
- [x] 5.2 Usar `DapperCrudEngine + QueryOptions` en todo repository nuevo o ajustado.
- [x] 5.3 Validar metadata antes de leer tablas dinamicas.
- [x] 5.4 Parametrizar `IdImagen`, `Radicado`, `IdTareaWorkflow` y valores de entrada.
- [x] 5.5 Diferenciar NotFound de error tecnico.
- [x] 5.6 No retornar `AppResponses<T>` desde repositories.
- [x] 5.7 No implementar reglas de precedencia en repositories.

## 6. Services

- [x] 6.1 Crear servicio de fuentes RADICACION bajo `MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/Radicacion/`.
- [x] 6.2 Implementar prioridad expediente -> documento origen -> seed fallback permitido.
- [x] 6.3 Validar que documento origen no sobrescriba `ID_TIPODOCUMENTO` ni `TIPODOCUMENTO`.
- [x] 6.4 Agregar runtime validation para resultados inconsistentes.
- [x] 6.5 Agregar warnings funcionales no bloqueantes.
- [x] 6.6 Mantener provider futuro desacoplado de SQL/repositories.

## 7. Dependency Injection

- [x] 7.1 Registrar servicios/repositorios nuevos en `DocuArchi.Api/Infrastructure/DependencyInjection/StorageServiceCollectionExtensions.cs`.
- [x] 7.2 No agregar registros concretos nuevos directamente en `Program.cs`.
- [x] 7.3 Agregar prueba de resolucion DI si se agregan interfaces nuevas.

## 8. Documentacion Tecnica

- [x] 8.1 Crear documentacion en `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-279-fuentes-provider-radicacion/`.
- [x] 8.2 Crear `01-Resumen.md`.
- [x] 8.3 Crear `02-Cambios-Tecnicos.md`.
- [x] 8.4 Crear `03-Funciones.md`.
- [x] 8.5 Crear `04-Contratos.md`.
- [x] 8.6 Crear `05-Pruebas.md`.
- [x] 8.7 Crear `06-Observabilidad.md`.
- [x] 8.8 Crear `07-Riesgos-SQL-Dinamico.md`.
- [x] 8.9 Actualizar documentacion arquitectonica existente de Cabinet Index Providers si cambia una regla general.

## 9. Pruebas

- [x] 9.1 Ejecutar `openspec.cmd validate scrum-279-implementacion-fuentes-provider-radicaci --strict`.
- [x] 9.2 Ejecutar `dotnet build DocuArchiCore.sln`.
- [x] 9.3 Ejecutar tests unitarios/focales de fuentes RADICACION.
- [x] 9.4 Ejecutar tests de seguridad para tabla dinamica.
- [x] 9.5 Ejecutar tests repository con fake/mock sin tocar DB real cuando aplique.
- [x] 9.6 Ejecutar tests DI si se agregan registros nuevos.
- [x] 9.7 Documentar E2E no ejecutado si el cambio se limita a fuentes internas; ejecutar E2E si se toca API o flujo StorageEngineV2 end-to-end.

## 10. Revision Arquitectonica Antes De Publish

- [x] 10.1 Ejecutar revision contra backend-architecture-review.
- [x] 10.2 Registrar evidencia ligada al commit HEAD en `architecture-review.json`.
- [x] 10.3 Corregir hallazgos bloqueantes antes de `opsxj:orchestrate:publish`.

## 11. Publicacion

- [x] 11.1 Ejecutar `opsxj:orchestrate:publish` solo con revision arquitectonica aprobada y vigente.
- [x] 11.2 Entregar archivos modificados, pruebas ejecutadas, documentacion actualizada y riesgos residuales.
