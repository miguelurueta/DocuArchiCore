# Documento Tecnico Frontend

## 1. Objetivo Frontend

Integrar ubicacion condicional en el formulario moderno de terceros/remitentes sin hardcodear campos legacy, sin replicar reglas de backend y sin traer deuda WebForms.

El frontend debe renderizar pais, departamento y municipio solo cuando el backend indique que la plantilla tiene ubicacion habilitada.

## 2. Alcance Funcional Para UI

Aplica al flujo de terceros/remitentes en:

- `src/modules/radicacion/services/radicacionTerceros.service.ts`
- `src/modules/radicacion/hooks/useRadicacionTerceros.ts`
- `src/modules/radicacion/types/radicacionTerceros.types.ts`
- `src/modules/radicacion/components/TerceroValidacionModal.tsx`
- `src/api/Clienteaxios.ts`
- `src/api/ApiResponse.ts`
- `src/modules/radicacion/utils/radicacionOptionMappers.ts`

La UI debe soportar:

- Formulario sin ubicacion cuando `ubicacion` sea `null` o `ubicacion.habilitada = false`.
- Formulario con selects cuando `ubicacion.habilitada = true`.
- Carga inicial de paises desde `ubicacion.campos[]`.
- Carga diferida de departamentos al seleccionar pais.
- Carga diferida de municipios al seleccionar departamento.
- Modo crear.
- Modo editar con `idValorActual` y `valorActual` cuando existan.
- Guardado compatible con el contrato CRUD actual de terceros.

## 3. Seguridad Y Permisos

Todos los endpoints requieren JWT Bearer. El frontend no debe enviar `defaulalias`; ese alias se resuelve desde claims del token en backend.

Permisos esperados en JWT:

- Crear/formulario modo `crear`: permiso de adicionar tercero.
- Formulario modo `editar`: permiso de editar tercero.
- Catalogos de ubicacion: al menos un permiso valido de terceros/remitentes segun validacion backend.

La UI puede ocultar acciones segun `data.permisos`, pero la autorizacion real esta en backend.

No persistir ni loguear:

- Token JWT.
- Header `Authorization`.
- Claims completos.
- Password.
- Connection strings.
- SQL o nombres de tabla recibidos por errores tecnicos.

## 4. Tabla De Flujo Frontend

| Paso | Evento UI | Endpoint | Entrada | Salida esperada | Estado UI |
|---|---|---|---|---|---|
| 1 | Abrir modal crear | `POST /api/PlantillaRadicado/terceros/formulario` | `{ idScript, modo: "crear" }` | Campos dinamicos, permisos, `ubicacion` | `loadingFormulario` |
| 2 | Abrir modal editar | `POST /api/PlantillaRadicado/terceros/formulario` | `{ idScript, modo: "editar", idRegistro }` | Campos con valores actuales, permisos, `ubicacion` | `loadingFormulario` |
| 3 | Evaluar ubicacion | Respuesta formulario | `data.ubicacion` | Render/no render | `sinUbicacion` o `ubicacionLista` |
| 4 | Render pais | Metadata backend | Campo canonico `pais` | Select con opciones iniciales | `paisDisponible` |
| 5 | Seleccionar pais | `GET /api/PlantillaRadicado/terceros/ubicacion/departamentos` | `idScript`, `idPais` | Opciones departamento | `departamentosCargando` |
| 6 | Seleccionar departamento | `GET /api/PlantillaRadicado/terceros/ubicacion/municipios` | `idScript`, `idDepartamento` | Opciones municipio | `municipiosCargando` |
| 7 | Guardar tercero | CRUD existente | `campos[nombreCampoLegacy]` | Operacion tercero | `guardando` |

## 5. Contratos Por Endpoint

### Formulario

Metodo: `POST`

Ruta:

```text
/api/PlantillaRadicado/terceros/formulario
```

Request crear:

```json
{
  "idScript": 798,
  "modo": "crear"
}
```

Request editar:

```json
{
  "idScript": 798,
  "modo": "editar",
  "idRegistro": 123
}
```

