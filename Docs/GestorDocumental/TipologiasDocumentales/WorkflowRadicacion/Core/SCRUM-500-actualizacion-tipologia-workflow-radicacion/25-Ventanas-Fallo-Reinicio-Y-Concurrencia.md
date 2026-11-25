# Ventanas de fallo, reinicio y concurrencia SQL/XML — SCRUM-500

Estado: **6.13 completada dentro del alcance aislado previsto**, con **69 pruebas correctas, cero fallos y cero omitidas** en la suite focal 251. Se contrastó el protocolo de [07](07-Recuperacion-Propia-Tipologia.md) y la [matriz 08](08-Matriz-Requisitos-Verificacion.md) con código y ejecución. Son pruebas automatizadas de integración y de componentes; las E2E reales siguen conservando sus resultados separados en [14](14-E2E-Real-Supervisado.md).

## Cambios y resultados nuevos

Se añadieron dos integraciones sobre el coordinador real, MySQL desechable y dos XML compartidos. La primera mantiene la exclusión de la operación inicial, hace que una segunda petición sobre otro documento intente acceder al mismo conjunto de archivos y comprueba la espera y posterior conservación de ambos cambios. La lectura mediante conexión independiente encuentra tipologías 46/47, cuatro índices coherentes y exactamente dos auditorías por tabla. Ambos XML conservan tres nodos, los folios y el documento ajeno: el árbol esperado solo cambia la tipología de los dos documentos existentes.

La segunda integración inserta un cambio externo en el nodo ajeno después de preparar material y escribir SQL sin commit, justo antes de intentar reemplazar XML. El coordinador devuelve TIPDOC-UPD-RECOVERY-PENDING; SQL e índices quedan en sus valores anteriores, sin auditorías confirmadas. Se conservan exactamente los bytes introducidos por el escritor externo, el segundo XML original, journals y respaldos. No se simula que ese escritor participe en los bloqueos propios.

Se extendió la sonda de reinicio de once a **trece escenarios**: preparada, copia, sql_sin_xml, parcial, xml_sin_commit, publicacion, confirmada, completar, cierre, tercero, auditoria, respaldo, bloqueada. Los dos nuevos terminan el proceso después de publicar la referencia de auditoría con SQL todavía sin commit y XML original, o después de reemplazar todos los XML antes del commit. Antes de recuperar se comprueban los estados intermedios; otro proceso y conexiones nuevas restauran los originales y mantienen el documento ajeno. Los trece escenarios se ejecutan dentro de una única prueba que falla si cualquiera de sus aserciones no se cumple; no son trece casos TRX independientes.

## Ventanas y evidencia de aceptación

| Ventana o conflicto | Comprobación ejecutada | Nivel de evidencia |
|---|---|---|
| Antes de escribir, fuente/nodo inexistente o preparación inválida | Durable: nodo ausente en segundo XML, material/hash/JSON/identidad/rutas corruptas; no se publica ni reemplaza el primero | Archivos reales aislados |
| SQL sin commit y XML original | Reinicio: sql_sin_xml; SQL revierte, ambos XML originales y recuperación desde nueva conexión/proceso | MySQL y procesos separados |
| Reemplazo parcial sin commit | Reinicio parcial/publicacion y coordinación Workflow con fallo real del segundo reemplazo; restauración bajo bloqueo SQL | MySQL, archivos y procesos |
| Todos los XML reemplazados sin commit | Reinicio xml_sin_commit; se observan XML destino y SQL anterior antes de recuperar; luego originales íntegros | MySQL y procesos separados |
| Commit confirmado y archivos/cierre pendientes | Reinicio confirmada/completar/cierre; completar solo lo pendiente, conservar nodo ajeno y una auditoría | MySQL y procesos separados |
| Commit con respuesta perdida, ausente o indeterminado | CoordinacionTests controla las tres respuestas; recuperación MySQL contrasta auditoría confirmada/ausente desde conexiones nuevas | Control unitario del fallo de respuesta y persistencia real de los estados; no se afirma corte físico de red |
| Rollback, base inaccesible o restauración fallidos | CoordinacionTests conserva causa primaria/secundarias y pendiente; recuperación con auditoría/material corrupto no limpia evidencia | Fallos controlados y archivos/SQL reales para corrupción |
| Transacción previa aún viva | Reinicio bloqueada: primer lector conserva pendiente, tras terminar escritor otro lector restaura; no infiere rollback prematuro | MySQL y procesos separados |
| Dos documentos compiten por XML compartidos | Nueva integración: dos coordinadores, conexiones propias, exclusión real de archivos, conservación de ambos cambios y nodo ajeno | Mismo proceso; el bloqueo entre procesos se prueba aparte en DurableTests |
| Exclusión entre procesos | DurableTests: otro proceso no adquiere el recurso retenido; tras caída adquiere handles liberados y lee material persistido | Archivos/procesos reales |
| Escritor externo cambia el XML | Nueva integración antes del reemplazo y reinicio tercero: no sobrescribir tercer hash ni restaurar a ciegas, conservar respaldos | MySQL/archivos reales, sin cooperación del escritor externo |

