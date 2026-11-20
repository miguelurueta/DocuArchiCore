# SCRUM-495 — Continuidad de validación y revisión

Al continuar la [implementación de autocomplete](../../../Radicacion/AutoCompleteRadicado/Core/SCRUM-495-autocomplete-radicados/README.md), registrar la validación vigente dejó el árbol pendiente de commit. Versionar ese registro invalidaba la revisión; guardar la revisión invalidaba la validación. El flujo estricto exigía un árbol limpio y ambos gates simultáneos.

La corrección conserva la evidencia a través de commits que cambian exclusivamente metadatos operativos del mismo cambio. No dispensa validación, revisión, árbol limpio, CI ni orden de dependencias. No modifica C# productivo, API, permisos ni datos.

Código, comportamiento, pruebas y límites: [cambios](02-Cambios-Tecnicos.md), [funciones](03-Funciones.md), [contrato](04-Contratos.md), [pruebas](05-Pruebas.md) y [observabilidad](06-Observabilidad.md). Cada archivo y resultado revisado queda ligado por hash en [la evidencia](verificacion.json).

La recuperación de checks remotos y el gate actual de CI se detallan en [Continuidad CI](07-Continuidad-CI.md), con 18 aserciones adicionales y regresiones renovadas.
