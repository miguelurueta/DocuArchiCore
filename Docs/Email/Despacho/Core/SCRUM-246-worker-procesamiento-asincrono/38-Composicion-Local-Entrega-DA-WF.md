# Composición local de entrega DA/WF

Actualización: 18 de noviembre de 2026. Se preparó la ampliación WF→DA sobre copias aisladas de los repositorios de entrega. No se reemplazaron cambios ajenos del proyecto principal ni se actualizaron referencias remotas.

## Código preparado

Services: rama local `scrum-246-centralizacion-da-wf`, commit `4022911d8dae56b7ffa621f5efb0b35f0e3ceeab`, sobre `c09666c1a831725d4463cf20783f9886cdc21784`. El commit cambia únicamente `EmailDispatchOptions.cs` y `ServicioDespachoCorreo.cs`: 17 líneas añadidas y 2 eliminadas. Conserva el parámetro de cancelación opcional y el código de empresa `EMAIL_COMPANY_REQUIRED` del contrato previamente preparado para entrega. Esas dos características diferían del árbol principal antes de esta ampliación y no se sustituyeron al incorporar el delta WF→DA.

La copia de API permanece en el commit local de saneamiento `3518804d76e181da03aaa0a2452e2dd0190a46e2`. La rama Core `scrum-246-integracion-da-wf-segura` incorpora las nuevas pruebas de enrutamiento, controles del contrato publicado, inventarios, diagramas y documentación/evidencias sanitizadas. Su commit definitivo se registra en la evidencia de composición, fuera del propio contenido del commit para evitar autorreferencias.

Los saltos de línea duplicados en los dos archivos editados del proyecto principal se normalizaron. Se verificó que su contenido no blanco permaneciera idéntico. No se incorporaron a la rama de entrega los otros cambios locales del proyecto principal.

## Validación de esta composición

- Services compila con cero errores.
- Once pruebas focales contra el commit aislado aprobaron, incluidas la conservación del contrato publicado, origen WF permitido, otro origen rechazado, empresa, idempotencia y autorización de adjuntos.
- La suite Email completa de la copia preparada, con MySQL desechable, terminó con **274 aprobadas, 0 fallidas y 2 externas omitidas**. No se suman estos resultados a las baterías del proyecto principal ni a las pruebas focales.
- Las pruebas usan los proyectos de Services/Repository y fuentes de API de la copia preparada, no los binarios del árbol principal.
- No se inició el Worker de DA ni se enviaron correos reales. La comprobación de solo lectura confirma que los cuatro Outbox heredados siguen idénticos y que broker/adjuntos permanecen deshabilitados en el perfil DA.

Esta es una validación de la composición local. El manifiesto publicado anteriormente no se alteró para presentar commits locales como remotos y no se declara una nueva reconstrucción desde GitHub ni CI aprobada.

## CI y saneamiento histórico

Se consultaron de nuevo las seis PR de GitHub: siguen privadas, abiertas y en borrador, con sus SHA remotos anteriores. GitHub vuelve a indicar que los jobs no comenzaron por pagos pendientes o límite de gasto de Actions. No es un límite del CLI. No se modificaron facturación, visibilidad, protección de ramas ni PR.

En las copias históricas privadas se verificaron dos coincidencias adicionales como expresiones C# no literales: una referencia a un miembro y un valor por defecto. Cinco controles sintéticos comprobaron que esta clasificación no acepta textos entre comillas ni comentarios como referencias de código. Permanecen **161 coincidencias para revisión manual**: 160 en Core y 1 en Services. No se exportaron los valores detectados ni se añadieron exclusiones al scanner; no se habilitó exposición pública ni se reescribieron referencias remotas.

## Pendientes conservados

El avance continúa en **60/63**. La tarea 8.4 exige finalizar saneamiento/revisión, integrar los SHA definitivos en la composición y obtener CI/gates reales; 8.5 exige merges y cierre. La tarea 10.7 requiere decidir la disposición de los cuatro LOGIN_OTP heredados antes de activar y verificar el Worker en DA. La [propuesta de cancelación](37-Propuesta-Correos-OTP-Heredados.md) sigue pendiente de autorización: no se cancela ni se reenvía ninguno.

Evidencias: [validación de entrega](Evidencias/wf-delivery/validation.json), [consulta de GitHub](Evidencias/wf-delivery/remote-readiness.json), [revisión histórica](Evidencias/wf-delivery/history-triage-v3-summary.json), [estado operativo DA](Evidencias/wf-delivery/operational-readiness.json).
