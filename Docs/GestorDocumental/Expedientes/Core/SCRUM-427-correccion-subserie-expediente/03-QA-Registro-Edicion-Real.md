# SCRUM-427 — QA encadenado de registro y edición

## Alcance

Implementación de una prueba real de backend: HTTP autenticado → API/servicio/repositorio desplegados → consulta MySQL → edición del mismo ID → nueva consulta. No modifica ni prueba React. Reutiliza `Tools/e2e-agent/src/auth.js`, `config.js`, `httpClient.js`, `utils.js`, `masking.js` y `mysqlQuery.ps1`.

No importa ni ejecuta los E2E antiguos SCRUM-401/402: contienen expectativas incompatibles con nombre opcional y descripciones independientes; SCRUM-402 además modifica estados directamente en SQL. El nuevo escenario escribe exclusivamente por POST/PUT sobre sus propios expedientes, y sus consultas de comprobación admiten únicamente SELECT.

## Archivos

- `Tools/e2e-agent/src/scrum427ExpedienteLifecycle.js`: matriz, orden de operaciones y oráculo de campos.
- `Tools/e2e-agent/test/scrum427ExpedienteLifecycle.live.e2e.test.js`: adaptadores reales y guardas de ambiente/cuenta.
- `Tools/e2e-agent/test/scrum427ExpedienteLifecycle.test.js`: pruebas del oráculo y detección de regresiones intencionales.
- `Tools/e2e-agent/scrum427-fixtures.example.json`: plantilla de referencias de catálogo, NO datos válidos garantizados.

## Casos y orden

Se crean nueve expedientes, secuencialmente. Cada uno se registra, verifica, edita y vuelve a verificar antes de crear el siguiente:

1. Fixture con clasificación informada.
2. Segundo fixture; entre ambos deben cubrirse subserie válida y ausencia de subserie.
3. Nombre repetido del primer expediente, con ID distinto.
4. Nombre omitido.
5. Nombre null.
6. Nombre vacío.
7. Nombre con espacios.
8. Nombre de 70 caracteres.
9. Nombre informado con espacios exteriores.

Por cada ID:

1. POST 201 y `success=true`; guardar inmediatamente el ID para trazabilidad.
2. SELECT de todas las columnas de `expediente_archivo`.
3. Verificar los campos de la petición, nombres de catálogo, nombre manual/generado, respuesta, constantes y defaults SQL.
4. Comprobar un evento `CREA EXPEDIENTE`, XML existente/no vacío y obtener su hash.
5. GET detalle y GET edit-model; comprobar precarga, capacidades y `rowVersion`.
6. PUT sobre ese mismo ID modificando alias, folios y ambos campos del responsable.
7. SELECT y GET posteriores; comparar campos editados y todas las columnas restantes contra la captura anterior. Clasificación, fechas, retenciones, tema, asunto y código deben conservarse.
8. Comprobar cambio de versión, una auditoría `EDITA UNIDAD` y conservación del XML.
9. Repetir PUT con la versión anterior: exigir 409/`EXPEDIENTE_EDIT_CONCURRENCY`; comprobar que ninguna columna, auditoría ni XML cambió.

Al final se envía un nombre de 71 caracteres: exigir HTTP 400 y ausencia de inserción con el alias exclusivo del intento. No se exige un único código funcional porque el rechazo puede ocurrir en model binding.

No se presupone que los consecutivos globales sean contiguos: otro usuario puede registrar concurrentemente. Sí se comprueba código generado contra el consecutivo de su propia respuesta.

## Qué significa comprobar todos los campos

