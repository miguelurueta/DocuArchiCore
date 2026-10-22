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

## Implementación relacionada: SCRUM-426

El detalle de diagnóstico seguro se documenta en su [carpeta propia](../SCRUM-426-expediente-corregir-control-error/09-Riesgos-Y-Compatibilidad.md).
