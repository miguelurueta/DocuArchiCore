# Contratos de gestión RBAC

Base: `/api/administracion/seguridad/rbac`. [Ocho fichas con objetivos, firmas y cuatro diagramas propios](03-Resumen-Funcional-Apis-Y-Funciones.md). Se preservan `success/message/data/meta/errors`, casing de los DTO y `meta.RequestId` del servidor. GET paginados mantienen arreglos y Total/Page/PageSize; R02 conserva objeto.

## Autenticación y claim por operación

JWT autenticado y claim `perm` exacto: R08 `ADM_RBAC_USUARIO_ASIGNAR`, R09 `ADM_RBAC_USUARIO_REVOCAR`, R12 `ADM_RBAC_PERFIL_CREAR`, R13 `ADM_RBAC_PERFIL_EDITAR`, R14/R15 `ADM_RBAC_PERFIL_ESTADO`. R02/R06 requieren `ADM_RBAC_CONSULTAR`; la previsualización en R02 exige además la capacidad de la operación elegida. La fuente revalida autoridad y ámbito; ocultar una acción en UI no autoriza el comando.

## Request y Response

Los ejemplos siguientes conservan casing y campos de los DTO reales. Los comandos rechazan propiedades desconocidas; la identidad y el ámbito proceden del servidor. La Response de éxito contiene el resultado histórico del comando y la correlación de esta petición; un GET posterior obtiene el estado actual por separado.

## Crear

```http
POST /api/administracion/seguridad/rbac/perfiles
Idempotency-Key: 40a87478-e0c2-4a8f-a0ed-e75f0de686bd
Content-Type: application/json
```

```json
{"Codigo":"OPERADOR_DOCUMENTAL","Nombre":"Operador documental","Descripcion":null,"Motivo":"Crear perfil para revision","EstadoEsperado":"ausente"}
```

HTTP 201 crea vacío/inactivo. No se acepta Activo ni se conceden relaciones implícitas. Código mayúsculo `[A-Z][A-Z0-9_]{0,79}`, nombre no vacío hasta 120, descripción nullable explícita hasta 250. Cadenas de negocio representables en latin1 sin NUL. Perfil reservado y duplicados se rechazan. Después de confirmar, R02 se consulta usando el Codigo ya conocido del request; el resultado no expone PerfilId interno.

## Editar

```http
PATCH /api/administracion/seguridad/rbac/perfiles/OPERADOR_DOCUMENTAL
Idempotency-Key: 00a87478-e0c2-4a8f-a0ed-e75f0de686bd
```

```json
{"Nombre":"Operador documental actualizado","Descripcion":"Descripcion nueva","NombreEsperado":"Operador documental","DescripcionEsperada":null,"Motivo":"Actualizar metadatos","EstadoEsperado":"inactivo"}
```

NombreEsperado/DescripcionEsperada explícitos distinguen null y vacío. No se edita estado, código, miembros o permisos. Igualdad de valores con expectativas coincidentes admite no-op; expectativa obsoleta sigue siendo 409.

## Revisar y confirmar impacto

```http
GET /api/administracion/seguridad/rbac/perfiles/OPERADOR_DOCUMENTAL?OperacionImpacto=asignar&UsuarioImpactoId=142
```

Requiere `perm=ADM_RBAC_CONSULTAR` y capacidad de la operación tanto en token como en la fuente vigente. Para asignar/revocar se exige UsuarioImpactoId; activar/desactivar lo rechazan. El detalle/conteos y `meta.Metadata.Impacto` comparten snapshot. El resumen contiene Operacion, EstadoAnterior, EstadoActual previsto, HuellaImpacto, UsuariosAfectados y RequiereNuevoLogin. No publica personas ni filas internas.

```http
POST /api/administracion/seguridad/rbac/usuarios/142/perfiles/OPERADOR_DOCUMENTAL/asignar
Idempotency-Key: 10a87478-e0c2-4a8f-a0ed-e75f0de686bd
```

```json
{"Motivo":"Asignacion revisada","EstadoEsperado":"ausente","HuellaImpactoEsperada":"<copiar los 64 caracteres hexadecimales de la revision>"}
```

El marcador es ilustrativo, no un valor válido. Los otros comandos de estado comparten ese DTO cerrado: `/usuarios/{usuarioId}/perfiles/{perfilCodigo}/revocar`, `/perfiles/{perfilCodigo}/activar` y `/perfiles/{perfilCodigo}/desactivar`. Huella requerida lowercase `[a-f0-9]{64}`; estado esperado ausente/activo/inactivo según operación. GUID D no vacío para Idempotency-Key y motivo 1..250 no vacío para las seis operaciones. Ningún campo de actor, empresa, alias o conexión se acepta del cliente.

