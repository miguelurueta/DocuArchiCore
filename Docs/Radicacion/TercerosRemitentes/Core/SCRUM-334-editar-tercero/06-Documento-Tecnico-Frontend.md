# Documento Tecnico Frontend

Objetivo frontend: actualizar un tercero/remitente ya seleccionado sin depender de ASMX, `data.d`, HTML legacy ni texto visible como identidad.

Seguridad:
- Requiere usuario autenticado.
- El backend exige `defaulalias` y permiso `DocuArchiRAClaims.TerceroEditar`.
- El frontend no debe exponer ni persistir tokens en logs.
- El frontend no debe permitir editar primary key dentro de `campos`.

Tabla De Flujo:

| Paso | Accion UI | API | Valor que conserva |
|---|---|---|---|
| 1 | Cargar formulario modo editar | `POST /api/PlantillaRadicado/terceros/formulario` | `idRegistro`, `idScript`, campos actuales |
| 2 | Usuario modifica campos | UI local | `campos` por nombre tecnico |
| 3 | Guardar cambios | `PUT /api/PlantillaRadicado/terceros/{idRegistro}` | `idRegistro` en route |
| 4 | Actualizar selector | response `rowTom` | `rowTom.idValue`, `rowTom.texValue` |

Valores Que Frontend Debe Conservar:
- `idRegistro` tecnico seleccionado.
- `idScript` de la plantilla.
- Nombres tecnicos de campos de metadata.
- Candidatos de homonimia recibidos para reenviar `candidatosRevisados` al confirmar.
- `requestId` de respuesta si se requiere soporte.

Reglas para UI:
- Enviar `idRegistro` solo en la ruta.
- No enviar ni modificar el campo primary key dentro de `campos`.
- Puede enviar solo los campos modificados. Tambien puede enviar todo el formulario, pero el backend hara diff contra base.
- No usar `texValue` para buscar o guardar.
- Mostrar errores desde `errors[].UserMessage` cuando exista.
- Mantener estados loading, success, validation, forbidden y unexpected.
- Si la API retorna `TERCEROS_HOMONIMIA_REQUIERE_REVISION`, mostrar candidatos y exigir revision explicita.
- Al confirmar homonimia, reenviar codigo de regla y `homonimia.candidatosRevisados`; no basta con enviar `confirmarHomonimia=true`.
- No inferir modo edicion por titulo del modal; el modo debe depender de la presencia de `idRegistro` y del endpoint PUT.

Estados UI:
- `idle`: formulario cargado con valores actuales.
- `dirty`: existe al menos un cambio local.
- `saving`: PUT en curso.
- `success`: API responde 200 y se refresca `rowTom`.
- `validation`: API responde 400 con errores de campos.
- `conflict`: API responde 409 por duplicidad u homonimia.
- `review`: usuario revisa candidatos de homonimia.
- `forbidden`: API responde 403.
- `unexpected`: API responde error tecnico sanitizado.

Manejo De Errores:
- `TERCEROS_EDITAR_FIELD_NOT_ALLOWED`: mostrar campo no permitido y bloquear guardado.
- `TERCEROS_EDITAR_PRIMARY_KEY_CHANGE_FORBIDDEN`: bloquear intento de editar identificador tecnico.
- `TERCEROS_DUPLICIDAD_DETECTADA`: mostrar tercero candidato y no permitir guardar.
- `TERCEROS_HOMONIMIA_REQUIERE_REVISION`: mostrar candidatos y habilitar confirmacion consciente.
- `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA`: exigir candidatos revisados y codigo correcto.
- `TERCEROS_EDITAR_UNEXPECTED`: mostrar mensaje generico y conservar `requestId` para soporte.

Tipo TypeScript sugerido:

```ts
type TerceroActualizarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
  confirmarHomonimia?: boolean;
  codigoConfirmacionHomonimia?: string;
  homonimia?: {
    confirmada?: boolean;
    codigoRegla?: string;
    candidatosRevisados?: string[];
  };
};
```

Lectura funcional para UI:
- Cambio solo en correo o municipio: el backend actualiza sin disparar reglas si esos campos no pertenecen a reglas activas.
- Cambio en identificacion: puede bloquear con duplicidad si existe otro tercero equivalente.
- Cambio en nombre empresarial: puede requerir revision de homonimia si el normalizador encuentra candidatos distintos al mismo registro.
- Cambio de `EMSA` a `EMSA S.A.S` sobre el mismo registro puede no generar candidatos si la llave normalizada queda igual y solo coincide el registro excluido. Esa politica es del backend; si negocio exige revision por cambio de sufijo juridico del mismo tercero, requiere una regla adicional de auditoria de cambio de forma juridica.

Checklist:
- PUT usa `/api/PlantillaRadicado/terceros/{idRegistro}`.
- No se envia primary key dentro de `campos`.
- Los nombres de campos salen de metadata, no de etiquetas visibles.
- Payload parcial y completo se prueban.
- Homonimia confirmada reenvia codigo y candidatos revisados.
- Selector se actualiza desde `rowTom`, no desde el payload local.
