# Exploracion - Obligatoriedad de tipologias documentales

## Objetivo y limite

Documentar las reglas legacy de obligatoriedad y su relacion con:

```http
GET /api/gestor-documental/tipologias-documentales
Authorization: Bearer <token>
```

Esta exploracion no autoriza cambios en `POST /api/gestor-documental/almacenamiento` ni en su pipeline.

## Fuentes revisadas

Backend moderno:

- `DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/`
- `MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/`
- `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/`
- `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/`
- Documentacion de `SCRUM-303`, `SCRUM-304` y `SCRUM-309`.

Legado `D:/imagenesda/DocuachiNet/DocuArchiNet/`:

- `radicador/Class_ra_dig_config_digitalizacion.vb`
- `radicador/ra_dig_tipos_docum_lista_chequeo.vb`
- `webservice/WebService_Config_Digitalizacion.asmx.vb`
- `generic_control/FileUploadHandler.js`
- `js/workflow/Webworkflow.js`
- `workflow/ClassAlmacenamiento.vb`
- `workflow/ClassWorkflowDigitalizacion.vb`
- `workflow/Webworkflow.aspx.vb`

## Estado moderno

El endpoint admite `PRODUCCION`, `RADICACION`, `WORKFLOW`, `TRD_SERIE`, `TRD_SUBSERIE` y `MIGRACION`. Usa `[Authorize]`, obtiene `defaulalias` del JWT y retorna actualmente `AppResponses<List<ResponseDropdownDto>>`.

```json
{
  "success": true,
  "message": "YES",
  "data": [{ "id": 123, "descripcion": "Documento de identidad" }],
  "meta": { "status": "success", "total": 1 },
  "errors": []
}
```

El ID publico canonico es `tipo_doc_series.Id_Tipo_Doc_Series`. `ID_TIPO_DOCUMENTAL_CHEQUEO` es interno y no debe exponerse.

## Regla 1 - Seleccion global obligatoria

Fuente de verdad:

```text
RA_DIG_CONFIG_DIGITALIZACION.OBLIGA_LISTA_CHEQUEO
```

| Valor | Regla |
|---:|---|
| `1` | Cada archivo debe tener alguna tipologia. |
| `0` | Puede cargarse sin tipologia. |

La configuracion se relaciona por `tipo_doc_entrante_id_Tipo_Doc_Entrante` o `tipo_doc_saliente_id_Tip_Doc_Saliente`.

Evidencia:

- `Class_ra_dig_config_digitalizacion.vb:113-134`: consulta y asignacion.
- `Class_ra_dig_config_digitalizacion.vb:192-226`: valor `0` si no hay configuracion.
- `WebService_Config_Digitalizacion.asmx.vb:24-55`: ASMX `ServiceSolicitaEstructuraConfiguracion`.
- `FileUploadHandler.js:417-423` y `:910-917`: validacion de cada archivo cuando tambien `CargaTipologia = 1`.
- `ClassAlmacenamiento.vb:7374`, `:7649`, `:7891`, `:8078`: repeticion de la regla en servidor.

El legado considera ausente la tipologia si el ID es `0` o `-1`; la interfaz tambien rechaza descripcion vacia.

## Regla 2 - Tipologias especificas obligatorias

Fuente de verdad:

```text
ra_dig_tipos_docum_lista_chequeo.OBLIGATORIO
```

Significa que esa tipologia concreta debe existir para completar el tramite; no equivale a exigir alguna seleccion durante una carga.

Evidencia:

- `ra_dig_tipos_docum_lista_chequeo.vb:535-576`: consulta para entrada o salida con `OBLIGATORIO=1`.
- `ra_dig_tipos_docum_lista_chequeo.vb:802-880`: listado de obligatorias por tramite entrante.

## Regla 3 - Unicidad

Fuente:

```text
ra_dig_tipos_docum_lista_chequeo.UNICO
```

Impide repeticion dentro del alcance configurado. Es una regla separada de `OBLIGATORIO`.

## Regla 4 - Completitud de Workflow

