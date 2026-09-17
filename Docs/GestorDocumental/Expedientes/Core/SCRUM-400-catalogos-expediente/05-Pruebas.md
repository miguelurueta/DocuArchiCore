# Pruebas

## Evidencia local ejecutada

- `dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore`: aprobado, 0 errores, 1 advertencia NU1903 preexistente.
- `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~ExpedienteCreateModelTests`: 6 aprobadas, 0 fallidas, 0 omitidas.
- `node --check Tools/e2e-agent/test/scrum400ExpedienteCreateModel.live.e2e.test.js`: aprobado.
- inventario E2E: aprobado; confirmó ausencia previa de cobertura específica y justificó el nuevo escenario.

## E2E real

Runner: `powershell -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum400-real.ps1`.

Reutiliza los perfiles `instrumentosManager` e `instrumentosOrganigrama` de `config.local.json` y las variables comunes `E2E_INSTRUMENTOS_MANAGER_USER`, `E2E_INSTRUMENTOS_MANAGER_PASSWORD`, `E2E_INSTRUMENTOS_ORGANIGRAMA_USER` y `E2E_INSTRUMENTOS_ORGANIGRAMA_PASSWORD`. También acepta los parámetros reutilizables `-Port`, `-ApiRoot` y `-TimeoutSeconds`. Igual que SCRUM-396/397, en ejecución TTY propone `LUZ.AGUILERA` y `carolina.cruz` y captura únicamente las contraseñas como `SecureString`; si las variables ya existen, no pregunta.

El runner compila la API integrada en salida aislada, la inicia en una ventana oculta, espera Swagger, autentica contra el endpoint real, ejecuta todos los endpoints SCRUM-400, valida 400/401-403, alcance, límite 20 y ausencia de precarga masiva, genera `summary.json` y `report.html`, apaga la API y elimina la contraseña del proceso.

## Resultado E2E real

Ejecución final reforzada aprobada el 2026-09-17T13:05:44Z, sin `skip`: 1 prueba aprobada, 0 fallidas, 0 omitidas; duración total reportada por Node de 100.568,8701 ms. La compilación integrada terminó con 0 errores. La prueba comparó fila por fila —no solo cantidades— las respuestas con MySQL real para tipos de expediente, tipos de unidad documental, unidades de conservación, fondos, ciclos, organigramas, instrumentos, áreas y responsables, incluyendo identificadores, valores, estados, relaciones, orden y transformaciones del DTO.

| Escenario | HTTP | Resultado real |
|---|---:|---|
| create-model | 200 | contrato agregado con 10 propiedades; 5 tipos de expediente, 2 tipos de unidad documental, 1 unidad de conservación, 1 fondo, 1 ciclo, 1 organigrama, 0 áreas iniciales y 5 instrumentos |
| tipos-expediente | 200 | 5 elementos; coincidencia de cantidad con MySQL |
| fondos | 200 | 1 elemento; coincidencia de cantidad con MySQL |
| ciclos | 200 | 1 elemento; coincidencia de cantidad con MySQL |
| unidades-conservacion | 200 | 1 elemento; coincidencia de cantidad con MySQL |
| tipos-unidad-documental | 200 | 2 elementos |
| organigramas | 200 | 1 elemento visible |
| áreas del organigrama | 200 | 6 elementos, todos con el organigrama solicitado |
| organigramaId=0 | 400 | `ORGANIGRAMA_ID_INVALID` |
| texto responsable de 2 caracteres | 400 | `RESPONSABLE_SEARCH_TEXT_INVALID` |
| responsables con limit=999 | 200 | 15 coincidencias; no excede el máximo servidor de 20 |
| sin JWT | 401 | rechazado por autenticación |
| usuario sin `gd.exp.registrar` | 403 | `EXPEDIENTE_CREATE_FORBIDDEN` |

La prueba también verificó que `create-model` no contenga `responsables`, `series` ni `subseries`. Cada respuesta aplicable incluyó `meta.requestId`.

Evidencia sanitizada: `Tools/e2e-agent/reports/scrum-400-expediente-create-model-live/summary.json` y `report.html`. Solo conserva estados, duraciones, requestId, cantidades, nombres de propiedades y códigos funcionales. La inspección confirmó que no contiene contraseñas, JWT, cadenas de conexión ni valores de identificación; `identificacion` aparece únicamente como nombre de propiedad del contrato.

## Prueba automática de documentación

Comando ejecutado:

`dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --configuration Release --no-restore --filter FullyQualifiedName~Scrum400DocumentationContractTests --verbosity minimal`

Resultado: 4 aprobadas, 0 fallidas, 0 omitidas, duración de pruebas 60 ms. La compilación mostró advertencias preexistentes, incluida NU1903, pero ningún error.

Filtro documental completo equivalente al CI (`InstrumentosArchivisticosDocumentationContractTests`, `Scrum400DocumentationContractTests` y `Scrum406AutocompleteDocumentationContractTests`): 12 aprobadas, 0 fallidas, 0 omitidas, duración 69 ms.

La prueba usa `Diagramas/diagram-contract.json` como inventario explícito de los cuatro diagramas requeridos. Mediante reflexión sobre los assemblies compilados valida tipos, propiedades, propietarios de métodos, parámetros, nulabilidad, retornos y sobrecargas; también verifica archivos fuente, notación textual, cajas del flujo, rutas HTTP, verbos GET y `[Authorize]`. El workflow `.github/workflows/reusable-multirepo-backend-build.yml` incluye `Scrum400DocumentationContractTests` en el perfil `docs`.

Limitación: esta prueba demuestra existencia y correspondencia estructural. No demuestra por sí sola la fidelidad semántica completa del comportamiento ni que todos los casos de uso posibles estén cubiertos. Esa fidelidad se complementa con revisión contra código, pruebas focales y la E2E real contra MySQL.