| Grupo | Comprobación |
|---|---|
| Propiedades del DTO de creación | Comparación con columnas o consulta edit-model; prueba de contrato local detecta propiedades agregadas sin cobertura. |
| Propiedades del DTO de edición | Todas se envían y comprueban; se modifican cuatro campos, se conserva clasificación/fechas/nombre y se usa la versión vigente. No significa cambiar cada FK a otra referencia. |
| Nombres derivados | Se comparan con sus catálogos reales mediante SELECT antes de escribir. |
| Campos calculados | Código, consecutivo, código corto y retenciones se cotejan entre respuesta y persistencia; no se sustituye aquí la suite del algoritmo de retención. |
| Columnas no escritas por el cliente | Comprobar valores iniciales conocidos/defaults del esquema y preservación completa en edición. |
| Todas las columnas en edición | Captura dinámica con `INFORMATION_SCHEMA`; se admiten cambios solo en alias, folios, responsable, identificación del responsable y versión. |
| Tema/asunto | Escritura independiente en creación, conservación al editar; el PUT actual no admite modificarlos. |
| Observación, solicitante y contadores | No afirmar escritura desde la API: faltan contratos o decisión funcional. Se verifican sus columnas como defaults/preservación. |
| Renombrado | Pendiente de definición; se envía el nombre persistido, no se cambia ni se presenta el caso como prueba de renombrado. |

Se transportan las capturas SQL como JSON codificado en HEX para distinguir null de vacío y preservar tabulaciones, saltos de línea y texto frente a la codificación de consola PowerShell.

La comprobación contra el ambiente real identificó MySQL **5.1.37-community**, sin `JSON_OBJECT` ni `utf8mb4`. `mysqlQuery.ps1` agrega el formato opcional `JsonHex`, serializado en el cliente .NET/PowerShell; su salida TSV predeterminada se conserva para los consumidores anteriores. No se requieren funciones JSON del servidor ni migraciones del esquema. Las capturas combinan expediente y recuentos de auditoría en una consulta; la ruta XML se resuelve una vez por disco y el archivo se vuelve a leer en cada comprobación.

El resultado `passed` se refiere al contrato backend soportado y descrito aquí, no a las correcciones frontend pendientes ni a todos los posibles cambios de clasificación.

## Preparación de una ejecución real

Identificar y autorizar ambiente y cuenta antes de habilitarla, conforme a `D:\imagenesda\GestorDocumental\AGENTS.md`. No inferir autorización de credenciales encontradas en disco. La implementación y las pruebas locales no satisfacen esa autorización.

1. Usar el archivo de configuración existente del E2E y perfil autorizado; no duplicar configuración de autenticación.
2. Crear un archivo local ignorado `scrum427-fixtures.local.json` a partir del ejemplo. Sustituir todos los IDs por referencias reales compatibles de ese ambiente. No ejecutar el ejemplo asumiendo que los IDs 1 son válidos.
3. Usar dos fixtures, uno con subserie válida y otro con `idSubSerie:null`. Al menos uno debe informar fondo y tipo de unidad de conservación válidos para no reducir esos campos a cobertura null. El tipo de expediente del caso sin unidad debe permitirlo.
4. La cuenta debe poder crear, editar y cambiar responsable. No relajar estas capacidades para hacer pasar la prueba.
5. API en ejecución con los cambios correctos; conexión SQL de comprobación al mismo esquema/alias; acceso de lectura a la ruta XML configurada por ese backend.
6. Acordar que quedarán nueve expedientes sintéticos y sus auditorías/XML. No hay borrado automático: la limpieza posterior requiere su procedimiento autorizado. Las ejecuciones fallidas conservan IDs y marcador para localizar los datos creados.

Variables:

