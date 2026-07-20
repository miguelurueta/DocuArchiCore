# Cambios Tecnicos

| Repo | Ubicacion | Pieza | Funcion/Responsabilidad | Entradas Principales | Salida | Alcance |
|---|---|---|---|---|---|---|
| DocuArchiCore | `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js` | E2E live | Valida contrato real de validacion dinamica de radicacion contra API, JWT y DB. | `E2E_USER`, `E2E_PASSWORD`, `E2E_BASE_URL`, connection string MySQL | Resultado node:test y `summary.json` | Pruebas |
| DocuArchiCore | `Docs/Radicacion/Validacion/Core/SCRUM-342-pruebas-e2e-validacion-campos-radicacion/` | Documentacion | Registra alcance, contratos, pruebas, observabilidad y riesgos. | Evidencia E2E y revision de codigo | Documentacion enterprise | Documentacion |
| DocuArchiCore | `openspec/changes/scrum-342-pruebas-e2e-validacion-campos-radicacion/` | OpenSpec | Formaliza requisitos y tareas del cambio. | Jira SCRUM-342, reglas backend | Artefactos validables | Gobernanza |
| DocuArchi.Api | `Controllers/Radicacion/PlantillaRadicado/PlantillaRadicacionController.cs` | Sistema bajo prueba | Expone `listaPlantilla` y `validacion-dinamica/asignar-campos`. | JWT, claim `defaulalias`, request JSON | `AppResponses<T>` | Sin cambio productivo |
| MiApp.Services | `Service/Radicacion/PlantillaValidacion/AsignacionCamposValidacionDinamicaService.cs` | Sistema bajo prueba | Orquesta validacion, relacion fuente/destino y normalizacion. | Request, alias, requestId | Campos destino asignados | Sin cambio productivo |
| MiApp.Repository | `Repositorio/Radicador/PlantillaValidacion/` | Sistema bajo prueba | Resuelve script, plantilla, relaciones y datos fuente. | IdScript, tabla validacion, primary key | Datos fuente/destino | Sin cambio productivo |

## Test E2E

Nombre: `SCRUM-342 E2E live valida contrato real de asignacion dinamica radicacion`

Ruta: `Tools/e2e-agent/test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js`

Responsabilidad:

- Cargar configuracion real del e2e-agent.
- Resolver connection string sin imprimir secretos.
- Descubrir escenario activo desde MySQL.
- Autenticar contra API real.
- Consultar `listaPlantilla`.
- Validar metadata de destino dinamico.
- Ejecutar asignacion dinamica.
- Validar negativos.
- Escribir evidencia JSON sanitizada.

Parametros relevantes:

- `RUN_SCRUM342_LIVE_E2E=1`: habilita la prueba live.
- `SCRUM342_E2E_ID_SCRIPT`: permite fijar un script especifico; por defecto usa `799`.
- `E2E_BASE_URL`: sobrescribe URL base.
- `SCRUM342_MYSQL_CONNECTION_STRING`: sobrescribe conexion DB.

Retorno:

- PASS/FAIL por `node:test`.
- Evidencia en `Tools/e2e-agent/reports/scrum-342-validacion-dinamica-contract-live/summary.json`.

Errores:

- Falla si falta usuario/password.
- Falla si no hay DB configurada.
- Falla si no existe script activo con relacion fuente/destino.
- Falla si la API no retorna el contrato esperado.

## Sistema Bajo Prueba

Endpoint:

```http
POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos
```

Request:

```json
{
  "IdScript": 799,
  "IdPlantillaRadicacion": 67,
  "CampoRadicacion": "CODIGOCLIENTE",
  "IdRegistroValidacion": "172"
}
```

Response esperado:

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
  }
}
```

## Alcance

Este SCRUM no modifica controladores, servicios, DTOs, modelos ni repositorios productivos. La responsabilidad es validar de forma real el comportamiento ya implementado y dejar evidencia enterprise.
