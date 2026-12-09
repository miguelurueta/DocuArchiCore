# Validación documental local — DOC-01 a DOC-08

Complementa [la revisión arquitectónica](Skills/backend-architecture-review-skill-draft.md) y [LEG-01 a LEG-08](REGLA-LEGIBILIDAD-METODOS.md). Se aplica al cierre de cambios que adoptan `documentation-local-policy: v1`, después de implementar y actualizar la documentación existente. No añade trabajo a CI ni modifica la lógica de aplicación.

| Regla | Obligación |
|---|---|
| DOC-01 | Inspeccionar código antes de documentar; declarar repositorios y directorios/archivos incluidos. Toda exclusión lleva motivo. Distinguir fuentes documentadas y fuentes de contexto. La cobertura declarada corresponde únicamente a ese alcance. |
| DOC-02 | Registrar diagramas requeridos independientemente de los encontrados: cuatro canónicos y adicionales del cambio. Eliminar archivo y entrada del contrato debe fallar igualmente. Conservar estructura documental existente. |
| DOC-03 | Usar `code_`, `external_` y `concept_`, con sufijos `[code]`, `[external]`, `[concept]`. Todo código resuelve contra símbolos reales; actores externos/conceptos requieren motivo explícito. No usar categorías conceptuales para ocultar código. |
| DOC-04 | Contrastar inventario, clases/interfaces, implementaciones, constructores, métodos privados/públicos, funciones locales, propiedades y campos contra Roslyn. Identificar propietario, sobrecarga, parámetros/tipos y retorno. Las llamadas de secuencia muestran firma exacta. Tipos sin resolver o preprocesador no revisado bloquean. |
| DOC-05 | La tabla incluye Repo, Tipo, Ruta relativa, Clase/interfaz, Nombre exacto, Parámetros/tipos, Retorno, Descripción y Dependencias. Usar No aplica explícito. Las propiedades muestran tipo, atributos y obligatoriedad declarada. `DeclaredRequired` no demuestra obligatoriedad funcional: revisar validadores, binding y configuración global. |
| DOC-06 | Documentar casos de uso con actores, precondiciones, principal, alternativas, errores y resultados, vinculados a símbolos existentes. Endpoints con verbo/ruta y autorización declarada deben relacionarse con casos y DTOs. Revisar explícitamente autorización global, validaciones y DTOs no visibles en firmas/atributos; no inferirlos ni inventarlos. |
| DOC-07 | Ejecutar la prueba local y corregir hallazgos antes de publicar. Reutilizar PASS solo con hashes idénticos de fuentes, contexto, referencias, documentos, contratos y validadores. Registrar revisor y revisión del comportamiento ligada a sourceDigest. Pendientes impiden emitir PASS completo. Exportar un inventario candidato no es validar. |
| DOC-08 | Registrar comando, resultado, alcance, exclusiones y reporte. La prueba acredita correspondencia estructural y consistencia documental; no prueba fidelidad completa del comportamiento ni totalidad de casos de uso. Preservar CI y pruebas funcionales existentes. |

## Dos contratos y un resultado local

`openspec/changes/<cambio>/local-documentation.json` identifica las carpetas a validar:

```json
{
  "schemaVersion": 1,
  "scopes": ["Docs/<Dominio>/<Componente>/Core/SCRUM-000-asunto/documentation-local.json"]
}
```

Solo tooling/contexto sin código productivo ni documentación funcional de módulo admite `notApplicable: {"kind":"tooling", "reason":"Motivo concreto"}` en lugar de scopes. El gate lo contrasta con cambios reales. No es una dispensa general de documentación.

En cada carpeta, `documentation-local.json` configura el alcance:

```json
{
  "schemaVersion": 1,
  "repositories": [{
    "name": "MiApp.Services",
    "include": ["Service/<Modulo>"],
    "exclude": [{"path":"Service/<Modulo>/Generados", "reason":"Código generado fuera del alcance documentado"}],
    "context": [], "references": [], "globalUsings": [], "defines": []
  }],
  "contract": "diagram-contract.json",
  "inventory": "04-Funciones.md",
  "useCaseDocument": "02-Modelo-De-Requerimientos.md",
  "requiredUseCases": ["UC-01"],
  "requiredDocuments": ["04-Funciones.md", "02-Modelo-De-Requerimientos.md"],
  "requiredDiagrams": []
}
```

`include`/`context` admiten rutas relativas de archivos o directorios, sin globs. Las referencias son DLL locales relativas al repositorio: se deben proporcionar las necesarias cuando los tipos no se resuelven. No hay restore/build de proyectos de aplicación ni instalación automática de dependencias. Los cuatro diagramas canónicos se exigen aunque requiredDiagrams esté vacío; ese arreglo solo agrega diagramas.

`diagram-contract.json` conserva la convención del validador Mermaid existente: symbols, diagrams, relations. Agrega useCases y review (`reviewedBy`, `reviewedAtUtc`, `sourceDigest`, `explanation`, `pending`). El inventario semántico se obtiene independientemente y debe coincidir con todos los símbolos del contrato y filas de tabla. Los endpoints incorporan revisión de autorización/validaciones y DTOs. El ejemplo ejecutable de este cambio muestra el formato completo.

## Ejecución

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/<ruta>/documentation-local.json
```

Las rutas de este comando son relativas al coordinador. `-RepoMapPath` acepta un JSON nombre/ruta absoluta para worktrees o repositorios no adyacentes. En publish se obtienen los checkouts reales del cambio automáticamente. `docs-review` también ejecuta este control cuando la carpeta contiene el contrato y resuelve worktrees de cambios activos identificables.

Para preparar el contrato sin inventar firmas, asegurar los archivos documentales y un `diagram-contract.json` inicial, ejecutar el mismo comando con `-ExportPath .tmp/inventario-candidato.json`, revisar el resultado y completar descripciones, diagramas, casos y revisión. Estado `inventory` no es PASS. Para reanalizar sin usar caché: `-Refresh`.

Reportes ignorados: `Tools/jira-open/.opsxj/local-documentation/`. Al reutilizar un reporte, `cached: true`; las fuentes se vuelven a hashear y se muestran los HEAD actuales, aunque no se repitan Roslyn/Mermaid. La revisión inicial permanece ligada al contenido. Cambios anteriores sin marcador conservan el flujo previo.

## Límites de v1

Mermaid `sequence`, `class`, `flowchart` y `state` con el subconjunto explícito del validador existente. `state` admite `stateDiagram-v2` plano, estados declarados con etiqueta e inicio/fin `[*]`; rechaza estados implícitos sin clasificar y estados compuestos no soportados. Los casos de uso pueden representarse en `flowchart` con elipses `(["etiqueta"])` y actores externos explícitos. PlantUML/otros formatos requieren adaptador; no se declaran validados por encontrar una etiqueta. Endpoints de controladores con atributos HttpGet/Post/Put/Delete/Patch/Head/Options y Route; Minimal APIs y selectores no soportados producen diagnóstico, no una ruta inventada. Los atributos y nullabilidad no prueban validaciones de negocio, binding completo ni políticas globales.

No se ejecuta la aplicación, no se lee la base de datos ni se demuestra el comportamiento con estos contratos. La revisión semántica debe identificar limitaciones y pendientes del alcance; no declarar cobertura completa del repositorio.