El resto de aserciones seleccionadas incluye escritura exacta, truncamientos/charset, filas cero, cambio concurrente de estado/índices, unicidad y consulta indeterminada. La suite ejecutada selecciona únicamente las nueve clases de protocolo indicadas en el helper; no se atribuye a esta corrida el total histórico de 337 pruebas ni una nueva aceptación integral HTTP.

## Composición y trazabilidad

Se compiló el proyecto de pruebas con DocuArchiApiProject apuntando al worktree aislado de SCRUM-500 y CustomAfterMicrosoftCommonTargets reutilizando el mapa existente de referencias a sus hermanos. MySQL **8.0.36** se crea y elimina mediante Testcontainers; los archivos y procesos son propios de los fixtures en Windows local. No se cargaron credenciales de negocio, no se iniciaron hosts contra bases reales ni se ejecutaron los scripts de estados/permisos de las E2E reales.

La primera invocación sin mapa falló antes de probar. La corrida 250 pasó tres casos y falló el nuevo simultáneo por la configuración del contexto HTTP del fixture. Se corrigió solo ese fixture para representar peticiones independientes, manteniendo CurrentUserService, autorización, coordinador y persistencia productivos. La corrida 251 verifica el resultado final. [Incidencias preservadas](Evidencias/249-incidencias-preparacion-suite-protocolo.json); [TRX focal inicial](Evidencias/250-resultados-http/maum__WORKFLOW_2026-11-24_07_30_52_net10.0.trx); [TRX final](Evidencias/251-resultados-protocolo/maum__WORKFLOW_2026-11-24_07_49_23_net10.0.trx).

Las únicas fuentes C# modificadas en esta continuación son las dos clases de pruebas de coordinación y recuperación MySQL. Se conservaron las 60 fuentes productivas del checkpoint 151 y las 20 fuentes de almacenamiento cotejadas. Se completa 6.13 y el progreso pasa a **42/52**, manteniendo abiertas las demás tareas y las E2E aún no acreditadas. La asignación al iniciar sesión sigue documentada en [12](12-Asignacion-Permisos-Inicio-Sesion.md); esta corrida no cierra 4.28 ni amplía el alcance a administración externa.

## Límites

No certifica pérdida eléctrica, volúmenes de red, otros sistemas operativos, MySQL 5.1 ni exclusión global de escritores legados. Un escritor ajeno puede sustituir contenido después de la última comprobación de la operación; no se promete coordinación global ni se modifica almacenamiento para añadirla. La aceptación se limita a las ventanas observables y al protocolo propio probado. Las revisiones finales LEG/ERR/DOC y de entrega mantienen sus tareas; no se publica ni cierra Jira con esta evidencia.
