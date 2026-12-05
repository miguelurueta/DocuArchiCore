# Contrato local de plantillas

Este transporte es PowerShell HttpListener, independiente de DocuArchi.Api y del futuro BE-04. Se reutiliza [el contrato local anterior](../../../../../openspec/changes/asistente-local-administracion-html-powershell/contrato-local.md) para sesión, CSRF, origen, paquetes y verificación.

## POST /local/plantillas/validaciones

Sesión local y X-CSRF-Token válidos, Origin/Host exactos y body JSON UTF-8, máximo 64 KiB. Entrada cerrada: `{plantilla}`. plantilla admite objeto JSON o texto JSON acotado; el texto permite detectar claves duplicadas del archivo antes de convertirlo. No abre DB ni necesita proveedor funcional.

Validar-PlantillaRbac -> Normalizar-PlantillaRbac -> definición normalizada/hash/advertencias. Éxito HTTP 200:

```json
{"success":true,"message":"Operacion completada.","data":{"plantillaNormalizada":{},"plantillaHash":"SHA256-de-la-definicion","advertencias":[]},"errors":[],"meta":{"RequestId":"correlacion","Metadata":{"Stage":"plantilla","Operation":"validar-plantilla","TechnicalCode":null,"TechnicalDetail":null}}}
```

El objeto vacío y hash del ejemplo son abreviaciones documentales, no una plantilla válida. Los datos reales deben cumplir el schema/validación descritos abajo. No inventar diagnósticos desconocidos ni reutilizar el hash como autorización.

## POST /local/despliegues/planes

Mismas protecciones de sesión/origen/CSRF. Entrada cerrada:

```json
{"connectionId":"destino-aprobado","plantilla":{"version":1},"operadorGestionId":200,"motivo":"Instalar navegacion administrativa","asignacion":null,"reservas":[{"valueNode":"ADM-PDOC-01","id":950000,"referencia":"Reserva DBA del destino"}]}
```

plantilla se abrevia; debe contener la definición completa. También admite texto, validado antes de consultar DB. Campos requeridos, incluido asignacion como null explícito. Para prueba habilitada, asignacion={perfilCodigo,usuarioGestionId,reactivar}; nunca recibe propósito de ambiente, DSN, SQL o rutas privadas.

Crear-PlanDespliegueRbac valida, comprueba capacidad de asignación, lee snapshot del destino y construye modelo por datos. Respuesta HTTP 201 con planId, revision, fingerprint, expiresAtUtc, connectionId, metadata de destino, estado borrador/revisable, aplicable, actor, usuario nullable, perfil nullable, perfiles[], diff, existentes, propuestos, impactoPerfil, arbol, advertencias y confirmacionesRequeridas. Añade plantillaHash, modulo, alcance=configuracion/configuracion-y-asignacion y asignacion=no-solicitada/acción concreta. Sin perfiles/destinatario no se fabrican registros ficticios.

## Recursos fijos y reutilización

GET /local/catalogo/administracion-ocr devuelve únicamente el catálogo incluido. GET /plantillas.js entrega únicamente el módulo UI. Son recursos de interfaz disponibles bajo la protección de Host/origen loopback, como el HTML; no exponen conexiones ni aceptan paths arbitrarios. No son endpoints de datos de usuarios.

POST /local/paquetes y POST /local/verificaciones mantienen sus entradas: identificadores del plan, revisión y confirmaciones/huella según corresponda. Solo el nuevo plan general rechaza exportación de borrador; el flujo de prueba histórico conserva su señalización de borrador. Toda asignación desde cualquier recorrido se bloquea fuera de test al crear/exportar. La lectura de verificación no asigna ni revoca.

GET /local/conexiones añade assignmentAllowed calculado por servidor. No comunica secretos. purpose vive en configuración confiable cargada al inicio, no en un request autorizante. Ausencia=deployment. Se admiten hasta 1.000 conexiones configuradas; seleccionar/listar no consulta todas las bases.

