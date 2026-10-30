# Legibilidad de métodos C# — LEG-01 a LEG-08

Norma para código de producción nuevo o modificado. Complementa [el estándar de revisión](Skills/backend-architecture-review-skill-draft.md) y [las reglas OPSXJ](../../../openspec/context/OPSXJ_BACKEND_RULES.md). No ordena una migración general del código histórico ni cambios de contratos públicos.

| Regla | Obligación |
|---|---|
| LEG-01 | Nombrar métodos en español con verbo de acción y objeto/finalidad del dominio: `ConsultarPoliticaTerminacionRadicacionAsync`, `ResolverDestinoGestionadoRadicacionAsync`. Evitar `GetAsync`, `ResolveAsync`, `BuildAsync`, `ExecuteAsync`, `ProcesarAsync` y equivalentes sin objeto. `BuildWorkflowPolicyAsync` requiere revisión: tiene objeto, pero no expresa la acción en español. |
| LEG-02 | El nombre describe el comportamiento real: consultar, validar, preparar, registrar, actualizar y terminar no son intercambiables. Mantener `Async` para métodos asíncronos y retornos Task/ValueTask. No traducir identificadores de protocolos ni nombres impuestos. |
| LEG-03 | Documentar encima de cada método público/privado afectado y firma de interfaz con XML `///`. Documentar constructores explícitos y primarios; en estos últimos el XML se ubica sobre la declaración del tipo y sus parámetros corresponden a la inyección de dependencias. Los constructores conservan el nombre del tipo. |
| LEG-04 | `summary` explica en español qué hace y para qué sirve. No basta fecha, autor, repetir el nombre o decir “procesa los datos”. Documentar condiciones, errores y efectos reales cuando ayuden a comprender el comportamiento. No inventar excepciones que el método no propaga. |
| LEG-05 | Un `param` no vacío por cada parámetro real, sin nombres sobrantes, duplicados ni heredados de otro miembro. Explicar papel y restricciones relevantes. `repository`, `responseEvaluator` y `fingerprint` del constructor no sustituyen `request` y `cancellationToken` de un método. Documentar `typeparam` si ayuda a entender genéricos. |
| LEG-06 | Incluir `returns` no vacío cuando hay retorno, incluso Task/ValueTask, explicando resultado y estados relevantes. En `void`/constructores no corresponde `returns`. El texto XML debe estar bien formado. |
| LEG-07 | Excepciones de nombre únicamente por framework, dependencia o contrato compatible, identificadas por miembro y justificadas con el vínculo/contrato que impone el nombre. No dispensa XML ni permite conservar inglés solo por costumbre histórica. Overrides/implementaciones externas no se renombran a ciegas; interfaces propias se actualizan coordinadamente con consumidores cuando sea compatible. |
| LEG-08 | Inspeccionar código afectado y registrar revisión semántica por miembro con SHA256 vigente. Comprobaciones estructurales y revisión textual del prompt no acreditan idioma ni significado. Bloquear publicación con incumplimientos en modo arquitectónico required. Transportar norma y evidencia explícitamente a repos hermanos. |

## Alcance incremental

Comparar contra merge-base de la rama base configurada: métodos completos nuevos/modificados, comentarios incluidos, firmas de interfaz y constructores explícitos/primarios. Se incluyen miembros privados y sobrecargas individualmente. No exigir cambios a miembros intactos del archivo. Si se modifica una firma, revisar consumidores y compatibilidad antes de renombrar.

El validador excluye segmentos de ruta `Tests`, `Test`, `Tools`, `bin`, `obj`, proyectos/carpetas terminados en `.Tests`, `Generated`, archivos `*.g.cs`, `*.generated.cs`, `*.designer.cs` y reporta esas exclusiones. No usar esas rutas para ocultar código de producción. Propiedades, accesores, lambdas y funciones locales quedan fuera del inventario v1; aplicar el criterio de claridad al escribirlos y registrarlos en revisión si afectan al comportamiento. Archivos de producción afectados con código deshabilitado por preprocesador se rechazan para no omitir variantes silenciosamente.

## Operación y evidencia

### Control textual del prompt

`opsxj:prompt-review` exige instrucciones de esta norma cuando el objetivo/alcance crea o modifica funciones C# de producción, incluidos servicios y APIs backend. No exige LEG por referencias o ejemplos ni por documentación, frontend o tooling sin funciones C# productivas. Alcance insuficiente/contradictorio produce `LEG_SCOPE_REVIEW_REQUIRED` (MAJOR, exit 0); requiere revisión manual.

Omisiones producen BLOCKER y exit 1: `LEG_NORM_REQUIRED`, `LEG_NAMES_REQUIRED`, `LEG_SCOPE_REQUIRED`, `LEG_XML_REQUIRED`, `LEG_NAME_EXCEPTIONS_REQUIRED` y `LEG_SEMANTIC_REVIEW_REQUIRED`. No basta enlazar la norma o enumerar palabras clave. No se admiten obligaciones opcionales o negadas. La cobertura incluye funciones nuevas y modificadas; conserva Async y excluye renombrado general histórico.

`npm.cmd --prefix Tools/jira-open run opsxj:test-prompt-review --` ejecuta los casos de este control, junto a las regresiones existentes. Un PASS verifica instrucciones textuales, no el significado ni el cumplimiento del código implementado. Ejemplo de bloque completo: `Tools/jira-open/fixtures/prompt-review/legibilidad-compliant.md`.

### Control del código implementado

`npm.cmd --prefix Tools/jira-open run opsxj:code-readability -- -RequestPath <request.json>` genera inventario. Con `-Verify` exige revisión semántica. El request contiene `repositories: [{name, root, baseRef}]` y opcionalmente `review`. `baseRef` identifica la rama base local/remota; no usar HEAD para ocultar el diff. No se ejecutan fetch ni servicios externos.

En `architecture-review.json.codeReadabilityReview` registrar:

```json
{
  "reviewedBy": "nombre del revisor",
  "reviewedAtUtc": "2026-10-30T12:00:00Z",
  "members": [
    {
      "id": "copiar literalmente del inventario",
      "sourceHash": "SHA256 del miembro informado",
      "status": "passed",
      "explanation": "Se contrastaron nombre español, propósito, parámetros, retorno, errores y efectos con la implementación. Describir lo observado."
    }
  ]
}
```

Una excepción agrega `nameException: {"kind":"framework|dependency|compatibility", "reason":"Contrato concreto y motivo de conservación"}` al miembro. El inventario no aprueba automáticamente ninguno. Cambiar el miembro invalida su revisión. El gate vuelve a analizar los repositorios de implementación declarados y no confía en un reporte anterior.

Los artefactos nuevos de OPSXJ declaran `code-readability-policy: v1`. Los anteriores conservan su contenido; pueden adoptar la política agregando conscientemente marcador, tareas y evidencia. Los modos required/advisory/off existentes del gate arquitectónico siguen vigentes. El control no reemplaza pruebas funcionales ni la revisión ERR-01..08 cuando aplica a APIs.
