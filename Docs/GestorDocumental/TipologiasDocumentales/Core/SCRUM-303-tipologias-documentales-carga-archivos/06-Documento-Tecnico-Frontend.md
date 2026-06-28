# SCRUM-303 - Documento tecnico frontend

## 1. Objetivo frontend

Consumir un unico endpoint para poblar selectores de tipologias documentales en pantallas de carga de archivos. El frontend deja de depender de listas legacy por modulo y de identificadores de lista de chequeo.

## 2. Alcance funcional para UI

| UI / Flujo | Contexto | Campos fuente |
|---|---|---|
| Produccion documental | `PRODUCCION` | `idExpediente` |
| Radicacion de tramite | `RADICACION` | `idTipoTramite`, `tipoPlantillaTramite` |
| Workflow de tramite | `WORKFLOW` | `idTipoTramite`, `tipoPlantillaTramite` |
| Carga por serie TRD | `TRD_SERIE` | `idSerie` |
| Carga por subserie TRD | `TRD_SUBSERIE` | `idSubSerie` |
| Migracion documental | `MIGRACION` | `idSerie` o `idSubSerie` |

## 3. Seguridad y permisos

- Requiere usuario autenticado.
- El token debe aportar `defaulalias`.
- `usuarioid` es opcional para trazabilidad.
- No se deben loguear tokens ni claims completos en frontend.

## 4. Tabla de flujo frontend

| Paso | Accion UI | Request backend | Resultado esperado | Estado UI |
|---|---|---|---|---|
| 1 | Resolver contexto de pantalla | N/A | Contexto canonico | Interno |
| 2 | Validar campos base | N/A | Parametros requeridos disponibles | Si falta dato, no consultar |
| 3 | Consultar endpoint | `GET /api/gestor-documental/tipologias-documentales` | `AppResponses` | Loading |
| 4 | Mapear opciones | `data[]` | Select con `id` y `descripcion` | Ready |
| 5 | Sin resultados | `meta.status=empty` | Select vacio | Empty |
| 6 | Error funcional | `success=false` | Mensaje y codigo soporte | Error |

## 5. Contrato por endpoint

Endpoint:

```text
GET /api/gestor-documental/tipologias-documentales
```

Query:

```ts
type TipologiasDocumentalesQuery = {
  contexto: 'PRODUCCION' | 'RADICACION' | 'WORKFLOW' | 'TRD_SERIE' | 'TRD_SUBSERIE' | 'MIGRACION';
  idExpediente?: number;
  idTipoTramite?: number;
  tipoPlantillaTramite?: string;
  idSerie?: number;
  idSubSerie?: number;
};
```

Response:

```ts
type ResponseDropdownDto = {
  id: number;
  descripcion: string;
};

type AppResponses<T> = {
  success: boolean;
  message: string;
  data: T;
  meta?: {
    status?: 'success' | 'empty' | 'error';
    requestId?: string;
    total?: number;
  };
  errors?: Array<{
    type?: string;
    code?: string;
    field?: string;
    message?: string;
    userMessage?: string;
  }>;
};
```

## 6. Tabla general de campos

| Campo | Tipo | Obligatorio | Fuente UI | Regla | Uso |
|---|---|---|---|---|---|
| `contexto` | string | Si | Pantalla | Canonico uppercase | Selecciona consulta |
| `idExpediente` | number | `PRODUCCION` | Expediente seleccionado | `> 0` | Resolver serie/subserie |
| `idTipoTramite` | number | `RADICACION`, `WORKFLOW` | Tramite | `> 0` | Filtrar lista de chequeo |
| `tipoPlantillaTramite` | string | No | Tipo de tramite | Contiene `SALIENTE` para saliente | Direccion |
| `idSerie` | number | `TRD_SERIE`, condicional `MIGRACION` | TRD | `> 0` | Consultar serie |
| `idSubSerie` | number | `TRD_SUBSERIE`, condicional `MIGRACION` | TRD | `> 0` | Consultar subserie |
| `data[].id` | number | Respuesta | Backend | Siempre `Id_Tipo_Doc_Series` | Valor del select |
| `data[].descripcion` | string | Respuesta | Backend | No vacia | Texto del select |

