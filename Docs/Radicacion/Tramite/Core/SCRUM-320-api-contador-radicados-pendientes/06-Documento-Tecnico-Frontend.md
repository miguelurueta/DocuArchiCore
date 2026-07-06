# Documento Tecnico Frontend

## 1. Objetivo Frontend

Consumir `GET /api/radicacion/pendientes/contador` para pintar badges, campanas o indicadores de pendientes sin abrir el listado completo.

## 2. Alcance Funcional Para UI

- Mostrar total de pendientes.
- Refrescar indicador liviano.
- No cargar tabla de pendientes cuando solo se necesita el total.
- No usar este endpoint para activar Documentos.

## 3. Seguridad Y Permisos

Usar JWT actual. Backend lee `defaulalias` y `usuarioid` desde claims; frontend no debe enviarlos por query/body.

## 4. Tabla De Flujo Frontend

| Paso | Accion UI | Endpoint | Condicion | Resultado |
|---|---|---|---|---|
| 1 | Montar badge o indicador | GET contador | JWT valido | Recibe total |
| 2 | Evaluar total | n/a | `totalPendientes > 0` | Mostrar badge con numero |
| 3 | Evaluar cero | n/a | `totalPendientes = 0` | Ocultar badge o mostrar 0 |
| 4 | Abrir listado | GET/POST listado pendientes | Usuario abre modal/lista | Usar `Pagination.Total` del listado |

## 5. Contratos Por Endpoint

Los tipos de frontend usan camelCase. La prueba E2E real confirmo que el API actual puede serializar en PascalCase; el adaptador debe aceptar `totalPendientes`/`TotalPendientes`.

```ts
type ContadorPendientesResponse = AppResponses<RadicacionPendientesContadorDto>;

type RadicacionPendientesContadorDto = {
  totalPendientes: number;
};
```

## 6. Tabla General De Campos

| Campo | Tipo | Fuente | Uso UI |
|---|---|---|---|
| totalPendientes | number | COUNT estado 1 | Badge/indicador |
| meta.requestId | string | API | Soporte/debug |
| message | string | API | Estado funcional |

## 7. Relacion Entre Pasos

Este endpoint no reemplaza el listado `apListaRadicadosPendientes`. Si la tabla ya se cargo, usar `DynamicUiTableDto.Pagination.Total`. Si solo se requiere el indicador, usar el contador liviano.

## 8. Valores Que Frontend Debe Conservar

Solo `totalPendientes` y opcionalmente `meta.requestId` para soporte.

## 9. Reglas De Validacion Y Negocio

No activar Documentos por `totalPendientes`. La activacion Documentos pertenece a `GET /api/radicacion/pendientes/estado-activo`.

## 10. Estados De UI Recomendados

`loading`, `conPendientes`, `sinPendientes`, `errorControlado`.

## 11. Manejo De Errores

Mostrar `errors[0].userMessage` si existe. Registrar `meta.requestId` para soporte, sin guardar tokens.

## 12. Ejemplos End To End

E2E real del 2026-07-06 retorno:

- `totalPendientes=58`
- `message=YES`
- `meta.Status=ok`
- `requestId=0HNMRLS792Q8T:00000002`

## 13. Tipos/Helpers Frontend

```ts
async function getContadorPendientes(http: HttpClient) {
  return http.get<ContadorPendientesResponse>('/api/radicacion/pendientes/contador');
}
```

## 14. Checklist De Integracion Y Debug

- Confirmar JWT con claims.
- Confirmar `meta.requestId` en errores.
- Confirmar que no se envia `usuarioid`.
- Confirmar que el badge no habilita Documentos.

## 15. Compatibilidad Y Restricciones

No reemplaza listado de pendientes ni estado-activo. No cambia estados.
