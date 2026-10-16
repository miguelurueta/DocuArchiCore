# Integración frontend

## 1. Objetivo, alcance y seguridad

Construir el formulario con mínima selección manual sin aceptar combinaciones inválidas. Requiere Bearer JWT y permiso de creación; no persistir token, claims, textos buscados ni respuestas con datos personales en logs/local storage. No hay feature flag nuevo.

1. Cargar `create-model` y aplicar únicamente defaults no nulos presentes en su colección.
2. Organigrama cambia → limpiar área, instrumento, ciclo, serie, subserie; cargar áreas.
3. Área cambia → limpiar serie y subserie; cargar instrumentos contextualizados. Conservar instrumento y ciclo solo si el instrumento continúa en la respuesta vigente; de lo contrario, limpiar ambos.
4. Instrumento cambia → limpiar ciclo, serie, subserie; cargar ciclos y series.
5. Serie cambia → limpiar subserie; cargar subseries.
6. Tipo de expediente cambia → recalcular obligatoriedad/unidad de conservación.
7. Autocomplete solo sugiere los cuatro textos; el usuario conserva texto libre.
8. Enviar POST; tratar `403` como alcance, `404` como referencia no visible y `422` como combinación incompatible.

Fuentes propietarias copiadas en `Referencias-Frontend/`; el backend siempre revalida.

## 2. Tabla de flujo frontend

| Paso | Acción UI | Endpoint | Entrada | Salida | Alimenta a | Estado UI |
|---|---|---|---|---|---|---|
| 1 | Abrir formulario | GET create-model | JWT | catálogos+defaults | controles iniciales | loading/success/403 |
| 2 | Cambiar organigrama | GET áreas | organigrama | áreas autorizadas | área | loading parcial/vacío |
| 3 | Cambiar área | `GET /api/instrumentos-archivisticos?soloActivos=true&organigramaId={idOrganigrama}&areaId={idArea}` | organigrama+área | instrumentos seleccionables | instrumento | loading parcial/vacío |
| 4 | Cambiar instrumento | GET ciclos y GET series | instrumento+área | ciclos/series | ciclo+serie | cargas paralelas |
| 5 | Cambiar serie | GET subseries | instrumento+serie | subseries | subserie | vacío permitido |
| 6 | Escribir campo textual | POST autocomplete | campo+prefijo+límite | sugerencias | input, sin forzar selección | debounce/cancelación |
| 7 | Guardar | POST expediente | payload final | identidad/códigos | navegación/confirmación | enviando/creado/error |

## 3. Valores que frontend debe conservar

| Campo | Tipo/Formato | Requerido | Fuente | Regla | Uso/UI |
|---|---|---:|---|---|---|
| IDs de organigrama/área/instrumento/ciclo/serie | entero positivo | Sí | catálogos backend | jerarquía compatible | selects dependientes |
| idSubSerie, idFondo | entero/null | No | catálogos | solo opción vigente | select opcional |
| idTipoExpediente, idTipoUnidadDocumental | entero positivo | Sí | create-model | opción visible | select |
| idUnidadConservacion | entero/null | Condicional | create-model | requerida por tipo | select condicional |
| fechas | `YYYY-MM-DD` | inicial sí | usuario/default | final ≥ inicial | date inputs |
| nombre/alias | string ≤120 | nombre sí | texto/autocomplete | texto libre | inputs |
| nombreResponsable | string ≤255 | No | texto/autocomplete | snapshot textual | input |
| identificacionResponsable | string ≤120 | No | texto/autocomplete | conservar pareja sugerida | input |

| Dato | Producido en | Conservar | Consumido en | Riesgo si falta |
|---|---|---:|---|---|
| organigrama+área | pasos 1–2 | Sí | instrumentos y POST | 403/422 |
| instrumento | paso 3 | Sí | ciclos, series, subseries, POST | catálogo incompatible |
| ciclo+serie+subserie | pasos 4–5 | Sí | POST | 404/422 |
| RequestId | cualquier error | Sí, solo memoria/soporte | diagnóstico | pérdida de trazabilidad |

Backend calcula creador, tenant, consecutivo, códigos y retención; frontend no los envía.

## 4. Estados UI y manejo de errores

Estados: loading inicial; loading por selector; success; colección vacía; validación cliente; error recuperable; error bloqueante; sin permisos; reintento manual y cancelación de autocomplete anterior.

| HTTP | Código funcional | Escenario | Mensaje UI sugerido | Acción UI |
|---:|---|---|---|---|
| 400 | `EXPEDIENTE_REQUEST_INVALID`/autocomplete inválido | formato o texto corto | Revise los campos | marcar campo |
| 403 | `EXPEDIENTE_SCOPE_FORBIDDEN` | área/permiso | No tiene acceso | bloquear o recargar contexto |
| 404 | `INSTRUMENTO_*_NOT_FOUND` | opción dejó de ser visible | La opción ya no está disponible | limpiar descendientes |
| 422 | `EXPEDIENTE_CLASSIFICATION_INVALID` | combinación incompatible | Actualice la clasificación | conservar textos, recargar catálogos |
| 500 | `*_FAILED` | infraestructura | No fue posible completar | mostrar RequestId y reintento consciente |

## 5. Tipos y helper de consumo

```ts
type AutocompleteCampo = 'nombreExpediente'|'aliasExpediente'|'nombreResponsable'|'identificacionResponsable';
type AppResponse<T> = { success:boolean; message:string; data:T|null; meta?:{requestId?:string}; errors?:Array<{code?:string;userMessage?:string}> };
type AutocompleteRequest = { campo:AutocompleteCampo; texto:string; limite?:number };
async function autocomplete(body: AutocompleteRequest, signal?: AbortSignal) {
  return http.post<AppResponse<{campo:AutocompleteCampo;items:Array<{valor:string;etiqueta:string;nombreResponsable?:string;identificacionResponsable?:string}>;hasMore:boolean}>>('/api/gestion-expedientes/campos/autocomplete', body, { signal });
}
```

Mapear catálogos a selects; sugerencias a dropdown no vinculante; errores inline por campo y RequestId en mensaje global. No duplicar catálogos contenidos en create-model ni asumir IDs/nombres.

## 6. Checklist

- Aplicar defaults únicamente si pertenecen a su colección.
- Limpiar descendientes exactamente como indica el flujo.
- Cancelar autocomplete previo y usar debounce desde 2 caracteres.
- Conservar la pareja nombre/identificación de la misma sugerencia.
- Enviar fechas civiles, no timestamps con conversión horaria.
- No reintentar automáticamente un POST cuyo resultado sea incierto.
