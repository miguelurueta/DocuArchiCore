# Riesgos y límites

- Captura el cuerpo de publish, incluyendo sus gates internos, restauración de visibilidad nativa y preparación del observador. El preflight y lock del dispatcher suceden antes: un fallo allí no genera reporte de esta opción.
- No añade consultas remotas. Cola CI, espera humana, coste facturado, número completo de commits/reintentos, unidad de validación, intento del run y duración de check permanecen desconocidos si el snapshot nativo no los proporciona o no se capturan.
- Baseline HEAD identifica un commit local; cambios sin commit o repositorios satélite requieren sus propios hechos. Las identidades remotas observadas se mantienen aparte.
- Las fases pueden solaparse y el elapsed de publish puede contener espera remota del flujo. No sumar fases o jobs para fabricar duración total.
- El modo normal puede crear PRs sin haber observado todavía sus checks. Ausencia de snapshots no significa que CI aprobó ni que no habrá jobs posteriores.
- El observador agrega coste opcional local. Se informan setup y parte de finalización; no se mide aisladamente todo el coste de hooks ni la última escritura. No se promete overhead cero ni ausencia universal de regresiones.
- El reporte puede ser parcial por permisos, límite de captura o fallo de disco. Los avisos son controlados; decisiones y errores originales siguen vigentes.
- Se verifican contención y reparse points antes de crear/escribir; no se ofrece una garantía frente a un atacante local que cambie el filesystem concurrentemente entre comprobaciones y escrituras.
- Dos invocaciones usan sesiones diferentes, sin compartir punteros ni sobrescribir evidencia. No se elimina la captura automáticamente.
- No se implementaron las mejoras de estabilización del gate/estado/capacidad: esta opción aporta evidencia para decidirlas.

Desactivar la opción conserva el recorrido sin medición; no requiere migración ni rollback de estados. La publicación de este código es una acción separada de su implementación local.
