# Despliegue, activación y recuperación

## Alcance y estado

SCRUM-453 está integrado en main según [cierre histórico](../Evidencias/cierre-verificado.json). Integración Git/CI no significa migración aplicada ni OCR activado en producción. Esta corrección es documental; no altera settings, JWT, proxy React, publish ni servicios en ejecución.

## Prerrequisitos

1. Revisar documentación previa450/451/452 y compatibilidad del manifiesto de commits; esquema y workers previos deben existir.
2. Resguardar la base y verificar provider MySQL5.1/InnoDB. Ejecutar00-preflight mediante procedimiento operativo aprobado; comprobar base objetivo, tablas/index/FK y ausencia de conflicto de tabla existente.
3. Aplicar01-up solo en la base/ámbito autorizado; detener al primer error (DDL no transaccional). Ejecutar02-verificacion; registrar servidor/base sin credenciales, fecha, revisión y resultado. Los fixtures E2E no sustituyen esta evidencia.
4. Reconstruir conjunto compatible: Models/DTOs → Repository → Services → API → Core. Abstractions se fija al commit de dependencia existente. Desplegar el conjunto compatible y validar resolución DI, sin mezclar DLL antiguas.
5. Verificar alias firmado y una única entrada BaseScopes por alias; metadatos de gabinete y permisos persistidos. No configurar estas identidades desde body/query.
6. Verificar perfil y motor OCR/Office, ejecutables/proveedores/directorios con permisos del servicio y almacenamiento físico previos. No copiar claves ni connection strings de ejemplos o evidencias.

## Configuración y activación explícita

Configuración del servidor: DocumentProcessing:StorageIntegration (Enabled/BaseScopes), Dispatch (Enabled y opciones previas), Query (presupuestos453). Workers: DocumentProcessing:OcrWorker y OfficeWorker. Se conserva el mecanismo de configuración existente del entorno; no existe un archivo nuevo obligatorio ni se cambia Program.cs. Revisar los valores efectivos del proceso publicado (incluidas variables y overrides del host), sin imprimir secretos.

Administración API: GET policy del nivel base/gabinete para obtener revisión; PUT policy habilita/deshabilita con perfil válido y expectedRevision. Gabinete inherit usa política base. PUT pause pausa/despausa independientemente del motor. Ambas revisiones corresponden al mismo nivel de política: releer después de otra escritura. Un gate de servidor apagado o pausa efectiva mantiene aceptaciones paused. No activar masivamente al aplicar SQL ni al publicar binarios.

Query por defecto: MaxDocuments=200, MaxChunks=10000, MaxVerificationBytes=67108864 y TimeoutSeconds=15. Caps: documentos999, chunks10000, timeout120; bytes debe ser positivo. Presupuesto se comparte por petición; lectura directa también verifica bytes/chunks. La cancelación es cooperativa; el proveedor puede tardar más que el timeout configurado. Cambiar pageSize no reduce el conjunto que hay que acreditar para obtener total exacto.

## Comprobaciones después de despliegue

- Sin token:401 en rutas seleccionadas. Admin sin permiso:403; lectura sin permiso:404 sin texto/metadata ajenos.
- GET policy muestra ámbito/revisiones efectivos; pausa puede guardarse aun con perfil no ejecutable.
- Con datos de prueba autorizados y plan de activación aprobado, almacenar un documento soportado por flujo existente, esperar job automático y consultar texto/search; comprobar original intacto y misma versión.
- Correlacionar X-Correlation-ID/meta.RequestId con log seguro; no habilitar logging de body/SQL/tokens para diagnosticar.
- Si hay error de presupuesto, restringir documentId/alcance; medir capacidad antes de aumentar límites. No presentar fixtures E2E como medición productiva.

No ejecutar runner vivo sobre una base de negocio. El runner de453 crea bases GUID propias y conserva únicamente fixtures sintéticos; necesita permisos locales específicos y herramientas de extracción instaladas, según07.

## Recuperación por escenario

| Escenario | Diagnóstico | Acción y verificación |
|---|---|---|
| Policy/profile inválido |400 PROFILE_INVALID o500 QUERY_CONFIGURATION_INVALID | Revisar perfil/motor del entorno; pausar con PUT pause si se requiere detener nuevas admisiones/dispatch; no borrar texto |
| CAS409 | Revisión cambió | GET recurso, revisar diferencia y repetir nueva acción con revisión actual |
| Timeout/red después de POST | Resultado de aceptación incierto | Repetir body/clave exactos; consultar operationId si se recibió; no nueva clave automática |
| Retry409 | Estado/lease/versión/fallo no recuperable | Releer intención/operación y diagnóstico; no forzar estados ni reiniciar contadores |
| Backfill paused/failed | Política/gates/estado y checkpoint | Restaurar condición autorizada y POST resume con revisión actual/clave nueva; verificar avance conservado |
| GET200 failed/partial | diagnostics del archivo | Mostrar causa segura y requestId; administrador decide recuperación; no reintentar desde GET |
| obsolete tras cambio físico | Versión no corresponde al conjunto actual | Consultar última intención; seguir admisión/recuperación existente para nueva versión, no servir artefacto anterior |
| DB/rollback fallido |500 con causa segura/SecondaryFailure | Soporte investiga correlación; conservar fallo primario y evidencia durable; no borrar operación |

## Rollback

Seguir [03-rollback-aplicacion](../Sql/03-rollback-aplicacion.md). Detener nuevas acciones/dispatch mediante gates/pausa según procedimiento operativo; dejar que trabajos ya iniciados se manejen por el worker existente. Restaurar conjunto compatible de aplicación y conservar tabla/evidencia administrativa. No DROP automático, no borrar jobs/snapshots/operaciones y no resetear checkpoints. El rollback de aplicación no revierte por sí mismo DDL ni efectos ya confirmados.

## Límites conocidos

No UI de453, no ACL universal WF/RA/Solicitud ni cancelación de operación pública. Consulta de texto conserva acceso con OCR apagado pero depende de permisos, metadatos y físico disponibles. No hay atomicidad distribuida DB/FS/permisos. Un poller debe usar backoff/cancelación de espera; detener fetch no revoca una aceptación durable. Los repositorios Git permanecen privados fuera de la ventana final autorizada; esta corrección no abre esa ventana.
