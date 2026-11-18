# Conservación de adjuntos y seguimiento posterior

El usuario aprobó conservar las copias de adjuntos del equipo de pruebas, sin borrado automático, mientras se completa SCRUM-246. Solicitó dejar explícito que la política definitiva se debe definir después.

## Política vigente para las pruebas locales

| Decisión | Configuración |
|---|---|
| Modo | RetainAllDuringTests |
| Copias preparadas válidas y comprometidas | Conservar |
| Envíos exitosos | Conservar |
| Fallidos e inciertos | Conservar para revisión |
| Borrado automático | Desactivado |
| RetentionDays | null |
| Fuente de la decisión | Confirmación expresa del usuario |

Se registró en `EmailDispatch:Attachments:Lifecycle` del perfil privado. Es metadata de la política aprobada; el motor actual no tiene un limpiador TTL activo. El comportamiento vigente de conservar las copias coincide con esa decisión. La retirada inmediata de sondas temporales propias o de copias incompletas rechazadas durante preparación no es un borrado por antigüedad de adjuntos válidos.

Se comprobó de nuevo Outbox 4, el manifiesto, los bytes del PDF y su respaldo local: integridad correcta y cero archivos eliminados. La política no afecta los originales del gabinete ni cambia la integración documental diferida. Tampoco activa productores, Workers permanentes ni adjuntos de trámites.

## Seguimiento que queda registrado

Al cerrar SCRUM-246, revisar esta política para acordar la conservación definitiva antes de habilitar un ciclo de limpieza en producción. El cierre del ticket **no activa ningún borrado por sí solo**.

Los 30 días para copias de envíos exitosos son una propuesta futura, no una regla aprobada ni programada. Deben definirse expresamente el plazo y su fecha de inicio, excepciones documentales, tratamiento de fallidos/inciertos, huérfanos, respaldo y evidencia de auditoría. La implementación de eliminación debe coordinarse con referencias persistidas y productores concurrentes, incluir simulación previa y pruebas de que no borra archivos activos o compartidos.

El responsable y la fecha concreta de esa decisión posterior quedan por acordar. Esta nota mantiene visible el seguimiento y evita que la conservación temporal se convierta accidentalmente en una eliminación automática.

## Evidencia y alcance

[Política aprobada](Evidencias/retention-local/approved-policy.json) y [verificación de integridad/conservación](Evidencias/retention-local/inspection.json).

Se completa el criterio local de 10.5 conforme a la política vigente: almacenamiento y scanner instalados/verificados, conservación acordada y limpieza automática desactivada. El respaldo externo, almacenamiento compartido entre servidores, despliegue general y política definitiva siguen sujetos a sus criterios separados; esta decisión no los declara resueltos.
