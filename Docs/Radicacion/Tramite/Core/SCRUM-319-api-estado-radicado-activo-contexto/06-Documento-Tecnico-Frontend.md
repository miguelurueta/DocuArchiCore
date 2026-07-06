# Documento Tecnico Frontend

## 1. Objetivo Frontend

Consumir `GET /api/radicacion/pendientes/estado-activo` al montar `src/modules/radicacion` para decidir si se restaura un tramite activo en Documentos o si el modulo inicia limpio.

## 2. Alcance Funcional Para UI

- Detectar tramite activo estado 0.
- Activar Documentos solo con `tieneTramiteDocumentalActivoEstado0=true`.
- Navegar a `/dashboard/radicacion/registro/{idEstadoRadicado}/documentos` cuando exista activo.
- Bloquear la toma de otro pendiente cuando exista activo.

## 3. Seguridad Y Permisos

Usar JWT actual. Backend lee `defaulalias` y `usuarioid` desde claims; frontend no debe enviarlos por query/body.

## 4. Tabla De Flujo Frontend

| Paso | Accion UI | Endpoint | Condicion | Resultado |
|---|---|---|---|---|
| 1 | Montar modulo radicacion | GET estado-activo | JWT valido | Recibe contexto |
| 2 | Evaluar activo | n/a | `tieneActivoEstado0=true` | Guarda contexto y habilita Documentos |
| 3 | Navegar | n/a | `destinoPostRegistro=documentos` | Abre panel Documentos |
| 4 | Inicio normal | n/a | `tieneActivoEstado0=false` | Mantiene Documentos inactivo |

## 5. Contratos Por Endpoint

Los tipos de frontend usan camelCase. La prueba E2E real confirmo que el API actual puede serializar en PascalCase; el adaptador debe aceptar `tieneActivoEstado0`/`TieneActivoEstado0`, `contextoDocumental`/`ContextoDocumental` y equivalentes hasta confirmar una politica de serializacion unica.

```ts
type EstadoActivoResponse = AppResponses<RadicacionPendienteEstadoActivoDto>;

type RadicacionPendienteEstadoActivoDto = {
  tieneActivoEstado0: boolean;
  idEstadoRadicado?: number | null;
  idRadicado?: number | null;
  consecutivoRadicado?: string | null;
  idTareaWorkflow?: number | null;
  estadoActual?: number | null;
  tramite?: string | null;
  remitente?: string | null;
  plantillaId?: number | null;
  tipoPlantillaId?: number | null;
  requiereGestionDocumental: boolean;
  tieneTramiteDocumentalActivoEstado0: boolean;
  destinoPostRegistro: 'documentos' | 'resumen';
  contextoDocumental?: {
    idGabinete?: number | null;
    nombreGabinete?: string | null;
    idTipoTramite?: number | null;
    nombreTramite?: string | null;
    utilEstadoPendienteRad: boolean;
  } | null;
};
```

## 6. Tabla General De Campos

| Campo | Tipo | Fuente | Uso UI |
|---|---|---|---|
| tieneActivoEstado0 | boolean | estado 0 | Decide reentrada |
| idEstadoRadicado | number | estado radicado | Ruta Documentos |
| idTareaWorkflow | number | workflow | Contexto operativo |
| destinoPostRegistro | string | backend | Navegacion |
| tieneTramiteDocumentalActivoEstado0 | boolean | backend | Habilitar Documentos |
| contextoDocumental | object | joins documental | Gabinete/tramite |

## 7. Relacion Entre Pasos

El response de este endpoint se consume antes del listado de pendientes. Si hay activo, el frontend no debe llamar a tomar pendiente.

## 8. Valores Que Frontend Debe Conservar

`idEstadoRadicado`, `idRadicado`, `consecutivoRadicado`, `idTareaWorkflow`, `plantillaId`, `tipoPlantillaId`, `contextoDocumental`.

## 9. Reglas De Validacion Y Negocio

No activar Documentos por `idEstadoRadicado` aislado; usar `tieneTramiteDocumentalActivoEstado0`.

## 10. Estados De UI Recomendados

`loading`, `sinActivo`, `activoRestaurado`, `multipleActiveWarning`, `errorControlado`.

## 11. Manejo De Errores

Mostrar `errors[0].userMessage` si existe. Registrar `meta.requestId` para soporte, sin guardar tokens.

## 12. Ejemplos End To End

E2E real del 2026-07-06 retorno activo:

- `idEstadoRadicado=197`
- `consecutivoRadicado=2600466700013`
- `idTareaWorkflow=945`
- `destinoPostRegistro=documentos`
- `meta.Status=multiple-active-warning`

## 13. Tipos/Helpers Frontend

```ts
async function getEstadoActivo(http: HttpClient) {
  return http.get<EstadoActivoResponse>('/api/radicacion/pendientes/estado-activo');
}
```

## 14. Checklist De Integracion Y Debug

- Confirmar JWT con claims.
- Confirmar `meta.requestId` en errores.
- Confirmar que no se envia `usuarioid`.
- Confirmar que Documentos solo se habilita con bandera booleana.

## 15. Compatibilidad Y Restricciones

No reemplaza listado de pendientes ni toma de pendiente. No cambia estados.