Response relevante:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 798,
    "idRegistro": null,
    "nombrePlantillaValidacion": "destinatario_externo",
    "campoPrimaryKey": "id_Dest_Ext",
    "campos": [],
    "permisos": {
      "puedeAdicionar": true,
      "puedeEditar": false,
      "puedeEliminar": false
    },
    "ubicacion": {
      "habilitada": true,
      "camposRequeridos": ["Pais", "Departemento", "Ciudad"],
      "campos": [
        {
          "nombreCampoLegacy": "Pais",
          "nombreCanonico": "pais",
          "etiqueta": "Pais",
          "control": "select",
          "valorActual": null,
          "idValorActual": null,
          "opciones": [
            { "id": 1, "valor": "Colombia", "seleccionado": false }
          ],
          "dependencia": null
        }
      ]
    }
  },
  "errors": []
}
```

### Paises

Metodo: `GET`

Ruta:

```text
/api/PlantillaRadicado/terceros/ubicacion/paises?idScript={idScript}
```

Response:

```json
{
  "success": true,
  "message": "OK",
  "data": [
    { "id": 1, "valor": "Colombia", "seleccionado": false }
  ],
  "errors": []
}
```

### Departamentos

Metodo: `GET`

Ruta:

```text
/api/PlantillaRadicado/terceros/ubicacion/departamentos?idScript={idScript}&idPais={idPais}
```

Regla frontend:

- Llamar solo si `idPais > 0`.
- Al cambiar pais, limpiar departamento y municipio.

### Municipios

Metodo: `GET`

Ruta:

```text
/api/PlantillaRadicado/terceros/ubicacion/municipios?idScript={idScript}&idDepartamento={idDepartamento}
```

Regla frontend:

- Llamar solo si `idDepartamento > 0`.
- Al cambiar departamento, limpiar municipio.

## 6. Tipos TypeScript Recomendados

```ts
export type TerceroFormularioModo = 'crear' | 'editar';

export interface TerceroFormularioRequest {
  idScript: number;
  idRegistro?: number | null;
  modo: TerceroFormularioModo;
}

export interface TerceroFormularioResponse {
  idScript: number;
  idRegistro?: number | null;
  nombrePlantillaValidacion: string;
  campoPrimaryKey: string;
  campos: TerceroCampoFormulario[];
  permisos: TerceroPermisos;
  ubicacion?: TerceroUbicacionMetadata | null;
}

export interface TerceroUbicacionMetadata {
  habilitada: boolean;
  camposRequeridos: string[];
  campos: TerceroCampoSeleccion[];
}

export interface TerceroCampoSeleccion {
  nombreCampoLegacy: string;
  nombreCanonico: 'pais' | 'departamento' | 'municipio' | string;
  etiqueta: string;
  control: 'select' | string;
  valorActual?: string | null;
  idValorActual?: number | null;
  opciones: TerceroCampoOpcion[];
  dependencia?: TerceroCampoDependencia | null;
}

export interface TerceroCampoOpcion {
  id: number;
  valor: string;
  seleccionado: boolean;
}

