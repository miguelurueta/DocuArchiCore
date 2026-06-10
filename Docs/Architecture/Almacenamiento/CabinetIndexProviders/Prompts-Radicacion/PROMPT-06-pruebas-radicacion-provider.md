# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - PRUEBAS ENTERPRISE RADICACION CABINET INDEX PROVIDER

# ENTERPRISE FINAL - Unit + Integration Boundary + Regression + Runtime Validation

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- Testing Enterprise
- StorageEngineV2
- Cabinet Index Providers
- Dynamic Cabinets
- xUnit/NUnit segun repo
- Mocks/Fakes
- Regression Testing
- Observabilidad verificable
- Documentacion Tecnica

## CONTEXTO

Los tickets previos implementan:

```text
RequestIndexSeed
Radicacion source repositories
RadicacionCabinetIndexProvider
CabinetIndexMergeService
Radicacion service integration
```

Este ticket no implementa funcionalidad nueva. Solo prueba, endurece y documenta.

El repositorio ya contiene herramienta E2E tecnica:

```text
Tools/e2e-agent/
```

Documentacion existente:

```text
Tools/e2e-agent/README.md
Tools/e2e-agent/docs/ALMACENAMIENTO_DOCUMENTAL.md
Tools/e2e-agent/docs/CONFIGURACION.md
Tools/e2e-agent/docs/LOAD_TESTING.md
```

Fixtures existentes de almacenamiento:

```text
Tools/e2e-agent/fixtures/scrum-250-almacenamiento-trd-expediente-anexo.inputs.json
Tools/e2e-agent/fixtures/scrum-250-almacenamiento-sin-trd-exp-unidad-sin-anexo.inputs.json
Tools/e2e-agent/fixtures/scrum-250-almacenamiento-anexo-sin-trd-exp-unidad.inputs.json
Tools/e2e-agent/fixtures/scrum-243-almacenamiento-contabil.inputs.json
Tools/e2e-agent/fixtures/scrum-243-almacenamiento-workflow.inputs.json
Tools/e2e-agent/fixtures/files/small.pdf
```

## OBJETIVO

Crear pruebas suficientes para garantizar:

```text
prioridad expediente -> documento origen -> seed
tipo documental frontend-owned
provider no transaccional
servicio RADICACION resuelve antes de invocar almacenamiento
E2E almacenamiento con e2e-agent
no regression
warnings no bloqueantes
fail-fast controlado
```

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar comportamiento productivo para hacer pasar pruebas;
- usar base productiva;
- depender de orden accidental de diccionarios;
- probar solo ausencia de excepciones;
- abrir transacciones reales en unit tests;
- llamar APIs externas;
- modificar controllers;
- modificar endpoints;
- modificar upload temporal.

OBLIGATORIO:

- validar campos efectivos por nombre fisico/logico;
- validar ownership de tipo documental;
- validar cantidad de ejecuciones de `BuildAsync`;
- validar que warnings queden registrados;
- validar fail-fast;
- validar no regression;
- usar `Tools/e2e-agent` para pruebas E2E HTTP cuando aplique;
- ejecutar primero `flow:dry` antes de cualquier prueba mutante;
- usar fixtures controlados y documentar si el caso requiere datos reales del ambiente;
- generar reportes E2E y referenciarlos en la documentacion del ticket.

## ESTRUCTURA AFECTADA

