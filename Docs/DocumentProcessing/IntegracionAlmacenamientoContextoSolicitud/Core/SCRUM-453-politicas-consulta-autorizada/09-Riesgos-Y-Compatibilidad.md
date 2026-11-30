# Riesgos, compatibilidad y entrega

La tabla administrativa es aditiva y MySQL5.1/InnoDB. No ejecutar un DROP automático como rollback ni borrar operaciones con evidencia histórica. Desplegar productores antes que consumidores según el DAG Models/DTOs → Repository → Services → API → Core. La migración debe aplicarse mediante el proceso de despliegue; ejecutar tests sobre fixtures no certifica la base de aplicación.

Preservar contratos de jobs, guardado documental, enlaces y snapshots existentes. La nueva pausa no exige perfil/motor válidos, permite detener procesamiento y conserva el resto de configuración. Desactivar OCR no borra texto ni revoca permisos de lectura.

Presupuestos configurables en `DocumentProcessing:StorageIntegration:Query`: MaxDocuments=200, MaxChunks=10000, MaxVerificationBytes=67108864 y TimeoutSeconds=15. Los máximos admitidos son999 documentos,10000 fragmentos y120 segundos. El timeout es cooperativo: no promete un deadline absoluto para todas las operaciones del proveedor SQL. Exceso produce400 sin totales/páginas parciales. No hay medición de capacidad productiva aprobada hasta registrar la prueba propia.

La autorización genérica cubre metadatos activos, precedencia persistida grupo/usuario y existencia documental. ACL adicionales de cada origen deben componerse antes de contar/paginar; esta API no las concede. La revalidación detecta revocaciones durante la petición sin prometer una transacción distribuida entre permisos, SQL y sistema de archivos.

Trabajar en checkouts principales, sin worktree nuevo. Conservar cambios locales del usuario y configuración de API/Visual Studio. Los siete repos permanecen privados durante implementación; la autorización existente limita la ventana pública a CI/merge final y exige restaurar privacidad. No publicar ni archivar con E2E/ERR/LEG/DOC pendientes.

## Matriz de compatibilidad y límites

| Área | Garantía de esta implementación | Riesgo/límite y mitigación |
|---|---|---|
| Contrato HTTP | Once rutas nuevas con AppResponses; jobs previos conservan catálogo/status/message | Respetar casing mixto del envelope; no reenviar DTO de salida como body |
| Funciones previas | Constructor público AgentContext de dos argumentos y Build histórico conservados; métodos de backfill se enlistan sin nueva conexión | Cambios posteriores deben contrastar consumidor y regresiones, no solo compilar |
| Persistencia | Una tabla aditiva con FK RESTRICT; checkpoint/jobs/snapshots anteriores conservados | Aplicar preflight/migración/verificación en base correcta; DDL no es transaccional; no DROP automático |
| Lectura | Autoriza y verifica conjunto vigente antes de entrega; OCR apagado no impide texto previo autorizado | No transacción distribuida DB/archivos/permisos; revalidar no elimina carrera posterior a respuesta |
| Autorización de negocio | Permiso común gabinete/existencia, precedencia grupo/usuario y ambigüedad denegada | ACL fina WF/RA/Solicitud exige composición por consumidor antes de total/página |
| Rendimiento | Presupuesto acotado y rechazo completo; orden estable | Total exige verificar conjunto antes de paginar; LIKE/collation y acceso físico pueden ser costosos; capacidad productiva no medida |
| Cliente JS | JSON usa números para long/ulong según contrato actual | Fuera de Number.MAX_SAFE_INTEGER se pierde precisión; validar rango o parser sin pérdida, sin cambiar contrato unilateralmente |
| Asincronía | Aceptación durable, replay y resume con mismo recurso público | Cancelar fetch no cancela operación; no hay endpoint cancel; polling acotado y claves conservadas |
| Frontend | Guía y ejemplo de consumo disponibles | No pantalla ni pruebas UI entregadas en453; comprobar integración al implementarla |

[Despliegue/activación/rollback](Implementacion/Despliegue-Y-Recuperacion.md) ofrece la secuencia operativa. La migración no se aplicó a producción ni se activó OCR por cerrar Git/Jira. [Corrección documental](Evidencias/Correccion-Documental.md) distingue revisión actual de evidencia runtime histórica.
