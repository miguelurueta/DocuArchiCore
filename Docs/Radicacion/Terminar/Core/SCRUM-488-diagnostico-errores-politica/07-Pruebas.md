# SCRUM-488 — Pruebas y decisión E2E

Estado: implementación local. Baseline 60/60, conjunto integrado 143/143 y seis suites React 182/182, sin fallos ni omitidos. Los siete grupos live siguen pendientes. Comandos, hashes de fuentes y resultados en [resultados-implementacion.json](evidencias/resultados-implementacion.json).

## Inventario ejecutado

Desde el checkout principal del coordinador:

```powershell
npm.cmd --silent --prefix Tools/e2e-agent run e2e:inventory -- --scope radicacion --format json
```

Resultado: exit 0, modo `local_read_only`, 1551 hallazgos (1502 documentación y 49 runners live). Es un inventario amplio; la presencia de un runner no acredita cobertura ni una ejecución live. El [reporte seleccionado](evidencias/e2e-inventory.json) conserva comando, resumen, referencias relevantes y hash del inventario completo local, sin consultar credenciales ni iniciar API/login.

| Runner inspeccionado | Reutilización permitida en el diseño | Límite observado |
|---|---|---|
| scrum417RadicationWorkflowPolicy.live.e2e.test.js | auth/httpClient y assertions del GET | Prepara filas mediante SQL sobre conexiones configuradas; no ejecutarlo indiscriminadamente |
| scrum418ManagedDestinationCompletion.live.e2e.test.js | Contrato gestionado y fixtures aptas | Incluye comandos de terminación y evidencia histórica propia; no equivale a prueba read-only del GET |
| scrum428WorkflowTerminationErrors.live.e2e.test.js | Patrón de API Production y contenedor MySQL propio | Incluye login, POST y evidencia SCRUM-428; extraer patrón, no sobrescribir sus resultados |

Decisión implementada: runner específico `Tools/e2e-agent/test/scrum488RadicationPolicyDiagnostics.live.e2e.test.js`, con auth/httpClient existentes, esquema canónico y fixtures en un contenedor MySQL propio. Su sintaxis se verificó con `node --check`; todavía no se ejecutó live. No modifica datos 271/1070/1071 ni documentos reales del actor.

## Suites focales y HTTP ejecutadas

Proyecto: `Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj`, desde el checkout principal del coordinador. Preparar las ramas del ticket en los checkouts principales de los ejecutores y comprobar las rutas hermanas del catálogo antes de compilar. El worktree temporal fue retirado; no se requiere materializar otro workspace.

| Suite/área | Aserción principal ejecutada |
|---|---|
| RadicationCompletionPolicyRepositoryTests.cs | Failed/Cause, vacío, ambigüedad, filtros y cancelación |
| RadicationCompletionPolicyTests.cs | Motivos, remapeos públicos y tres éxitos, sin llamadas indebidas ni escrituras |
| Radicacion/Terminar/WorkflowTerminationPolicyGatewayTests.cs | Autorización, lookup, propietario, estructura y vínculo, con causas conservadas |
| Radicacion/Terminar/WorkflowManagedDestinationPolicyResolverTests.cs | Estados no Ready y contrato gestionado |
| Workflow/Terminar/WorkflowPreviewServiceTests.cs | Regresión del preview compartido |
| Workflow/Terminar/WorkflowManagedDestinationResolverTests.cs | Regresión de reglas de respuesta/aprobación/destino |
| Workflow/Terminar/WorkflowTerminationErrorHostingTests.cs | Regresión HTTP Production del POST compartido |
| Radicacion/Terminar/RadicationCompletionPolicyErrorHostingTests.cs | 25 rechazos y tres éxitos HTTP serializados en Production, contrato público, sanitización y mismo ID en JSON/message/logs |
| Suites React vigentes | Compatibilidad de parser, servicio y acciones sin modificar parser/Axios |

Comando focal base, ampliado en la corrida integrada con las suites documentales históricas. El comando exacto ejecutado figura en el reporte enlazado:

```powershell
dotnet test Tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~RadicationCompletionPolicy|FullyQualifiedName~WorkflowTerminationPolicyGateway|FullyQualifiedName~WorkflowManagedDestinationPolicyResolver|FullyQualifiedName~WorkflowPreviewService|FullyQualifiedName~WorkflowManagedDestinationResolver|FullyQualifiedName~WorkflowTerminationErrorHosting"
```

Ampliar suites de autorización/evaluador/repositorios según el diff real. Guardar comandos y TRX después de reconstruir; no usar un ensamblado anterior como certificación del código modificado.

