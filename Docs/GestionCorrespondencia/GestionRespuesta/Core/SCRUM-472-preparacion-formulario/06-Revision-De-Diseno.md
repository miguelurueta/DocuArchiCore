# Revisión del diseño — 2026-10-24

Nota de continuidad: revisión inicial conservada como antecedente. La implementación posterior, límites y pruebas se documentan en `02-Cambios-Tecnicos.md`, `05-Pruebas.md` y `09-Riesgos-Y-Compatibilidad.md`. La revisión de código vigente se registra en architecture-review.json del cambio OpenSpec; los pendientes históricos siguientes no son un estado runtime actual.

Resultado: diseño en refinamiento con fuente contractual disponible y matriz técnica pendiente. La exigencia previa de otro archivo del usuario se corrige como innecesaria. No aprobación arquitectónica de implementación, no confirmación OpenSpec y no autorización de publicación/merge.

## Hallazgos y resolución

| ID | Hallazgo | Resolución/estado |
|---|---|---|
| B-01 cerrado | Se confundió la representación DTO/OpenAPI pendiente con ausencia de fuente contractual. | La sección «CONTRATO DE PREPARACION DEL FORMULARIO» está en 01-BE, commit b7dd8e81. Permite continuar el diseño sin pedir otro archivo ni completar todo SCRUM-473; no acredita runtime. |
| B-02 | Falta completar dominio moderno de canal/firma opcional y vínculo decisión-vigencia-versión desde fuentes reales. | Matriz con origen y verificaciones, sin equivalencias ni permisos inventados. Debe cerrarse antes del resolvedor. |
| H-01 | Fallback de estructura puede escribir tarea. | D-03 prohíbe ese camino; nueva preparación usa lectura pura y conflicto/ausencia explícitos. |
| H-02 | Firmas/tipos colapsan fallo a vacío; correo mezcla ausencias de configuración. | Adaptación focal distinguible y pruebas de causa sin excepción/compatibilidad, no reutilización ciega. |
| H-03 | Contexto global anterior pertenecía a SCRUM-416. | Copia histórica conservada y contexto regenerado con HEAD reales inspeccionados. |
| H-04 | La estrategia de PRs era una plantilla pending. | Secuencia compatible concreta, final Core/full_reconstruct. Gate de estrategia ahora PASS. No PRs satélite vacíos. |

## ERR-01..08: revisión de instrucciones y cobertura prevista

Aplicabilidad de implementación: API nueva, más compatibilidad de consultas existentes que se adapten. D-08, RQ-11/12 y el traspaso explican diagnóstico, causa, sanitización, correlación, Production y pruebas. Se identificaron puntos concretos donde hoy se pierde causa. No existen aún código/pruebas de la nueva preparación que permitan acreditar cumplimiento; no se crea un `architecture-review.json` con requisitos `passed` ficticios.

## Validaciones ejecutadas sobre planificación

- `openspec.cmd validate scrum-472-formalizar-respuesta-inicio-formulario --strict`: exit 0, cambio válido. Valida estructura/especificación, no contrato aprobado ni runtime.
- `git diff --check`: exit 0; avisos de normalización LF/CRLF no son errores de formato.
- `opsxj:orchestrate:status -- SCRUM-472 -Output json`: estrategia PASS, artefactos PASS; faltan tareas y confirmación de revisión. El PASS de evidencia corresponde al baseline previo, no certifica la API nueva.
- Mapa propuesto: 17 tareas, 2 S y 15 M, cobertura D-01..09/RQ-01..12. Continuar concretando DTO/frontera/referencia y matriz desde la fuente 01 disponible antes de fijar el plan definitivo.

## Siguiente paso concreto

Usar la sección contractual 01 del repo para concretar IDs, ruta, casing, estado HTTP, errores, aprobación y referencia contrastando código/consumidores. Cerrar matriz técnica con lecturas autorizadas, actualizar tareas atómicas e iniciar implementación. No requiere otro archivo del usuario ni esperar ejecutores 02–05, confirmación 06 o EMAIL-SERVICE.
