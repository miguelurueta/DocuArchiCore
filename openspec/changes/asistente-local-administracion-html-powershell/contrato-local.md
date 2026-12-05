# Contrato del transporte local

Estado: implementación local verificada. Transporte exclusivo de la
herramienta PowerShell/HTML en loopback, sin cambios en DocuArchi.Api.
Norma aplicable: `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`.
No se crea un controller productivo ni un sistema de administración remota.

## Inicio y autorización local

El iniciador genera URL `http://127.0.0.1:<puerto>/#<secreto-aleatorio>`.
La página retira el fragmento con history.replaceState y envía el secreto una
vez al bootstrap; no existe secreto en query ni se registra la URL completa.
Bootstrap válido en 120s, sesión con cookie HttpOnly/SameSite=Strict y CSRF en
memoria JavaScript. No credenciales en HTML, localStorage ni parámetros de proceso.

Host exacto, origen de loopback aprobado y dirección remota de loopback se
comprueban antes de leer datos. POST exige application/json y, salvo bootstrap,
sesión y cabecera `X-CSRF-Token`. La página estática no tiene información
real de la base. Un GET sin Origin es válido con Host/loopback y, si accede a
datos, sesión; si envía Origin debe coincidir. Todo POST requiere Origin exacto,
incluido bootstrap. No aceptar Origin ausente o null en POST. No CORS ni wildcard
de host ni servicio de archivos arbitrarios.
La cookie local no es un JWT de producto. El operador del sistema operativo
controla la configuración SELECT; elegir un login en el formulario no autentica
a esa persona ni autoriza por sí mismo la aplicación del SQL generado.

## Inventario de rutas

| Método y ruta | Entrada | Salida correcta | Protección y límite |
|---|---|---|---|
| GET `/` | Sin datos de negocio | 200, asistente.html | Solo página conocida, sin datos de conexión; CSP y sin CDN/eval. |
| POST `/local/session` | `{ secretoInicio }` | 200, `{ csrfToken, expiresInSeconds: 1800 }` y cookie | Origen/Host, secreto de un uso, 120s, sin logging del body. |
| GET `/local/conexiones` | Sin parámetros | 200, `{ provider, connections }`; cada conexión incluye connectionId, label, server, database e isolation | Sesión; no DSN, credenciales, rutas físicas ni valores de entorno. |
| POST `/local/consultas` | `{ connectionId, operation, parameters }` | 200, resultado tipado de la lectura | Sesión/CSRF; catálogo cerrado, 15s, pageSize máximo 200. |
| POST `/local/planes` | Propuesta estructurada | 201, plan canónico validado | Sesión/CSRF; filas releídas y alcance confirmado. |
| POST `/local/paquetes` | `{ planId, revision, fingerprint, confirmaciones }` | 201, manifiesto público de paquete | Sesión/CSRF; revalidación del snapshot y confirmaciones de impacto. |
| GET `/local/paquetes/{packageId}/archivos/{fileId}` | IDs emitidos por el servidor | 200, contenido autorizado del archivo | Misma sesión propietaria; fileId enum, sin rutas del cliente. |
| POST `/local/verificaciones` | `{ planId, revision }` | 200, comparación de lecturas actuales | Sesión/CSRF; no ejecuta ni recibe SQL y no acepta una declaración como prueba. |

No hay ruta de aplicar, ejecutar, migrar, reparar, cargar SQL ni modificar BD.
Una ruta desconocida retorna 404 y un verbo no admitido 405. No confiar en el
método POST como evidencia de escritura DB: planes/paquetes solo crean estado
en memoria o archivos locales delimitados.

## Lecturas admitidas

La conexión puede declarar la excepción root local autorizada en configuración
privada. Esa autorización no forma parte de ninguna entrada HTTP. Los metadatos
de los planes distinguen `readOnly` de la cuenta, `queryOnly` del catálogo y
`privilegedLocalAccountAuthorized`. El plan muestra la excepción como advertencia.