## Resultado de comandos

```json
{"success":true,"message":"OK","data":{"CambioAplicado":true,"EstadoAnterior":"ausente","EstadoActual":"activo","Reproducido":false,"UsuariosAfectados":1,"RequiereNuevoLogin":true},"meta":{"Status":"success","RequestId":"correlacion-actual"}}
```

Fragmento del envelope, no eliminación de los demás campos opcionales existentes. HTTP 200 para los cinco comandos restantes; creación 201. Estados e indicadores describen ejecución original, también en replay; la correlación pertenece a la petición actual. UsuariosAfectados es diferencia efectiva, no conteo de miembros. El indicador de login no invalida tokens.

| CambioAplicado | Reproducido | Significado |
|---|---|---|
| true | false | Primera aplicación con cambio |
| false | false | Primera intención aceptada como no-op, con evento propio |
| true | true | Recuperación de una aplicación original con cambio |
| false | true | Recuperación de un no-op original |

Misma clave y cuerpo/contexto idénticos reproducen HTTP y resultado originales tras reautorizar. Otra intención con la misma clave devuelve 409. Resultado incierto 503 conserva diagnóstico CommitAttempted/CommitConfirmed y se reconcilia con clave/cuerpo originales, sin crear otra intención. Un GET posterior informa estado vigente por separado; si falla, el comando confirmado sigue siendo exitoso.

## R06 exacto

`GET /usuarios/142/perfiles?PerfilCodigo=OPERADOR_DOCUMENTAL&Page=1&PageSize=25` conserva array y estados independientes de persona, perfil y relación. Sin filtros adicionales que oculten filas, Total=0 demuestra ausencia al instante de lectura. Una página vacía o filtrada no demuestra ausencia y nunca reemplaza la expectativa transaccional. Los filtros exclusivos de auditoría siguen siendo inválidos aquí.

## Errores

### Codigos HTTP y codigos funcionales

| HTTP | Código funcional estable | Interpretación |
|---|---|---|
| 400 | RBAC_SOLICITUD_INVALIDA | Binding, filtros, clave o intención inválidos |
| 401 | RBAC_NO_AUTENTICADO | Falta autenticación válida |
| 403 | RBAC_OPERACION_NO_AUTORIZADA / RBAC_DELEGACION_NO_PERMITIDA | Falta autoridad vigente o concesión prohibida |
| 404 | RBAC_RECURSO_NO_ENCONTRADO | Recurso ausente tras autorizar |
| 409 | RBAC_ESTADO_EN_CONFLICTO | Código, expectativas, impacto o clave incompatibles |
| 500 | RBAC_OPERACION_FALLIDA | Causa no clasificada para exposición pública |
| 503 | RBAC_DEPENDENCIA_NO_DISPONIBLE / RBAC_RESULTADO_INCIERTO | Dependencia fallida o confirmación no acreditada |

### Sanitizacion y compatibilidad

La fábrica publica vocabulario controlado en `meta.Metadata.Stage/Operation/TechnicalCode/TechnicalDetail`; sanitiza sin copiar mensajes crudos del proveedor. `message` y `errors[].Code` conservan el código público; `errors[].UserMessage` explica la acción correctiva cuando la causa está acreditada. El diagnóstico seguro permanece en Production y se correlaciona con logs. [Observabilidad](08-Observabilidad.md) y [riesgos de integración](09-Riesgos-Y-Compatibilidad.md).

400 solicitud/filtros inválidos; 401 no autenticado; 403 capacidad o delegación prohibida; 404 recurso ausente después de autorizar; 409 expectativa/huella/clave/código en conflicto; 503 dependencia o confirmación incierta; 500 inesperado controlado. Se conservan Code/UserMessage, RequestId y diagnóstico técnico seguro en Production; no se publican motivo, claves, huella de solicitud ni causa cruda. [Pruebas](05-Pruebas.md).

### Precision de validacion de comandos

Conservar HTTP 400 y message/errors[].Code=RBAC_SOLICITUD_INVALIDA. Clave ausente/invalida y motivo vacio/largo/no representable tienen UserMessage especifico y TechnicalCode/Detail controlados; Stage=validacion y Operation=validar_clave|validar_intencion permanecen. No cambia el DTO ni se publican valores recibidos. Otras validaciones desconocidas conservan fallback. [Cinco causas y compatibilidad](11-Precision-Validaciones-Comandos.md).

[Cierre del diagnostico de edicion y contrato OpenAPI](12-Cierre-Diagnostico-Edicion-Y-OpenApi.md): 206 pruebas y 16 APIs TCP; mensajes precisos de R13 y declaraciones de error en seis acciones, con compatibilidad y limites documentados.
