# Riesgos, compatibilidad y transición — SCRUM-509

La migración elimina la suficiencia del permiso histórico en nueve acciones. Una sesión que solo lo tenga recibirá 403 hasta que se le concedan capacidades mediante un perfil autorizado y obtenga un JWT nuevo. No se concede por nombre de perfil ni por disponer del menú.

CONSULTAR, CONFIGURAR y OPERAR son independientes. Una admisión con OPERAR puede retornar statusUrl cuyo GET exige CONSULTAR; esto debe reflejarse en el cliente. Ninguna capacidad administrativa concede texto documental ni evita ACL persistida, prioridad de grupos, ámbito o versión actual.

Las concesiones se preparan parametrizadas y sin ejecutar sobre perfiles existentes. Los JWT ya emitidos mantienen sus claims hasta expirar; revocación de RBAC debe observarse con nuevo login. La revocación de ACL documental se consulta de forma persistida y debe impedir lectura con el mismo token. [Plan de transición](Implementacion/Transicion.md).

La reversión no promete atomicidad global de archivos ni restaura automáticamente estados previos. Detectar cambios concurrentes, conservar auditoría y revertir únicamente cambios propios comprobados. La versión anterior de Services vuelve a exigir el permiso histórico, por lo que una reversión binaria también requiere evaluación de autorizaciones.

Bloqueos actuales: la entrega local development no completó porque la API iniciada desde Visual Studio (PID 33112) mantiene DLL bloqueadas; se solicitó permiso para detener solo esa instancia. Los E2E reutilizados, emisión normal, datos existentes, revisión visual y gates finales siguen pendientes. Las pruebas focales y SQL aprobadas se describen con sus límites en [07](07-Pruebas.md).
