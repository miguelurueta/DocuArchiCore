# Sección reutilizable para prompts backend

Insertar esta sección en la plantilla Enterprise vigente del componente. Completar decisiones y evidencias siguiendo la [fuente normativa ERR-01 a ERR-08](../REGLA-DIAGNOSTICO-ERRORES-API.md); este fragmento no es un prompt completo ni certifica código.

```markdown
## APLICABILIDAD / CONTRATO DE ERRORES
Tipo: API existente.
Alcance: <operación y contrato que se modifica; elegir API nueva cuando corresponda>.

<Instrucción concreta ERR-01/02 sobre diagnóstico HTTP y separación del contrato público>.
<Instrucción ERR-03 sobre causa entre capas, resultados fallidos y compensación>.
<Instrucción ERR-04 sobre sanitización antes de truncar y datos prohibidos>.
<Instrucción ERR-05 sobre correlación respuesta/logs, contexto y protección de datos>.
<Instrucción ERR-06 sobre Production, Network y dependencias de depuración>.
<Inspección ERR-07 de consumidores/serializadores/status y evidencia del contrato existente o alternativo>.
<Pruebas ERR-08 y evidencia requerida; no confundir aprobación textual con runtime>.

Implementar estos requisitos reutilizando la infraestructura existente. Inspeccionar el código y ejecutar pruebas de la respuesta HTTP serializada, fallos conocidos/desconocidos, propagación, sanitización, correlación y Production. Registrar por ERR-01..08 explicación, referencias de código y pruebas, comando ejecutado y resultado en architecture-review.json.apiErrorReview conforme a la norma. En APIs existentes comprobar consumidores y compatibilidad. Incluir estas obligaciones en cada traspaso a un repo hermano. No aprobar solo por compilar o superar prompt-review.
```

Para tooling, documentación o frontend que solo citan una API, declarar el tipo y describir el alcance sin atribuir cambios al manejo de errores del backend. No usar «no aplica» para eludir obligaciones de una API que sí se modifica. El fixture `Tools/jira-open/fixtures/prompt-review/api-error-compliant.md` muestra una redacción completa aceptada por el revisor; adaptar sus instrucciones a la operación real.