`operation` enum: `esquema`, `usuario-exacto`, `perfiles`, `permisos`,
`menu`, `asignaciones`, `permisos-efectivos`, `impacto-perfil`, `reservas-menu`.
Cada operación tiene su esquema de parameters: identidad exacta o ID validado,
filtro acotado de código, page/pageSize o lista máxima de dos IDs de menú según
el caso. Rechazar claves desconocidas y valores fuera de tipo/rango. No admitir
propiedades sql, statement, connectionString, host, table, alias, path ni archivo.
Los nombres de servidor/base solo proceden de configuración autorizada local.

Los resultados incluyen total/paginación cuando aplica. El impacto de un perfil
no se calcula contando únicamente su primera página. Los datos de identidad
son los mínimos seleccionados para el operador; nunca passwords/hashes/firmas.

## Propuesta de plan

Recorridos: `ocr-completo`, `nuevo-menu`, `asignar-perfil`, `verificar`.
Campos adicionales solo según el recorrido. IDs de usuario/operador se contrastan
con remit_dest_interno, no se aceptan como prueba de identidad autenticada.

```json
{
  "connectionId": "documental-aprobada",
  "recorrido": "nuevo-menu",
  "actor": {
    "usuarioGestionId": 100,
    "operadorGestionId": 200,
    "motivo": "Solicitud DEMO-001",
    "reactivar": false
  },
  "menu": {
    "nombre": "Auditoria de procesos",
    "valueNode": "ADM-AUD-PROC-01",
    "tipo": "pantalla",
    "padreValueNode": "ADM-PR-00",
    "ruta": "/dashboard/administrador/auditoria-procesos",
    "icono": "fa-solid fa-clock-rotate-left",
    "orden": 40,
    "idReservado": null,
    "referenciaReserva": null
  },
  "permiso": {
    "origen": "nuevo",
    "codigo": "ADM_AUDITORIA_PROCESOS_CONSULTA"
  },
  "perfil": {
    "origen": "nuevo",
    "codigo": "MENU_AUDITORIA_CONSULTA",
    "nombre": "Consulta del menu de auditoria"
  }
}
```

Ejemplo ficticio, no valores que deban usarse en una base real. El servidor
normaliza y valida todo; no admite DTOs más amplios «por flexibilidad». Perfil
existente se resuelve por código/ID real, sin aplicar los campos propios de un alta.
El recorrido verificar no requiere motivo/operador de modificación ni datos nuevos.

`ocr-completo` admite únicamente `connectionId`, `recorrido`, `actor` y el array
opcional `reservas` únicamente vacío por compatibilidad. Reservas manuales
se rechazan; los nodos nuevos usan AUTO_INCREMENT y referencias por ValueNode.
El perfil del preset es fijo. `asignar-perfil` y `verificar` solo aceptan perfil
existente; no admiten campos `menu`, `permiso` o `reservas`.

Salida del plan: planId, revision, fingerprint, expiresAtUtc, connectionId,
estado `borrador|revisable`, `aplicable` booleano, existentes/propuestos/diff,
validaciones, advertencias, impactoPerfil (total y muestra acotada), árbol y
confirmacionesRequeridas. La aplicabilidad depende del esquema y estado real,
sin reserva manual de IDs. Una selección explícita de otro
recorrido no convierte una revocación en alta silenciosa.

## Exportación y lectura posterior

`confirmaciones` contiene `revisionRevisada: true` y, si corresponde,
`impactoCompartido: true` y `reactivacion: true`, ligados a planId/revisión/hash.
Modificar cualquier dato exige plan/revisión nuevos. Identificadores de sesión
y conexión de otra sesión no sirven para reusar planes/paquetes.

El servidor relee datos relevantes antes de exportar. Un cambio devuelve 409;
plan caducado también exige regeneración. Se conserva el borrador de UI para
revisar, sin afirmar que la confirmación anterior sigue vigente.