export interface TerceroCampoDependencia {
  campoPadreCanonico: 'pais' | 'departamento' | string;
  endpointOpciones: string;
  parametroPadre: 'idPais' | 'idDepartamento' | string;
}
```

## 7. Tabla General De Campos

| Campo backend | Tipo | Requerido | Fuente | Uso UI | Persistencia |
|---|---|---|---|---|---|
| `ubicacion.habilitada` | boolean | Si cuando `ubicacion` existe | Backend | Decide si renderiza ubicacion | No se envia |
| `camposRequeridos[]` | string[] | No | Backend | Validacion visual si aplica | No se envia |
| `nombreCampoLegacy` | string | Si | Backend | Key de payload CRUD | Si, como nombre de campo |
| `nombreCanonico` | string | Si | Backend | Estado UI estable | No persistir como campo |
| `etiqueta` | string | Si | Backend | Label visible | No se envia |
| `control` | string | Si | Backend | Tipo de control | No se envia |
| `valorActual` | string/null | No | Backend | Valor modo editar | Si se conserva si no cambia |
| `idValorActual` | number/null | No | Backend/catalogo | Value visual del select | No usar como texto persistido salvo contrato existente |
| `opciones[].id` | number | Si | Catalogo backend | `value` visual | Solo para cascada |
| `opciones[].valor` | string | Si | Catalogo backend | `label` visual | Valor recomendado para payload legacy |
| `dependencia.endpointOpciones` | string | No | Backend | Endpoint cascada | No se envia |
| `dependencia.parametroPadre` | string | No | Backend | Query param cascada | No se envia |

## 8. Relacion Entre Pasos

El backend entrega paises en la metadata inicial. Departamentos y municipios se consultan bajo demanda.

Reglas de relacion:

- `pais` no depende de otro campo.
- `departamento` depende de `pais`.
- `municipio` depende de `departamento`.
- Si cambia `pais`, limpiar estado local de `departamento` y `municipio`.
- Si cambia `departamento`, limpiar estado local de `municipio`.
- Si una llamada de cascada retorna lista vacia, mostrar select vacio y no fabricar opciones.

## 9. Valores Que Frontend Debe Conservar

Conservar por cada campo renderizado:

- `nombreCampoLegacy`
- `nombreCanonico`
- `idValorActual`
- `valorActual`
- `opciones[].id`
- `opciones[].valor`
- `dependencia`

Para guardar:

- El payload CRUD existente de terceros usa diccionario `campos`.
- La key debe ser `nombreCampoLegacy`.
- Para compatibilidad legacy, enviar texto visible (`opciones[].valor`) cuando el campo dinamico historico almacena nombre.
- Usar `opciones[].id` solo para pedir cascadas o para inicializar el select visual.

Ejemplo de payload conceptual:

```json
{
  "idScript": 798,
  "campos": {
    "Pais": "Colombia",
    "Departemento": "Antioquia",
    "Ciudad": "Medellin"
  }
}
```

No cambiar a IDs persistidos sin migracion de datos y contrato backend explicito.

## 10. Reglas De Validacion Y Negocio

Validaciones UI recomendadas:

- `idScript > 0` antes de pedir formulario.
- `modo` solo puede ser `crear` o `editar`.
- En modo editar, `idRegistro > 0`.
- Si `ubicacion.habilitada = false`, no validar pais/departamento/municipio.
- Validar solo campos visibles entregados por backend.
- No validar campos de ubicacion que no esten presentes en `ubicacion.campos`.
- Si un campo esta en `camposRequeridos`, exigir seleccion antes de guardar.

Reglas que NO debe implementar frontend:

- No consultar `Habilita_Ubicacion` directamente.
- No decidir desde UI si la plantilla tiene ubicacion.
- No construir SQL ni enviar tabla/columna.
- No enviar `defaulalias`.
- No hardcodear `Pais`, `Departemento`, `Departamento`, `Municipio` o `Ciudad` para decidir render.

## 11. Estados UI Recomendados

| Estado | Condicion | Accion UI |
|---|---|---|
| `loadingFormulario` | Formulario en carga | Skeleton/spinner del modal |
| `sinUbicacion` | `ubicacion == null` o `habilitada=false` | No renderizar selects |
| `ubicacionLista` | Metadata habilitada | Renderizar selects entregados |
| `departamentosCargando` | Cambio de pais | Deshabilitar departamento/municipio |
| `municipiosCargando` | Cambio de departamento | Deshabilitar municipio |
| `catalogoVacio` | Cascada retorna `[]` | Mostrar select sin opciones |
| `errorUbicacion` | Error funcional/tecnico | Mostrar mensaje usuario |
| `guardando` | CRUD en curso | Bloquear submit |

## 12. Manejo De Errores

Leer errores desde `ApiResponse<T>`:

- Preferir `errors[].userMessage`.
- Si no existe, usar `message` sanitizado.
- No mostrar trazas ni detalles SQL.

Codigos funcionales relevantes:

| Codigo | Escenario | Accion UI |
|---|---|---|
| `TERCEROS_UBICACION_VALIDATION` | `idScript`, `idPais` o `idDepartamento` invalido | Revisar parametros locales |
| `TERCEROS_UBICACION_CLAIM_REQUIRED` | Token sin `defaulalias` | Forzar re-login o mostrar error de sesion |
| `TERCEROS_UBICACION_DISABLED` | Ubicacion no habilitada | No renderizar ubicacion |
| `TERCEROS_UBICACION_CAMPO_NO_CONFIGURADO` | Gate activo sin campos visibles | Mostrar error funcional, no fabricar campos |
| `TERCEROS_UBICACION_REPOSITORY_ERROR` | Error DB/catalogo | Mostrar error y permitir reintento |
| `TERCEROS_UBICACION_UNEXPECTED` | Error no esperado | Mostrar error generico |

## 13. Ejemplo De Consumo

```ts
export async function obtenerFormularioTercero(
  request: TerceroFormularioRequest
): Promise<ApiResponse<TerceroFormularioResponse>> {
  return clienteApi.post('/api/PlantillaRadicado/terceros/formulario', request);
}

