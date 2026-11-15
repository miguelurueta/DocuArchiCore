# Contraste de cobertura controlada de SCRUM-492

Las tareas 6.3 y 6.4 se revisaron contra código, casos ejecutados y las evidencias reales anteriores. La [matriz verificable](Evidencias/matriz-cobertura-controlada.json) identifica los nombres exactos aprobados y hashes de fuentes. La [regresión actual](Evidencias/regresion-backend-ampliada.json) tiene 213/213 aprobadas, cero fallidas y cero omitidas. El [conjunto de 202](Evidencias/regresion-backend-ampliada-202-historico.json) se conserva por separado. Las once adiciones usan dobles controlados, sin SQL, Docker ni cambios de producción.

| Tarea | Riesgo contrastado | Evidencia |
|---|---|---|
| 6.3 | Una instancia puede conservar tabla o parámetros de una solicitud anterior | Dos casos nuevos ejecutan solicitudes consecutivas de plantillas distintas, con tabla compartida o distinta, y verifican la fuente, el ID y la equivalencia de predicados/parámetros de filas y COUNT. |
| 6.3 | Modalidad puede confundirse con dirección; filtros, sort, paginación o whitelist pueden cambiar el alcance | Regresión previa de QueryOptions y whitelist, más los runners reales de plantillas 67 y 69. El conteo SQL independiente de la plantilla 67 incluye las modalidades observadas; el plan no filtra por modalidad. |
| 6.4 | Configuración histórica inactiva puede sustituirse por la operativa | Un caso nuevo acredita directamente plantilla inactiva e identidad concordante conservando objetos y tabla, sin invocar conexión ni selección operativa. Es un caso controlado. |
| 6.4 | Una identidad interna puede contradecir alias, plantilla, ID, consecutivo completo, dirección o tabla | Seis casos nuevos usan la fuente real con interfaces estrictas y comprueban rechazo anterior a abrir conexiones. El consecutivo con ceros iniciales debe compararse completo. |
| 6.4 | Dos filas pueden producir un detalle arbitrario o una ausencia puede reutilizar datos anteriores | Dos casos nuevos verifican rechazo de duplicados y ausencia después de una lectura encontrada sobre la misma instancia. |
| 6.4 | Proyección, ausencia/ajeno, límite 60/61 y consumidor copiar | Casos previos aprobados de campos/destacados/404/bordes, detalle HTTP directo en ambas tablas y preparación real de copia 5/5 desde tabla saliente, sin listado previo. |

No se ejecutaron los fixtures de escritura de SCRUM-491 para fabricar escenarios. La tarea real 7.2 queda completa por sus ejecuciones de query sobre las tablas propias de las plantillas 67 y 69. El usuario confirmó que tabla compartida no aplica al dominio; la prueba controlada de ese supuesto se conserva como cobertura defensiva adicional. La tarea 7.3 acepta el detalle directo real de las plantillas activas y registra la exclusión expresa del histórico inactivo, sin convertir su cobertura controlada en E2E aprobada.

La [revisión del fixture histórico](Evidencias/revision-fixture-historico.json) comparó siete archivos clave —fixture, preparación, servicio, adaptador de errores, repositorio del alta y selector— contra sus bases Git observadas. Los siete coinciden. El fallo observado sigue conservado como fallo; esta comparación de fuentes no reproduce el baseline ni demuestra su primera causa. No se modificó el fixture ni se volvió a ejecutar Docker.

Los commits productivos de Models, Repository, Services y API no cambian en este avance. La aceptación HTTP real conserva su unidad y fecha originales. Los hashes del reporte identifican las fuentes nuevas de pruebas; su entrega development se renueva antes de cualquier nuevo host de API.
