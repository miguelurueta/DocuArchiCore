## Why

El operador exige que las comprobaciones de columnas/esquema se generen en un archivo independiente. El SQL principal debe mostrar lo solicitado para crear menús y sus relaciones, sin diagnóstico técnico ni reordenamientos automáticos ajenos a la creación.

## What Changes

- Agregar 00-prevalidacion.sql y retirar sus comprobaciones de 02-ensayo.sql.
- Mantener un protocolo de misma conexión/transacción ligado a plan/revisión/fingerprint para impedir ejecutar un ensayo sin su prevalidación o con autorización sobrante de otro paquete.
- Mantener verificación posterior en 03-verificacion.sql y explicar orden en UI/informe/manifiesto. Paquete pasa de cuatro a cinco archivos.
- OCR predeterminado deja de reordenar Contexto Histórico/Terceros; órdenes explícitas de plantillas avanzadas se conservan como intención revisable.
- Probar archivos separados, descargas, protocolo/replay/rollback y compatibilidad de errores; comprobar solo precondiciones SELECT en MySQL real cuando sea posible, sin DML.

## Capabilities

### New Capabilities
- `asistente-local-sql-prevalidacion-separada`: prevalidación técnica y SQL de creación independientes.

### Modified Capabilities
Ninguna especificación publicada.

## Impact

Asistente local PS/HTML/JS/catalogo, tests y documentación propia con SCRUM pendiente. Extiende inventario de archivos de API local y selector de descarga; ERR-01..08 aplicable. Sin API principal/C#/CI, SQL aplicado al destino ni modificación de descargas previas. Antecedente sql-alcance-acotado.
