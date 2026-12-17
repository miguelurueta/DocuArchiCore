# E2E-A real de SCRUM-509

Resultado: **6 escenarios aprobados, 98 intercambios HTTP y 10 logins normales** en Production, con API, repositorios y MySQL reales. Una única fuente docuarchi alimentó asignación, emisión y consumo; sin JWT fabricado, clones ni sustituciones DI.

Perfil propio: E2E509_STORAGE_A3698B57483D4B7C, ID 10; destinataria 136; operador 141. Scope del proceso: scrum509-rbac-a3698b57483d4b7c.

| Capacidad individual | Consumo permitido | Nuevo login tras revocar | JWT anterior tras revocar |
| --- | ---: | --- | --- |
| CONSULTAR | 200 | 403 en nueve rutas | 200 con la misma referencia de sesión anterior |
| CONFIGURAR | 200 | 403 en nueve rutas | 200 con la misma referencia de sesión anterior |
| OPERAR | 200 | 403 en nueve rutas | 200 con la misma referencia de sesión anterior |

Los otros tres escenarios probaron las capacidades combinadas, conflicto de reversión 409 sin cambio de filas/auditoría y restauración con auditoría correlacionada. Se reutilizan auth/config/httpClient, decodificación existente y el helper de impacto extraído de SCRUM-505.

## Entradas y salidas

- [Comando y plan ejecutados](commands.json), [entradas HTTP](entradas-http.json), [salidas HTTP](salidas-http.json), [resultado completo](resultado.json) y [cobertura y límites](cobertura.json).
- [Tablas anteriores](tablas-antes.json), [capacidad CONSULTAR](tablas-capacidad-0.json), [CONFIGURAR](tablas-capacidad-1.json), [OPERAR](tablas-capacidad-2.json), [combinadas](tablas-combinadas.json) y [tablas posteriores](tablas-despues.json).
- [Antes del conflicto](tablas-antes-conflicto.json), [después del conflicto](tablas-despues-conflicto.json), [restauración](tablas-restauracion.json) y [relectura independiente posterior a la interrupción](verificacion-persistencia-posterior.json).

## Persistencia y limpieza

Se crearon únicamente un perfil propio, una membresía propia, tres concesiones propias y un override CORRESPO del scope nuevo. Quedaron inactivos perfil/membresía/concesiones; el override terminó en inherit, sin pausa, revisión 8. Se preservan **17 eventos RBAC y 8 eventos de política**, correlacionados individualmente con los HTTP exitosos. Los fingerprints y datos anteriores inspeccionados conservaron sus valores. ADMINISTRADOR y sus tres concesiones permanentes no se modificaron. El host propio quedó detenido.

La comparación de JWT anterior y nuevo usa referencias distintas del mismo login normal; no se archivan tokens ni contraseñas. La prueba verifica la vigencia observada durante la ejecución, no vigencia indefinida.

No se ejecutaron extracción, retry, backfill ni resume, ni lecturas de contenido documental. Estos resultados no sustituyen E2E-D. Se conservan dos intentos anteriores: fallo de preflight sin HTTP/SQL y 503 por ámbito RBAC ausente, ambos sin recursos compartidos creados. El ámbito verificado de SCRUM-504 se reutilizó solo en el entorno del host final.
