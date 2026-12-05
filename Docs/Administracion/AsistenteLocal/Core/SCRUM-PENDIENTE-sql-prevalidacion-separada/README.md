# Prevalidación separada del registro de menús

Cambio `asistente-local-sql-prevalidacion-separada`, SCRUM pendiente. Antecedentes preservados: [alcance acotado](../SCRUM-PENDIENTE-sql-alcance-acotado/README.md), [IDs automáticos](../SCRUM-PENDIENTE-menus-auto-increment/README.md) y [sesiones activas](../SCRUM-PENDIENTE-renovacion-sesion-actividad/README.md). El procedimiento anterior de cuatro archivos con comprobaciones dentro de 02 queda como historia.

La solicitud del operador es que el archivo principal contenga la creación del menú, y las comparaciones técnicas estén en otro archivo. El paquete nuevo tiene cinco archivos:

| Archivo | Contenido/uso |
|---|---|
| 00-prevalidacion.sql | Comprobaciones de esquema, dependencias y estado. Inicia la transacción y aprueba ese paquete en la conexión actual; no aplica DML |
| 01-resumen.html | Intención, cambios, auditoría e instrucciones del DBA |
| 02-ensayo.sql | Creación/relaciones solicitadas y control mínimo de aprobación; sin information_schema ni diagnóstico posterior; final ROLLBACK |
| 03-verificacion.sql | Consultas de resultado separadas de la creación |
| manifiesto.json | Versión de formato 2 e integridad/tamaños de los cuatro archivos anteriores |

El catálogo OCR predeterminado 1.1.0 crea Procesamiento documental y OCR, su permiso de navegación y dos relaciones: cinco INSERT, ningún UPDATE automático. Conserva Contexto Histórico y Terceros sin reordenarlos ni exigir sus permisos como requisitos de esta nueva navegación. No revoca permisos o relaciones ya existentes. Perfiles/asignaciones siguen siendo opcionales/expresos según el modo actual; un ordenExistente de una plantilla avanzada importada se conserva como intención explícita, visible en revisión.

## Ejecución

1. Abrir una conexión DBA dedicada y configurar el cliente para detenerse al primer error.
2. Ejecutar **00-prevalidacion.sql**. Si precondiciones_ok=0 o aparece error, detenerse y ejecutar ROLLBACK.
3. Con resultado 1, ejecutar **02-ensayo.sql del mismo paquete, en esa MISMA CONEXIÓN**. No ejecutar otro START TRANSACTION entre ambos.
4. El ensayo revierte todo. Para aplicar, revisar una copia de 02 con COMMIT final y volver a ejecutar 00 + esa copia completos, en la misma conexión. Un COMMIT después de un ensayo ya revertido no aplica cambios anteriores.
5. Ejecutar 03 desde otra conexión para consultar el resultado y usar Verificar en el asistente.

00 deja una transacción abierta: terminar con el principal o con ROLLBACK. No se puede validar en una conexión y crear en otra. El principal aislado, de otro paquete o reutilizado sin nueva prevalidación no aplica DML. La aprobación se limpia antes del final. Es un control del procedimiento DBA, no un sustituto de los permisos de MySQL ni una exclusión de toda escritura concurrente fuera de la ventana controlada.

Los paquetes previos no se transforman. Inicie un proceso nuevo, cargue la definición OCR actual y genere un paquete nuevo; no mezcle archivos de paquetes distintos. No se modifican archivos descargados ni bases reales.

[Contrato, arquitectura y diagramas](01-Contrato-Y-Arquitectura.md), [inventario y pruebas](02-Inventario-Y-Pruebas.md), [revisión arquitectónica/ERR](../../../../../openspec/changes/asistente-local-sql-prevalidacion-separada/architecture-review.json). Las mediciones exactas y ejemplos son sintéticos y están en evidencias; el ejemplo de creación no es un paquete válido para una base real distinta de su fixture.
