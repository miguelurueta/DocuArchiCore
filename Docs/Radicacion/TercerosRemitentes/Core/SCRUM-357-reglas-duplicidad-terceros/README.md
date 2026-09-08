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
| Edicion parcial | Desde SCRUM-360, una regla solo debe evaluarse si cambio al menos uno de sus campos participantes detectado por backend contra base de datos. |
| NIT | `NIT_BASE_DV` compara `900.499.171-8` contra `900.499.171` por base equivalente. |
| Homonimia empresarial | Desde SCRUM-359, una regla con `tipo_regla=HOMONIMIA` o `accion=PERMITIR_CON_CONFIRMACION` no bloquea definitivamente: retorna revision con candidatos y exige confirmacion explicita. |

## Actualizacion SCRUM-359 - Homonimia Revisable

SCRUM-359 extiende esta capacidad existente de reglas configurables. No reemplaza el motor de duplicidad de SCRUM-357; agrega una semantica adicional para separar duplicidad fuerte de homonimia empresarial revisable.

Documentacion puntual del cambio: `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-359-homonimia-tercero/`.

## Actualizacion SCRUM-360 - Edicion Parcial

SCRUM-360 precisa el comportamiento de edicion: mezclar valores actuales con enviados sigue siendo necesario para reglas compuestas, pero no implica evaluar todas las reglas. Primero se calcula `camposModificados` contra base de datos y solo se evalúan reglas con interseccion entre sus campos participantes y los campos modificados.

Documentacion puntual del cambio: `Docs/Radicacion/TercerosRemitentes/Core/SCRUM-360-edicion-parcial-validacion-reglas-tercero/`.

### Cambios En La Capacidad Base

| Pieza | Antes SCRUM-357 | Despues SCRUM-359 |
|---|---|---|
| Regla configurada | La decision principal dependia de `accion`, especialmente `BLOQUEAR`. | Se lee tambien `tipo_regla` para identificar `HOMONIMIA`. |
| Nombre empresarial equivalente | Podia comportarse como duplicidad bloqueante o pasar si el normalizador no removia sufijos tokenizados. | Puede configurarse como revision obligatoria con `PERMITIR_CON_CONFIRMACION`. |
| Normalizador `NOMBRE_SIN_SUFIJO_JURIDICO` | Removia sufijos simples como `SA`, `SAS`, `LTDA`. | Remueve tambien secuencias generadas por puntuacion: `S A`, `S A S`, `E S P`. |
| Respuesta API | `data.Duplicidad` representaba el detalle del conflicto. | Se conserva `data.Duplicidad` y se agrega `data.Homonimia` como alias semantico cuando aplica revision. |
| Persistencia | Se bloqueaba antes de insertar/actualizar cuando la regla era fuerte. | Se bloquea si falta revision; se permite persistir solo si la confirmacion coincide con la regla detectada. |
| E2E | Validaba reglas bloqueantes y normalizadores. | Se agrega E2E live con candidatos reales que ya tienen `S.A.`, `SAS`, `S.A.S.`, `LTDA`, `CIA` o equivalentes. |

### Regla Generica De Homonimia

La regla no contiene nombres empresariales concretos. La configuracion esperada es:

| Campo | Valor |
|---|---|
| `codigo_regla` | `HOMONIMIA_NOMBRE_EMPRESARIAL` |
| `tipo_regla` | `HOMONIMIA` |
| `accion` | `PERMITIR_CON_CONFIRMACION` |
| `codigo_normalizador` | `NOMBRE_SIN_SUFIJO_JURIDICO` |
| `codigo_comparador` | `EXACTO_NORMALIZADO` |
| Campo objetivo | Campo de metadata marcado como nombre de tercero/remitente |
| Creacion | `evaluar_creacion=1` |
| Edicion | `evaluar_edicion=1` |

### Politica Actualizada

| Caso | Resultado |
|---|---|
| Identificacion/NIT equivalente | Bloquear siempre como duplicidad fuerte. |
| Nombre empresarial equivalente + identificacion equivalente | Bloquear siempre si coincide una regla fuerte. |
| Nombre empresarial equivalente + identificacion distinta | Retornar `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION`. |
| Nombre empresarial equivalente + identificacion ausente | Retornar `409 TERCEROS_HOMONIMIA_REQUIERE_REVISION` si la regla esta activa. |
| Confirmacion valida de homonimia | Permitir persistencia y retornar `TERCEROS_HOMONIMIA_CONFIRMADA`. |
| Confirmacion de homonimia contra duplicidad fuerte | No permite persistir; prevalece `TERCEROS_DUPLICIDAD_DETECTADA`. |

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
| Duracion | 522.7s |
| IdScript | 794 |
| IdPlantillaValidacion | 1 |
| Tabla dinamica | `destinatario_externo` |
| Campo identificacion unico | `IDENTIFICACION` |
| Campo nombre unico | `Nombre_Remitente` |
| Campo no unico validado | `Direccion_Dest` |
| Casos reales | 9 |
| Evidencia | `Tools/e2e-agent/reports/scrum-357-terceros-duplicidad-reglas-live/summary.json` |

Casos E2E reales ejecutados:

| Caso | Campo real | Normalizador | Comparador | Resultado |
|---|---|---|---|---|
| `TEXTO_BASICO_EXACTO_NORMALIZADO` | `Nombre_Remitente` | `TEXTO_BASICO` | `EXACTO_NORMALIZADO` | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `DOCUMENTO_COLOMBIA_EXACTO_NORMALIZADO` | `IDENTIFICACION` | `DOCUMENTO_COLOMBIA` | `EXACTO_NORMALIZADO` | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `NIT_BASE_DV_BASE_IGUAL` | `IDENTIFICACION` | `NIT_BASE_DV` | `BASE_IGUAL` | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `NOMBRE_TERCERO_EXACTO_NORMALIZADO` | `Nombre_Remitente` | `NOMBRE_TERCERO` | `EXACTO_NORMALIZADO` | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `NOMBRE_SIN_SUFIJO_JURIDICO_EXACTO_NORMALIZADO` | `Nombre_Remitente` | `NOMBRE_SIN_SUFIJO_JURIDICO` | `EXACTO_NORMALIZADO` | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `EMAIL_EXACTO_NORMALIZADO` | `Nombre_Remitente` | `EMAIL` | `EXACTO_NORMALIZADO` | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `TOKENS_COMPARADOR` | `Nombre_Remitente` | `TEXTO_BASICO` | `TOKENS` | `409 TERCEROS_DUPLICIDAD_DETECTADA` |
| `REQUIERE_UNICO_CAMPO_IGNORA_CAMPO_NO_UNICO` | `Direccion_Dest` | `TEXTO_BASICO` | `EXACTO_NORMALIZADO` | `200 OK`, no bloquea por `Unico_campo=0` |
| `EDITAR_EXCLUYE_MISMO_REGISTRO_Y_BLOQUEA_OTRO` | `IDENTIFICACION` | `NIT_BASE_DV` | `BASE_IGUAL` | `200 OK` mismo registro, `409` al duplicar otro |

## Validaciones de Compilacion

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: 0 errores. Advertencias preexistentes de nulabilidad y vulnerabilidad `Microsoft.OpenApi`.
