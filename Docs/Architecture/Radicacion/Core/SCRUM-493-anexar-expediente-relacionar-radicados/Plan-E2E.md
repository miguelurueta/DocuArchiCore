# Alcance preparado para las pruebas de escritura

Estado: alcance aprobado explícitamente por el usuario mediante «aprobada» y ejecutado; resultados finales: 18 verificaciones HTTP y 13 integraciones MySQL aprobadas, con limpieza e integridad acreditadas. Se cumple la restricción del [traspaso](Traspaso-Implementacion.md): «No mutar datos históricos ni ejecutar pruebas de escritura sobre fixtures sin autorización». La autorización está registrada en [su evidencia](Evidencias/autorizacion-fixtures.json). El arnés debe implementar las guardas antes de ejecutar los comandos; la aprobación no acredita una ejecución.

El [manifiesto](Evidencias/plan-fixtures-delimitados.json) contiene las identidades, 14 INSERT parametrizados con cardinalidad esperada y las condiciones/DELETE de limpieza. El [preparador](../../../../../Tools/e2e-agent/prepare-scrum493-fixtures.cjs) únicamente genera ese archivo; no ejecuta SQL ni sobrescribe un manifiesto preparado. La [validación](Evidencias/validacion-preparacion.json) comprobó 50 condiciones, incluidos columnas reales, parámetros exactos, evidencia del baseline y OpenSpec estricto. No acredita que los INSERT hayan funcionado.

| Objeto nuevo | Cantidad | IDs candidatos leídos |
|---|---:|---|
| Radicados entrantes, plantilla 67 | 3 | 5, 6, 7 |
| Radicados salientes, plantilla 69 | 3 | 58, 183, 184 |
| Entradas en el índice general | 6 | 7, 8, 9, 10, 44, 45 |
| Expedientes propios | 2 | 4, 5 |
| Vínculos creados por las dos APIs | hasta 12 simultáneos | capturar PK generada y referencias completas |

Son huecos observados por SELECT, inferiores al máximo actual, sin reserva. Antes de insertar se debe volver a comprobar ausencia de cada ID y del marcador completo; una colisión aborta, nunca actualiza una fila existente. No se reinician AUTO_INCREMENT; los vínculos pueden consumir números que queden libres al limpiarlos.

Cada consecutivo/código propio empieza por el marcador aleatorio SCRUM493-E2E del manifiesto, dentro del límite de 40 caracteres del vínculo externo. Los valores descriptivos nuevos son explícitamente de prueba. Sólo se referencian metadatos válidos de tipo documental, área y unidad: no se clona contenido personal o documental de un histórico. El actor y empresa se obtienen de usuarioid y emp del JWT real, contrastados contra el contexto del login; no se inventa companyId ni se cambia un permiso.

Las escrituras permitidas son exclusivamente las dos APIs de este ticket sobre origen y destino del manifiesto, con agrega/remplaza y los cuatro tipos existentes. Confirmación, repetición/duplicado, cambio entre preparación y escritura y fallos controlados deben distinguirse en la evidencia. Las pruebas controladas de fallos no se etiquetan como E2E de negocio histórica; las confirmaciones reales observarán API completa Production y SQL persistido.

La limpieza elimina primero vínculos por PK capturada y ambas identidades propias; después, índice y documentos por PK/plantilla/consecutivo; finalmente, expedientes por ID/código. Si aparece una referencia externa, se detiene la limpieza y se informa. Se contrasta el ámbito ajeno por SQL antes/después. No se modifican plantillas, permisos, tablas, constraints, registros históricos ni consecutivos del sistema, ni se desactivan FKs.

Una autorización de este alcance habilita crear, usar y limpiar estos fixtures una vez implementadas las guardas; no acredita la E2E, no aprueba código pendiente ni autoriza ampliar operaciones a documentos ajenos.

La [revisión de candidatos](Evidencias/revision-candidatos-indice.json) conserva el intento inicial revertido y su comparación SQL idéntica. Los huecos físicos 59/60 tienen identidad persistida en el índice general y no se usan ni se corrigen. Los candidatos deben estar ausentes también por plantilla/documento en ese índice; el alcance aprobado no cambia.
