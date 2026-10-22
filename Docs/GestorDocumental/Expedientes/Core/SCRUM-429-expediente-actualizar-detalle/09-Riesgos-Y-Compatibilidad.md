# Riesgos y operación

SCRUM-429 · GET /api/gestion-expedientes/{idExpediente} · Implementación local verificada; publicación y despliegue no acreditados por estas pruebas.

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