Antes de continuar una tarea, el legado obtiene las tipologias con `OBLIGATORIO=1` y verifica su existencia en el gabinete por `ENLASE`, `ID_TIPODOCUMENTO`, `ID_SERIE` e `ID_SUB_SERIE` cuando aplica.

Evidencia:

- `ClassWorkflowDigitalizacion.vb:1942-1988`: recorrido de obligatorias.
- `ClassWorkflowDigitalizacion.vb:1990-2028`: consulta del gabinete.
- `Webworkflow.aspx.vb:4963-4971`: invocacion antes de continuar.

Esta validacion pertenece a terminacion de Workflow y queda fuera del cambio inmediato del GET.

## Diferencias que deben preservarse

| Concepto | Fuente | Significado |
|---|---|---|
| Aplica TRD | Configuracion del gabinete | El gabinete maneja TRD. |
| Requiere tipologia | `OBLIGA_LISTA_CHEQUEO` | Cada archivo necesita alguna tipologia. |
| Obligatorio | Lista de chequeo | Esa tipologia debe existir en el tramite. |
| Unico | Lista de chequeo | Esa tipologia no debe repetirse. |

No se debe usar `AplicaTrd` como sustituto de `OBLIGA_LISTA_CHEQUEO`.

## Relacion con el GET moderno

Para `RADICACION` y `WORKFLOW`, la proyeccion debe poder incluir:

```sql
SELECT DISTINCT
    tds.Id_Tipo_Doc_Series AS Id,
    tds.Descripcion_Documento AS Descripcion,
    COALESCE(rdt.OBLIGATORIO, 0) AS Obligatorio,
    COALESCE(rdt.UNICO, 0) AS Unico
FROM ra_dig_tipos_docum_lista_chequeo rdt
INNER JOIN tipo_doc_series tds
    ON tds.Id_Tipo_Doc_Series = rdt.tipo_doc_series_Id_Tipo_Doc_Series
```

La politica global debe consultarse con el tipo de tramite resuelto y su direccion.

| Contexto | Politica esperada |
|---|---|
| `RADICACION` | Regla global y banderas individuales por tramite/direccion. |
| `WORKFLOW` | Resolver primero el tramite y aplicar las mismas reglas. |
| `PRODUCCION` | No inferir desde `AplicaTrd`; `false` sin tramite inequívoco. |
| `TRD_SERIE`, `TRD_SUBSERIE`, `MIGRACION` | Banderas `false` por defecto, sin reglas inventadas. |

## Contrato recomendado

Usar DTOs especificos, no `ResponseDropdownDto` ni `AppMeta` compartidos:

```csharp
public sealed class TipologiasDocumentalesResponseDto
{
    public bool RequiereTipologia { get; init; }
    public string ContextoSolicitado { get; init; } = string.Empty;
    public string ContextoResuelto { get; init; } = string.Empty;
    public string FuenteConfiguracion { get; init; } = string.Empty;
    public IReadOnlyList<TipologiaDocumentalDto> Tipologias { get; init; } = [];
}

public sealed class TipologiaDocumentalDto
{
    public long Id { get; init; }
    public string Descripcion { get; init; } = string.Empty;
    public bool Obligatorio { get; init; }
    public bool Unico { get; init; }
}
```

## Compatibilidad

El contrato actual usa `data` como arreglo. Convertirlo en objeto es incompatible. Antes de implementar se deben inventariar consumidores y adoptar migracion coordinada, versionamiento o una extension aditiva aprobada. No cambiar silenciosamente la forma de `data`.

## Fuera de alcance

- Controller, request, use case, validadores y repositories transaccionales de Almacenamiento Documental.
- Contrato de `POST /api/gestor-documental/almacenamiento`.
- Migracion de la validacion de terminacion Workflow.

Las validaciones existentes no deben eliminarse ni relajarse.

## Conclusion

El GET de tipologias es el punto correcto para exponer configuracion preventiva al frontend. Debe separar politica global, obligatoriedad individual y unicidad, preservar el ID canonico y resolver la compatibilidad antes de modificar la respuesta.