Respuesta del paquete: packageId, planId, revision, fingerprint, estado
`borrador-no-aplicable|preparado-para-revision-dba`, generatedAtUtc y lista
`files: [{ fileId, nombre, mediaType, sha256, bytes }]`. No incluir paths absolutos
de salida. fileId enum: `resumen`, `prevalidacion`, `ensayo`, `aplicacion`, `verificacion`, `manifiesto`.
El servidor reutiliza el paquete de la misma sesión/revisión/fingerprint en
reintentos idénticos; la UI bloquea doble clic mientras espera. No marcar aplicado.

La verificación posterior informa `pendiente|coincidente|divergente` y diferencias
reales, sin crear datos. La coincidencia del esquema/RBAC no confirma un nuevo
login, la respuesta de la API del producto ni la pantalla React.

## Envelope y estados de error

Para endpoints JSON:

```json
{
  "success": false,
  "message": "No fue posible abrir la conexion aprobada.",
  "data": null,
  "errors": [{
    "Code": "ADMIN_ASSISTANT_CONNECTION_UNAVAILABLE",
    "UserMessage": "No fue posible abrir la conexion aprobada."
  }],
  "meta": {
    "RequestId": "id-generado-por-el-servidor",
    "Metadata": {
      "Stage": "consulta-rbac",
      "Operation": "esquema",
      "TechnicalCode": "DB_CONNECTION_UNAVAILABLE",
      "TechnicalDetail": "El servidor no pudo abrir la conexion aprobada."
    }
  }
}
```

Este ejemplo solo corresponde a esa causa conocida. Si no se conoce, los
campos técnicos desconocidos van null; no reutilizar DB_CONNECTION_UNAVAILABLE
para cualquier excepción. Success usa errors vacío y conserva un message
funcional. Todas las respuestas llevan requestId del servidor, también errores
de binding, límites y autorización. La UI no espera que fetch lance excepción
por un 4xx/5xx: comprueba HTTP status y envelope.

| HTTP | Condición |
|---:|---|
| 400 | JSON, campos, tipos, valores o consulta no válidos. |
| 401 | Sesión local ausente/vencida o bootstrap inválido. |
| 403 | Host/origen/CSRF no permitido o recurso de otra sesión. |
| 404 / 405 | Recurso inexistente / verbo no admitido. |
| 409 | Identidad ambigua, colisión, snapshot distinto, plan vencido o equivalencia incompatible. |
| 413 / 415 | JSON demasiado grande / content type no admitido. |
| 500 | Fallo interno no clasificado o exportación fallida, con causa segura cuando exista. |
| 503 | Proveedor, esquema, aislamiento o conexión aprobada no disponibles/compatibles. |
| 504 | Consulta vencida sin resultado parcial presentado como completo. |

Usar un catálogo estable específico por condición, no deducir causas buscando
fragmentos de ex.Message. Conservar causas disponibles en memoria, incluidos
resultados fallidos sin excepción y fallos secundarios de liberación/staging.
Sanitizar antes de truncar; nunca SQL, secretos, rutas o stack traces en errores
ni logs. La descarga autorizada de un archivo SQL es contenido de negocio
explícito, distinto del diagnóstico; esa excepción no permite poner SQL en logs.

## Pruebas exigidas antes de aprobar

HTTP real serializado y UI consumidora: éxitos, causa conocida/desconocida,
resultado fallido sin excepción, fallo secundario, binding, sesión, CSRF, Host,
origen, límites, charset, correlación y modo `Production`. Probar nombres con
SQL/HTML y secretos señuelo en fallos, verificando también logs y reporte.
Completar exactamente ERR-01..08 en architecture-review.json con código,
pruebas/resultados/comandos y hashes vigentes. Los resultados actuales están
ligados a fuentes y consumidores ejecutados en la documentación de cada incremento.
# Ampliación Perfiles y permisos — contrato local

POST `/local/perfiles/consultas`: cuerpo `{connectionId,perfilCodigo,page,pageSize}`, perfilCodigo vacío para listar perfiles; código para detalle/relaciones/permisos paginados (máximo 200). Retorna HTTP200 con la data de consulta dentro del envelope vigente.

