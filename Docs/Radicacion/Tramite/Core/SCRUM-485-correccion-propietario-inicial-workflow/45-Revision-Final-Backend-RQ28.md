# Revisión final local del backend — SCRUM-485 / RQ-28

## Alcance y versión revisada

Revisión incremental del checkout de Services y Repository, coordinada desde SCRUM-485. Actualiza el dictamen de [34](34-Revision-Integral-Y-Pendientes-De-Publicacion.md) y complementa las evidencias de [Nuevo](41-Implementacion-Modalidad-Documental-Y-E2E-Nuevo.md), [Anexo](42-E2E-Anexo-Expediente-647.md), [Relacionado](43-E2E-Relacionado-Radicado-0082.md) y [Ambos](44-E2E-Ambos-Vinculos-Y-Matriz-Backend.md). Se conserva la documentación histórica.

React permanece en consulta. Durante esta revisión no se ejecutaron altas de negocio, cargas, tomas, terminaciones ni movimientos de los cuatro registros. Tampoco publicación, merge ni escrituras Jira. Los hashes identifican el árbol de trabajo; todavía faltan commits que contengan toda la ampliación.

## Comportamiento contrastado

| Pieza | Comportamiento implementado | Verificación |
|---|---|---|
| `RegistrarRadicacionEntranteAsync` | Canoniza una copia, valida expediente y referencias, resuelve modalidad y consulta configuración por `tipoModuloRadicacion`. Conserva `TipoRadicado` y las fases existentes. | Matriz de servicio, HTTP Production y cuatro E2E reales. |
| `ResolverModalidadDocumentalDesdeRelacionesValidadas` | Sin vínculos → Nuevo1; solo expediente → Anexo2; relacionados solos o junto con expediente → Relacionado3. | Matriz16, HTTP8 y persistencia de los cuatro casos. |
| `ValidarRadicadosRelacionadosAntesDelAltaAsync` | Valida/completa identidades y deduplica; la modalidad la asigna después el orquestador. Conserva `RADICACION_RELACION_REQUIRED` cuando el cliente pide3 sin referencias. | Rechazos previos al alta y diagnóstico HTTP correlacionado. |
| PLACA | La copia canónica conserva su valor. El builder incluye la columna cuando está configurada, independientemente de Interna/Externa y modalidad documental/envío. | Matriz16 con PLACA y builder con clasificaciones1/2 y combinaciones documentales/envío1/2/3. |

La clave funcional de configuración es distinta de Nuevo/Anexo/Relacionado. El mapper React consultado sigue repitiendo `tipoRadicadoId` en `TipoPlantillaRadicado`; el backend admite sus valores antiguos1/2 y resuelve la modalidad desde vínculos válidos. Esto no acredita la futura separación visual solicitada para React.

## Pruebas y hallazgos

Los comandos exactos, contadores, archivos y hashes se registran en [el resultado final](Evidencias/rq28-revision-final-backend.json). Las pruebas HTTP utilizan Kestrel en Production y el controller real con repositorios dobles: validan serialización, sin presentarse como E2E de autenticación o persistencia real.

La matriz HTTP conserva200 y el envelope exitoso; los negativos combinados conservan400, `success=false`, `data=null`, código, mensaje funcional y correlación, sin escrituras. Las pruebas de expediente, relacionados, propietario, fecha y transacción observan causas conocidas/desconocidas, resultados fallidos sin excepción, fallos secundarios y ausencia de datos sensibles en respuesta y logs. Esto no certifica todas las ramas antiguas del endpoint.

Se corrigieron dos expectativas de pruebas sin alterar producción: el fixture de soporte conserva su advertencia de respuesta omitida; el builder de continuidad Workflow reserva `Flag_Flow=4`, no0, antes de que el traspaso confirmado lo cambie a1. Código y pruebas de traspaso ya describían esa reserva. Los intentos fallidos se conservan en evidencia y no se presentan como PASS.

La regresión de alta, fechas, respuesta, propietario y toma se mantiene separada de las E2E. Los resultados MySQL de esta retoma conservan su identidad de fuentes; no se afirma haberlos repetido durante esta revisión. El resultado enumera omisiones de entorno. No se utiliza Docker.

## Documentación y legibilidad

El inventario estructural contiene27 archivos y517 símbolos de Services/Repository, cuatro diagramas y once casos de uso. Se añadió el archivo parcial de modalidad, se corrigió la ubicación semántica del tipo parcial y se actualizaron inventario, UC-10, UC-11 y secuencia. Roslyn determina el archivo de declaración del tipo parcial; sus constructores conservan el original. El inventario explícito incluye documentos35–45 y los cuatro diagramas obligatorios.

LEG verifica132 miembros:129 revisiones reutilizadas contra hashes coincidentes y tres revisiones semánticas RQ-28. Cinco nombres Workflow conservan excepciones de compatibilidad de SCRUM-487: `ResolveSelectionAsync`, dos `ResolveAsync`, `UpdateAsync` y `ExecuteAsync`. No se renombraron contratos compartidos.

DOC se ejecuta solo localmente con `Tools/jira-open/documentation-local-command.ps1` y `documentation-local.json`. Verifica existencia, inventario, pertenencia, firmas, sintaxis Mermaid y documentos/casos requeridos. Su resultado estructural no demuestra fidelidad conductual completa ni cobertura de todos los repositorios. Controller, serializador, DTO y consumidor React se inspeccionan como fronteras; no integran el inventario Roslyn de estos27 archivos.

## E2E reales y aceptación

| Caso | Radicado | Documento | ID estado DA | Tarea Workflow | Vínculos |
|---|---|---|---|---|---|
| Nuevo | 2600456700135 | 1028 | 307 | 1120 | Ninguno |
| Anexo | 2600456700136 | 1029 | 308 | 1121 | Expediente647 |
| Relacionado | 2600456700137 | 1030 | 309 | 1122 | Relación5 con2600576700082 |
| Ambos | 2600456700138 | 1031 | 310 | 1123 | Expediente647 y relación6 con2600576700082 |

La [matriz](Evidencias/rq28-e2e-matriz-cuatro-casos.json) conserva alta original y verificación posterior: los cuatro estados quedaron en pendiente1 por acción del usuario, comprobada mediante SELECT. No se alteran las evidencias originales. Faltan negativos E2E de negocio específicos de RQ-28 y aceptación del frontend; los dobles HTTP no los sustituyen. No hace falta repetir las cuatro altas positivas ya efectuadas.

## Límites y publicación

- Las tareas React30.8–30.11 siguen pendientes por instrucción del usuario. El prompt de traspaso conserva alcance y pruebas.
- Las consultas antiguas de configuración todavía pueden perder `meta` o devolver mensajes de proveedor; existe además una captura genérica con `ex.Message`. Se inspeccionan como deuda ajena al cambio de modalidad y sus catálogos afectados. No se declara ERR completo para todo el endpoint.
- SCRUM-487 ya está implementado en este checkout y conserva revisión/evidencias propias. El diagnóstico de34 sobre su ausencia y los dos rechazos era histórico; no representa el estado actual de esa dependencia.
- SCRUM-490 de contexto documental y SCRUM-489 de política documental siguen separados. No se reparan históricos ni se acredita propagación durante cargas por estas pruebas de alta.
- La revisión global y publicación permanecen detenidas hasta resolver negativos/aceptación restantes, alcance frontend y commits por repositorio. Los PASS focales no demuestran cero regresión universal.