| Variable | Uso |
|---|---|
| `E2E_CONFIG` | Ruta al archivo existente de configuración. |
| `E2E_AUTH_PROFILE` | Perfil existente; por defecto `instrumentosManager`. |
| `E2E_BASE_URL` | Opcional, reemplaza baseUrl de configuración. |
| Variables de autenticación existentes | Según placeholders del perfil; alternativamente `E2E_BEARER_TOKEN`. No imprimir sus valores. |
| `SCRUM307_MYSQL_CONNECTION_STRING` | Conexión SQL a través del helper existente; no incluir en Git/evidencia. |
| `SCRUM427_FIXTURE_FILE` | Ruta del JSON local de los dos fixtures. |
| `SCRUM427_AUTHORIZED_BASE_URL` | URL aprobada que debe coincidir con el destino efectivo. |
| `SCRUM427_AUTHORIZED_USER_ID` | ID aprobado que debe coincidir con el JWT. |
| `SCRUM427_AUTHORIZED_ALIAS` | Alias aprobado que debe coincidir con el JWT. |
| `SCRUM427_AUTHORIZED_DATABASE` | Nombre del esquema aprobado que debe coincidir con `DATABASE()`. |
| `SCRUM427_LIVE` | `1` solo para ejecución real autorizada. Ausente/otro valor omite el E2E con motivo explícito. |

Comandos desde el workspace Core:

```powershell
# Sin HTTP ni SQL real: comprueba el oráculo y su cobertura de DTO.
npm.cmd --prefix Tools/e2e-agent run test:scrum427

# Solo después de configurar y autorizar ambiente/cuenta:
npm.cmd --prefix Tools/e2e-agent run e2e:scrum427
```

No ejecutar `npm test` general para esta tarea: el repositorio contiene otros E2E reales históricos sin el mismo opt-in.

## Evidencia y manejo de fallo

Reportes ignorados por Git:

```text
Tools/e2e-agent/reports/scrum-427-expediente-lifecycle/<marcador>/summary.json
```

Incluyen estado final, casos, IDs creados, campos comprobados, número de columnas, HTTP esperado/obtenido y RequestId cuando existe. Se guardan después de cada operación, también en caso de fallo. La ampliación D-09 añade `snapshots.jsonl` con todas las columnas de los registros sintéticos creados por esa corrida, previa comprobación de ID, autor y empresa. No se guardan cuerpos HTTP completos, tokens, conexiones ni mensajes crudos de infraestructura.

## Ampliación D-09

El runner verifica los 22 campos de creación y 23 de edición, incluyendo tema, asunto, observación y solicitante. Los nueve registros se renombran; dos admiten el mismo nombre. En el primero se agrega una edición omitiendo todos los opcionales (deben conservarse), otra con borrado explícito mediante `null`, y diez solicitudes inválidas que no deben escribir ni auditar. Los contadores digital/electrónico se consultan y permanecen calculados; enviarlos para escritura produce 400.

Las pruebas del oráculo se ampliaron a 13. La evidencia de IDs 612–620 pertenece al contrato anterior y no acredita D-09; consultar la evidencia nueva para esta implementación.

El runner no reintenta POST/PUT automáticamente. Un timeout puede haber ocurrido después de que el servidor escribiera: antes de repetir, localizar los registros por los aliases del marcador de ejecución mediante SELECT autorizado. Un error de lectura de XML queda como fallo, no se convierte en PASS por ausencia de acceso.

## Estado al preparar la prueba (2026-10-20)

- Implementación del escenario encadenado: creada.
- Pruebas locales del oráculo: 11 aprobadas, 0 fallidas, 0 omitidas.
- Sintaxis del adaptador real: verificada con `node --check`.
- Ejecución real API/SQL: ejecutada con LUZ.AGUILERA (usuario 141, empresa 2), localhost:5022, alias DA/base docuarchi; 10 casos aprobados, IDs 612–620. Ver [evidencia real](04-QA-Evidencia-Real-2026-10-20.md).
- React: sin modificaciones ni pruebas.

Las ocho pruebas .NET/MySQL aislado documentadas previamente y las once pruebas del oráculo no acreditan ejecución E2E real de este escenario.

La corrida real posterior sí acredita el alcance backend descrito: un E2E aprobado, cero fallos y cero omitidos, duración aproximada de 365 segundos. El primer intento no creó datos y falló por el uso de funciones JSON incompatibles con MySQL 5.1; se corrigió el helper y se conserva ese reporte fallido.
