# Riesgos, compatibilidad y transición — SCRUM-509

La migración elimina la suficiencia del permiso histórico en nueve acciones. Una sesión que solo lo tenga recibirá 403 hasta que se le concedan capacidades mediante un perfil autorizado y obtenga un JWT nuevo. No se concede por nombre de perfil ni por disponer del menú.

CONSULTAR, CONFIGURAR y OPERAR son independientes. Una admisión con OPERAR puede retornar statusUrl cuyo GET exige CONSULTAR; esto debe reflejarse en el cliente. Ninguna capacidad administrativa concede texto documental ni evita ACL persistida, prioridad de grupos, ámbito o versión actual.

Las concesiones permanentes se aplicaron expresamente a ADMINISTRADOR. El perfil temporal del E2E-A quedó desactivado, con membresía y concesiones inactivas y auditoría preservada. Los JWT ya emitidos mantienen sus claims hasta expirar; revocación de RBAC debe observarse con nuevo login. La revocación de ACL documental se consulta de forma persistida y debe impedir lectura con el mismo token. [Plan de transición](Implementacion/Transicion.md).

La reversión no promete atomicidad global de archivos ni restaura automáticamente estados previos. Detectar cambios concurrentes, conservar auditoría y revertir únicamente cambios propios comprobados. La versión anterior de Services vuelve a exigir el permiso histórico, por lo que una reversión binaria también requiere evaluación de autorizaciones.

Limitaciones de pruebas pendientes: falta la tabla durable previa de SCRUM-453 y no hay intenciones aptas de los candidatos seleccionados. Ampliar el backfill queda fuera del alcance, y su ausencia no se convierte en una nueva dependencia de SCRUM-509. La entrega development y E2E-A ya aprobaron. Ver [hallazgos y delimitación](Pruebas/Hallazgos-E2E-D.md); la revisión de aceptación y los pasos finales conservan sus estados reales.
