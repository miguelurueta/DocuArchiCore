# PROMPT-02-FE-APLICAR-VALIDACION-DINAMICA-CAMPOS-DESTINO

## Objetivo

Implementar en React la aplicacion de campos relacionados por validacion dinamica de radicacion.

Cuando el usuario seleccione un registro en un campo con `idScript` activo, el frontend debe llamar la API backend de asignacion dinamica, recibir campos destino con valores, asignarlos al formulario y mantenerlos inactivos para evitar digitacion manual.

## Rol Esperado

Actua como arquitecto frontend senior React/TypeScript del modulo Radicacion, especialista en:

- React con Ant Design.
- React Query.
- Formularios dinamicos.
- Contratos API `AppResponses<T>`.
- Integracion con backend DocuArchiCore.
- Pruebas unitarias/focales con Vitest y Testing Library.
- Pruebas E2E reales cuando aplique.

## Contexto Tecnico Actual

Ruta raiz del repo legacy viejo que explica el comportamiento a replicar desde UI:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Archivos legacy de referencia para el flujo UI:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_detalle_plantilla_radicado.vb
```

Funciones legacy de UI/asignacion a comparar:

```text
ClassRadicador.Asigna_datos_validacion_interface_radicacion
Class_plantilla_validacion.Asigna_datos_validacion_campos_radicacion
Class_ra_detalle_plantilla_radicado.Retorna_Tipo_Campo_Plantilla_Radicacion
```

Rutas frontend:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\components\RadicacionForm.tsx
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\components\CamposPlantillaAutoCompleteRenderer.tsx
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\hooks\useAutocompleteCamposPlantilla.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\models\CampoPlantillaDTO.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\utils\radicacionOptionMappers.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\adapters\radicacionRegistroRequest.mapper.ts
```

Estado actual:

- `SelectDestinatarioToken` usa `Destinatario_Cor`.
- `useAutocompleteCamposPlantilla` enruta `Destinatario_Cor` a `/api/PlantillaRadicado/solicitaAutoCompleteDestinatarioRestriccion`.
- El autocomplete conserva `idValue`, `texValue` y `relacionWorkflow`.
- `handleChange` de `SelectDestinatarioToken` solo asigna `destinatario`.
- Todavia no se llama API de asignacion dinamica.
- Todavia no hay bloqueo generico de campos destino por validacion.

## Dependencia Backend

Depende de:

```text
PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA.md
```

Ruta absoluta del prompt backend de referencia:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\Validacion\PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA.md
```

Endpoint esperado:

```http
POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos
```

Request:

```ts
type AsignacionCamposValidacionDinamicaRequest = {
  idScript: number;
  campoRadicacion: string;
  idPlantillaRadicacion: number;
  idRegistroValidacion: string;
};
```

Response:

```ts
type AsignacionCamposValidacionDinamicaResponse = {
  idScript: number;
  campoRadicacion: string;
  campos: Array<{
    nombreCampo: string;
    tipoCampo: string;
    valor: string;
    soloLectura: boolean;
    origen: "VALIDACION_DINAMICA" | string;
  }>;
};
```

## Cambio Requerido

### Hook API

Crear hook de mutacion:

```text
src/modules/radicacion/hooks/useAsignacionCamposValidacionDinamica.ts
```

Responsabilidades:

- llamar `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`;
- usar `clienteApi`;
- retornar `AppResponses<AsignacionCamposValidacionDinamicaResponse>`;
- no dispararse automaticamente;
- exponer `mutateAsync`, `isPending`, `error`.

### Tipos

Crear o extender tipos:

```text
src/modules/radicacion/models/ValidacionDinamicaRadicacion.ts
```

Tipos minimos:

```ts
export type CampoAsignadoValidacionDinamica = {
  nombreCampo: string;
  tipoCampo: string;
  valor: string;
  soloLectura: boolean;
  origen: string;
};

