# Prompt de implementación — Frontend autocomplete de Consulta Previa

## Rol

Actúa como arquitecto frontend senior React/TypeScript y desarrollador de `DocuArchiCore.react`. Implementa autocomplete en Consulta Previa integrándolo con controles, estado, servicios y pruebas existentes. Conserva compatibilidad, accesibilidad y tipado estricto.

No conectes Consulta Previa directamente al endpoint legacy de `PlantillaRadicado`. Confirma el OpenAPI o DTO backend finalmente implementado; no inventes propiedades.

## Contexto obligatorio

Repositorio frontend:

```text
D:\imagenesda\React\DocuArchiCore.react
```

Lee antes de implementar:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\ConsultaPrevia\Exploracion\AutoComplete\EXPLORACION-AUTOCOMPLETE-CAMPOS-CONSULTA-PREVIA.md
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\ConsultaPrevia\Exploracion\AutoComplete\FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\ConsultaPrevia\Exploracion\AutoComplete\PROMPT-BE-AUTOCOMPLETE-CONSULTA-PREVIA.md
```

Revisa completas:

```text
src/modules/radicacion/consulta/types/consultaPreviaRadicado.types.ts
src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoFilters.tsx
src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoFilters.module.css
src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoFilters.test.tsx
src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.filters.ts
src/modules/radicacion/consulta/adapters/consultaPreviaRadicado.mapper.ts
src/modules/radicacion/consulta/services/consultaPreviaRadicado.service.ts
src/modules/radicacion/consulta/services/consultaPreviaRadicado.service.test.ts
src/modules/radicacion/consulta/hooks/useConsultaPreviaRadicado.ts
src/modules/radicacion/consulta/hooks/useConsultaPreviaRadicado.test.tsx
```

Solo como patrón de interacción:

```text
src/modules/radicacion/components/CamposPlantillaAutoCompleteRenderer.tsx
src/modules/radicacion/hooks/useAutocompleteCamposPlantilla.ts
src/modules/radicacion/components/CamposPlantillaAutoCompleteRenderer.spec.test.tsx
```

## Objetivo

Agregar `autocomplete` como quinto control sin romper:

- `text`, `date`, `number` y `select`;
- rango Desde/Hasta;
- estado `value[field.id]`;
- `onFieldChange(field.id, value)`;
- aplicación con **Consultar**;
- borrado con **Limpiar**;
- modos `popup` y `embedded`;
- conversión a `Filtros[].Valor`.

## Contrato esperado

Usa ruta y casing del backend/OpenAPI final. Contrato lógico:

```http
POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete
```

```json
{
  "tipo": "entrante",
  "texto": "car",
  "limite": 20,
  "contexto": {}
}
```

```json
{
  "success": true,
  "message": "Sugerencias obtenidas correctamente.",
  "data": {
    "nombreCanonico": "remitente",
    "items": [
      { "value": "CAMARA DE COMERCIO", "label": "Cámara de Comercio" }
    ],
    "hasMore": false
  },
  "errors": []
}
```

Guarda `item.value`, no el objeto ni un ID diferente. El query debe terminar enviando:

```json
{
  "NombreCanonico": "remitente",
  "Operador": "contains",
  "Valor": "CAMARA DE COMERCIO"
}
```

Si backend cambia justificadamente el contrato, sincroniza tipos, pruebas y as-built. No agregues compatibilidad silenciosa con múltiples shapes.

## Implementación requerida

### Tipos

Extiende `ConsultaPreviaCampoTipo` con `"autocomplete"` de forma aditiva. Modela según el DTO final:

```ts
type ConsultaPreviaAutocompleteConfig = {
  enabled: boolean;
  minSearchLength: number;
  maxResults: number;
};

