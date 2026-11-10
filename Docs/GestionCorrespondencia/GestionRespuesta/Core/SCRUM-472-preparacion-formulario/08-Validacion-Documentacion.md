# Validación estructural de documentación — SCRUM-472

## Alcance y convención

El manifiesto [review-scope.json](review-scope.json) delimita 25 archivos de API, Services, Repository, DTOs y Models. Cada entrada indica revisión completa o frontera seleccionada por tipos/métodos. El [inventario técnico](07-Inventario-Tecnico.md) incluye los símbolos declarados dentro de esas fronteras; no atribuye una auditoría completa a todos los repositorios. React se revisa como consumidor externo legacy; sus referencias manuales y límites están en el documento frontend.

- `code_...`, etiqueta `[code]`: clase, interfaz, record o enum real; nombre completo, repositorio y archivo en `diagram-contract.json`. Resolución semántica Roslyn obligatoria.
- `external_...`, etiqueta `[external]`: actor o sistema externo. No representa una clase y queda excluido únicamente de la resolución contra C#.
- `concept_...`, etiqueta `[concept]`: caso de uso, estado observable o decisión. No se presenta como enum o implementación. Excluido únicamente de resolución contra C#.

Todos los nodos deben declararse y clasificarse. Mermaid analiza también los nodos implícitos, para impedir referencias escondidas sin clasificación. Cada llamada de secuencia está enlazada al símbolo de un método concreto, su propietario, parámetros con nombres/tipos/defaults y retorno. Las sobrecargas tienen identidades distintas. Las devoluciones conceptuales se rotulan como tales; el retorno C# figura en la firma de cada llamada. Los genéricos son tipos C#, no nuevos componentes.

## Inventario requerido de diagramas

La lista está fijada en la prueba C# y debe coincidir exactamente con el manifiesto; no se limita a recorrer archivos encontrados.

| Archivo relativo a esta carpeta | Propósito |
|---|---|
| `Diagramas/01-Casos-De-Uso.md` | GET y alternativas implementadas UC-01 a UC-08. |
| `Diagramas/02-Secuencia.md` | Participantes reales y firmas exactas. |
| `Diagramas/03-Estados.md` | Estados HTTP/conceptuales; sin inventar una máquina React. |
| `Diagramas/04-Clases.md` | Interfaces, implementaciones y dependencias de constructor. |
| `Diagramas/05-Lecturas-Y-Diagnostico.md` | Lecturas y conservación de causa. |
| `Diagramas/06-Composicion.md` | Registros Scoped y filtros OpenAPI. |

Cada diagrama enumera las fuentes que lo respaldan. Las relaciones `implements` y `constructor` se verifican contra Roslyn. La composición DI y el comportamiento de las condiciones se revisaron leyendo las fuentes; el test no demuestra automáticamente la semántica de todas las flechas.

## Infraestructura y ejecución

Se reutilizan `tests/TramiteDiasVencimiento.Tests`, xUnit, el SDK fijado por `global.json` y `Tools/documentation-tests` con Mermaid/jsdom y lockfile existente. Roslyn proviene del SDK, sin una nueva dependencia NuGet. El test compara símbolos semánticos con el manifiesto completo y verifica su presencia en el inventario. Comprueba fuentes, propietarios, sobrecargas, firmas, tipos, anotaciones y referencias de los diagramas. No se resuelve código con búsquedas de texto; las comprobaciones textuales adicionales solo vinculan documentación con los símbolos ya resueltos.

Desde la raíz Core, con los repositorios hermanos en el directorio padre:

```powershell
npm.cmd --prefix Tools/documentation-tests ci --ignore-scripts --no-audit --no-fund
npm.cmd --prefix Tools/documentation-tests test
dotnet restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --locked-mode --configfile NuGet.config
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~Scrum472DocumentationContractTests
```

CI ejecuta el test sobre la documentación del head presentado y el código satélite reconstruido de forma inmutable mediante `SCRUM472_DOC_SATELLITE_ROOT` y `-p:SatelliteRoot`. No usa un directorio de desarrollo arbitrario. El paso se incorpora al workflow reusable existente en perfiles backend/docs.

`SCRUM472_DOC_EXPORT=1` es exclusivamente una herramienta local de generación de candidato para revisión: exporta símbolos y falla intencionalmente. No puede acreditar un PASS. El manifiesto se mantiene versionado y una firma nueva o modificada requiere revisión explícita, sin regeneración automática en CI.

Las pruebas negativas fuerzan errores de propietario, parámetros, retorno, archivo y tipo inexistente; otra prueba semántica distingue sobrecargas de igual aridad y pertenencia de funciones locales. Los fixtures Node comprueban diagrama faltante, sintaxis inválida, firma alterada, propietario incorrecto y nodos implícitos. Los errores identifican archivo, símbolo y motivo.

Resultados de esta ejecución: [evidencia de revisión](Evidencias/13-Revision-Documentacion.json). No confundirlos con ejecuciones funcionales históricas de esta carpeta.

## Límites de la prueba

Esta prueba valida existencia, sintaxis y correspondencia estructural. No demuestra por sí sola fidelidad completa del comportamiento ni cobertura de todos los casos de uso. No acredita la UI React, operación de correo, firma, confirmación, autenticación del host en cada ambiente, atomicidad entre lecturas o esquema Production. Las dependencias excluidas del inventario exhaustivo están enumeradas en `review-scope.json` y `07-Inventario-Tecnico.md`. ERR-01 a ERR-08 no implican rediseño de APIs aquí: esta corrección solo modifica documentación, pruebas documentales y CI; conserva los contratos y evidencias históricas existentes.

## Mantenimiento por SCRUM-499

Se contrastaron las firmas, las dependencias y la autorización vigentes: responsable operativo y asignación Workflow. El alcance se amplía a las dos interfaces lectoras reutilizadas. Resultado local: 9 pruebas correctas, 0 fallidas y 0 omitidas; 379 símbolos en 25 fuentes y seis diagramas. La evidencia de esta revisión se conserva en [SCRUM-499, evidencia 21](../../../../Workflow/Terminar/Core/SCRUM-499-continuidad-autorizacion-gestion-preparacion/Evidencias/21-Mantenimiento-Contrato-Documental-Preparacion.json), separada de los resultados históricos de esta carpeta.
