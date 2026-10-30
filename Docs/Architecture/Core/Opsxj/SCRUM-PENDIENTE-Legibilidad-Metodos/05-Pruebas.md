# Pruebas y límites de la evidencia

Ejecuciones locales reales con SDK .NET 10, Git y Roslyn. Las pruebas de OPSXJ usan repositorios temporales y dobles para Jira/GitHub; no publican tickets ni PR reales. No son E2E funcionales de Radicación: este cambio modifica exclusivamente herramientas de desarrollo.

| Requisito | Evidencia ejecutable | Resultado |
|---|---|---|
| RQ-01 | `test-opsxj-orchestrate-new-architecture-tasks.ps1` | Artefactos incluyen norma, revisión semántica y traspasos; reejecución conserva refinamiento humano. |
| RQ-02 | `test-code-readability.ps1` | Se ignora método histórico intacto; métodos privados, interfaces, sobrecargas, constructores explícitos/primarios y métodos parciales tienen inventario independiente. CRLF no produce cambios falsos; modificar método hijo no modifica constructor primario. |
| RQ-03 | `test-code-readability.ps1` | Rechaza XML vacío/malformado/duplicado, parámetros erróneos, resumen con fecha/autor o nombre repetido, retorno ausente y Async inconsistente. |
| RQ-04 | `test-code-readability.ps1` | La estructura válida no basta en Verify. Excepción de contrato con motivo vigente permite el nombre impuesto; motivo vacío falla. |
| RQ-05 | `test-opsxj-architecture-review-gate.ps1` | Publicación bloqueada sin revisión semántica o con hash obsoleto aunque HEAD sea vigente; revisión válida permite continuar. Sin fuentes productivas no exige SDK ni evidencia vacía. |
| RQ-05 | Evaluación MSBuild dentro de `test-code-readability.ps1` | Utilidad anidada excluida de Compile, Content, None y EmbeddedResource del host. |

Comandos principales:

```powershell
dotnet build Tools/jira-open/code-readability/CodeReadability.csproj --nologo -v quiet
npm.cmd --prefix Tools/jira-open run opsxj:test-code-readability
npm.cmd --prefix Tools/jira-open run opsxj:test-orchestrate-new-architecture-tasks
npm.cmd --prefix Tools/jira-open run opsxj:test-architecture-review-gate
npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review
npm.cmd --prefix Tools/jira-open test
openspec.cmd validate exigir-legibilidad-metodos-csharp --strict
git diff --check
```

El analizador compila sin errores ni advertencias. La ejecución focal final pasa 29 casos. Los resultados de regresión y hashes de archivos se registran en `implementation-evidence.json` junto a este documento. Una primera ejecución de la suite detectó una dependencia faltante en la extracción AST de la prueba ERR; se corrigió cargando la función nueva, manteniendo la revisión ERR existente.

No se compiló el host y sus repos hermanos: se evaluaron sus entradas MSBuild para comprobar aislamiento de la utilidad. No se ejecutaron APIs ni bases de datos. No existe aprobación de publicación ligada a un commit de esta implementación: los cambios permanecen en el árbol de trabajo. El registro de pruebas no sustituye `architecture-review.json` de una futura publicación.

Límite semántico: las pruebas acreditan selección, estructura, excepciones y vigencia de evidencia. El significado en español, la correspondencia con el código y la validez del motivo de una excepción deben revisarse por una persona/agente; un nombre largo o un XML no vacío pueden seguir siendo incorrectos.

## Extensión de prompt-review — RQ-06

Ejecutado `npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review`: PASS. Incluye 40 casos LEG focales por AST, 27 casos ERR textuales, 21 casos de evidencia ERR y la suite CLI completa. Los seis tipos de omisión LEG producen exit 1 en el comando real; alcance LEG ambiguo conserva MAJOR y exit 0. Las aserciones previas conservan el esquema JSON y su resumen de severidades.

Los casos LEG incluyen funciones nuevas/modificadas, constructores, API backend, verbos obligatorios, ausencia/negación/opcionalidad de cada regla, referencia aislada y palabras clave, parámetros sin correspondencia, summary sin propósito, dispensa contradictoria de XML, documentación/frontend/tooling excluidos, secciones anidadas de ejemplo, bloques de código, ambigüedad, acentos, mayúsculas y CRLF. No se invocan Jira, GitHub, APIs de aplicación ni bases de datos reales.

La suite completa de OPSXJ del apartado anterior corresponde a la implementación inicial. Para esta extensión se ejecutó el conjunto afectado `opsxj:test-prompt-review`, con sus controles ERR incluidos, además de validación estricta OpenSpec y diff sin errores. La evidencia de extensión conserva los hashes previos y registra los actuales por separado.