El host HTTP de prueba reutiliza el patrón de SCRUM-428 con dobles explícitos. Cubrir causa conocida/desconocida, Success=false sin excepción, secretos largos antes/después del límite, cancelación, RequestId del host con dos puntos y remapeos. Su resultado será HTTP complementario, no E2E real.

## Siete grupos live obligatorios, todos pendientes

| Grupo | Recorrido | Evidencia requerida |
|---|---|---|
| 1 | Bandera apagada con JWT real, registro ausente y propio no activo | Status baseline y motivo seguro diferente |
| 2 | Módulo 2 sin vínculo, tarea seleccionable y excluida | Diferenciar vínculo ausente de lookup vacío, sin inferir causa histórica |
| 3 | Propiedad ajena e identidad incompatible, con perfiles propios | Rechazo intacto y ninguna asignación divulgada |
| 4 | Gestionado: respuesta ausente/incompleta, aprobación y destino | Motivo real de cada condición alcanzable sin relajar reglas |
| 5 | Fallo real controlado de datos | Punto ejercido, causa y correlación; fallo sin excepción cuando el motor lo exponga |
| 6 | Éxitos Ruta, Flujo, gestionado y módulo 3 | Contrato/URI/token vigentes y SQL antes/después sin mutaciones del GET |
| 7 | Production y correlación | ID real con dos puntos cuando lo emita el host, mismo en HTTP/logs, sin secretos |

Requisitos antes de ejecutar: checkpoint local development, binario/commits revisados, API completa Production y proveedor real, login/JWT reales, entorno/cuenta/conexiones autorizados y supervisión del usuario. La autorización de login no autoriza mutar sus documentos. Preparar exclusivamente bases/contenedores y filas propias aisladas; limpiar solo recursos propios de esa corrida.

Ramas imposibles por esquema real —duplicidad impedida por una clave o éxito incompleto artificial— se verifican con focal/HTTP y dobles identificados. No falsear producción ni reemplazar los grupos alcanzables con esos dobles. Si faltan login, Docker, permisos o infraestructura, dejar validación pendiente; skip, build o justificación no permiten aprobar/cerrar.

Guardar fecha/comando, configuración segura, commits/hash del binario, HTTP/JSON redactado, RequestId/logs, assertions SQL antes/después y limpieza. Tokens y etiquetas se validan en memoria y se redactan al guardar; no persistir conexiones, JWT, secretos ni DTOs completos. Pruebas API no certifican navegador.

## Evidencia de planificación

Los resultados de OpenSpec y la auditoría de planificación están en [refinamiento-plan.json](evidencias/refinamiento-plan.json). El PASS LEG verifica 41 miembros afectados, con once excepciones de compatibilidad justificadas por miembro. El PASS DOC verifica 333 símbolos, cuatro diagramas y un caso de uso. La aprobación ERR final exige completar las pruebas live pendientes y actualizar evidencia/commits.

## Preparación concreta de la corrida live

El runner requiere `RUN_SCRUM488_LIVE_E2E=1` y `SCRUM488_AUTHORIZATION_FILE` apuntando a una autorización JSON emitida solo después de la confirmación del usuario. Campos: `issueKey: SCRUM-488`, `approvedByUser: true`, `supervised: true`, `fixtureScope: disposable-container-only`, `loginScope: existing-account-read-only`, `environment: local-complete-api-production` y `account` igual a la cuenta autorizada configurada. No contiene contraseña ni token.

La corrida obtiene JWT por el endpoint de login real local configurado (`http://localhost:5022` por defecto; `SCRUM488_LOGIN_BASE_URL` permite otro endpoint local autorizado). No inicia un host de login con conexiones documentales reales. Levanta la API completa Production en hosts propios y redirige todos los nombres de conexión configurados/heredados al contenedor aislado, incluidos aliases que no usa el GET. Deshabilita el broker de correo y los workers OCR/Office mediante sus opciones existentes, usa una carpeta de uploads propia y no carga perfiles privados adicionales. El worker de recuperación de tipologías permanece real, pero solo puede consultar el proveedor propio sin tablas/documentos históricos.

Las mutaciones de preparación ocurren únicamente en el contenedor. Cada GET compara huellas de tablas antes/después y exige correlación del logger del controlador. No se ejecutan POST de terminación. La limpieza valida nombre y label de ownership antes de eliminar el contenedor. [runner-isolation-preflight.json](evidencias/runner-isolation-preflight.json) registra cuatro verificaciones en memoria de nombres de conexión JSON/JSONC; no acredita arranque ni E2E.

Preflight observado: Docker instalado, motor `dockerDesktopLinuxEngine` detenido/no disponible. No se inició Docker ni se prepararon fixtures. Falta confirmar cuenta/entorno y supervisión. Esa condición no convierte los siete grupos en aprobados.
