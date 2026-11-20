# Cambios técnicos

`Tools/jira-open/opsxj.ps1` amplía la continuidad de metadatos del coordinador. Validación acepta architecture-review.json, orchestration-state.json y sync.md exclusivamente bajo la carpeta del ChangeName recibido. El nombre debe ser un slug válido. Se conserva el requisito de que el commit de validación sea ancestro y el tratamiento previo de registros validation-evidence.json.

La revisión arquitectónica incorpora validation-evidence.json del mismo cambio a su lista de metadatos permitidos. Los gates siguen inspeccionando estado, hallazgos, evidencia ERR y revisión LEG; aceptar continuidad del árbol no aprueba el contenido de esos registros.

El fixture de regresión de validación ahora crea orchestration-state.json 1.1 válido, obligatorio en el publicador actual. Se reprodujo el fallo anterior también con opsxj.ps1 sin cambios, antes de corregir el fixture. Los dos tests de validación se incorporan a la suite existente, sin añadir jobs de CI.

La recuperación de checks remotos y el gate actual de CI se detallan en [Continuidad CI](07-Continuidad-CI.md), con 18 aserciones adicionales y regresiones renovadas.
