# SCRUM-485 — Matriz de marcadores y preparación E2E comparativa

Revisión de código y contexto local: 2026-11-02T22:38:15.485Z. Complementa 10-Ampliacion-Correcciones-Alta-Radicacion.md y conserva la evidencia original. Esta revisión precedió a la ejecución positiva posterior documentada en [13-E2E-Real-Comparacion-Legacy.md](13-E2E-Real-Comparacion-Legacy.md).

## Matriz comprobada del alta entrante normal

| Modalidad backend | Plantilla inicial | Registro general inicial | Confirmación Workflow |
|---|---|---|---|
| 1 | flow_tipo configurado | 0 | No se fuerza el marcador 7 por el alta |
| 2 | 2 | 0 | Plantilla 2 a 7 únicamente al confirmar vínculo DA de la tarea nueva |
| 3 | 2 | 0 | No se fuerza creación Workflow ni marcador 7 |

Trazabilidad legacy: Class_tipo_doc_entrante.vb, Determina_Suberadicado_Tipo_Tramite (1102), obtiene flow_tipo. ClassRadicador.vb, Registra_Radicacion_entrante (1484..1493), aplica 2 a módulos 2/3 y conserva la configuración para los demás; el registro general comienza en 0 (1737). Class_ra_rad_estados_modulo_radicacion.vb, Asignar_radicado (1499..1513), mantiene DA 0, vincula la tarea y escribe marcador 7 después del éxito. La consulta PRODUCCION filtra Flag_Flow=2 (ClassRadicador.vb:7966/7969); ClassAlmacenamiento.vb:6109 distingue 1 al preparar contexto Workflow de almacenamiento.

En el código moderno los productores están en ValoresInternosAltaRadicacion.ObtenerMarcadorInicialPlantilla, RegistroPlantillaBuilder.ConstruirRegistroPlantilla y RegistroGeneralBuilder.ConstruirRegistroGeneral. La confirmación está en RaRadEstadosModuloRadicacionR.ConfirmarMarcadorPlantillaVinculadaAsync. La búsqueda de referencias en Services/Repository no encontró otros lectores funcionales de Flag_Flow en esos repositorios; CamposFijosRadicacionEntrante solo declara su nombre como campo conocido.

Fuentes, hashes y límites: [matriz-marcadores-retoma-2026-11-02.json](Evidencias/matriz-marcadores-retoma-2026-11-02.json). No se trasladan al endpoint entrante normal los marcadores 5 de otros recorridos internos legacy ni 777 de correspondencia. Estado DA, ESTADO_TAREA y marcadores de actividad Workflow conservan significados separados.

## Contexto real del caso comparable

La lectura actual del catálogo encontró una sola ruta habilitada: 9. Coincide con tipo_doc_entrante.id_ruta del trámite 3 y con la ruta del actor Gestión 141. El actor tiene usuario Workflow 137, grupo 44 y actividad 91. Estas filas son datos de prueba observados, no constantes de implementación.

La implementación general de ValidaPreRegistroWorkflowService selecciona rutasWorkflowResult.data.FirstOrDefault(); el repositorio filtra Estado_Ruta=1 y ordena id_Ruta ASC. No selecciona por tipo_doc_entrante.id_ruta. La coincidencia del caso actual no demuestra selección por trámite para otras configuraciones. Este punto se registra como límite de la matriz pendiente; no se añade una corrección de routing silenciosa al SCRUM.

La lectura actual de detalle_plantilla_radicado identifica IDENTIFICACION_REMITENTE, MEDIORECEPCION y PLACA como campos dinámicos obligatorios/activos. El formulario legacy de referencia contiene los dos primeros y no contiene PLACA. Se respeta la aclaración del usuario: PLACA es independiente de interna/externa; el arnés no suministra un valor ficticio ni modifica metadata.

## Arnés real de casos negativos

Comando preparado: npm.cmd --prefix Tools/e2e-agent run e2e:scrum485:comparable -- --live --current-test-db --negative-only.

Tools/e2e-agent/run-scrum485-comparable.cjs reutiliza el arranque de API y lector MySQL del launcher original. Comprueba fuentes y binarios de Services/Repository por hashes, inicia la API completa en Production, usa login/JWT reales y prueba la entrada legacy sin PLACA con ambos valores válidos de TipoRadicado. Esto comprueba la validación; no elige un TipoRadicado para el caso positivo. Compara contadores de ocho tablas de negocio antes/después y conserva un reporte sin payload, credenciales ni contenido documental.

El launcher original conserva su comando y comportamiento CLI. Sus utilidades ahora pueden importarse sin ejecutar el alta original y cada arnés cierra únicamente sus propios procesos API. No se ejecuta el escenario antiguo con su payload de julio ni su vencimiento fijo de más siete días.

Actualización posterior: ante la solicitud expresa de ejecutar la E2E, se reutilizaron TipoRadicado INTERNA (2) y PLACA del fixture moderno existente 0098, sin inventar valores ni modificar metadata. La elección del fixture la hizo el agente y no se presenta como respuesta del usuario. Se crearon 0101 y 0102; resultado y diferencias en 13-E2E-Real-Comparacion-Legacy.md.

## Resultado real de validación de entrada

Se ejecutó el comando negativo con API completa Production, DI original, login/JWT reales y las bases locales DA/WF. Dos casos aprobados: TipoRadicado EXTERNA (1) e INTERNA (2), ambos HTTP 400, success=false y únicamente PLACA en los campos de validación. Los contadores de las ocho tablas de negocio coinciden antes/después. No se interpreta el conteo por sí solo como auditoría de cada valor de fila; el servicio retorna la validación antes de llamar al repositorio de alta.

Evidencia: [e2e-comparable-negativos-2026-11-02.json](Evidencias/e2e-comparable-negativos-2026-11-02.json). La prueba no impone relación de PLACA con interna/externa, no inventa su contenido y no elige un TipoRadicado para la aceptación positiva. Los errores de campo conservan su contrato preexistente; este arnés no implementa una migración general de errores.

El primer arranque bajo sandbox falló con acceso Win32; el segundo intento detectó una preparación incompleta de variables del perfil de autenticación en el arnés nuevo. Se reutilizó la preparación del launcher existente y se repitió la ejecución fuera del sandbox con éxito. Los intentos se conservan en retoma-e2e-intentos-2026-11-02.json. No se cambió lógica C# para acomodar estas pruebas.
