# Pruebas — SCRUM-495

| Comprobación | Resultado | Evidencia |
|---|---|---|
| HTTP Production/repositorio/DI/OpenAPI controlados | 67/67 aprobadas; ejecución histórica sin cambios de fuentes C# posteriores. | [pruebas-controladas.json](Evidencias/pruebas-controladas.json) |
| Regresión focal de contratos existentes | 225/225 aprobadas en corrida separada, con su propio alcance/TRX. | [Comandos y hashes](Evidencias/pruebas-controladas.json) |
| E2E API real actual: entrada y salida | 30 casos aprobados con login real, MySQL local y oráculo SQL. Un contexto autorizado. | [e2e-real-entrada-salida.json](Evidencias/e2e-real-entrada-salida.json) |
| Compatibilidad con detalle | GET actual recupera la misma identidad de entrada y de salida. | [compatibilidad-detalle-entrada-salida.json](Evidencias/compatibilidad-detalle-entrada-salida.json) |
| Ausencia de escrituras durante la E2E | Snapshots completos iguales; host detenido y puerto cerrado. | [sin-escrituras-entrada-salida.json](Evidencias/sin-escrituras-entrada-salida.json) |
| Ajuste administrativo previo autorizado | Una fila/columna: plantilla 69, marca 0→1; entrante y demás filas iguales. | [ajuste-autorizado-plantilla-69.json](Evidencias/ajuste-autorizado-plantilla-69.json) |
| Cambio de usuario o contexto real | Cinco casos aprobados con actores 141/140, misma empresa/módulo/alias, oráculo y logs correlacionados. | [contexto-real-8.5.json](Evidencias/contexto-real-8.5.json) |
| Reconstrucción local y Swagger del host | Build completo aprobado; Swagger aprobado y host cerrado. Diagnóstico general con advertencias; entrega development verificada en siete repositorios. | [reconstruccion-swagger-20261119.json](Evidencias/reconstruccion-swagger-20261119.json) |
| E2E inicial histórica | 18 casos, parcial por configuración saliente entonces incoherente y contexto faltante. Conservada sin modificar. | [e2e-real-actual.json](Evidencias/e2e-real-actual.json) |

## Pruebas controladas y regresión

`SugerenciasRadicadosHttpProductionTests`, `SugerenciasRadicadosRepositoryTests` y `SugerenciasRadicadosComposicionTests` verificaron serialización HTTP Production con controller/servicio/DI reales y dependencias controladas. Cubren binding/tipos/rangos/null, selección/contexto, fecha civil, página/hasMore, once códigos, causas conocidas/desconocidas/nulas, liberación/log secundario y sanitización con sensibles después de 4000 caracteres. Se generó OpenAPI y se resolvió DI. Repositorio comprueba SQL parametrizado, aislamiento, orden/límite+1, esquema, referencias, cancelación y ausencia de escrituras.

Las 225 regresiones verifican resolución/selector/Consulta Previa/copia/acciones existentes. Se conservan los comandos efectivamente ejecutados, TRX, hashes y fuentes en [pruebas-controladas.json](Evidencias/pruebas-controladas.json); no se atribuye esa corrida a DLL posteriores sólo por compartir nombres. Esta configuración administrativa y la nueva E2E no modificaron las fuentes C# revisadas ni son una repetición de esos tests. El fallo anterior de anotaciones OpenAPI sigue siendo histórico, sin presentarlo como aprobado.

## Ejecución real actual y oráculo

```powershell
node Tools/e2e-agent/run-scrum495-autocomplete-real.cjs --live --current-test-db
```

Ejecutado tras entrega development verificada sobre los siete repositorios; host Production propio y autenticación real, sin JWT inventado ni mocks de producción. Se comparan items completos con un oráculo SQL independiente sobre la tabla documental y su índice. Se ejecutaron ambas direcciones: fragmentos exacto/inicio/medio/final, caracteres literales, vacío, límites 1/20 con hasMore, tres repeticiones y GET de detalle de la misma PK/plantilla/consecutivo. La ambigüedad histórica entrante devuelve 409 esperado, sin ocultar documentos. Se verificaron además 401, 400 de ID/tipo cruzado y 404 de plantilla ausente.

Entrantes: 13 casos. Salientes: 13 casos. Seguridad/validación adicional: 4 casos. Correlación de logs aprobada. Snapshots completos de documentos, índice, relaciones, configuración/consecutivos y auto-increments coinciden antes/después de la E2E. Host propio detenido y puerto cerrado.

El ajuste administrativo autorizado ocurrió **antes** del snapshot inicial de esta E2E: cambió sólo `util_default_radicado` de 0 a 1 en la plantilla 69 mediante transacción, una fila afectada, sin cambios en la entrante 67 ni en las otras filas de configuración. La API y el runner siguen siendo de lectura; el [diario separado](Evidencias/ajuste-autorizado-plantilla-69.json) evita atribuir ese cambio a la búsqueda. La [trazabilidad](Evidencias/ajuste-saliente-trazabilidad.json) conserva autorización, fuentes ejecutadas y hashes.

