# Riesgos y compatibilidad

| Riesgo/limitación | Estado | Mitigación |
|---|---|---|
| No existe llamador desde creación de expediente | Pendiente fuera del alcance | Consumir la interfaz por DI cuando se implemente |
| Ruta histórica cae en Swagger `cross-cutting` según resolución actual | Observación de compatibilidad | No cambiar ruta existente en SCRUM-398; evaluar migración separada |
| Repositorio de subserie filtra subserie+serie, no instrumento directo | Aceptado | Servicio valida primero que la serie pertenezca al instrumento; prueba focal cubre el orden |
| Estados activos no forman parte del filtro productivo | No requerido por contrato | E2E selecciona fixtures activos; definir requisito antes de cambiar comportamiento |
| Prueba de diagramas no demuestra semántica total | Limitación conocida | Revisión arquitectónica y E2E complementan metadata/sintaxis |

Compatibilidad: endpoint nuevo, sin modificación de contratos existentes; DTO nuevo; no hay migración de base, Model nuevo ni cambio breaking identificado.
