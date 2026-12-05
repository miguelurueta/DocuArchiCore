# Contratos locales y compatibilidad incremental

Consumidores inspeccionados: `asistente.html` (recorridos previos), `plantillas.js` (portable), `solicitar`, serializador Crear-RespuestaAsistente y dispatcher Resolver-PeticionAsistente. Se conserva autenticación local, Origin/Host exactos, cookie/CSRF, límites de cuerpo y envelope AppResponses. No hay C# ni API productiva afectada.

| Operación existente | Cambio deliberado | Se conserva |
|---|---|---|
| POST /local/despliegues/planes | reservas deja de ser obligatorio; ausente o [] válido; no vacío se rechaza. Nodo nuevo sin ID produce plan aplicable | Plantilla, operador, motivo, asignación opcional, snapshot/TTL, status 201 |
| POST /local/planes | Nuevo menú no admite idReservado/referenciaReserva; OCR acepta reservas ausentes/[] y rechaza no vacío; orden topológico antes del SQL | Cuatro recorridos, actor/perfil/permiso, control test, status 201 |
| POST /local/consultas | Lectura de esquema exige AUTO_INCREMENT y unicidad real ValueNode | Solo SELECT, paginación/identidad, status 200 y envelope |
| POST /local/paquetes | Menús nuevos sin ID previo exportan; guard de no aplicable permanece genérico | Revisión/fingerprint/confirmaciones, snapshot vigente, archivo atómico, cuatro archivos, status 201 |
| POST /local/verificaciones | Esperados de menús insertados no fijan PK: identifican por ValueNode y resuelven FK contra snapshot posterior | Pendiente/coincidente/divergente y alcance de lectura, status 200 |

Ejemplo portable vigente:

```json
{
  "connectionId": "destino-aprobado",
  "plantilla": { "version": 1, "modulo": "usar definición completa validada" },
  "operadorGestionId": 101,
  "motivo": "Preparar navegación administrativa",
  "asignacion": null
}
```

El fragmento de plantilla es ilustrativo, no un payload ejecutable: el esquema completo sigue en el catálogo. No se transporta ID físico entre destinos. `arbol[].id=null` en un nodo `proposed=true` significa generación al aplicar; `aplicable=true` y `estado=revisable` ya no dependen de reservas. No se cambia el significado de message ni códigos/estados de fallos existentes.

| Error observado | HTTP / código público | Etapa/operación y causa segura |
|---|---|---|
| Reserva manual no vacía | 400 / ADMIN_ASSISTANT_INVALID_REQUEST | planificacion / rechazar-reservas-manuales; REQUEST_VALIDATION_FAILED |
| Campos idReservado/referenciaReserva en menú previo | 400 / ADMIN_ASSISTANT_INVALID_REQUEST | Contrato cerrado; no se ignora un ID impuesto por cliente |
| Esquema sin AUTO_INCREMENT o índice único ValueNode | 503 / ADMIN_ASSISTANT_SCHEMA_INVALID | esquema / comprobar-identidad-menu; RBAC_SCHEMA_INCOMPATIBLE |
| Datos incompatibles/snapshot cambiado | 409 / ADMIN_ASSISTANT_CONFLICT | Causa controlada existente RBAC_STATE_CONFLICT |
| Falta confirmación | 400 / ADMIN_ASSISTANT_INVALID_REQUEST | exportacion / confirmar-impacto |

ERR-01..08 aplican: modificación explícita de contrato local y validación de errores. Se reutiliza Diagnostico.ps1; Code/UserMessage y message funcional se separan de Metadata.Stage/Operation/TechnicalCode/TechnicalDetail. Causa desconocida mantiene campos técnicos nulos; no se publica ex.Message, SQL, rutas, tokens o datos personales. Logs y HTTP se correlacionan por requestId. Las pruebas Production cubren causas conocidas/desconocidas, resultado fallido sin excepción y secundaria; revisión estructurada con ocho requisitos, comandos y hashes propios.

Compatibilidad deliberada: clientes que imponían PK/reservas deben cargar la UI nueva y preparar otro plan; no se promete exportar planes antiguos alojados en procesos anteriores. Ausencia/array vacío conserva consumidores sin IDs y las formas existentes del envelope. Sesión/bootstrap siguen probados por regresión.

Precondición de despliegue: tabla de menú con AUTO_INCREMENT/UNIQUE y relaciones compatibles. En el SQL base documental previo, adm_menu_permiso declara id_menu_principal firmado; el DDL aportado usa PK unsigned. El fixture ajusta **solo esa FK** al mismo tipo unsigned para reproducir una relación válida, sin alterar claves ni tipos en bases reales. Cualquier instalación nueva debe alinear el tipo de FK con el PK real; no se ejecuta una migración automática desde este cambio.
