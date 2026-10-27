# SCRUM-450 — Observabilidad y operación

## Alcance observable

Esta fase añade persistencia/invariantes internas, sin ejecutor nuevo. No declara métricas de throughput, duración OCR o completitud de extracción real: corresponden al worker de fase 3.

- Intención: request_id, identidad técnica, admission_key/dedupe_key, status, revision, attempts, lease_owner/lease_until, next_attempt_at y last_error_code.
- Política: revision, actor administrativo, request_id y auditoría before/after.
- Retención: referencia opaca y liberación con released_at/released_by/release_request_id.
- Fallos DB: DatabaseOperationDiagnostics conserva causa primaria y secundarias de rollback en memoria. No serializar ese objeto a HTTP ni imprimir SQL, credenciales, rutas o contenido.
- Usuario originador no condiciona admisión/ejecución. No añadir logging por usuario para decidir elegibilidad.

El nuevo componente no publica logs de excepciones crudas ni incorpora un nuevo sistema de logging. La correlación durable está en request_id/auditoría; fases con HTTP/worker deben añadir sus eventos operativos y pruebas de correlación siguiendo ERR-01..08.

## Configuración de identidad técnica

Ejemplo sin credenciales:

```json
{
  "DocumentProcessing": {
    "StorageIntegration": {
      "BaseScopes": { "DA": "base-documental-principal" }
    }
  }
}
```

La clave DA debe existir en IDbConnectionFactory. Aliases que representen la misma base documental usan el mismo ScopeKey; bases diferentes usan claves diferentes. No derivar ScopeKey de password, ruta física o usuario. Renombrar un alias no cambia la identidad documental si se mantiene la clave estable. El lector de vínculo valida también el scope del alias registrado en el job.

Esta configuración no habilita OCR. Sin política, el resultado es deshabilitado. No se ha editado appsettings ni activado procesamiento productivo.

## Despliegue y rollback

1. Inventariar esquema real, tipos InnoDB/unsigned BIGINT de jobs/artefactos y colisiones de nombres.
2. Aplicar 01-up-mysql51.sql a la base seleccionada. Contiene siete CREATE TABLE directos; no utiliza rutinas, variables, PREPARE ni delimitador especial. Comprobar previamente los requisitos del paso 1 y configurar el cliente para detenerse ante errores.
3. Desplegar componentes aditivos Models -> Repository -> Services -> Api. No hay endpoints o disparadores nuevos.
4. Ante incidente, conservar documentos/jobs/evidencias. La reversión de binarios no requiere borrar tablas.
5. 02-down-empty-mysql51.sql solo acepta las siete tablas propias, completas y vacías, sin dependencias externas. Ante datos se niega; exige plan explícito de preservación.

MySQL 5.1 no tiene SIGNAL ni DDL transaccional. El alta simplificada ejecuta DDL directo y una falla puede dejar tablas creadas parcialmente; detenerse e inventariar antes de reanudar. No reejecutar con IF NOT EXISTS para adoptar objetos desconocidos. El rollback conserva SET/PREPARE/EXECUTE y devuelve SCRUM450_DOWN_BLOCKED sin ejecutar DROP cuando fallan las comprobaciones iniciales. Ejecutar el rollback entero en la misma sesión y revisar esos resultados. No deshabilitar FOREIGN_KEY_CHECKS. Ejecutar durante una ventana sin escrituras ni cambios concurrentes de esquema: las comprobaciones y el DDL no son atómicos.

La corrección de ejecución manual y sus verificaciones se registran en [Sql/README.md](Sql/README.md). Las evidencias v1 conservadas describen el script anterior con procedimientos; no acreditan los bytes de v2.

Las pruebas usan exclusivamente bases nuevas scrum450_test_<GUID> del servidor local; su fixture valida nombres creados por la ejecución antes de eliminarlas. No modifica tablas de la base configurada de la aplicación.

## Administración futura

Consulta de trabajos/estados, reintento manual, backfill y seguimiento/reanudación se diseñan en 04-Contratos y se implementan en fases 3–4. Se mantiene separación entre pausa, retry y procesamiento histórico. Este ticket no entrega pantalla React ni esos endpoints ejecutables.
