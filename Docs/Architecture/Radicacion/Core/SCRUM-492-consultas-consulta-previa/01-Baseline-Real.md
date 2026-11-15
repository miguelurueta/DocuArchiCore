# SCRUM-492 — Baseline real antes de implementar

API completa Production, login/JWT real y MySQL local existente. Se ejecutaron 13 solicitudes HTTP y 32 comprobaciones del arnés; el host propio quedó detenido. Los defectos existentes se registran como tales, sin convertir esta captura en aceptación de SCRUM-492.

| Plantilla | Dirección | Documentos SQL | Total API | Detalle | Autocomplete |
|---|---|---|---|---|---|
| 67 | entrante | 944 | 865 | 200, identidad correcta | 200, 3 sugerencias |
| 69 | saliente | 436 | 0 | 404 pese a documento existente | 200, vacío |

La diferencia entrante corresponde a 73 documentos de modalidad 2 y seis de modalidad 3. La dirección saliente está acreditada por configuración; sus 436 documentos tienen modalidad 1. Modalidad no equivale a dirección.

Se inspeccionaron seis plantillas: dos con documentos y cuatro inactivas sin documentos. No hay tablas compartidas entre las plantillas de ese catálogo. La longitud máxima observada es 15: no apareció necesidad de ampliar el límite público de 60.

El esquema saliente no contiene TipoRadicado ni CARGO_DESTINATARIO; sí contiene CARGO_REMITENTE. La fuente DetallePlantillaRadicadoR.SolicitaCamposEspecializados distingue esos cargos según dirección. No se inventa una equivalencia entre roles ni se reparan datos para pasar.

Evidencias: [HTTP y esquemas JSON sanitizados](Evidencias/baseline-http.json), [datos/esquema](Evidencias/levantamiento-datos.json), [metadata de campos](Evidencias/metadata-campos-baseline.json), [recibo development](Evidencias/entrega-development-baseline.json) e [intentos del arnés](Evidencias/baseline-intentos.json). Las filas muestreadas, referencias/conteos/configuración/secuencias comprobados conservaron sus hashes; no se acredita toda la base ni concurrencia externa. No se ejecutaron escrituras documentales.

La E2E de la implementación corregida permanece pendiente. Los casos de tabla compartida e histórico inactivo no tienen datos existentes en este catálogo; se solicitó al usuario otra fuente/IDs y no se marcan como aprobados.
