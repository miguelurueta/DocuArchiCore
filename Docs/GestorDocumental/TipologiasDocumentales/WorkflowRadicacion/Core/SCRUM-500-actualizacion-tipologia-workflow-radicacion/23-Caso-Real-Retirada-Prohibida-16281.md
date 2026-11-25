# Caso real de retirada prohibida — CONTABIL / 16281

Estado: **REAL-RA-02-REQUIRED ejecutado y verificado — PASS técnico del rechazo esperado**. El usuario indicó continuar el flujo de pruebas reales bajo supervisión. La configuración vigente exige tipología; se probó la variante de rechazo prevista para REAL-RA-02 en el [plan de E2E](14-E2E-Real-Supervisado.md). No se modificó la política para obtener otro resultado.

## Petición y resultado

Login real Gestión **141** / radicador **27**, permiso ra.documentos.cambiar-tipologia presente y destino documental DA comprobado. Una sola petición PATCH a /api/gestor-documental/tipologias-documentales/actualizacion/workflow-radicacion/16281, con Contexto=RADICACION, NombreGabinete=CONTABIL, Radicado=2600496700166, Tipo=entrante y **IdTipologiaDocumental=null explícito**. No se omitió el campo, no se envió cero ni se reutilizó un marcador anterior.

Resultado: **HTTP 409 en 150 ms**, success=false, data=null y **TIPDOC-UPD-TYPOLOGY-REQUIRED**. RequestId **0HNQ9MIVI7L10:00000001**. La petición llegó al planificador de retirada y fue rechazada por la política acreditada, no por ausencia de permiso ni por binding.

| Comprobación | Antes | Después independiente |
|---|---|---|
| Configuración / trámite | 30 / 296 | Igual |
| OBLIGA_LISTA_CHEQUEO | 1 | 1 |
| Documento 16281 | Factura 44; clasificación 49/5/9 | Igual |
| Inventario 23411 | Factura 44; clasificación 49/5/9 | Igual |
| Otros campos del gabinete / inventario | 41 / 45 comparados por hash | Mismos hashes |
| Expediente / índices del documento | Ninguno | Ninguno creado |
| Auditorías de actualización, inventario / documento | 1 / 1 | 1 / 1; mismos IDs y hashes |
| Firmas / versiones vinculadas | 0 / 0 | 0 / 0 |

El runner hizo una lectura posterior al PATCH y el verificador volvió a consultar de forma independiente. Ambos conservan todos los campos comparados, relaciones de Gestión/radicador, contexto, reglas y permisos, además de la política 30. No se borraron registros, se alteraron flags ni se ejecutó SQL de escritura fuera de la API.

## Contrato HTTP y correlación

La respuesta serializada contiene errors[].Code/UserMessage y meta.RequestId. Metadata.Stage=**planning**, Operation=**PrepararRetiradaTipologia**, TechnicalCode=null y TechnicalDetail controlado: **La política vigente acreditada no permite retirar la tipología.** El log registra el mismo RequestId, errorCode, metaStatus=error y usuario 141. Las comprobaciones no encontraron los secretos configurados evaluados, SQL crudo, rutas absolutas ni stackTrace en la respuesta. No se guardaron JWT, contraseñas ni cadenas de conexión.

PoliticaRetiradaTipologiaRepository exige una configuración única con valor conocido 0/1; PreparadorTransaccionalTipologia consulta esa política antes de planificar una retirada. PlanificadorMutacionTipologiaDocumental rechaza exigeTipologia=true con el código observado y ErrorActualizacionTipologiaFactory establece el 409 y el diagnóstico público controlado. Esta lectura de código se contrasta con la respuesta y el log de la ejecución real.

## Exploración de restricciones y alcance

La [exploración de solo lectura 223](Evidencias/223-exploracion-restricciones-reales-radicados-acordados.json) encontró cuatro documentos en los dos radicados acordados: todos tienen inventario vinculado, no hay registros electrónicos de firma ni versiones y los flags de firma son cero. El expediente relacionado 575 está disponible. No se encontró entre esos datos un candidato de documento firmado, expediente cerrado o inventario ausente; **esos escenarios no se declaran ejecutados**. Los trámites 296 y 307 tienen política obligatoria 1.

Este caso cubre REAL-RA-02 en su variante de **retirada rechazada por política**. No acredita la retirada exitosa con política permisiva ni una retirada Workflow. No se cambió una configuración real para fabricar esos escenarios. XML no aplicable al documento 16281 sin expediente; no se atribuye una comparación XML a esta ejecución.

La API completa se ejecutó temporalmente en Production local con las fuentes y ensamblados comprobados. Las 20 fuentes de almacenamiento cotejadas conservan sus hashes. No hubo cambios C# productivos, de almacenamiento, esquema, permisos o configuración persistida. Se detuvo únicamente el host temporal PID **42436** tras la verificación independiente. **Factura 44 permanece aplicada**. La matriz restante, revisión del usuario y gates de ERR/DOC/LEG mantienen abierto SCRUM-500.

## Evidencias

- [224: preflight y política real](Evidencias/224-preflight-real-retirada-prohibida.json).
- [225: host completo Production local](Evidencias/225-host-real-retirada-prohibida-arranque.json).
- [226: login, único PATCH, 409 y lectura posterior](Evidencias/226-e2e-real-retirada-prohibida-resultado.json).
- [227: lectura independiente y correlación](Evidencias/227-e2e-real-retirada-prohibida-verificacion.json).
- [228: host temporal detenido](Evidencias/228-host-real-retirada-prohibida-detenido.json).

Runner: Tools/e2e-agent/run-scrum500-real-withdrawal-required.cjs; lector: src/scrum500RealWithdrawalRequiredCase.cjs. Marcador específico, una petición, sin reintentos automáticos. Las lecturas previas y posteriores abortan ante errores SQL; una lectura fallida no equivale a ausencia de registros.
