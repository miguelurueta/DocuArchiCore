# Riesgos y compatibilidad

- Configuración operativa no confirmada: los aliases locales carecen de las tablas de correo; consultar `11-Preflight-Resultados.md`.
- E2E real pendiente: no existe ambiente/runner configurado; consultar `07-Pruebas.md`.
- La corrida controlada llega hasta un capturador de `IServiceDespachoCorreo`; valida construcción y orden poscommit, pero no outbox, broker, worker, proveedor ni entrega.
- La capacidad se entrega apagada por defecto. `NotRequested` en ese modo significa “integración no habilitada”, no “correo aceptado” ni “correo fallido”.
- La prueba documental valida existencia, firmas, sobrecargas y una sintaxis Mermaid soportada; no demuestra por sí sola fidelidad conductual completa ni cobertura exhaustiva de casos de uso.
- La notificación se solicita en proceso después del commit. Una caída entre commit y llamada se recupera mediante el marcador canónico pendiente y replay, pero requiere que el cliente reintente con la misma clave.
- La transición puede ser exitosa aunque el correo sea rechazado o su publicación quede incierta; el consumidor debe respetar la alarma.
- La infraestructura genérica de eventos Workflow sigue existiendo, pero no es el worker de correo de SCRUM-380.
- La publicación multirrepositorio conserva temporalmente una sobrecarga obsoleta de `IServiceDespachoCorreo` sin `idEmpresa`. Esa firma falla cerrado con `EMAIL_COMPANY_REQUIRED` antes de cualquier I/O; no infiere empresa y debe retirarse cuando no existan consumidores anteriores.
- SCRUM-418 no deriva correo de un conector inexistente: `ManagedDestination` conserva
  `Notification=NotRequested`, no consulta eventos, no crea outbox de conector y no invoca el
  dispatcher. `ManualConnector` conserva sin cambios sus eventos y recuperación poscommit.

Pendientes de revisión exhaustiva: frontend real, bases distintas a los tres aliases locales, despliegue productivo del broker/worker y todo componente histórico de Workflow no invocado por esta integración.

## Rollback

La reversión se documenta en `12-Despliegue-Y-Rollback.md`: deshabilitar la integración, preservar outbox/estados y revertir solo un conjunto multirrepositorio compatible. En modo apagado se devuelve `NotRequested`; cuando el rollout está activo, un fallo de correo sí produce alarma. Nunca se revierten tareas ya confirmadas por un fallo de correo.
