# Contrato propuesto del transporte local

Estado: diseño; estos endpoints no existen todavía. Transporte exclusivo de la
herramienta PowerShell/HTML en loopback, sin cambios en DocuArchi.Api.
Norma aplicable: `Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`.
No se crea un controller productivo ni un sistema de administración remota.

## Inicio y autorización local

El iniciador genera URL `http://127.0.0.1:<puerto>/#inicio=<secreto-aleatorio>`.
La página retira el fragmento con history.replaceState y envía el secreto una
vez al bootstrap; no existe secreto en query ni se registra la URL completa.
Bootstrap válido en 120s, sesión con cookie HttpOnly/SameSite=Strict y CSRF en
memoria JavaScript. No credenciales en HTML, localStorage ni parámetros de proceso.

Host exacto, origen de loopback aprobado y dirección remota de loopback se
comprueban antes de leer datos. POST exige application/json y, salvo bootstrap,
sesión y cabecera `X-Asistente-Csrf`. La página estática no tiene información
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
| GET `/local/conexiones` | Sin parámetros | 200, metadatos aprobados de conexiones | Sesión; no DSN, credenciales, rutas físicas ni valores de entorno. |
| POST `/local/consultas` | `{ connectionId, operation, parameters }` | 200, resultado tipado de la lectura | Sesión/CSRF; catálogo cerrado, 15s, pageSize máximo 200. |
| POST `/local/planes` | Propuesta estructurada | 201, plan canónico validado | Sesión/CSRF; filas releídas y alcance confirmado. |
| POST `/local/paquetes` | `{ planId, revision, fingerprint, confirmaciones }` | 201, manifiesto público de paquete | Sesión/CSRF; revalidación del snapshot, impacto y reservas. |
| GET `/local/paquetes/{packageId}/archivos/{fileId}` | IDs emitidos por el servidor | 200, contenido autorizado del archivo | Misma sesión propietaria; fileId enum, sin rutas del cliente. |
| POST `/local/verificaciones` | `{ planId, revision }` | 200, comparación de lecturas actuales | Sesión/CSRF; no ejecuta ni recibe SQL y no acepta una declaración como prueba. |

No hay ruta de aplicar, ejecutar, migrar, reparar, cargar SQL ni modificar BD.
Una ruta desconocida retorna 404 y un verbo no admitido 405. No confiar en el
método POST como evidencia de escritura DB: planes/paquetes solo crean estado
en memoria o archivos locales delimitados.

## Lecturas admitidas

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

Salida del plan: planId, revision, fingerprint, expiresAtUtc, connectionId,
estado `borrador|revisable`, `aplicable` booleano, existentes/propuestos/diff,
validaciones, advertencias, impactoPerfil (total y muestra acotada), árbol y
confirmacionesRequeridas. Sin IDs reservados es borrador no aplicable; eso no
impide explicar el árbol y las relaciones. Una selección explícita de otro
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
de salida. fileId enum: `resumen`, `ensayo`, `verificacion`, `manifiesto`.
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
  "message": "No fue posible verificar la configuracion.",
  "data": null,
  "errors": [{
    "Code": "ADMIN_ASSISTANT_QUERY_FAILED",
    "UserMessage": "Revise la conexion configurada y vuelva a intentar."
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
pruebas/resultados/comandos y hashes vigentes. Esta fase de diseño no aporta
PASS de ejecución ni garantiza compatibilidad de un consumidor todavía no creado.
