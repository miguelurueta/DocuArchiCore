# Riesgos y compatibilidad

## Compatibilidad

El endpoint es aditivo y no cambia `GET /api/gestion-expedientes/create-model` ni catálogos existentes. Reutiliza tablas legacy, formato de códigos, reglas TRD/TVD y estructura XML. No requiere DDL ni cambio en `MiApp.Models`.

## Riesgos

| Riesgo | Control implementado | Residual |
|---|---|---|
| Consecutivo duplicado | transacción + `FOR UPDATE` + compare-and-set | depende del soporte de bloqueo del motor |
| XML huérfano | archivo temporal, movimiento final y compensación | caída abrupta entre movimiento y compensación |
| Alcance manipulado | claims y scope backend | configuración incorrecta de permisos/datos |
| Contratos de error dobles | documentación explícita de ValidationProblemDetails y AppResponses | frontend debe normalizar ambos |
| Dependencia vulnerable | evidencia `NU1903` | actualización de paquete fuera de SCRUM-401 |

## Rollback

Antes del commit, cualquier fallo revierte expediente, contador y log. Si el XML final fue creado y luego falla el commit, `CompensateAsync` intenta eliminarlo. El sistema no afirma una transacción distribuida ACID entre base de datos y filesystem.

Rollback operativo del despliegue: revertir los PR en orden inverso Core → API → Services → Repository → DTOs; no requiere rollback de esquema.

## SCRUM-426 — diagnóstico seguro

La recuperación DB/XML sigue siendo compensatoria. Un rollback, una compensación o Dispose pueden fallar; el diagnóstico conserva el principal y señala los secundarios, sin prometer reversión. Un fallo de commit deja incertidumbre; un fallo de liberación posterior al commit requiere consultar el expediente antes de repetir POST.

La preservación de causas compartidas se limita a dos lecturas Dapper, lookup y retención. Se ejecutan regresiones de edición, retención y almacenamiento; el logger compartido de retención evita volcar la nueva cadena y conserva una respuesta serializada equivalente. Los consumidores React inspeccionados toleran Metadata y priorizan UserMessage; no se certifica compatibilidad universal ni recorrido visual de navegador.

No hay DDL, cambios de ACL, configuración IIS, payload ni nuevas rutas. Despliegue compatible: Repository → Services → API → Core; reversión en orden inverso. La clasificación usa números del proveedor y vocabulario fijo: cuando no existe una causa clasificable se informa el contexto real disponible, sin divulgar texto crudo. El incidente remoto y otras APIs permanecen fuera del alcance.
