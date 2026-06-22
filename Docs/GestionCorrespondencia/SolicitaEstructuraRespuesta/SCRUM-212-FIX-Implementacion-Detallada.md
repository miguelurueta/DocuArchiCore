# SCRUM-212 FIX - Implementacion Detallada

## 1. Problema reproducible

- API afectada:
  - `GET api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea?idTareaWf={long}`
- Sintoma:
  - Respuesta vacia (`success=true`, `message="Sin resultados"`, `data=[]`) para tareas que si tenian relacion funcional.
- Condicion de datos:
  - `ra_respuesta_radicado.RADICADO` existente.
  - `ra_respuesta_radicado.ID_TAREA_WF` en `NULL` o `0`.

## 2. Causa raiz

- El query principal filtraba solo por `ID_TAREA_WF`.
- No existia recuperacion tecnica cuando el dato estaba desalineado pero el radicado era recuperable por workflow.

## 3. Decision tecnica

- Mantener endpoint y contrato actual.
- Implementar fallback en service:
  - Resolver radicado por `idTareaWf`.
  - Sincronizar `ID_TAREA_WF` por `RADICADO`.
  - Reconsultar solo cuando el update afecte filas.

## 4. Detalle por capas

### Rutas fisicas completas (workspace local)

- API:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\Controllers\GestionCorrespondencia\GestionRespuesta\SolicitaEstructuraRespuestaIdTareaController.cs`
- Service principal:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestionCorrespondencia\GestionRespuesta\Core\ServiceSolicitaEstructuraRespuesta.cs`
- Interface service principal:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\GestionCorrespondencia\GestionRespuesta\Core\ServiceSolicitaEstructuraRespuesta.cs` (`IServiceSolicitaEstructuraRespuesta`)
- Service workflow consumido por fallback:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Workflow\RutaTrabajo\SolicitaGabineteRadicadoWorkflowService.cs`
- Interface workflow consumida:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\Service\Workflow\RutaTrabajo\SolicitaGabineteRadicadoWorkflowService.cs` (`ISolicitaGabineteRadicadoWorkflowService`)
- Repository principal:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestionCorrespondencia\GestionRespuesta\Core\SolicitaEstructuraRespuestaIdTareaRepository.cs`
- Interface repository principal:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\GestionCorrespondencia\GestionRespuesta\Core\SolicitaEstructuraRespuestaIdTareaRepository.cs` (`ISolicitaEstructuraRespuestaIdTareaRepository`)
- Repository workflow de soporte:
  - `D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Repository\Repositorio\Workflow\RutaTrabajo\SolicitaGabineteRadicadoWorkflowRepository.cs`

### Controller

- Archivo:
  - `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs`
- Sin cambios de ruta ni contrato.
- Mantiene validaciones:
  - claim `defaulalias`
  - `idTareaWf > 0`

### Service

- Archivo:
  - `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/ServiceSolicitaEstructuraRespuesta.cs`
- Dependencias nuevas en la orquestacion del FIX:
  - `ISolicitaGabineteRadicadoWorkflowService`
  - `ISolicitaEstructuraRespuestaIdTareaRepository.ActualizaIdTareaWfPorRadicadoAsync(...)`
- Orquestacion:
  1. Consulta primaria por `ID_TAREA_WF`.
  2. Si vacio, consulta workflow por tarea para resolver radicado.
  3. Si hay radicado valido, invoca sincronizacion repository.
  4. Reconsulta solo cuando `RowsAffected > 0`.
  5. Conserva semantica de vacio cuando no hay recuperacion.

### Repository

- Archivo:
  - `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/SolicitaEstructuraRespuestaIdTareaRepository.cs`
- Nuevo artefacto tecnico:
  - `UpdateIdTareaWfResult`
- Nuevo contrato tecnico:
  - `UpdateIdTareaWfResult` (`Success`, `RowsAffected`, `ErrorMessage`).
- Nuevo metodo:
  - `ActualizaIdTareaWfPorRadicadoAsync(long idTareaWf, string radicado, string defaultDbAlias)`.
- Data access:
  - `IDapperCrudEngine + QueryOptions`.

## 5. SQL del FIX

```sql
UPDATE ra_respuesta_radicado
SET ID_TAREA_WF = @idTareaWf
WHERE RADICADO = @radicado
  AND (ID_TAREA_WF IS NULL OR ID_TAREA_WF = 0);
```

## 6. Estrategia de reconsulta

1. Si update falla: no reconsulta, retorna vacio controlado.
2. Si update afecta `0` filas: no reconsulta, retorna vacio controlado.
3. Si update afecta `>0` filas: reconsulta por `ID_TAREA_WF` y retorna resultado final.

## 7. Observabilidad y logs

- Campos recomendados:
  - `idTareaWf`
  - `alias`
  - `radicado`
  - `rowsAffected`
  - `fallbackApplied`
  - `requeryExecuted`
- Severidades:
  - `Information`: inicio fallback, update aplicado, reconsulta.
  - `Warning`: sin radicado o update sin impacto.
  - `Error`: errores tecnicos en sync.

## 8. Riesgos y mitigaciones

1. Riesgo: update no idempotente sobre filas ya sincronizadas.
   - Mitigacion: filtro `ID_TAREA_WF IS NULL OR ID_TAREA_WF = 0`.
2. Riesgo: radicado no resoluble en workflow.
   - Mitigacion: conservar comportamiento vacio compatible.
3. Riesgo: ruido en logs.
   - Mitigacion: logging estructurado con campos estables.

## 9. Rollback logico

1. Deshabilitar fallback en service (retornar resultado primario).
2. Mantener endpoint y contrato sin cambios.
3. No requiere migracion inversa en tabla: el update es correccion de consistencia.