type ConsultaPreviaAutocompleteItem = {
  value: string;
  label: string;
};
```

Conserva `ConsultaPreviaFilterValue` escalar. No hagas limpieza colateral de propiedades heredadas; solo elimínalas si demuestras que no tienen consumidores y el alcance lo autoriza.

### Servicio

Extiende `consultaPreviaRadicado.service.ts` con:

- builder usando `encodeURIComponent`;
- request/response tipados;
- función para solicitar sugerencias;
- `AbortSignal` si el patrón real de `clienteApi` lo permite;
- ninguna propiedad física o de tenant en el request.

Prueba URL, encoding, body exacto, response y errores.

### Hook de dominio

Crea siguiendo las convenciones reales:

```text
src/modules/radicacion/consulta/hooks/useConsultaPreviaRadicadoAutocomplete.ts
```

Debe:

- recibir plantilla, tipo, campo, texto y contexto permitido;
- habilitarse solo con panel/campo/configuración activos y longitud mínima;
- aplicar debounce de 300 ms o valor acordado;
- usar React Query con key por plantilla, tipo, campo, texto y contexto;
- evitar retries por pulsación salvo política demostrada;
- cancelar o ignorar respuestas obsoletas;
- exponer items, loading, fetching y error;
- jamás llamar `fetchConsultaPreviaRadicados` ni `onApply`.

No reutilices directamente `useAutocompleteCamposPlantilla`: selecciona endpoints especiales y envía metadata física. Reutiliza solo patrones o utilidades genuinamente genéricos.

### Componente

Crea según convención:

```text
src/modules/radicacion/consulta/components/ConsultaPreviaRadicadoAutocompleteField.tsx
```

Usa `AutoComplete` de Ant Design, ya presente en Radicación, si coincide con la versión instalada.

| Prop lógica | Propósito |
|---|---|
| `field` | Metadata del campo. |
| `idPlantilla` | Identifica plantilla sin exponer tabla. |
| `tipo` | Entrante/saliente. |
| `value` | Texto escalar controlado. |
| `disabled`/`loading` | Estado cuando aplique. |
| `onChange(nextValue)` | Actualiza la fuente única de verdad. |

Comportamiento obligatorio:

- toma valor de `getValue(value, field.id)`;
- escritura y selección llegan a `onFieldChange(field.id, string)`;
- opciones `{value,label}` y selección única;
- permite limpiar;
- loading, vacío y error son locales;
- limpiar desde padre elimina texto/selección interna;
- conserva `aria-label={field.etiqueta}` y teclado;
- Escape es compatible con el diálogo padre;
- no dispara submit ni query principal;
- funciona en `popup` y `embedded`;
- estilos coherentes con `ConsultaPreviaRadicadoFilters.module.css`.

No anides un `Form` de Ant Design ni crees una segunda fuente de verdad.

### Integración

Agrega en `ConsultaPreviaRadicadoFilters` una rama explícita para `field.tipo === "autocomplete"`. No cambies las ramas existentes.

Si necesita plantilla/tipo, extiende props desde el workbench/hook que ya posee esos valores. No uses globales ni DOM.

```text
escribir
 -> onFieldChange(field.id, texto)
 -> buscar sugerencias tras debounce
 -> NO consultar grilla

seleccionar
 -> onFieldChange(field.id, option.value)
 -> NO consultar grilla

presionar Consultar
 -> onApply()
 -> mapConsultaPreviaQueryRequest
 -> POST /api/radicacion/consulta-previa/query
