# Traspaso: corregir el consumidor de política de terminación

Trabaja en `D:/imagenesda/React/DocuArchiCore.react`. Este documento conserva el prompt solicitado por el usuario; no afirma que su corrección se haya ejecutado ni autoriza al coordinador a editar React.

## Problema y evidencia

`GET /api/radicacion/estados/302/politica-terminacion` respondió HTTP200 con `success=true` y `errors=[]`. Su cuerpo completo está en [la captura aportada por el usuario](../Evidencias/politica-302-respuesta-aportada-usuario.json), propiedad `body`: úsalo literalmente como fixture de regresión. No reemplaces PascalCase por camelCase al preparar esa fixture.

El parser `src/modules/radicacion/terminarTarea/types/radicationCompletionPolicy.parser.ts` exige `meta.status` y `data.mode`, pero recibe `meta.Status` y `data.Mode`. También difieren los objetos y campos internos: `PolicyVersion`, `Action`, `Workflow`, `NextAction`, `Key`, `Label`, `RequiresConfirmation`, `ConfirmationMessage`, `TaskId`, `TokenVersion`, `TransitionsPreviewUri`, `ManagedDestinationPreview`, etc. La captura corresponde a `WorkflowConnectorSelection`, tarea`"1116"` y tokenVersion2801. [Diagnóstico y límites](../50-Captura-302-Y-Bloqueo-Consumidor-React.md).

## Corrección acotada

Lee las instrucciones locales y conserva los cambios de otros agentes. Contrasta la documentación existente del consumidor SCRUMCORE-437 con la respuesta HTTP comprobada. Mantén trazabilidad de su documentación previa y de la implementación que realices, sin mezclar carpetas de distintos SCRUM.

Adapta el contrato real al modelo interno camelCase existente, dentro del consumidor de esta política. El envelope `success/message/data/meta/errors` sigue en minúsculas; los campos internos recibidos son PascalCase. Conserva las tres variantes `WorkflowConnectorSelection`, `WorkflowManagedDestination` y `CloseRadication`, sus campos obligatorios y nulos permitidos. Contrasta las variantes no capturadas con sus contratos backend existentes; no inventes respuestas ni las presentes como HTTP observado.

Mantén `TaskId` como string decimal en el wire y conviértelo de forma explícita a entero positivo seguro del modelo interno. Conserva `TokenVersion` numérico seguro, validación de operaciones y URIs, mensajes de confirmación, sesión, identidad, concurrencia y reconciliación. No conviertas una respuesta inválida en una política ficticia. Si conservas compatibilidad con otros formatos, documenta su necesidad y prueba ambos; evita aliases globales indiscriminados.

Reutiliza el diagnóstico existente y preserva códigos/estados HTTP y correlación disponibles. No modifiques el backend, serialización global, Axios global ni contratos de otras APIs. No implementes el cierre directo en esta corrección.

## Elegibilidad independiente

`RadicacionPage.tsx` entrega solo `completion.session`, mientras `useRadicationCompletionCoordinator` exige `eligibility` ligada a la sesión y estado. Identifica su proveedor legítimo y documenta la dependencia. No añadas `eligibility=true` constante ni deduzcas autorización del GET200. Conserva el bloqueo cuando falte esa evidencia; resolver el parseo por sí solo no acredita envío funcional.

## Verificación y entrega

Reproduce el rechazo antes de corregir y verifica aceptación del mismo JSON después, con el modelo interno esperado. Añade cobertura de las tres variantes y rechazos de campos inválidos, identidades inseguras, URI y errores HTTP. Comprueba que el componente presenta «Enviar a flujo» sin error de contrato; sin elegibilidad el botón debe seguir deshabilitado.

Ejecuta pruebas focales, lint de los archivos afectados y compilación. Entrega archivos/commits, comandos, resultados y límites. Distingue fixture real aportada, pruebas simuladas y prueba real de navegador. No realices altas, envíos o cierres de negocio para esta corrección; no publiques ni hagas merge. Si falta aceptación funcional, mantenla pendiente.

## Normas transportadas

Aplicar compatibilidad y diagnóstico seguro conforme a [ERR-01 a ERR-08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), documentación conforme a [DOC-01 a DOC-08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md) y, si se coordinan métodos C# nuevos o modificados, [LEG-01 a LEG-08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md). Son referencias expresas de traspaso, no una migración general. Esta corrección consume el contrato existente y no crea una API ni altera su manejo de errores; no declarar cumplimiento backend por un prompt-review, build o prueba simulada frontend. No registrar tokens, credenciales ni contenido documental.