Tests:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/
tests/TramiteDiasVencimiento.Tests/StorageEngine/Radicacion/
```

Si no existe estructura equivalente, crear la minima consistente con el repo.

E2E:

```text
Tools/e2e-agent/
Tools/e2e-agent/fixtures/
Tools/e2e-agent/reports/
```

Docs:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

## MATRIZ DE PRUEBAS OBLIGATORIA

### Provider - expediente

1. Con expediente relacionado retorna `ID_AREA`.
2. Con expediente relacionado retorna `ID_SERIE`.
3. Con expediente relacionado retorna `ID_SUB_SERIE`.
4. Con expediente relacionado retorna nombres de area/serie/subserie.
5. Con expediente no consulta documento origen.
6. Con expediente conserva `ID_TIPODOCUMENTO` del frontend.
7. Con expediente conserva `TIPODOCUMENTO` del frontend.

### Provider - documento origen fallback

8. Sin expediente consulta documento origen.
9. Documento origen retorna TRD heredable.
10. Documento origen con `ID_TIPODOCUMENTO` distinto no sobrescribe.
11. Documento origen con `TIPODOCUMENTO` distinto no sobrescribe.
12. Diferencia de tipo documental genera warning.
13. Documento origen no encontrado usa seed permitido.

### Seed frontend

14. Seed completa faltantes permitidos.
15. Seed sin tipo documental obligatorio falla.
16. Seed con campos duplicados falla o normaliza por politica.
17. Seed null falla controlado cuando provider lo requiere.

### Merge

18. `FrontendOwned` gana sobre provider.
19. `ProviderOwnedWhenSourceExists` gana cuando provider trae valor.
20. `SeedFallback` gana cuando provider no trae valor.
21. Campo obligatorio vacio falla.
22. Duplicado fisico falla controlado.

### Servicio RADICACION

23. El servicio RADICACION construye `StorageContext`.
24. Resolucion ocurre antes de invocar el flujo de almacenamiento.
25. `BuildAsync` se ejecuta una sola vez.
26. ValidationService se ejecuta despues de merge.
27. El flujo de almacenamiento recibe campos efectivos en `StorageContext`.
28. Los coordinadores posteriores no ejecutan provider ni recalculan indices.

### Fail-fast

29. Policy not found detiene flujo.
30. Policy ambiguous detiene flujo.
31. Provider not found detiene flujo.
32. Parameters invalid detiene flujo.
33. Resolution null detiene flujo.
34. Validation invalid detiene flujo.

### Regression

35. Controller no cambia.
36. Endpoints no cambian.
37. Upload temporal no cambia.
38. Fuente request-only sigue funcionando.
39. Swagger no pierde rutas existentes.

### Observabilidad

40. Warning no bloquea.
41. Warning queda registrado.
42. Error queda registrado con provider/cabinet/requestId.
43. Logs incluyen fieldsResolved y warningsCount.

### E2E con Tools/e2e-agent

44. `list:apis` descubre endpoints de almacenamiento.
45. `flow:dry --target almacenamiento` planea el flujo sin ejecutar mutaciones.
46. `flow:auto --target almacenamiento` ejecuta flujo con fixture controlado cuando se habilita `--allow-mutations`.
47. Caso con expediente/TRD valida que el API acepte payload con `Trd` y `Expediente`.
48. Caso sin expediente valida fallback o rechazo controlado segun regla del ambiente.
49. Caso negativo valida `IdTipoDocumento` faltante o invalido como `client_validation_failed` o `business_or_validation`.
50. Reporte HTML/JSON queda generado en `Tools/e2e-agent/reports/`.

## FAKES Y MOCKS

Crear fakes para:

```text
IRadicacionCabinetIndexSourceRepository
IStorageCabinetIndexProvider
StorageCabinetIndexPolicyResolver o interfaz equivalente
StorageCabinetIndexProviderResolver o interfaz equivalente
ICabinetIndexValidationService
RadicacionService spy
ExistingStorageFlow spy o facade equivalente
```

No usar mocks fragiles sobre detalles privados si se puede validar por contrato publico.

## E2E AGENT OBLIGATORIO

Antes de ejecutar pruebas mutantes:

```powershell
npm.cmd --prefix Tools/e2e-agent test
npm.cmd --prefix Tools/e2e-agent run list:apis -- --target almacenamiento
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento
```

Para ejecutar flujo real con fixture controlado:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-250-almacenamiento-trd-expediente-anexo.inputs.json --fixture smallPdf --chunk-size 100 --allow-mutations
```

Para casos negativos:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:negative -- --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-250-almacenamiento-trd-expediente-anexo.inputs.json --allow-mutations
```

Reglas:

```text
No ejecutar `--allow-mutations` contra ambiente productivo.
No crear datos permanentes sin fixture disposable.
Si el ambiente no tiene expediente/gabinete/TRD requeridos, documentar como blocked_by_environment.
El E2E valida contrato HTTP y comportamiento integrado; no reemplaza unit tests de provider/merge.
```

## DATOS DE PRUEBA MINIMOS

Seed:

```text
IdTipoDocumento = 15
NombreTipoDocumento = "Contrato"
```

Expediente:

```text
IdArea = 10
IdSerie = 20
IdSubSerie = 30
NombreArea = "Juridica"
NombreSerie = "Contratos"
NombreSubSerie = "Prestacion Servicios"
```

Documento origen conflictivo:

```text
IdArea = 11
IdSerie = 21
IdSubSerie = 31
IdTipoDocumento = 99
TipoDocumento = "Otro tipo"
```

Resultado esperado cuando no hay expediente:

```text
IdArea = 11
IdSerie = 21
IdSubSerie = 31
IdTipoDocumento = 15
TipoDocumento = "Contrato"
warning = document type ignored from documento origen
```

## CRITERIOS DE ACEPTACION

- Matriz minima cubierta.
- Tests verifican prioridad TRD.
- Tests verifican frontend-owned document type.
- Tests verifican resolucion antes de invocar almacenamiento desde RADICACION.
- Tests E2E con `Tools/e2e-agent` documentados o ejecutados en dry-run si faltan datos de ambiente.
- Tests verifican no regression.
- Tests verdes.
- Documentacion de pruebas creada.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
01-Plan-Pruebas.md
02-Matriz-Casos.md
03-Fakes-Mocks.md
04-E2E-Agent.md
05-Resultados.md
06-Changelog.md
```

## INSTRUCCION FINAL

Implementar la suite de pruebas enterprise para RADICACION Cabinet Index Provider, cubriendo prioridad de fuentes, ownership de tipo documental, merge, integracion acotada del servicio RADICACION, fail-fast, warnings, regresion de endpoints/upload y validacion E2E con `Tools/e2e-agent`.
