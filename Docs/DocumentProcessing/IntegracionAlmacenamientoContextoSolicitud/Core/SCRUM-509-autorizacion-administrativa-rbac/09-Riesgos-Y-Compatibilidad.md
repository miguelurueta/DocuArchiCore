# Riesgos, compatibilidad y transición — SCRUM-509

La migración elimina la suficiencia del permiso histórico en nueve acciones. Una sesión que solo lo tenga recibirá 403 hasta que se le concedan capacidades mediante un perfil autorizado y obtenga un JWT nuevo. No se concede por nombre de perfil ni por disponer del menú.

CONSULTAR, CONFIGURAR y OPERAR son independientes. Una admisión con OPERAR puede retornar statusUrl cuyo GET exige CONSULTAR; esto debe reflejarse en el cliente. Ninguna capacidad administrativa concede texto documental ni evita ACL persistida, prioridad de grupos, ámbito o versión actual.

Las concesiones permanentes se aplicaron expresamente a ADMINISTRADOR. El perfil temporal del E2E-A quedó desactivado, con membresía y concesiones inactivas y auditoría preservada. Los JWT ya emitidos mantienen sus claims hasta expirar; revocación de RBAC debe observarse con nuevo login. La revocación de ACL documental se consulta de forma persistida y debe impedir lectura con el mismo token. [Plan de transición](Implementacion/Transicion.md).

La reversión no promete atomicidad global de archivos ni restaura automáticamente estados previos. Detectar cambios concurrentes, conservar auditoría y revertir únicamente cambios propios comprobados. La versión anterior de Services vuelve a exigir el permiso histórico, por lo que una reversión binaria también requiere evaluación de autorizaciones.

Limitaciones de pruebas pendientes: falta la tabla durable previa de SCRUM-453 y no hay intenciones aptas de los candidatos seleccionados. Ampliar el backfill queda fuera del alcance, y su ausencia no se convierte en una nueva dependencia de SCRUM-509. La entrega development y E2E-A ya aprobaron. Ver [hallazgos y delimitación](Pruebas/Hallazgos-E2E-D.md); la revisión de aceptación y los pasos finales conservan sus estados reales.
## Resultados existentes posteriores a la prueba — 2026-12-17

E2E-D de PROTOCOLO ejecutado: política/pausa, backfill/replay/reinicio/resume, timeout nativo/retry y lectura ready/ACL sobre 5009. El backfill completó el recorrido con uno procesado y tres fallos de formato en conjuntos .00000. Es una limitación del preparador existente, fuera de la migración de permisos; no se amplía el contrato ni se crea una dependencia Jira. La evidencia registra el resultado parcial por documento, sin afirmar extracción de los cuatro.

El worker OCR selecciona trabajos por alias DA. La ventana autorizada y los controles de colas evitaron trabajar sobre filas ajenas: las huellas agregadas de las 29 tablas previas coincidieron. Este resultado no transforma la selección por alias en aislamiento permanente por scope. La tabla creada por el usuario conserva TABLE_COMMENT vacío, documentado sin ALTER. La política propia fue restaurada y los derivados/auditorías se conservaron.
