# Documento Tecnico Frontend

## 1. Objetivo Frontend

Consumir metadata de plantilla y endpoint de asignacion dinamica para que los campos destino configurados no sean editables manualmente y se llenen desde el registro seleccionado.

## 2. Alcance Funcional Para UI

- Cargar plantilla de radicacion.
- Detectar campos con `validacionDinamicaDestino=true`.
- Inactivar visualmente esos campos.
- Enviar seleccion del campo origen al endpoint de asignacion.
- Aplicar valores retornados.
- Mantener `soloLectura=true` para campos asignados.

## 3. Seguridad Y Permisos

Todas las llamadas requieren token Bearer valido. El backend resuelve `defaulalias` desde claims; frontend no debe enviar ese alias en el body.

## 4. Tabla De Flujo Frontend

| Paso | Accion UI | Endpoint | Dato Conservado | Resultado |
|---|---|---|---|---|
| 1 | Montar formulario | `GET /api/PlantillaRadicado/listaPlantilla` | `idScriptOrigen`, nombre campo destino | Campos destino disabled/readOnly |
| 2 | Seleccionar origen/autocomplete | Flujo autocomplete existente | `IdRegistroValidacion` | Registro fuente seleccionado |
| 3 | Asignar destinos | `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos` | `campos[]` | Valores aplicados |
| 4 | Registrar radicacion | Endpoint de registro existente | Valores destino | Request final con valores asignados |

## 5. Contratos Por Endpoint

Ver `05-Contratos-Api.md`.

Response relevante para UI:

```json
{
  "success": true,
  "message": "OK",
  "data": {
    "idScript": 799,
    "campoRadicacion": "CODIGOCLIENTE",
    "campos": [
      {
        "nombreCampo": "CODIGOCLIENTE",
        "tipoCampo": "VARCHAR",
        "valor": "...",
        "soloLectura": true,
        "origen": "VALIDACION_DINAMICA"
      }
    ]
  },
  "meta": {
    "status": "OK",
    "requestId": "..."
  }
}
```

## 6. Tabla General De Campos

| Campo | Fuente | Uso UI | Regla |
|---|---|---|---|
| `IdScript` | Metadata `idScriptOrigen` | Body asignacion | Obligatorio |
| `CampoRadicacion` | Campo origen | Body asignacion | Debe corresponder al script |
| `IdPlantillaRadicacion` | Plantilla cargada | Body asignacion | Obligatorio |
| `IdRegistroValidacion` | Autocomplete | Body asignacion | Numerico como string |
| `data.campos[].nombreCampo` | Backend | Nombre destino | Aplicar al control correspondiente |
| `data.campos[].valor` | Backend | Valor destino | Reemplaza valor previo |
| `data.campos[].soloLectura` | Backend | Estado UI | Debe mantener no editable |

## 7. Relacion Entre Pasos

El frontend no debe inferir el valor destino. Solo debe aplicar lo que retorna `data.campos`.

## 8. Valores Que Frontend Debe Conservar

- `IdScript`.
- `CampoRadicacion`.
- `IdPlantillaRadicacion`.
- `IdRegistroValidacion`.
- Valores destino retornados por backend.

## 9. Reglas De Validacion Y Negocio

- Si falla la asignacion, no exponer stack trace.
- Si cambia la seleccion del origen, reemplazar valores destino con la nueva respuesta.
- No permitir edicion manual de campos destino dinamicos.

## 10. Estados UI Recomendados

- Loading durante asignacion.
- Success silencioso al aplicar campos.
- Error funcional visible si `success=false`.
- Disabled/readOnly persistente para destinos dinamicos.

Estados UI obligatorios:

| Estado UI | Condicion | Comportamiento |
|---|---|---|
| `loading` | Llamada de asignacion en curso | Bloquear seleccion repetida del origen |
| `ready` | Plantilla cargada | Destinos dinamicos disabled/readOnly |
| `assigned` | `success=true` | Aplicar valores y mantener solo lectura |
| `functional-error` | `success=false` o HTTP 400 | Mostrar mensaje funcional |
| `unauthorized` | HTTP 401 | Redirigir o pedir autenticacion segun flujo global |

## 11. Manejo De Errores

Mostrar `UserMessage` o mensaje funcional del backend. No mostrar `message` tecnico si contiene detalle interno.

## 12. Ejemplo End To End

Con script `799`, el destino esperado descubierto por la prueba viva es `CODIGOCLIENTE`. El valor se obtiene de la tabla de validacion real y se aplica al campo destino del formulario.

## 13. Tipos/Helpers Frontend

```ts
type CampoAsignadoValidacionDinamica = {
  nombreCampo: string;
  tipoCampo: string;
  valor: string;
  soloLectura: boolean;
  origen: 'VALIDACION_DINAMICA';
};
```

## 14. Checklist De Integracion Y Debug

- Confirmar token valido.
- Confirmar metadata `validacionDinamicaDestino`.
- Confirmar `IdRegistroValidacion` real.
- Revisar `meta.requestId` en errores.
- Comparar destino UI con `data.campos[].nombreCampo`.

## 15. Compatibilidad Y Restricciones

Este SCRUM no cambia contrato frontend. Solo valida que el contrato actual sea consumible y que el backend mantenga la forma esperada.
