# Documento Tecnico Frontend

## 1. Objetivo Frontend

Integrar la asignacion de campos destino de validacion dinamica en el formulario de radicacion sin cambiar el flujo de autocomplete existente.

Frontend debe:

- Cargar `listaPlantilla` como hoy.
- Detectar campos destino dinamicos por metadata aditiva.
- Inactivar esos campos desde el montaje.
- Llamar la API de asignacion cuando el usuario seleccione un registro fuente.
- Aplicar valores retornados por `nombreCampo`.

## 2. Seguridad Y Permisos

Todos los endpoints requieren JWT:

```http
Authorization: Bearer {jwt}
```

Frontend no debe enviar `defaulalias`. Backend lo toma del claim.

Si la API responde error por claim faltante, frontend debe tratarlo como problema de sesion/token y no como error de formulario.

## 3. Tabla De Flujo Frontend

| Paso | Endpoint/Accion | Dato que debe conservar frontend | Resultado |
|---:|---|---|---|
| 1 | `GET /api/PlantillaRadicado/listaPlantilla` | Campos de plantilla, `idScriptOrigen`, `validacionDinamicaOrigen`, destinos dinamicos. | Render de formulario. |
| 2 | Render de campos | `name_campo`, `disable_campo`, `validacionDinamicaDestino`. | Destinos dinamicos no editables. |
| 3 | Usuario selecciona registro en campo origen | `idRegistroValidacion` seleccionado. | Se prepara request de asignacion. |
| 4 | `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos` | `idScript`, `campoRadicacion`, `idPlantillaRadicacion`, `idRegistroValidacion`. | Backend retorna campos destino. |
| 5 | Aplicar response | `campos[*].nombreCampo`, `campos[*].valor`, `soloLectura`. | Formulario actualizado. |

## 4. Metadata De listaPlantilla

Ejemplo validado por E2E real:

```json
{
  "name_campo": "CODIGOCLIENTE",
  "disable_campo": 1,
  "validacionDinamicaDestino": true,
  "validacionDinamicaOrigen": "CODIGOCLIENTE",
  "idScriptOrigen": 799
}
```

Reglas UI:

- Si `validacionDinamicaDestino=true`, el campo debe renderizarse no editable.
- Si `disable_campo=1`, respetar el comportamiento existente de campo deshabilitado.
- No inactivar campos que no traigan `validacionDinamicaDestino=true`.
- En SCRUM-341 vivo, solo `CODIGOCLIENTE` debe aparecer como destino dinamico.

## 5. Request De Asignacion

```json
{
  "idScript": 799,
  "campoRadicacion": "CODIGOCLIENTE",
  "idPlantillaRadicacion": 67,
  "idRegistroValidacion": "172"
}
```

Origen de cada campo:

| Campo request | Fuente frontend |
|---|---|
| `idScript` | `idScriptOrigen` o metadata del campo con script activo. |
| `campoRadicacion` | `validacionDinamicaOrigen` o campo origen seleccionado. |
| `idPlantillaRadicacion` | Id de plantilla cargada para el formulario. |
| `idRegistroValidacion` | Id del registro seleccionado en el control de validacion/autocomplete. |

Frontend no debe construir el request parseando textos visibles como nombres compuestos, cargos, aliases o labels.

