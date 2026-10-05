# SCRUM-411 — Evidencia de pruebas

## Prueba documental estructural

Comando ejecutado:

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~Scrum411DocumentationContractTests" --verbosity minimal
```

Resultado local del 2026-10-05: exit code `0`; 5 superadas, 0 fallidas, 0 omitidas.

La prueba valida:

- inventario explícito de `01-Casos-De-Uso.md`, `02-Secuencia.md`, `03-Estados.md` y `04-Clases.md`;
- existencia de cada archivo y un único bloque Mermaid del tipo declarado;
- estructura soportada de flowchart, sequence, state y class, incluidos participantes, relaciones y bloques alternativos balanceados;
- repositorio/ruta fuente, assembly y tipo;
- propietario exacto, sobrecarga, aridad genérica, parámetros, retorno y nulabilidad mediante reflexión;
- propiedades de resultados/modelos/DTOs y relaciones de implementación de interfaces;
- correspondencia entre marcadores `CODE-REF`/`CODE-TYPE` y `diagram-contract.json`;
- exclusión contra código sólo para identificadores declarados `[EXTERNAL]` y `[CONCEPT]`.

Límite: esta prueba demuestra existencia y correspondencia estructural para el subconjunto Mermaid y los símbolos inventariados. No demuestra por sí sola fidelidad completa del comportamiento, corrección de Mermaid fuera del subconjunto soportado, ejecución HTTP real ni cobertura de todos los casos de uso.

## Integración CI

El perfil `docs` de `.github/workflows/reusable-multirepo-backend-build.yml` incluye `FullyQualifiedName~Scrum411DocumentationContractTests` en el paso `Validate documentation diagrams against compiled code`. La ejecución local pasó; la ejecución remota del workflow sólo puede confirmarse después de publicar el commit y observar GitHub Actions.

El filtro completo usado por ese paso también se ejecutó localmente con `--no-build`: exit code `0`; 25 superadas, 0 fallidas, 0 omitidas.

## Pruebas funcionales existentes

| Comando | Resultado registrado |
|---|---|
| `dotnet build DocuArchiCore.sln --no-restore --verbosity minimal` | Exit 0, 0 errores, 9 warnings preexistentes |
| Filtro `FullyQualifiedName~EditorImageContent` | 26 superadas, 0 fallidas, 0 omitidas |
| Filtro `EditorImageContent|GuardaEditorImage|FullSaveEditorDocument|ResolveEditorDocument` | 42 superadas, 0 fallidas, 0 omitidas |
| Suite completa | Exit 1: 2058 superadas, 6 fallidas ajenas al diff, 20 omitidas |

Los seis fallos completos registrados siguen fuera del alcance: un caso de sincronización de imágenes, dos casos de InitialContent por `HttpContext`, dos de ConsultaPrevia y uno de RespuestaRadicadoAnexo por ruta fuente.

## E2E

`e2e:inventory -- --scope SCRUM-411 --format json` terminó con exit 0 y sin cobertura específica. No se ejecutó el ciclo HTTP por falta de Bearer, tenant/base y fixture reversible autorizados. No se declara E2E como superado.