## Formato portable v1

Raíz cerrada: version=1, modulo={codigo,version,nombre}, menus[], permisos[], perfiles[], enlacesMenu[] y ordenExistente[]. Schema offline: Tools/administracion-local/catalogo/plantilla-rbac.schema.json. Validación de negocio adicional en PlantillasRbac.ps1.

| Colección | Forma | Máximo |
|---|---|---:|
| menus | valueNode, padreValueNode, nombre, tipo, ruta, icono, orden, tooltip, valueCard | 100; mínimo 1 |
| permisos | modo/codigo; definir añade nombre/descripcion/modulo | 100 |
| perfiles | modo/codigo/permisos[]; definir añade nombre/descripcion | 20; vacío permitido |
| enlacesMenu | valueNode, permisoCodigo | 200 |
| ordenExistente | valueNode, orden | 100 |

Profundidad máxima 12; definición normalizada máximo 50.000 bytes. Texto importado aceptado por el servidor hasta 60.000 bytes, sujeto al límite HTTP de 64 KiB incluido el escape/envoltorio. La UI limita archivos a 50.000 bytes. Ningún límite de colección elimina el límite total.

Modo requerir conserva metadata activa existente; definir crea o compara todos sus campos declarados. Se bloquean variantes ambiguas de código, relaciones repetidas, ciclos, padres pantalla, rutas no administrativas, tarjetas distintas de código_card_boton, códigos ADM_RBAC_* y perfil ADMIN_SEGURIDAD_RBAC reservados al ticket de seguridad. Las referencias externas deben existir activas en el destino y llegar al Administrador. No hay evaluación de SQL, JS ni descarga de schemas remotos.

Los datos del origen excluidos son campos de usuario, operador, conexión, snapshot, auditoría e IDs físicos; cualquier propiedad desconocida se rechaza. No se promete detectar secretos o nombres personales escritos libremente en un título: la ayuda exige no incluirlos.

## Errores, diagnóstico y límites

| HTTP | Código público habitual | Significado |
|---:|---|---|
| 400 | ADMIN_ASSISTANT_INVALID_REQUEST | Contrato, formato, tipos o referencias declarativas inválidos |
| 400 | ADMIN_ASSISTANT_CHARSET_INVALID | Texto no representable en destino |
| 401 | ADMIN_ASSISTANT_SESSION_REQUIRED | Iniciar sesión local nueva |
| 403 | ADMIN_ASSISTANT_ACCESS_DENIED | Origen/CSRF/sesión o asignación fuera de prueba |
| 405 | ADMIN_ASSISTANT_METHOD_NOT_ALLOWED | Método incorrecto |
| 409 | ADMIN_ASSISTANT_CONFLICT | Estado incompatible, plan vencido, revisión/snapshot/reserva incompatibles |
| 413 | ADMIN_ASSISTANT_BODY_TOO_LARGE | JSON/envoltorio fuera de límite |
| 500 | ADMIN_ASSISTANT_INTERNAL_ERROR | Causa desconocida, diagnóstico técnico null |
| 503 | ADMIN_ASSISTANT_SCHEMA_INVALID / PROVIDER_REQUIRED | Infraestructura o esquema requieren revisión |
| 504 | ADMIN_ASSISTANT_QUERY_TIMEOUT | Lectura de destino agotada |

message funcional, errors[].Code/UserMessage y meta.RequestId con Stage/Operation/TechnicalCode/TechnicalDetail seguros; X-Request-Id correlaciona el log. Los logs no contienen cuerpo, motivo, plantilla, SQL, credenciales, rutas o datos documentales. usuarioId es null en una sesión local sin identidad de Gestión autenticada: seleccionar responsable para auditoría no demuestra su autenticación.

La fuente se conserva en memoria y errores desconocidos no publican mensajes del proveedor. Las causas secundarias de limpieza se cuentan sin sustituir la principal. No existe comportamiento distinto que oculte diagnóstico seguro en Production.