## 6. Response De Asignacion

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 799,
    "campoRadicacion": "CODIGOCLIENTE",
    "cantidadCampos": 1,
    "campos": [
      {
        "nombreCampo": "CODIGOCLIENTE",
        "tipoCampo": "VARCHAR",
        "valor": "valor-normalizado",
        "soloLectura": true,
        "origen": "VALIDACION_DINAMICA"
      }
    ]
  },
  "errors": []
}
```

Mapeo response -> formulario:

| Response | Uso UI |
|---|---|
| `data.campos[*].nombreCampo` | Buscar campo del formulario por nombre tecnico. |
| `data.campos[*].valor` | Setear valor controlado del campo. |
| `data.campos[*].soloLectura` | Mantener el campo bloqueado. |
| `data.campos[*].origen` | Trazabilidad interna/debug; no editable. |
| `data.cantidadCampos` | Validar cantidad aplicada contra `campos.length`. |

## 7. Estados UI Recomendados

| Estado | Cuando aplica | Comportamiento |
|---|---|---|
| `idle` | Plantilla cargada, sin seleccion. | Campos destino dinamicos bloqueados y vacios/valor actual. |
| `loading` | POST en curso. | Deshabilitar seleccion origen para evitar doble llamada. |
| `success` | `success=true`. | Aplicar valores por `nombreCampo`. |
| `empty` | `success=true` y `campos=[]`. | No modificar formulario; dejar mensaje no intrusivo si aplica. |
| `validation` | HTTP 400 funcional. | Mostrar mensaje funcional y conservar valores previos. |
| `unauthorized` | HTTP 401/403. | Renovar sesion o redirigir segun flujo global. |
| `error` | HTTP 500. | Mostrar error generico con requestId si viene. |

## 8. Manejo De Errores

| Codigo funcional | Mensaje UI sugerido | Accion |
|---|---|---|
| `VALIDACION_DINAMICA_REQUEST_INVALID` | No fue posible validar la seleccion. | Refrescar datos de plantilla antes de reintentar. |
| `VALIDACION_DINAMICA_CLAIM_REQUIRED` | La sesion no tiene informacion de base de datos. | Renovar token/sesion. |
| `VALIDACION_DINAMICA_SCRIPT_NOT_FOUND` | La configuracion de validacion no esta activa. | Refrescar plantilla; reportar configuracion. |
| `VALIDACION_DINAMICA_FIELD_NOT_ALLOWED` | El campo seleccionado no corresponde a la validacion configurada. | No aplicar valores. |
| `VALIDACION_DINAMICA_DESTINATION_NOT_FOUND` | Un campo destino no existe en la plantilla. | Reportar configuracion. |
| `VALIDACION_DINAMICA_SOURCE_DATA_NOT_FOUND` | El registro seleccionado ya no esta disponible. | Solicitar nueva seleccion. |
| `VALIDACION_DINAMICA_REPOSITORY_ERROR` | No fue posible consultar la validacion. | Permitir reintento manual. |
| `VALIDACION_DINAMICA_UNEXPECTED` | Error inesperado al asignar campos. | Mostrar requestId si esta disponible. |

## 9. Valores Que Frontend Debe Conservar

- Id de plantilla de radicacion.
- Metadata completa del campo origen con script.
- `idScriptOrigen`.
- `validacionDinamicaOrigen`.
- Id del registro seleccionado.
- Lista de campos destino marcados en `listaPlantilla`.

## 10. Valores Que Frontend No Debe Enviar

- `defaulalias`.
- SQL, nombres de tabla o columnas.
- Valores destino calculados por backend como fuente de verdad.
- Tokens en body.
- Labels visibles parseados.

## 11. Ejemplo End To End Validado

Datos reales de E2E:

| Campo | Valor |
|---|---|
| `idScript` | `799` |
| `idPlantillaRadicacion` | `67` |
| `campoRadicacion` | `CODIGOCLIENTE` |
| `idRegistroValidacion` | `172` |
| `plantillaValidacion` | `ra_con_codigo_clientes` |
| `campoFuente` | `Codigo_cliente` |
| `campoDestino` | `CODIGOCLIENTE` |

Evidencia:

```json
{
  "dynamicDestinationNames": ["CODIGOCLIENTE"],
  "asignacion": {
    "httpStatus": 200,
    "success": true,
    "cantidadCampos": 1,
    "assigned": {
      "nombreCampo": "CODIGOCLIENTE",
      "tipoCampo": "VARCHAR",
      "soloLectura": true,
      "origen": "VALIDACION_DINAMICA"
    }
  }
}
```

## 12. Helper TypeScript Sugerido

```ts
type CampoAsignadoValidacionDinamica = {
  nombreCampo: string;
  tipoCampo: string;
  valor: string;
  soloLectura: boolean;
  origen: 'VALIDACION_DINAMICA';
};

type AsignacionCamposValidacionDinamicaResponse = {
  idScript: number;
  campoRadicacion: string;
  cantidadCampos: number;
  campos: CampoAsignadoValidacionDinamica[];
};
```

## 13. Checklist De Integracion

- `listaPlantilla` se consume antes de renderizar.
- Destinos con `validacionDinamicaDestino=true` quedan no editables.
- El POST se dispara solo despues de seleccionar registro fuente.
- El request usa ids/metadata, no textos visibles.
- Los valores se aplican por `nombreCampo`.
- Si `soloLectura=true`, el campo queda bloqueado.
- `CODIGOCLIENTE` es el unico destino dinamico esperado en el escenario SCRUM-341 validado.
- Errores funcionales no borran valores ya diligenciados.
- No se loguean tokens ni valores sensibles completos en consola.