## 7. Relacion entre pasos

- El frontend no debe llamar el endpoint hasta tener el parametro requerido por contexto.
- El resultado no depende de llamadas previas salvo que la pantalla primero resuelva expediente, serie, subserie o tramite.
- El valor seleccionado debe conservarse como `Id_Tipo_Doc_Series`.

## 8. Valores que frontend debe conservar

| Valor | Conservar | Motivo |
|---|---|---|
| `data[].id` | Si | Se usa como identificador canonico de tipo documental |
| `data[].descripcion` | Si, solo visual | Texto mostrado al usuario |
| `meta.requestId` | Si, para soporte | Correlacion de errores |
| `errors[].code` | Si, para soporte | Diagnostico funcional |

Valores que frontend no debe conservar:

- `ID_TIPO_DOCUMENTAL_CHEQUEO`.
- SQL o detalles tecnicos.
- Claims completos.

## 9. Reglas de validacion y negocio

- Usar solo contextos canonicos uppercase.
- No traducir slugs legacy a nivel frontend sin decision explicita.
- No asumir que `idTipoTramite` sirve para TRD.
- Si `MIGRACION` tiene subserie, enviar `idSubSerie`.
- Si el tramite es saliente, enviar texto que contenga `SALIENTE`.

## 10. Estados UI recomendados

| Estado | Condicion | Comportamiento |
|---|---|---|
| Disabled | Falta parametro requerido | No llamar backend |
| Loading | Request en curso | Bloquear selector |
| Ready | `success=true`, `data.length > 0` | Mostrar opciones |
| Empty | `meta.status=empty` | Mostrar selector vacio o mensaje discreto |
| ValidationError | `TIPDOC-VAL-*` | Corregir integracion o datos de pantalla |
| InfrastructureError | `TIPDOC-DB-QUERY-FAILED` | Permitir reintento y registrar soporte |

## 11. Manejo de errores

Mostrar `errors[0].userMessage` si existe. Registrar `errors[0].code` y `meta.requestId`.

No mostrar al usuario:

- SQL.
- Stack traces.
- Rutas locales.
- Connection strings.

## 12. Ejemplos end to end

### TRD serie

```ts
const response = await http.get<AppResponses<ResponseDropdownDto[]>>(
  '/api/gestor-documental/tipologias-documentales',
  { params: { contexto: 'TRD_SERIE', idSerie: 10 } }
);
```

### Radicacion saliente

```ts
const response = await http.get<AppResponses<ResponseDropdownDto[]>>(
  '/api/gestor-documental/tipologias-documentales',
  {
    params: {
      contexto: 'RADICACION',
      idTipoTramite: 5,
      tipoPlantillaTramite: 'RADICACION SALIENTE'
    }
  }
);
```

## 13. Helper sugerido

```ts
function toOptions(response: AppResponses<ResponseDropdownDto[]>) {
  if (!response.success) {
    throw new Error(response.errors?.[0]?.userMessage ?? response.message);
  }

  return response.data.map(item => ({
    value: item.id,
    label: item.descripcion
  }));
}
```

## 14. Checklist de integracion y debug

- Confirmar que el token contiene `defaulalias`.
- Confirmar que el contexto enviado es canonico.
- Confirmar que el parametro requerido por contexto llega como numero positivo.
- Confirmar que el select usa `data[].id`, no otro campo.
- Registrar `meta.requestId` en errores.
- Revisar en Swagger que la ruta este bajo `gestor-documental`.

## 15. Compatibilidad y restricciones

- No usar `ID_TIPO_DOCUMENTAL_CHEQUEO`.
- No depender de orden legacy si difiere de `Descripcion_Documento`.
- No construir endpoints por modulo para este mismo catalogo.
- No persistir descripcion como identificador.
