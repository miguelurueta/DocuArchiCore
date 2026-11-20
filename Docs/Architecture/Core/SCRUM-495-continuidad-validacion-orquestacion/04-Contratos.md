# Contrato de continuidad

Un commit de validación idéntico sigue vigente. Un descendiente con solo registros de evidencia y metadatos operativos permitidos conserva la vigencia. Una evidencia sin ancestro acreditado, un ChangeName ausente/inválido ante cambios de revisión, o un cambio de código, documentación, specs, design o tasks invalida la validación. Metadatos de revisión de otro cambio también la invalidan.

La revisión admite el registro versionado de validación del mismo cambio. Cambios funcionales y documentales siguen requiriendo revisión nueva. La publicación continúa usando -RequireValidationEvidence, revisión required y árbol limpio; no se activa ForceIncompleteTasks ni ningún modo de omisión.

No cambian argumentos obligatorios del CLI, esquema de reportes ni contrato HTTP. El nuevo parámetro interno ChangeName es opcional para conservar consumidores previos.

La recuperación de checks remotos y el gate actual de CI se detallan en [Continuidad CI](07-Continuidad-CI.md), con 18 aserciones adicionales y regresiones renovadas.
