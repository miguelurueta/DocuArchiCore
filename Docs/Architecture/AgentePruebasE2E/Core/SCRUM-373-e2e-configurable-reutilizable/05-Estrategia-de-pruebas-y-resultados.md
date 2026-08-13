# Estrategia de pruebas y resultados

## Matriz

| Nivel | Artefacto | Qué verifica | Resultado SCRUM-373 |
| --- | --- | --- | --- |
| Unidad | `e2eInventory.test.js` | Descubrimiento, vacío honesto, orden y ausencia de secretos locales. | Pasó en corrida focal. |
| Unidad | `scenarioSchema.test.js` | Esquema, headers sensibles y guardas de mutación/DELETE. | Pasó en corrida focal. |
| Unidad | `scenarioRunner.test.js` | Claims, 403 negativo, evidencia, bloqueo y carga multiidentidad. | Pasó en corrida focal. |
| Unidad | `load.test.js` | Programación, métricas y token aislado por usuario virtual. | Pasó en corrida focal. |
| Regresión | `concurrencyRunner.test.js` | Métricas de concurrencia del agente. | Pasó en corrida focal. |
| Integración tooling | Pruebas OPSXJ | Texto generado y gate de exploración. | Pasaron antes de la validación final. |
| E2E viva | Runner/escenario configurado | API, JWT, permisos y datos reales. | No ejecutada: requiere ambiente y perfiles autorizados. |

## Distinción esencial

`RegistrarEntranteConcurrencyTests` usa `Task.WhenAll` y un doble de servicio para verificar consecutivos únicos. Es una prueba unitaria de concurrencia del comportamiento de aplicación; no cubre transporte HTTP, JWT, perfiles distintos, menú, autorización ni persistencia real.

`flow:load` o `probe:load` sin `--auth-per-user` emplea un JWT compartido: mide carga técnica. Solo una carga con aliases locales distintos y login aislado por usuario virtual puede aportar evidencia de concurrencia entre identidades, y aun así debe usar datos seguros y el escenario correcto.

## Evidencia esperada

Una E2E real debe registrar: comando, entorno, escenario, datos no sensibles, códigos HTTP, duración, aserciones, ruta de reporte y resultado. La indisponibilidad de ambiente se registra como bloqueo externo; no se reemplaza por una prueba simulada.

## Resultados de esta implementación

- Corrida focal Node: 32 pruebas aprobadas, sin fallos ni omisiones.
- Corrida completa final del agente: 107 aprobadas, 68 E2E vivas omitidas por sus propias banderas de ambiente y sin fallos.
- `e2e:inventory --scope SCRUM-364 --format json`: encontró el runner vivo `scrum364RbacContextHistory.live.e2e.test.js`, el escenario declarativo y la documentación asociada; recomendó reutilizar el runner antes de duplicarlo.
- `scenario:dry --scenario scrum-364-context-read-only`: validó tres pasos sin usar configuración local ni red.
- No se ejecutó `scenario:run`, `scenario:load` real ni runner vivo porque requieren perfiles, datos y ambiente expresamente autorizados.
- La revisión arquitectónica pre-commit aprobó el diff sin bloqueantes; el `architecture-review.json` y la publicación quedan pendientes de un commit autorizado, porque la evidencia debe referenciar exactamente ese SHA.