```

### Metadata y fallback

- Renderiza autocomplete solo si backend lo declara.
- Si está ausente/deshabilitado, conserva fallback seguro.
- No infieras por nombres como remitente/destinatario.
- `CONSULTA_PREVIA_FALLBACK_FIELDS` mantiene tipos actuales.
- `resolveConsultaPreviaFields` conserva canonicalización y orden.
- `select` y `opciones` no se convierten en autocomplete.

## Estados de UI

| Estado | Comportamiento |
|---|---|
| Menos del mínimo | No request. |
| Cargando | Indicador local; demás filtros operables. |
| Resultados | Muestra `label`; guarda `value`. |
| Vacío | Sin coincidencias; no error global. |
| Error funcional real | Mensaje asociado al campo. |
| 401 | Interceptor/sesión global; sin auth paralela. |
| Error técnico/red | Mensaje recuperable. |
| Limpiar | Borra texto, selección, opciones y error. |
| Cerrar/reabrir | Respeta política actual, sin estado fantasma. |

No documentes HTTP que backend no emita.

## Pruebas obligatorias

### Tipos, mapper y servicio

- metadata se interpreta como autocomplete;
- endpoint codifica plantilla/campo;
- request no contiene metadata física;
- response conserva `value/label`;
- selección llega a `Filtros[].Valor`.

### Hook

- no consulta bajo longitud mínima;
- debounce con temporizadores controlados;
- key separa plantilla/tipo/campo/texto/contexto;
- cambio rápido no muestra respuesta antigua;
- loading, vacío y error;
- cierre/desmontaje cancela o ignora actualización;
- nunca llama query principal.

### Componente/filtros

- renderiza autocomplete;
- escritura llama `onFieldChange`;
- selección guarda `option.value` y muestra `label`;
- limpieza externa vacía control;
- accesibilidad y teclado;
- popup y embedded;
- sin regresión text/date/number/select;
- rango inválido sigue bloqueando **Consultar**;
- escribir/seleccionar no llama `onApply`;
- **Consultar** usa el valor elegido.

### E2E real

Con navegador y backend desplegado, sin mock de red:

1. autenticar usuario;
2. abrir plantilla real;
3. comprobar campo autocomplete;
4. escribir y verificar request tras debounce;
5. seleccionar sugerencia real;
6. confirmar que la grilla no fue consultada aún;
7. pulsar **Consultar**;
8. verificar `Filtros[].Valor` y radicado esperado;
9. limpiar y confirmar desaparición del filtro;
10. cubrir cero resultados;
11. validar aislamiento tenant;
12. cubrir popup/embedded si son alcanzables.

Conserva evidencia sanitizada. Si el ambiente bloquea E2E, deja prueba preparada y bloqueo explícito; no llames E2E a una prueba mockeada.

## Restricciones

- No consumir `/api/PlantillaRadicado/solicitaAutoCompleteCampos`.
- No enviar `defaultDbAlias`, `tbl_control`, `name_campo` o `idScript`.
- No duplicar estado en `Form` de Ant Design.
- No consultar grilla durante escritura/selección.
- No cambiar AppTable, documentos, detalle, copiar o relacionar.
- No habilitar todos los campos de texto.
- No ocultar inconsistencias backend con normalizadores permisivos.
- No eliminar comportamiento sin prueba de regresión.

## As-built compartido

Actualiza al finalizar dentro del mismo cambio coordinado:

```text
Docs/Architecture/Radicacion/ConsultaPrevia/Exploracion/AutoComplete/FLUJO-TECNICO-AS-BUILT-AUTOCOMPLETE.md
```

La sección Cliente debe incluir componente, hook, servicio, props, condición React Query, debounce, query key, cancelación, mapeo, eventos, bifurcaciones, archivos/líneas y pruebas reales. Elimina todos los `[POR IMPLEMENTAR]` tras integrar backend y frontend.

## Verificación y entrega

Ejecuta scripts reales de lint, typecheck, test y build de `package.json`, además de E2E disponible. Ejecuta `git diff --check` y respeta cambios ajenos.

Entrega archivos, contrato consumido, flujo UX, comandos/resultados, evidencia E2E o bloqueo, enlace al as-built y riesgos residuales.

## Aceptación

- Autocomplete es un quinto control aditivo.
- Conserva `value[field.id]` y `onFieldChange`.
- Guarda valor consultable, no objeto/ID incorrecto.
- No ejecuta query antes de **Consultar**.
- No usa contrato legacy inseguro.
- Metadata, servicio, hook y componente están tipados.
- Limpieza, accesibilidad, popup y embedded funcionan.
- No hay regresión de controles existentes.
- Pruebas y E2E real cubren el recorrido.
- As-built coincide con código final y no tiene marcadores.

