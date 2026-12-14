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

## Calidad obligatoria para cambios nuevos: radiografia-v1

`opsxj:orchestrate:new` genera desde esta revisión el marcador `documentation-radiography-policy: v1` junto con `documentation-local-policy: v1` en `design.md`. Cada scope debe declarar `"qualityPolicy": "radiografia-v1"` en su `documentation-local.json`. El gate de publicación rechaza su omisión y ejecuta el validador local. La revisión inicial sigue siendo informativa porque aún no existe la implementación. Los cambios anteriores pueden adoptar ambos marcadores y completar estos requisitos. Se conserva la excepción de tooling/contexto verificada contra los archivos realmente cambiados.

Esta comprobación documental obligatoria ocurre antes de evaluar `OPSXJ_ARCHITECTURE_REVIEW_GATE_MODE`: `advisory` y `off` no la desactivan en cambios que adoptan `radiografia-v1`. Los demás controles conservan su configuración existente.

Requisitos adicionales obligatorios:

- Crear `04-Funciones-Resumen.md` con tabla de Repo, Ruta, Funcion y Responsabilidad, enlazada al inventario y a las fuentes reales. No sustituye las firmas completas.
- Mostrar atributos/campos/propiedades y operaciones/constructores reales de los tipos representados en clases. Registrar `members` con `owner`, `symbol` y `line` de declaración Mermaid. Se permite dividir un tipo entre vistas si todos sus miembros quedan representados en el conjunto. No inventar atributos cuando no existen.
- Crear una secuencia principal independiente por verbo/ruta descubierto en código: `endpoint: "VERBO /ruta"`, `viewRole: "endpoint"` y llamada vinculada a la acción. Las vistas de detalle usan `viewRole: "detail"` y el mismo endpoint. Registrar todas ellas en `requiredDiagrams`, independientemente del inventario de diagramas.
- Contrastar orden, parámetros, retornos, cortocircuitos y causas. Dibujar filtros, middleware y helpers consumidos como código cuando están en el alcance. Distinguir callbacks del framework y llamadas directas; una excepción no es un paso obligatorio de éxito y un rechazo previo no continúa la acción. La serialización de `JsonResult` ocurre después del retorno del controlador. Justificar el alcance resumido sin ocultar código como concepto ni afirmar cobertura de todas las instrucciones.
- Entregar `Diagramas/Visor.html` con zoom, selección de todas las vistas y exportaciones SVG/PNG en `Diagramas/Exportados/<nombre-del-diagrama>.*`. Revisar texto, recortes, miembros, flechas y ramas en las imágenes. Conservar hashes vigentes en `qualityReview.visualReview`.
- Documentar JSON entrante/saliente, errores posibles y puntos de origen/traducción en código. Si se declara E2E ejecutado, conservar comandos, entradas y salidas reales; cuando afecte persistencia, identificar tablas y datos antes/después. Un ejemplo, mock, prueba controlada o supuesto no acredita E2E real. Declarar lo no ejecutado y su motivo sin convertirlo en PASS de E2E. Proteger secretos y datos privados al conservar evidencia.
- Incluir SQL de creación/migración cuando falten o cambien tablas, o justificar no aplicabilidad.

En `diagram-contract.json`, agregar `qualityReview`. La revisión común `review` sigue exigiendo revisor, fecha, `sourceDigest` vigente y ausencia de pendientes. La explicación general y las de endpoints/colaboradores también deben constar literalmente en `Evidencias/Revision-Calidad-Documental.md`.

```json
{
  "qualityReview": {
    "explanation": "Contraste de orden, retornos, ramas, colaboradores y legibilidad; límites concretos del alcance.",
    "endpoints": [{
      "symbol": "<id Roslyn de la acción>",
      "explanation": "Revisión específica del recorrido y alternativas de este endpoint.",
      "collaborators": [{
        "symbol": "<id Roslyn del tipo filtro/helper/colaborador>",
        "methods": ["<ids Roslyn de métodos con llamadas en las vistas de esta API>"],
        "explanation": "Quién llama, cuándo y qué ramas se revisaron.",
        "notApplicableMethods": []
      }]
    }],
    "visualReview": [{ "file": "Diagramas/Visor.html", "sha256": "<SHA256 real>" }],
    "e2e": { "status": "not-run", "reason": "Motivo concreto; no representa un E2E aprobado." },
    "sql": { "status": "not-applicable", "reason": "Sin cambios de esquema en este alcance." }
  }
}
```

`visualReview` debe listar además el SVG y PNG de cada diagrama gráfico. Los filtros `ServiceFilter`/`TypeFilter` de la acción/controlador se descubren desde el inventario semántico; sus callbacks/helpers deben estar representados y revisados por API. Un método que no aplique requiere `notApplicableMethods: [{"symbol":"<id>","reason":"Motivo contrastado con código"}]`, con el mismo motivo en la evidencia legible; no inventar una llamada. Filtros globales, middleware y llamadas dinámicas necesitan revisión semántica explícita: el análisis de atributos no descubre todo el pipeline.

Para E2E declarado ejecutado, usar `status: "executed"`, `executionKind: "live"`, motivo/contexto y `database: {"applies": true, "reason": "Tablas y alcance realmente afectados"}`. `artifacts` contiene `{file, sha256, role}` con roles `commands`, `inputs`, `outputs` y, si aplica persistencia, `database-before` y `database-after`. Si no aplica base de datos, declarar `applies: false` y justificarlo. Los estados son `executed`, `not-run` y `not-applicable`. Para SQL requerido: `sql: {"status":"required","reason":"Cambio concreto","files":["Sql/crear-tabla.sql"]}`. Las rutas son relativas a la carpeta documental y no pueden escapar de ella.

El validador comprueba omisiones estructurales, miembros/llamadas y evidencia modificada. Hashes y declaraciones no demuestran que los datos provengan de un entorno real ni que se hayan inspeccionado todas las llamadas: el revisor debe comprobar artefactos y código. No se añaden tareas a CI ni se ejecutan APIs o SQL al iniciar el cambio.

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
