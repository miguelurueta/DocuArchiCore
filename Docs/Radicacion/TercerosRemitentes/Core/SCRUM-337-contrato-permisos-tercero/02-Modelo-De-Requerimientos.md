# Modelo De Requerimientos

## Objetivo Funcional

El frontend debe saber que botones mostrar para terceros/remitentes y el backend debe bloquear toda operacion si el JWT no contiene el permiso requerido.

## Actores

| Actor | Responsabilidad |
|---|---|
| Usuario radicador | Ejecuta acciones de tercero/remitente |
| Frontend radicacion | Consume flags para UI |
| Backend API | Autoriza y ejecuta operaciones |
| Sistema de claims | Carga permisos desde perfil RA |

## Reglas De Negocio

| Regla | Criterio |
|---|---|
| Crear tercero | Requiere `ra.interna.tercero.adicionar` |
| Editar tercero | Requiere `ra.interna.tercero.editar` |
| Eliminar tercero | Requiere `ra.interna.tercero.eliminar` |
| Formulario crear | Requiere permiso de adicionar |
| Formulario editar | Requiere permiso de editar |
| Autocomplete | Requiere al menos un permiso de tercero |
| Seguridad | Backend no acepta permisos enviados por frontend |

## Precondiciones

- JWT valido con `defaulalias`.
- Claims de permisos cargados en `DocuArchiClaimTypes.permisos`.
- Script y metadata de plantilla existentes.

## Postcondiciones

- Respuesta de formulario incluye `Permisos`.
- Operaciones sin permiso devuelven `AppResponses<T>` con `TERCEROS_PERMISOS_FORBIDDEN`.

## Criterios De Aceptacion

- El DTO de respuesta usa `TerceroPermisosDto`.
- Los permisos del formulario reflejan claims reales.
- Crear, editar y eliminar validan claims antes del servicio de datos.
- Autocomplete no expone datos si el usuario no tiene permisos de tercero.
- Tests focales de controller, service y DI pasan.