POST `/local/perfiles/planes`: cuerpo cerrado `{connectionId,operacion,perfil,operadorGestionId,motivo,cambios}`; `operacion` crear|mantener. Crear: perfil `{codigo,nombre,descripcion}`; mantener: `{codigo}`. `cambios` máximo100 de `{permisoCodigo,accion,estadoEsperado}`, sin repetir permiso; acción agregar|quitar|reactivar y estado ausente|activo|inactivo. Retorna HTTP201 con plan público vigente, impacto y confirmaciones. Crear admite cero permisos. No modifica menús, permisos del catálogo ni usuarios.

Ambas rutas requieren sesión/CSRF/Host/Origin, heredan límites/envelope y errores existentes: 400 solicitud inválida, 403 capacidades reservadas, 409 expectativa/equivalencia/perfil inválidos, 503 esquema base incompatible, 500/504 proveedor según causa. Auditoría requerida ausente/incompatible produce plan no aplicable y bloquea exportación409. `/local/paquetes` y `/local/verificaciones` sirven estos planes sin modificar su contrato de petición. La marca de plan no autentica al responsable elegido como usuario de producto.

## Catálogo de permisos por páginas — D-11

POST `/local/perfiles/catalogo` admite cuerpo cerrado `{connectionId,perfilCodigo,page,pageSize,buscar,modulo,estado}`. Código vacío para crear; estado activo/ausente/inactivo. SQL parametrizado filtra y pagina (máximo200, UI25), sin snapshot completo. Devuelve items/total/page/pageSize/perfil/conteos/modulos/auditoriaDisponible/limiteCambios. Conserva los contratos anteriores y reutiliza su seguridad/envelope/catálogo de errores. [Contrato, funciones y límites del incremento](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ux-permisos-perfil/04-Funciones-Y-Contrato.md). Pendientes/selección/deshacer viven en navegador; el plan sigue siendo el árbitro de estado y auditoría, sin DML HTTP.

## Paquete de ensayo y aplicación — D-13

POST `/local/paquetes` conserva el cuerpo; files agrega `aplicacion` con nombre02-aplicacion.sql, SHA256 y bytes. Seis archivos en total; manifiesto templateVersion3 y cinco contenidos, sin auto-incluirse. GET de archivos acepta `aplicacion` con controles/hashes anteriores; descriptor ausente404, incluso para paquetes legados inmutables.02-ensayo termina ROLLBACK,02-aplicacion termina COMMIT; ambos exigen00 del mismo paquete en la misma conexión. Después de ensayar se repite00 antes de aplicar. No se ejecuta DML por HTTP ni se requiere editar SQL. [Contrato e inventario del incremento](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-ensayo-aplicacion/04-Funciones-Y-Contrato.md).

## SQL autonomo — D-16 vigente

Sustituye el protocolo de misma conexion descrito en apartados anteriores para paquetes nuevos. Se conservan peticiones, respuestas HTTP, seis fileId, autorizacion, errores y hashes. El contenido del manifiesto identifica templateVersion4.00 diagnostica y cierra con ROLLBACK; cada02 configura personas, inicia transaccion y revalida antes de DML con final propio;03 configura sus personas y puede usar otra conexion. Los archivos antiguos no se reescriben: regenerar el paquete. [Contrato y evidencia del incremento](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-autonomo/README.md).

## D-17: contenido SQL compacto

Formato interno de validaciones reducido; seis archivos, fileId y templateVersion4 del protocolo autonomo se conservan. Cada archivo tiene sus propias personas y cada02 su transaccion/revalidacion. No cambia transporte/errores/serializacion/autorizacion. [Medicion y limites](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-compacto/README.md).

## D-18: control SQL seguro ante errores de validacion

Se conservan rutas, envelopes y seis archivos/templateVersion4. El contenido SQL usa operandos binarios y un contador esperado: omitir una comprobacion o ignorar su error deja precondiciones_ok0. Diagnostico SQL agrega realizadas/esperadas; no cambia el diagnostico HTTP. Sigue exigiendose cliente que detiene al primer error; no garantiza atomicidad ante errores DML ignorados. [Incidente y evidencia](../../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-collations/README.md).
