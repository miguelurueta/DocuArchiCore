## Context

MostrarRevision y ejecutar deshabilitan exportar si !revision.aplicable. El servidor marca no aplicable únicamente cuando un nodo nuevo no tiene IdMenuPrincipal reservado y rechaza exportación directa por exigir-reservas-destino. Confirmaciones no sustituyen reservas.

## Decisions

### D-01 Estado único

actualizarEstadoExportacion centraliza explicación y habilitación. Sin plan, borrador, confirmaciones pendientes o tarea en curso no se habilita. Solo revision.aplicable estrictamente true habilita tras confirmaciones requeridas. El servidor conserva autoridad para vigencia, snapshot y reservas.

### D-02 Recuperación guiada

Derivar menús pendientes del árbol del plan: proposed true e id null. Mostrar nombres/códigos con textContent, sin inyectar HTML. Si no hay detalle concreto, explicar bloqueo sin inventar campos. Botón Completar reservas vuelve al destino, invalida el plan y enfoca el primer ID pendiente existente sin recargar destino ni borrar responsable/motivo/reservas ya capturadas. Repreparar produce revisión nueva con confirmaciones reiniciadas.

### D-03 Evidencia

Navegador y HttpListener reales usando módulos normales; solo Obtener-SnapshotRbac se sustituye en harness por fixture sin DB. Verificar borrador incluso confirmado bloquea, POST directo rechazado, retorno conservando datos, reservas completas, confirmaciones y paquete de cuatro archivos descargable con SQL que termina en ROLLBACK. Regresión de validación de campos.

## Risks

Reservar un ID requiere procedimiento DBA real del destino; no se calcula MAX+1 ni se inventan IDs al operador. Las pruebas no aplican SQL ni certifican destinos reales. La expiración y concurrencia siguen protegidas en servidor; no prometer habilitación permanente. ERR/LEG C# no aplican: frontend sin modificación de contrato ni manejo de errores HTTP.