## Alcance y pendiente de aceptación

El runner de entrada/salida está aprobado en su contexto real y la tarea 8.5 añadió un segundo usuario existente, con dos logins y cinco casos aprobados. Se conservaron la misma empresa/módulo/alias y la habilitación existente, sin crear cuentas ni modificar permisos. La evidencia por frontera backend está completa; la revisión global, publicación y entrega final siguen pendientes. El recorrido visual React no se ejecutó y corresponde a su integración independiente.

La [matriz actualizada](Evidencias/matriz-aceptacion-actualizada.json) y la [aceptación por frontera](Evidencias/aceptacion-e2e.json) incorporan BE-02 y completan 8.5/8.8. Publicación, merge, archivo y Jira conservan sus verificaciones y tareas propias.

## Coste y límites

La corrida actual incluye EXPLAIN en ambas direcciones: ver `cost` del [reporte real](Evidencias/e2e-real-entrada-salida.json). El cronómetro de esos helpers incluye arranque de PowerShell; no es latencia pura de query. Los escaneos/filesort y subconsultas dependientes impiden inferir bajo coste por LIMIT. La [medición SQL directa histórica](Evidencias/medicion-sql-local.json) excluye ese arranque y conserva sus cuatro lecturas por plantilla, volumen y fechas. No se ejecutó DDL ni se promete escalabilidad de producción u otros proveedores.

## Evidencia y reproducción

Las [muestras actuales sanitizadas](Evidencias/muestras-http-entrada-salida-sanitizadas.json) muestran éxitos de ambas direcciones, preservando estructura/casing y omitiendo consecutivo/contenido. Las respuestas completas nuevas están privadas en `.tmp/scrum495-real-1795040802993/http-private.json`; la evidencia inicial permanece en `.tmp/scrum495-real-1795010230097/`. Sus hashes no se reescriben como ejecuciones recientes.

La [revisión documental posterior al ajuste](Evidencias/validacion-documental-saliente.json) registra el nuevo contraste estructural. Los reportes DOC anteriores se conservan sin reemplazar sus huellas. DOC no certifica por sí sola fidelidad funcional ni los casos de contexto pendientes. No se ejecutaron CI ni workflows por esta validación local.

## Continuación local del 19 de noviembre de 2026

Se repitieron las 67 pruebas focales con compilación del conjunto aislado: 67 aprobadas, cero fallos y cero omisiones. La verificación LEG pasó sin hallazgos; se contrastaron los 24 hashes de código/prueba/resultado ERR y se conservaron las 38 evidencias históricas de reubicación. La nueva validación DOC sin caché y sus comandos se registran en [la evidencia de continuidad](Evidencias/continuidad-20261119.json), separada de las corridas anteriores.

La lectura actual de configuración confirma ambas plantillas 67/69 activas y con marca operativa. El inventario vuelve a observar tres perfiles con un único cuerpo de autenticación y sujeto; no se ejecutó otra E2E real ni se completó BE-02. Se corrigieron el estado inicial de [Plan-E2E](Plan-E2E.md) y la fila BE-17 de la matriz para enlazar la corrida real de entrada/salida ya registrada. BE-17 conserva la distinción entre tabla compartida controlada y tablas reales; la aceptación global sigue parcial.

Posteriormente se ejecutó la reconstrucción nativa del workspace primario: build de la solución completa aprobado, sin errores y usando los assets de dependencias existentes. El diagnóstico general terminó con advertencias de higiene/guard/doctor, registradas por separado. Swagger se validó en el host real con SCRUM-495 explícito, reutilizando ese diagnóstico; el host se cerró y se comprobó el puerto libre. La entrega development volvió a verificarse, con los mismos commits y huellas de fuentes en los siete repositorios antes y después. Ver [resultado y comandos](Evidencias/reconstruccion-swagger-20261119.json) y [validación documental posterior](Evidencias/documentacion-reconstruccion-20261119.json).

Se registraron por el comando nativo `dotnet_build/full_reconstruct` y `api_run/swagger_validate` para el HEAD coordinador revisado; el estado de orquestación ya reconoce la evidencia requerida. Esto acredita reconstrucción local de desarrollo y arranque/lectura de Swagger, sin sustituir CI ni entrega final sobre ramas integradas. El inventario ampliado revisó `config.local.json` y `config.scrum402.local.json`: seis perfiles configurados, todos de la misma cuenta/empresa/módulo. BE-02 y las tareas 8.5/8.8 siguen pendientes; no se ejecutó otra E2E real ni se confirmó la revisión global o el cierre del flujo.

## Runner de cambio de usuario o contexto: tarea 8.5