export type AsignacionCamposValidacionDinamicaResponse = {
  idScript: number;
  campoRadicacion: string;
  campos: CampoAsignadoValidacionDinamica[];
};
```

### Aplicacion De Valores

Crear helper puro:

```text
src/modules/radicacion/utils/applyValidacionDinamicaCampos.ts
```

Responsabilidades:

- recibir `form`, `camposPlantilla`, `camposAsignados`;
- mapear por nombre canonico de campo;
- aplicar valores con `form.setFieldValue`;
- soportar campos fijos como `remitente`, `destinatario` solo si hay equivalencia canonica existente;
- no parsear labels visibles;
- no depender de textos como `"NOMBRE ((CARGO))"`;
- no sobrescribir el campo origen seleccionado salvo que backend lo retorne explicitamente como destino.

### SelectDestinatarioToken

En `RadicacionForm.tsx`, dentro de `SelectDestinatarioToken.handleChange`:

1. conservar el comportamiento actual de asignar `destinatario`;
2. si `campoIdScript` existe y el item seleccionado tiene `idValue`, llamar la mutacion;
3. enviar:

```ts
{
  idScript: campoIdScript,
  campoRadicacion: "Destinatario_Cor",
  idPlantillaRadicacion: plantilla.idPlantilla,
  idRegistroValidacion: selectedOption.value
}
```

4. aplicar `response.data.campos` al formulario;
5. manejar error con mensaje controlado, sin limpiar la seleccion del destinatario;
6. mantener `relacionWorkflow`.

Si `idPlantillaRadicacion` no esta disponible en el componente, subirlo por props desde `FormRadicacion`.

### Campos Destino Inactivos

Cuando se monte la plantilla de radicacion, los campos destino de validacion deben quedar inactivos.

Regla:

```text
Campo destino de validacion dinamica => disabled/readOnly en UI
```

Fuente de verdad:

- preferida: metadata backend por campo (`validacionDinamicaDestino`, `soloLectura`, `idScriptOrigen`);
- alternativa: endpoint de metadata de campos destino;
- prohibido: lista hardcodeada en React.

Implementacion sugerida:

1. Normalizar metadata de cada `CampoPlantillaDTO`.
2. Crear helper:

```ts
isCampoDestinoValidacionDinamica(campo: CampoPlantillaDTO): boolean
```

3. En renderizadores dinamicos y campos especiales, calcular disabled asi:

```ts
const disabledByValidacion = isCampoDestinoValidacionDinamica(campo);
const disabled = campo.disable_campo === 1 || disabledByValidacion;
```

4. Para campos destino, mostrar valor asignado pero impedir edicion.
5. No bloquear el campo origen (`Destinatario_Cor`) por tener `idScript`.

## Reglas Funcionales

- El autocomplete sigue siendo responsable solo de seleccionar el registro.
- La API de asignacion dinamica es responsable de traer campos relacionados.
- Los campos destino se aplican por nombre canonico.
- Si backend retorna un campo que no existe en la plantilla, se ignora y se registra `console.warn` solo en development.
- Si backend retorna valor vacio, se aplica valor vacio solo si el campo viene en la respuesta.
- Si la API falla, no se borra la seleccion del usuario.
- Si el usuario cambia de destinatario, se reemplazan los campos destino con la nueva respuesta.
- Si el usuario limpia destinatario, limpiar campos destino asociados a ese `idScript` si existe metadata para identificarlos.
- No se debe modificar el mapper de registro salvo que falte enviar valores dinamicos ya presentes en `Form`.

## Observabilidad Frontend

Logs permitidos solo en development:

```text
[Radicacion][ValidacionDinamica][request]
[Radicacion][ValidacionDinamica][response]
[Radicacion][ValidacionDinamica][apply]
```

No loguear documentos, tokens ni datos sensibles completos.

## Pruebas Obligatorias

Actualizar o crear pruebas:

```text
src/modules/radicacion/hooks/useAsignacionCamposValidacionDinamica.spec.test.ts
src/modules/radicacion/utils/applyValidacionDinamicaCampos.spec.test.ts
src/modules/radicacion/components/RadicacionForm.spec.test.tsx
src/modules/radicacion/components/CamposPlantillaAutoCompleteRenderer.spec.test.tsx
```

Casos minimos:

1. `SelectDestinatarioToken` conserva seleccion actual.
2. Si el campo tiene `idScript`, llama API de asignacion al seleccionar.
3. Si el campo no tiene `idScript`, no llama API.
4. Aplica campos destino por nombre canonico.
5. No parsea label visible.
6. Conserva `relacionWorkflow`.
7. Error de API no limpia destinatario.
8. Campo destino llega disabled al montar plantilla.
9. Campo origen con `idScript` no queda disabled por ser origen.
10. Cambio de destinatario reemplaza valores destino.
11. Limpieza de destinatario limpia valores destino si hay metadata de asociacion.
12. Mapper de registro conserva valores asignados.

Comando sugerido:

```powershell
npm.cmd test -- src/modules/radicacion/hooks/useAsignacionCamposValidacionDinamica.spec.test.ts src/modules/radicacion/utils/applyValidacionDinamicaCampos.spec.test.ts src/modules/radicacion/components/RadicacionForm.spec.test.tsx src/modules/radicacion/components/CamposPlantillaAutoCompleteRenderer.spec.test.tsx
```

## Documentacion Tecnica

Crear documentacion tecnica frontend en:

```text
Docs/Radicacion/Validacion/Core/Aplicar-Validacion-Dinamica-Frontend/
```

Archivos obligatorios:

```text
01-Resumen.md
02-Cambios-Tecnicos.md
03-Funciones.md
04-Reglas-UI.md
05-Contratos-Api.md
05-Pruebas.md
06-Documento-Tecnico-Backend.md
Diagramas/01-Casos-De-Uso.md
Diagramas/02-Secuencia.md
Diagramas/03-Estados.md
Diagramas/04-Clases.md
```

## Criterios De Aceptacion

- Al seleccionar destinatario, se llama la API de asignacion dinamica si existe `idScript`.
- Los campos destino retornados por backend se aplican al formulario.
- Los campos destino se muestran inactivos desde el montaje de plantilla.
- No se hardcodean campos destino en React.
- No se rompe el autocomplete actual de destinatario.
- No se rompe el autocomplete de remitente.
- No se pierde `relacionWorkflow`.
- Los valores asignados quedan incluidos en el request final de radicacion.
- Pruebas focales pasan.

## No Hacer

- No meter reglas de relacion fuente/destino en React.
- No parsear labels visibles.
- No hardcodear `IDENTIFICACION_REMITENTE` ni otros campos destino.
- No calcular validaciones de backend en frontend.
- No bloquear todos los campos con `idScript`; solo campos destino.
- No limpiar seleccion del usuario ante error de asignacion.
- No romper contratos existentes de `useAutocompleteCamposPlantilla`.
