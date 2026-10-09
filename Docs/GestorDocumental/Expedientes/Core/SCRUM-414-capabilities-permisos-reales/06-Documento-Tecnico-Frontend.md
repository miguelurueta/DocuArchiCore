# Documento técnico frontend

## Objetivo

Consumir el contrato real para controlar la presentación sin replicar reglas de autorización.

## Tabla De Flujo

| Paso | Frontend | Backend | Resultado |
|---:|---|---|---|
| 1 | Envía GET con Bearer | Middleware valida JWT | 401 o continúa |
| 2 | No envía body ni alias | Servicio proyecta claims | Booleanos reales |
| 3 | Espera respuesta | Política resuelve scope | GLOBAL o AREAS_AUTORIZADAS |
| 4 | Actualiza UI | Devuelve AppResponses | Estado success/error |

## Consumo

Consultar `GET /api/gestion-expedientes/capabilities` después de autenticar y al reconstruir el contexto de usuario. No enviar alias, usuario, permisos o scope.

### Request

`GET /api/gestion-expedientes/capabilities` sin body, query ni parámetros de ruta.

### Response

```ts
type ExpedienteCapabilities = {
  puedeConsultar: boolean;
  puedeRelacionar: boolean;
  puedeCrear: boolean;
  puedeEditar: boolean;
  puedeVerInstrumentosGlobales: boolean;
  scopeInstrumentos: "GLOBAL" | "AREAS_AUTORIZADAS";
};
```

## Correspondencia de interfaz

| Capacidad | Uso recomendado |
|---|---|
| `puedeConsultar` | Mostrar acceso general a consulta |
| `puedeRelacionar` | Habilitar acción general de relación |
| `puedeCrear` | Mostrar/habilitar creación |
| `puedeEditar` | Mostrar/habilitar edición general |
| `puedeVerInstrumentosGlobales` | Permitir selectores globales |
| `scopeInstrumentos` | Limitar experiencia a global o áreas autorizadas |

No usar estas banderas como control de seguridad. La API de cada operación conserva la decisión autoritativa.

## Estados UI

- `loading`: no habilitar acciones hasta recibir respuesta.
- `success`: aplicar exactamente los booleanos retornados.
- `401`: renovar autenticación o cerrar sesión.
- `400`: contexto autenticado incompleto; mostrar mensaje seguro y requestId.
- `403`: alcance no disponible; no asumir `GLOBAL`.
- `500` o red: estado no disponible; no habilitar acciones por defecto.

## Manejo De Errores

Mostrar `UserMessage` y requestId cuando estén presentes. No renderizar Message técnico ni detalles desconocidos. Ante 401, renovar sesión; ante 403, mantener ocultas las acciones globales.

## Valores Que Frontend Debe Conservar

Conservar en memoria los seis campos de `data` y el requestId mientras la vista esté activa. No persistir claims, alias ni scope como fuente de autorización.

## Renovación

Los claims viven dentro del JWT. Tras cambiar permisos, el usuario debe obtener un token nuevo. No persistir una copia paralela de permisos o scope en `localStorage` y no inferir capacidades por rol visible.

## Seguridad

Ocultar o deshabilitar acciones mejora UX, pero nunca autoriza operaciones. El frontend no debe fabricar permisos ni aceptar valores técnicos externos para reemplazar la response.

## Checklist

- Enviar únicamente Bearer y cabeceras institucionales.
- Tratar 401/403/500 como estados distintos.
- No habilitar por defecto si la consulta falla.
- Renovar JWT después de cambios de perfil.
- Mantener la autorización final en cada API operativa.