Se construyó `Tools/e2e-agent/run-scrum495-contextos-real.cjs`, con escenario compartido en `src/scrum495CambioContexto.js` y dos archivos de pruebas controladas. Ejecuta A→B→consulta de A bajo B→A y una consulta final sin bearer; compara con oráculo SQL, correlaciona el actor de cada evento, verifica snapshots y cierra el host propio. Conserva la habilitación existente: permite misma empresa, alias y documentos entre usuarios cuando corresponden. La precisión sustituye la interpretación previa de que era obligatoria otra empresa.

Las 18 pruebas nuevas del runner y 6 regresiones del cargador de perfiles se acreditan separadas de las 67 pruebas .NET y de las E2E históricas. El preflight con los perfiles disponibles queda pendiente por equivalencia, sin login ni HTTP. La consulta real de lectura del oráculo verifica candidatos entrante/saliente y snapshots; no representa el recorrido HTTP real de 8.5. Ver [construcción y resultados](Evidencias/construccion-e2e-8.5.json) y [guía reproducible](E2E-8.5-Cambio-Contexto.md).

Al construir el runner, 8.5 permaneció pendiente de ejecutar el recorrido real. Posteriormente se guardó el checkpoint `04ec57462d255620a10d219238fb4ad1d6e12af9`, se renovó y verificó la entrega development de siete repositorios y se ejecutó la prueba descrita a continuación. Las evidencias previas de construcción/build/Swagger conservan sus bytes, fechas y alcance.

## Ejecución real de 8.5 con el perfil B localizado

Se localizó una cuenta activa existente, Gestión 140/radicador 25, y se preparó `.tmp/scrum495-perfil-b.local.json`, ignorado por Git y sin valor de contraseña: referencia `E2E_PASSWORD`. Los flags de UI de los dos usuarios no son idénticos; la prueba mantuvo la habilitación backend existente y no creó permisos ni filtros nuevos. Los dos logins reales y las respuestas de autocomplete aprobaron el perfil.

| Caso real | Actor observado por requestId | HTTP |
|---|---|---|
| A inicial | 141 | 200 |
| B actual | 140 | 200 |
| Solicitud previa de A bajo B | 140 | 200 |
| Retorno a A | 141 | 200 |
| Solicitud final sin bearer | No aplica | 401 |

Cada respuesta autenticada coincidió con el oráculo SQL y tuvo correlación nueva y `no-store`. Los snapshots de nueve lecturas permanecieron iguales; el host propio terminó y el puerto se cerró. Ver [resultado real](Evidencias/contexto-real-8.5.json), [perfil B validado](Evidencias/perfil-b-e2e-8.5.json) y [validación documental posterior](Evidencias/documentacion-contexto-real-8.5.json). No se publican tokens, contraseñas ni contenido documental. Se completan 8.5 y la trazabilidad 8.8: 63/67 tareas. La revisión global y las cuatro tareas terminales siguen pendientes.

## Revalidación después de integrar main

Las bases actuales se integraron sin conflictos y sin cambiar los archivos propios del autocomplete. El conjunto renovado aprobó 67 pruebas focales, 225 regresiones, DOC de 79 símbolos, LEG, reconstrucción completa, Swagger y 35 casos reales (30 de entrada/salida y cinco de cambio de usuario). Los snapshots documentales permanecieron iguales y los hosts propios se cerraron. El broker de correo se desactivó solo para estos hosts de prueba.

Las fuentes y resultados actuales constan en [la actualización de bases](Evidencias/actualizacion-bases-main.json) y [la revalidación real](Evidencias/revalidacion-bases-runtime.json). Los resultados anteriores y sus hashes se conservan con sus unidades originales; esta revalidación no certifica CI ni entrega final.

## Integración de satélites y manifiesto de CI

Los cinco PR satélite se integraron por dependencia con CI satisfactorio: DTOs, Models, Repository, Services y API. [Las ejecuciones y asociaciones reales](Evidencias/integracion-satelites.json) conservan los estados observados y commits de merge. [El manifiesto](../../../../../openspec/changes/archive/2026-11-19-scrum-495-prompt-be-05-api-nueva-de-autocomplete-c/build-manifest.json) fija los siete repositorios del conjunto. [La comparación por árbol](Evidencias/manifiesto-integracion.json) acredita que los satélites integrados conservan las fuentes validadas localmente. El CI del coordinador, su merge, la entrega final, el archivo y Jira mantienen sus propios controles pendientes al registrar esta evidencia.

## Cierre operativo verificado

Los seis PR de implementación y el PR de archivo pasaron sus controles. La entrega final verificó siete repositorios y compilación con código 0; Jira confirmó Finalizado. Las cuatro tareas posteriores a publicación se completaron con esas evidencias, conservando los 35 casos reales y las 292 pruebas controladas. [Registro de cierre](Evidencias/cierre-flujo.json). Este cierre documental no repite pruebas de comportamiento.
