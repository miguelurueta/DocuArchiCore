# Riesgos y operación

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación integrada con CI aprobado; archivo verificado y Jira Finalizado. Sin certificación de despliegue.

| Riesgo | Tratamiento / comprobación |
|---|---|
| Tipo histórico distinto de FK | Usar RA; 278/468 diferencias en muestra. No corregir datos ni sustituir RA null |
| Fecha de registro ausente | 101/468; GET devuelve rowVersion null, edit-model mantiene rechazo existente |
| Organigrama ninguno/ambiguo | null; un único positivo distinto devuelve ID; no seleccionar arbitrariamente |
| Precisión temporal | Mismo algoritmo ticks, sin cambio timezone. MySQL inspeccionado datetime sin fracciones; pruebas adicionales de precisión del codec |
| HTTP técnico heredado400 | Preservado; no migrar a500 en este FIX. Consumidor verificado con Metadata aditiva |
| Autorización por área/propietario ausente en GET | Deuda previa explícita; no afirmar ACL adicional ni introducirla silenciosamente |
| Datos nuevos en adaptador | Siete propiedades aún ignoradas por React; aceptación funcional actual verificada, visualización fuera del cambio |
| Esquema divergente | Diagnóstico de consulta/relación/mapping; no inventar defaults ni ejecutar DDL en origen |

Orden de integración: Repository → Services → API → Core. DTOs/Models/Abstractions sin diff no requieren PR vacío. Verificar SHA remotos, manifiesto inmutable y reconstrucción final, luego CI requerido. La excepción documental anterior sin CI no aplica. Visibilidad pública temporal controlada cuando sea necesaria para cuota, retorno PRIVATE al finalizar.

Despliegue no realizado por esta validación. Después de desplegar, consultar un expediente autorizado y comparar campos/RA/versión con SQL; confirmar código/mensaje/RequestId de error sin datos sensibles. No inducir fallos SQL en producción. Reversión: restaurar conjunto coherente API/Services/Repository a los SHA anteriores, conservados en refinamiento/manifiesto. No hay migración que revertir.


## Dependencias integradas y reconstrucción final

| Repositorio | PR | SHA de merge |
|---|---|---|
| DocuArchi.Api | [248](https://github.com/miguelurueta/DocuArchi.Api/pull/248) | `25fb1258ef3355e1433a7bf73b927cb5c36ef521` |
| MiApp.Services | [321](https://github.com/miguelurueta/MiApp.Services/pull/321) | `2b2cfe2cbb9b3f79b31f994b40b9dce63c7e08ae` |
| MiApp.Repository | [210](https://github.com/miguelurueta/MiApp.Repository/pull/210) | `a24c1dfa99239f59d5100b501cfe3ae189fa7ebd` |

Manifiesto final verificado remotamente con siete fuentes; los satélites se fijan a SHA de merge y Core al snapshot funcional `5c010d3f`. [Evidencia](evidencias/implementacion/immutable-integration.json). Reconstrucción nativa en workspace dedicado: PASS, run `f302228ae71f43cf8385ca59e8b6d671`; [reporte completo](evidencias/implementacion/final-reconstruction.json). El CI y merge final de Core se verificaron posteriormente; véase la evidencia de cierre.

## Selección de unidad después del archivo

El push de main posterior al PR documental #725 seleccionó por fallback el manifiesto activo de SCRUM-391. Ese snapshot antiguo de API no contiene EmailServiceCollectionExtensions.cs ni ControladorCorreo.cs, exigidos por los contratos de documentación actuales (run 39816662770, CS2001). El PR #725 sí había validado SCRUM-429 y aprobado sus checks.

Para la publicación de cierre se normaliza la serialización UTF-8 del manifiesto archivado de SCRUM-429 retirando únicamente el BOM. Su presencia explícita en el diff hace que el selector existente elija esta unidad también en main. Los siete SHA, todos los valores JSON y su huella canónica se conservan, como comprueba [manifest-serialization.json](evidencias/implementacion/manifest-serialization.json). El SHA bruto anterior de immutable-integration.json es histórico; la evidencia nueva registra ambos hashes de serialización. No se modifican el selector, los workflows ni el manifiesto de otro SCRUM. La validación debe conservar la unidad de la implementación al publicar documentación posterior a su archivo.
