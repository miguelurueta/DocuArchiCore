# Documento Tecnico Frontend

## Objetivo

Consumir `Permisos` para habilitar u ocultar acciones de tercero/remitente sin asumir que esos flags autorizan la operacion.

## Seguridad Y Permisos

| UI | Flag | Backend valida |
|---|---|---|
| Boton crear | `Permisos.PuedeAdicionar` | `ra.interna.tercero.adicionar` |
| Boton editar | `Permisos.PuedeEditar` | `ra.interna.tercero.editar` |
| Boton eliminar | `Permisos.PuedeEliminar` | `ra.interna.tercero.eliminar` |

Frontend no debe enviar flags de permisos en requests de crear, editar o eliminar.

## Flujo

| Paso | Accion | Endpoint | Resultado |
|---|---|---|---|
| 1 | Abrir formulario crear | `POST /formulario` con `modo=crear` | Campos y permisos |
| 2 | Abrir formulario editar | `POST /formulario` con `modo=editar` | Valores y permisos |
| 3 | Buscar autocomplete | `POST /campos/autocomplete` | Opciones si autorizado |
| 4 | Guardar | `POST` o `PUT` | Backend valida claim |
| 5 | Eliminar | `DELETE` | Backend valida claim |

## Manejo UI

- Si un flag es falso, ocultar o deshabilitar la accion correspondiente.
- Si backend responde `TERCEROS_PERMISOS_FORBIDDEN`, mostrar mensaje de permiso insuficiente y refrescar sesion/perfil si aplica.
- Registrar `meta.RequestId` para soporte.

## Tipo TypeScript Sugerido

```ts
export type TerceroPermisosDto = {
  puedeAdicionar: boolean;
  puedeEditar: boolean;
  puedeEliminar: boolean;
};
```

## Restricciones

- No persistir el payload completo del JWT ni datos sensibles en storage local.
- No calcular permisos por rol en frontend.
- No asumir que un boton visible garantiza autorizacion final.
