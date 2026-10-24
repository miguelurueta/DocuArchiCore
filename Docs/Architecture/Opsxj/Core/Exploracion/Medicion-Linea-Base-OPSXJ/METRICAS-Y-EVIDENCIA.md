# Métricas y evidencia de línea base

## Identidad y procedencia

Las plantillas usan `recordKind: template`. Una salida real usa `capture` y debe tener issueKey/sessionId reales. En los eventos, `eventType` identifica comando, fase, job, decisión, cambio de visibilidad, espera humana u observación; `operation` es una etiqueta controlada del flujo, no el comando libre con argumentos.

`provenance` admite `observed`, `derived`, `unavailable`. `sourceRef` apunta al eventId, al registro local relativo/índice o a IDs remotos permitidos. Si es derivada, `reason` describe la fórmula y los inputs; si falta, `reason` explica la ausencia. Un valor null no puede convertirse en cero para sumar. Un cero medido requiere fuente y cobertura que lo justifiquen.

`source.attribution` admite `verified`, `partial`, `unavailable`. Un log filtrado solo por ticket puede incluir varias sesiones; usar límites temporales e identidad, no asumir atribución completa. Fechas UTC ISO-8601 con sufijo Z o desplazamiento explícito. Datos de plantilla no son muestras.

## Definiciones

| Métrica | Definición y condición |
|---|---|
| `flowWallTimeMs` | Fin observado menos inicio observado del tramo de flujo. Si falta un límite, null. Captura tardía significa tramo parcial; no renombrarlo como duración total del SCRUM. |
| `nativeCommandTimeMs` | Duraciones nativas o de la herramienta por comando. Un agregado suma solo comandos no solapados y con cobertura; conservar detalle. No sumar otra vez sus fases. |
| `ciJobExecutionMs` | Tiempo ejecutado por jobs/intentos identificados. Puede sumar consumo de jobs si está completo, pero no representa duración total de CI ni minutos facturados. Jobs paralelos permanecen identificados. |
| `ciQueueTimeMs` | Intervalo entre un hito de encolado y uno de inicio del mismo objeto según la fuente; citar ambos. Sin timestamps comparables, null. No atribuir diferencia entre creación de run e inicio de job solo a cola sin advertir otros pasos. |
| `humanWaitTimeMs` | Intervalos de espera humana explícitos, con inicio/fin. No deducirlos como residuo de los demás tiempos. |
| `observerTimeMs` | Coste externo disponible de lecturas/escrituras de captura. Si solo se mide una parte, indicar cobertura. No afirmar overhead cero ni sustraerlo de forma automática del tiempo total. |
| `operationalCommits` | Commits del flujo identificados como proyección/seguimiento por diff y contexto; no clasificar todos los commits por el título. No añadir commits para medirlos. |
| `heavyValidationAttempts` | Intentos únicos de ejecución pesada por unidad/run/attempt; no contar un snapshot repetido como otra ejecución. |
| `verifiedReuses` | Reutilizaciones probadas por plan/gate y evidencia compatible; `skipped` por sí solo no es reutilización. |
| `workflowRetries` | Reejecuciones verificadas del workflow por run/intento o relación demostrada; no inferir que cualquier nuevo run es retry. |
| `observerRemoteRequests` | Peticiones de lectura añadidas exclusivamente por el observador, separadas de las del flujo. Si la herramienta no muestra fan-out acotable, no añadir esa llamada. |
| `visibilityChanges` | Transiciones reales con repositorio y antes/después verificados, incluido retorno a estado previo; un intento fallido no es cambio confirmado. |

Las duraciones de recuperación, publicación, merge y archivo se conservan como eventos/intervalos del detalle aunque no tengan un agregado fijo en la plantilla. Los conteos parciales deben identificarse como tales mediante cobertura y limitaciones. `flowOutcome` conserva el resultado original; `captureIntegrity` puede ser `complete`, `partial` o `invalid`, con controles y razones. No implica que el flujo haya aprobado sus gates.

## Comparación futura

Comparar sesiones equivalentes por alcance, repositorios, perfiles, manifest/dependencias, entorno, caché, capacidad y escenario. Un cambio funcional deliberado se registra como intervención. Presentar muestras individuales, número de muestras, mediana y rango; percentiles solo con tamaño suficiente y método declarado.

Para sesiones comparables: reducción porcentual = `(tiempo anterior - tiempo nuevo) / tiempo anterior * 100`, con tiempo anterior positivo. Comparar la misma definición y cobertura; una diferencia negativa indica empeoramiento. Sin muestras comparables, valor null y razón. Un caso no prueba una reducción general del 40–60 %.

No sumar fases anidadas/intervalos paralelos para derivar tiempo total, ni restar sumas solapadas para inventar esperas. No evaluar este paquete por alcanzar un ahorro objetivo: su aceptación es integridad y ausencia de intervención añadida; el desempeño observado del flujo se informa aparte.
