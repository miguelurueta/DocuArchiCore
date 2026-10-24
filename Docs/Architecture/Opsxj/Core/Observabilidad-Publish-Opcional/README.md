# Observabilidad opcional de publish

Implementación local del cambio [opsxj-observabilidad-publish-opcional](../../../../../openspec/changes/opsxj-observabilidad-publish-opcional/proposal.md), 2026-10-24. SCRUM Jira pendiente de asignación; carpeta propia por change, sin reabrir SCRUM-416. No modifica APIs ni contratos de producto.

Ahora la medición se activa desde el comando:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive -MeasurePublish
```

Se aplica también al snapshot de consulta:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:orchestrate:publish -- SCRUM-XXX -NonInteractive -Resume -MeasurePublish -Output json
```

Y a la operación AutoMerge cuando ya esté autorizada, conservando sus gates y opciones existentes. `-Resume -AutoMerge` continúa rechazado; el flag de medición no autoriza merges ni cambios de visibilidad.

Sin `-MeasurePublish` se ejecuta el cuerpo anterior, sin cargar el helper ni crear capturas. Con la opción, se generan `report.json` y `report.md` en:

```text
.tmp/opsxj-publish-measurements/<ISSUE>/<UTC-GUID>/
```

En salida de texto se imprime la ruta relativa. En `-Output json` no se añade texto del observador al success stream; los mensajes nativos existentes se conservan. Se puede localizar el reporte recorriendo la carpeta del issue. No hay puntero latest compartido ni sobrescritura de sesiones anteriores.

| Documento | Contenido |
|---|---|
| [Contrato y funciones](01-Contrato-Y-Funciones.md) | Datos, seguridad, diagnóstico y puntos de captura |
| [Pruebas](02-Pruebas.md) | Compatibilidad y evidencia local |
| [Riesgos y límites](03-Riesgos-Y-Limites.md) | Cobertura y lectura correcta de resultados |

Contexto: [exploración de estabilización](../Exploracion/EXPLORACION-ESTABILIZACION-PUBLICACION-GIT-Y-CIERRE-OPSXJ.md). El [paquete manual anterior](../Exploracion/Medicion-Linea-Base-OPSXJ/README.md) se conserva como alternativa para observar más etapas; esta implementación añade la opción nativa específica de publish.
