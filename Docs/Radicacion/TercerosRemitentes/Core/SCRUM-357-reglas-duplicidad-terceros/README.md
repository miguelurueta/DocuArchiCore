# SCRUM-357 - Reglas configurables de duplicidad de terceros

## Objetivo

Implementar validacion de duplicidad configurable antes de crear o actualizar terceros/remitentes dinamicos en:

- `POST /api/PlantillaRadicado/terceros`
- `PUT /api/PlantillaRadicado/terceros/{idRegistro}`

La validacion se basa en metadata real de `campos_plantilla_validacion` y reglas almacenadas en tablas `ra_tercero_*`. No se hardcodea `plantilla_validacion_id_plantilla_validacion`, `Nombre_Remitente`, `IDENTIFICACION` ni nombres fisicos productivos.

## Alcance Tecnico

| Capa | Cambio |
|---|---|
| API | Registro DI de repositorio y servicio de duplicidad. El controller no contiene logica de negocio. |
| DTOs | `TerceroOperacionResponseDto` agrega `Duplicidad` para detalle de conflicto. |
| Models | Modelos internos `TerceroReglaDuplicidad`, `TerceroReglaDuplicidadCampo`, `TerceroDuplicidadCandidateRow`. |
| Repository | `ITercerosDuplicidadReglasRepository` lee reglas configuradas y candidatos de tabla dinamica validando identificadores. |
| Services | `ITercerosDuplicidadValidacionService` normaliza, compara y decide bloqueo antes de insertar/actualizar. |
| DB | SQL base en `Docs/Architecture/Radicacion/TercerosRemitentes/Sql/001-ra-terceros-reglas-duplicidad-mysql51.sql`. |
| E2E | `Tools/e2e-agent/test/scrum357TercerosDuplicidadReglas.live.e2e.test.js`. |

## Reglas Funcionales

| Regla | Comportamiento |
|---|---|
| Campo unico | Una regla con `requiere_unico_campo=1` solo aplica si el campo de metadata tiene `Unico_campo=1`. |
| Regla no unica | Si existe una regla heredada sobre campo no unico, se ignora para no bloquear el formulario dinamico. |
| Campo dinamico | Tabla y columnas salen de `plantilla_validacion.Nombre_Plantilla` y `campos_plantilla_validacion.Nombre_Campo`. |
| Creacion | Evalua duplicidad despues de validar campos y antes de `CrearRegistroAsync`. |
| Edicion | Mezcla valores actuales + valores enviados para evaluar reglas compuestas aunque el usuario cambie un solo campo. |
| NIT | `NIT_BASE_DV` compara `900.499.171-8` contra `900.499.171` por base equivalente. |

## Contrato de Error 409

Cuando se detecta duplicidad bloqueante:

```json
{
  "success": false,
  "message": "... code=TERCEROS_DUPLICIDAD_DETECTADA ...",
  "data": {
    "idScript": 794,
    "idRegistro": 0,
    "duplicidad": {
      "codigoRegla": "SCRUM357_E2E_...",
      "nombreRegla": "SCRUM357 E2E regla temporal",
      "accion": "BLOQUEAR",
      "comparador": "BASE_IGUAL",
      "campos": [
        {
          "nombreCampo": "IDENTIFICACION",
          "normalizador": "NIT_BASE_DV",
          "valorNormalizado": "900128116",
          "requiereUnicoCampo": true
        }
      ],
      "candidatos": [
        {
          "idRegistro": 275,
          "texto": "900128116-8",
          "valores": {
            "IDENTIFICACION": "900128116-8"
          }
        }
      ]
    }
  },
  "meta": {
    "status": "TERCEROS_DUPLICIDAD_DETECTADA"
  },
  "errors": []
}
```

## Resultado E2E Real

Ejecucion:

```powershell
$env:RUN_SCRUM357_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum357TercerosDuplicidadReglas.live.e2e.test.js
```

Resultado:

| Campo | Valor |
|---|---|
| Estado | Passed |
| Duracion | 77.6s |
| IdScript | 794 |
| IdPlantillaValidacion | 1 |
| Tabla dinamica | `destinatario_externo` |
| Campo unico real | `IDENTIFICACION` |
| Normalizador | `NIT_BASE_DV` |
| Comparador | `BASE_IGUAL` |
| Registro creado | `275` |
| Primer valor | `900128116-8` |
| Valor duplicado probado | `900128116` |
| Respuesta duplicado | `409` |
| Meta status | `TERCEROS_DUPLICIDAD_DETECTADA` |
| Evidencia | `Tools/e2e-agent/reports/scrum-357-terceros-duplicidad-reglas-live/summary.json` |

## Validaciones de Compilacion

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: 0 errores. Advertencias preexistentes de nulabilidad y vulnerabilidad `Microsoft.OpenApi`.