export async function obtenerDepartamentosTercero(
  idScript: number,
  idPais: number
): Promise<ApiResponse<TerceroCampoOpcion[]>> {
  return clienteApi.get('/api/PlantillaRadicado/terceros/ubicacion/departamentos', {
    params: { idScript, idPais }
  });
}

export async function obtenerMunicipiosTercero(
  idScript: number,
  idDepartamento: number
): Promise<ApiResponse<TerceroCampoOpcion[]>> {
  return clienteApi.get('/api/PlantillaRadicado/terceros/ubicacion/municipios', {
    params: { idScript, idDepartamento }
  });
}
```

## 14. Mapeo A Select

```ts
export function mapUbicacionOptions(options: TerceroCampoOpcion[]) {
  return options.map((option) => ({
    value: String(option.id),
    label: option.valor,
    raw: option
  }));
}

export function resolveSelectedId(field: TerceroCampoSeleccion): string | undefined {
  if (field.idValorActual == null) return undefined;
  return String(field.idValorActual);
}
```

Regla al guardar:

- Convertir el `value` seleccionado a opcion.
- Guardar `option.valor` bajo `field.nombreCampoLegacy`.
- Mantener `id` solo en estado local para cascadas.

## 15. Compatibilidad Con Legacy

El backend puede devolver `nombreCampoLegacy = "Departemento"` porque asi existe en datos legacy.

El frontend debe:

- Mostrar `etiqueta = "Departamento"`.
- Usar `nombreCanonico = "departamento"` para estado interno.
- Usar `nombreCampoLegacy = "Departemento"` solo como key del payload de guardado.

Esto evita traer deuda tecnica al UI sin romper persistencia existente.

## 16. Evidencia E2E Real

Prueba:

```text
Tools/e2e-agent/test/scrum347TercerosUbicacion.live.e2e.test.js
```

Comando:

```powershell
$env:RUN_SCRUM347_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools\e2e-agent test -- test\scrum347TercerosUbicacion.live.e2e.test.js
```

Resultado:

- 1/1 OK.
- Login real HTTP 200.
- API real `http://localhost:5022`.
- DB real.
- `idScript=798`.
- `plantillaValidacion=destinatario_externo`.
- `ubicacion.habilitada=true`.
- Campos canonicos: `pais`, `departamento`, `municipio`.
- Departamentos: 31 opciones.
- Municipios: 9 opciones.

Reporte:

```text
Tools/e2e-agent/reports/scrum-347-terceros-ubicacion-live/summary.json
```

## 17. Checklist De Integracion

- Definir tipos en `radicacionTerceros.types.ts`.
- Agregar funciones HTTP en `radicacionTerceros.service.ts`.
- Encapsular React Query en `useRadicacionTerceros.ts`.
- Renderizar selects en `TerceroValidacionModal.tsx` desde `ubicacion.campos`.
- No hardcodear campos legacy para decidir render.
- No enviar alias, tabla, columna ni SQL.
- No validar campos no visibles o no presentes.
- Limpiar hijos cuando cambia un padre.
- Guardar texto visible compatible con legacy.
- Mostrar errores desde `errors[].userMessage`.
- No loguear token ni datos sensibles.

## 18. Fuera De Alcance

- Migrar datos legacy de texto a ID.
- Cambiar estructura fisica de tablas de catalogo.
- Cambiar el contrato CRUD existente de terceros.
- Implementar WebForms, `FindControl`, `UpdatePanel`, `Hidden`, `DropDownList`, `drowlist` o `drowlis`.
