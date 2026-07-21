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
| 2 | Usuario confirma creacion | POST terceros | Registro creado |
| 3 | UI actualiza select/autocomplete | Usa `data.RowTom` | Nueva opcion visible |

Campos:

| Campo | Tipo | Obligatorio | Fuente | Uso |
|---|---|---|---|---|
| IdScript | number | Si | metadata del formulario | Resolver plantilla |
| Campos | object | Si | formulario dinamico | Persistir campos permitidos |

Manejo de errores:
- Mostrar `errors[0].UserMessage`.
- Conservar `meta.RequestId` para soporte.
- No reintentar automaticamente en duplicados o campos no permitidos.

Restricciones:
- No enviar `texValue`.
- No enviar primary key.
- No depender de ids DOM legacy.

