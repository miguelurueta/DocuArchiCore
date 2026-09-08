# Guia tecnica de implementacion - Validacion dinamica Radicacion

## Proposito

Esta guia ordena los prompts para implementar la validacion dinamica de campos de radicacion con paridad legacy.

El objetivo es recuperar el comportamiento historico donde un campo de la plantilla trae una senal de validacion (`ID_SCRIPT`, `TIPO_SCRIPT`, `ESTADO_ESCRIPT`) y, al seleccionar un registro relacionado, backend trae valores fuente y los asigna a campos destino de la plantilla de radicacion.

## Contexto funcional

En el legacy viejo, al cargar los campos de radicacion se consultaba `ra_script_actividades` y se marcaban los campos que tenian validacion activa.

Luego, cuando el usuario seleccionaba un registro de validacion, backend resolvia:

```text
idScript
campoRadicacion
idPlantillaRadicacion
idRegistroValidacion
```

Con esos datos consultaba la relacion fuente/destino y asignaba valores a campos relacionados.

## Evidencia legacy

Ruta raiz obligatoria del repo legacy viejo a migrar:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\
```

Rutas legacy validadas y de lectura obligatoria:

```text
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_script_actividades.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_ra_detalle_plantilla_radicado.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\Class_plantilla_validacion.vb
D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\radicador\ClassRadicador.vb
```

Funciones legacy relevantes:

```text
Class_ra_script_actividades.lista_campos_Validacion_plantilla
Class_ra_detalle_plantilla_radicado.Retorna_Tipo_Campo_Plantilla_Radicacion
Class_plantilla_validacion.Asigna_datos_validacion_campos_radicacion
Class_plantilla_validacion.Lista_Campos_fuente_destino_validacion_dinamica_externa
Class_plantilla_validacion.Asigna_Datos_Fuente_Destino_Plantilla_Validacion
ClassRadicador.Asigna_datos_validacion_interface_radicacion
```

## Contexto moderno existente

Backend ya tiene piezas migradas:

```text
MiApp.Repository/Repositorio/Radicador/PlantillaRadicado/RaScriptActividadesR.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/CamposPlantillaValidacionR.cs
MiApp.Repository/Repositorio/Radicador/PlantillaValidacion/IPlantillaValidacionR.cs
MiApp.Services/Service/Radicacion/PlantillaRadicado/PlantillaRadicacionL.cs
MiApp.Services/Service/Radicacion/PlantillaValidacion/PlantillaValidacionL.cs
MiApp.DTOs/DTOs/Radicacion/PlantillaValidacion/PlantillaValidacionDtos.cs
DocuArchi.Api/Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs
```

Frontend ya tiene el punto de integracion:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\components\RadicacionForm.tsx
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\hooks\useAutocompleteCamposPlantilla.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\models\CampoPlantillaDTO.ts
D:\imagenesda\GestorDocumental\DocuArchiCore.react\src\modules\radicacion\utils\radicacionOptionMappers.ts
```

## Brecha identificada

El backend moderno ya puede cargar la senal de validacion y parte de la metadata, pero falta cerrar el equivalente REST de:

```text
Asigna_datos_validacion_campos_radicacion
Asigna_datos_validacion_interface_radicacion
```

El frontend ya selecciona `Destinatario_Cor` con autocomplete restringido, pero hoy solo asigna el campo `destinatario`. Falta llamar la API de asignacion y aplicar los campos destino en el formulario.

## Orden recomendado

Ruta absoluta del prompt backend de referencia:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Docs\Architecture\Radicacion\Validacion\PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA.md
```

| Orden | Prompt | Tipo | Objetivo | Depende de | Desbloquea |
|---:|---|---|---|---|---|
| 1 | `PROMPT-01-BE-ASIGNACION-CAMPOS-VALIDACION-DINAMICA.md` | Backend | Crear servicio/API que recibe registro seleccionado y retorna campos destino con valores. | Repositorios modernos de PlantillaValidacion | Frontend puede aplicar asignacion |
| 2 | `PROMPT-02-FE-APLICAR-VALIDACION-DINAMICA-CAMPOS-DESTINO.md` | Frontend | Detectar campo con `idScript`, llamar API, aplicar valores y deshabilitar campos destino. | BE-01 | Flujo UI con paridad legacy |
| 3 | `PROMPT-03-E2E-VALIDACION-DINAMICA-RADICACION.md` | E2E | Probar flujo real de seleccion y asignacion contra backend y frontend ejecutables. | BE-01 implementado y frontend React disponible en su repo | Evidencia funcional completa |
| 4 | `PROMPT-04-BE-FINALIZAR-PLANTILLA-DEFAULT-PARA-VALIDACION-DINAMICA.md` | Backend | Exponer `GET /api/PlantillaRadicado/plantilla-default` para entregar al frontend la plantilla default activa. | Service/DTO/repository de SCRUM-345 ya creados | Frontend puede resolver plantilla default sin depender del menu |

## Bloqueo conocido para frontend

El frontend espera consumir:

```http
GET /api/PlantillaRadicado/plantilla-default
```

Si el endpoint `plantilla-default` no esta expuesto en `PlantillaRadicacionController`, ejecutar primero:

```text
PROMPT-04-BE-FINALIZAR-PLANTILLA-DEFAULT-PARA-VALIDACION-DINAMICA.md
```

## Regla principal

Implementar un prompt por vez.

No mezclar backend y frontend en el mismo PR salvo que el ticket lo exija explicitamente. Si se mezclan, documentar el riesgo y ejecutar pruebas de ambos repos.

## Regla critica de UI

Si un campo es destino de una validacion dinamica, el frontend debe inactivarlo al montar la plantilla para evitar digitacion manual inconsistente.

La inactivacion debe depender de metadata de relacion fuente/destino entregada por backend o de una API de metadata. No se debe hardcodear una lista fija de campos destino en React.

## Resultado esperado

Al terminar la secuencia:

- el campo con validacion activa conserva metadata `idScript`;
- backend resuelve relaciones fuente/destino;
- backend retorna campos destino con valores normalizados;
- React aplica valores al formulario por nombre de campo;
- React inactiva campos destino de validacion desde el montaje de plantilla;
- el usuario no puede sobrescribir manualmente campos calculados por validacion;
- el registro final envia los valores asignados en el request de radicacion;
- no se rompe el autocomplete existente de remitente ni destinatario.
