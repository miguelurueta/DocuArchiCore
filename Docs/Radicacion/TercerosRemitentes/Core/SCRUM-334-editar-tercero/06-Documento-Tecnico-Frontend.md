# Documento Tecnico Frontend

Objetivo frontend: actualizar un tercero/remitente ya seleccionado sin depender de ASMX, `data.d`, HTML legacy ni texto visible como identidad.

Flujo recomendado:

| Paso | Accion UI | API | Valor que conserva |
|---|---|---|---|
| 1 | Cargar formulario modo editar | `POST /api/PlantillaRadicado/terceros/formulario` | `idRegistro`, `idScript`, campos actuales |
| 2 | Usuario modifica campos | UI local | `campos` por nombre tecnico |
| 3 | Guardar cambios | `PUT /api/PlantillaRadicado/terceros/{idRegistro}` | `idRegistro` en route |
| 4 | Actualizar selector | response `rowTom` | `rowTom.idValue`, `rowTom.texValue` |

Reglas para UI:
- Enviar `idRegistro` solo en la ruta.
- No enviar ni modificar el campo primary key dentro de `campos`.
- No usar `texValue` para buscar o guardar.
- Mostrar errores desde `errors[].UserMessage` cuando exista.
- Mantener estados loading, success, validation, forbidden y unexpected.

Tipo TypeScript sugerido:

```ts
type TerceroActualizarRequestDto = {
  idScript: number;
  campos: Record<string, unknown>;
};
```
