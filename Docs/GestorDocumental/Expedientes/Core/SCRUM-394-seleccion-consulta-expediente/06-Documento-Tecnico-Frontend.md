# Integración técnica frontend

## Objetivo

Consumir la API independiente de Expedientes desde controles reutilizables, conservando identidad estable y revalidando la selección antes de persistirla.

## Tabla De Flujo

| Paso | Endpoint/acción | Dato conservado | Salida esperada |
|---|---|---|---|
| 1 | GET capabilities | capacidades | habilitación visual |
| 2 | POST search | items completos | opciones compatibles |
| 3 | seleccionar control | `value` + item | etiqueta visible e ID estable |
| 4 | GET detalle | `idExpediente` | dominio actualizado |
| 5 | POST validar-seleccion | módulo y contexto | decisión final |
| 6 | persistir en consumidor | ID validado | relación propia del módulo |

## Flujo obligatorio

1. Consultar `capabilities` al preparar la experiencia cuando el módulo requiera controlar la acción.
2. Buscar con debounce mediante `POST /search` y `limit <= 50`.
3. Usar `value` como identidad y `label` como texto visible.
4. Conservar el item completo para disponer de `idExpediente` y campos de dominio.
5. Antes de guardar una relación, llamar `/{idExpediente}/validar-seleccion`.
6. Persistir únicamente si `success=true` y `data.seleccionable=true`.

## Adaptación por control

| Control | Options requeridas | Valor controlado | Configuración | Evento recomendado | Compatibilidad |
|---|---|---|---|---|---|
| `AppInputTags` | item completo con `label`, `value`, `id`, `disabled` | `string[]`, p. ej. `["574"]` | `mode="single"`, `allowCustomValue={false}` | `onSelectOption(item)` | Directa con contrato nuevo |
| `AppInputSelect` | `{label,value,disabled,meta?}` | `string` o `number` según consumidor | selección única | `onChange(value, option)` | Directa |
| `AppInput` con options | `{label,value}` | string/number | normal | callback existente | Directa/proyección mínima |
| `AppInputSearch` | `{label,value}` | string | búsqueda normal | callback existente | Directa |

No usar `codigoUnico` como value: los datos reales contienen códigos repetidos. El ID 3 y el ID 338, por ejemplo, pueden compartir `codigoUnico=9097497` pero mantienen `value` diferentes.

## Ejemplo AppInputTags

```tsx
const [selectedValues, setSelectedValues] = useState<string[]>([]);
const [selectedExpediente, setSelectedExpediente] = useState<ExpedienteSearchItem>();

<AppInputTags
  aria-label="Expediente"
  mode="single"
  allowCustomValue={false}
  minLength={2}
  debounceMs={300}
  loading={isLoading}
  options={searchResponse?.data.items ?? []}
  value={selectedValues}
  onSearch={(texto) => search({
    texto,
    limit: 20,
    offset: 0,
    soloActivos: true,
    incluirCerrados: false,
  })}
  onAddTag={(value) => setSelectedValues([value])}
  onSelectOption={(option) => {
    setSelectedExpediente(option as ExpedienteSearchItem);
  }}
  onRemoveTag={() => {
    setSelectedValues([]);
    setSelectedExpediente(undefined);
  }}
/>
```

## Validación antes de persistir

```ts
await validarSeleccion(Number(selectedExpediente.idExpediente), {
  moduloOrigen: "RADICACION",
  operacion: "RELACIONAR_EXPEDIENTE",
  idTipoTramite: formulario.idTipoTramite ?? null,
  idPlantilla: formulario.idPlantilla ?? null,
});
```

### Valores permitidos

| Dato | Valores |
|---|---|
| `moduloOrigen` | `RADICACION`, `PRODUCCION`, `WORKFLOW`, `ALMACENAMIENTO`, `MIGRACION` |
| `operacion` | Usar `RELACIONAR_EXPEDIENTE` en esta fase |
| `idTipoTramite` | ID positivo si existe; de lo contrario `null` |
| `idPlantilla` | ID positivo si existe; de lo contrario `null` |
| `soloActivos` | boolean; recomendado `true` para selectores |
| `incluirCerrados` | boolean; recomendado `false` para selectores |

Aunque `operacion`, `idTipoTramite` e `idPlantilla` forman parte del contrato contextual, la implementación actual decide por módulo, existencia y estado. Se documentan para evitar asumir una validación que aún no existe.

## Estados UI

| Estado | Condición | Presentación/acción |
|---|---|---|
| `idle` | texto menor a minLength | No consultar |
| `loading` | request en curso | Spinner; conservar valor actual |
| `empty` | éxito con `items=[]` | “Sin resultados” |
| `ready` | items disponibles | Mostrar opciones por label |
| `selected` | opción real seleccionada | Mostrar label; conservar value/objeto |
| `validating` | validación previa a guardar | Bloquear confirmación |
| `invalid` | `seleccionable=false` | Mostrar warnings y no persistir |
| `unauthorized` | HTTP 401/403 | Renovar sesión u ocultar/deshabilitar acción |
| `stale` | HTTP 404 al detalle | Limpiar selección |
| `error` | error funcional/técnico | Mostrar `UserMessage` y requestId |

## Manejo De Errores

401 solicita renovar sesión; 403 oculta o deshabilita la acción; 400 muestra `UserMessage`; 404 limpia una selección obsoleta; un 200 con `seleccionable=false` muestra warnings y bloquea persistencia.

## Valores Que Frontend Debe Conservar

Conservar `value`, el item completo, `idExpediente`, `codigoUnico`, `label`, `seleccionable` y `disabled`. Persistir como referencia únicamente el ID que requiera el contrato del módulo consumidor.

## Checklist

- JWT presente; alias y permisos ausentes del body.
- Debounce, minLength y `limit <= 50` configurados.
- `value=idExpediente.toString()` y no `codigoUnico`.
- `allowCustomValue=false` en Expedientes.
- Opción completa conservada por `onSelectOption`.
- Selección revalidada antes de guardar.
- Estados loading, empty, unauthorized, stale e invalid representados.

## Reglas de seguridad y compatibilidad

- Enviar JWT; nunca enviar `defaulalias`, permisos ni capabilities.
- No inferir identidad desde label o código.
- `allowCustomValue` conserva default `true` para consumidores históricos; Expedientes lo establece en `false`.
- `onAddTag` continúa recibiendo string; `onSelectOption` entrega la opción completa.
- El endpoint legacy de PlantillaRadicado sigue disponible durante la transición.
