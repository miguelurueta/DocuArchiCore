# Documento Tecnico Frontend

Objetivo frontend: reemplazar la llamada legacy ASMX de creacion de tercero por API REST.

Endpoint a consumir:
- `POST /api/PlantillaRadicado/terceros`

Seguridad:
- Enviar JWT.
- El usuario debe tener permiso `ra.interna.tercero.adicionar`.
- Backend valida `defaulalias`; frontend no debe enviar alias de BD.

Tabla de flujo:

| Paso | UI | API | Resultado |
|---|---|---|---|
| 1 | Usuario completa formulario dinamico | No aplica | Campos listos |
| 2 | Usuario confirma creacion | POST terceros | Registro creado o regla detectada |
| 3 | API retorna duplicidad bloqueante | No aplica | UI muestra candidato y bloquea |
| 4 | API retorna homonimia revisable | No aplica | UI muestra candidatos y exige revision |
| 5 | Usuario confirma homonimia | POST terceros con confirmacion | Registro creado si candidatos son validos |
| 6 | UI actualiza select/autocomplete | Usa `data.RowTom` | Nueva opcion visible |

Campos:

| Campo | Tipo | Obligatorio | Fuente | Uso |
|---|---|---|---|---|
| IdScript | number | Si | metadata del formulario | Resolver plantilla |
| Campos | object | Si | formulario dinamico | Persistir campos permitidos |
| ConfirmarHomonimia | boolean | No | estado de revision | Confirmar caso revisable |
| CodigoConfirmacionHomonimia | string | No | respuesta previa del backend | Validar regla confirmada |
| Homonimia.CandidatosRevisados | string[] | No | candidatos mostrados al usuario | Evidenciar revision |

Response:
- `data.IdScript`: script usado para crear.
- `data.IdRegistro`: primary key generada por la tabla dinamica.
- `data.RowTom.IdValue`: valor tecnico para seleccionar el tercero creado.
- `data.RowTom.TexValue`: texto visible para autocomplete/select.
- `data.Duplicidad`: detalle de duplicidad cuando aplica bloqueo o revision.
- `data.Homonimia`: detalle de candidatos cuando aplica homonimia revisable.
- `meta.Status`: `OK`, `TERCEROS_HOMONIMIA_CONFIRMADA` o codigo funcional de error.
- `meta.RequestId`: correlacion para soporte.

Valores Que Frontend Debe Conservar:
- `IdScript` del formulario actual.
- Nombres tecnicos de campos desde metadata.
- Valores ingresados por el usuario mientras se resuelve homonimia.
- `data.Homonimia.CodigoRegla`.
- Lista de candidatos recibidos para reenviar `CandidatosRevisados`.
- `RowTom.IdValue` despues de creacion exitosa.

Manejo de errores:
- Mostrar `errors[0].UserMessage`.
- Conservar `meta.RequestId` para soporte.
- No reintentar automaticamente en duplicados o campos no permitidos.
- `TERCEROS_DUPLICIDAD_DETECTADA`: bloquear creacion.
- `TERCEROS_HOMONIMIA_REQUIERE_REVISION`: mostrar candidatos y permitir confirmacion consciente.
- `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`: no persistir; exigir candidatos revisados validos.

Restricciones:
- No enviar `texValue`.
- No enviar primary key.
- No depender de ids DOM legacy.
- No inventar candidatos de homonimia en frontend; deben venir de la respuesta vigente del backend.
- No asumir que `ConfirmarHomonimia=true` basta para crear.

Estados UI esperados:
- `idle`: formulario listo.
- `saving`: POST en curso.
- `validation`: errores de campos/obligatorios/tipos.
- `duplicate`: duplicidad bloqueante.
- `homonymy_review`: candidatos visibles para revision.
- `success`: rowTom recibido y selector actualizado.
- `unexpected`: error tecnico sanitizado con requestId.

Checklist:
- POST usa `/api/PlantillaRadicado/terceros`.
- El request incluye `IdScript > 0`.
- `Campos` usa nombres tecnicos, no etiquetas.
- No se envia primary key ni `texValue`.
- Duplicidad bloqueante se muestra y no permite guardar.
- Homonimia revisable muestra candidatos antes de confirmar.
- Confirmacion de homonimia reenvia codigo y candidatos revisados.
- Selector se actualiza con `RowTom` de la respuesta.

