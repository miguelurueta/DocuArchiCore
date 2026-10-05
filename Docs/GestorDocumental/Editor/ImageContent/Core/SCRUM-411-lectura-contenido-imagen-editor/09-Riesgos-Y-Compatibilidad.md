# SCRUM-411 — Riesgos, compatibilidad y pendientes verificables

## Compatibilidad

- No cambian DTOs/Models ni contratos de upload, full-save, resolve o limpieza.
- `PublicUrl` permanece `null` para almacenamiento DB protegido; `imageUid` sigue siendo metadata, no URL.
- La respuesta exitosa nueva es binaria; sólo los errores reutilizan `AppResponses<object?>`.
- No existe migración, tabla, índice o dependencia runtime nueva.

## Riesgos reales

- Autorización v1 por empresa, no por vínculo/propietario: conocer el UID dentro de la empresa permite solicitar una imagen activa.
- Los bytes completos permanecen en memoria por el modelo DB y `FileContentResult`.
- El MIME se confía a un allowlist sobre el valor persistido; no se inspecciona la firma binaria.
- El ETag depende sólo del UID y su comparación es exacta; no contempla listas, wildcard ni weak validators.
- La cancelación no interrumpe `GetAllAsync`; sólo se detecta antes y después.
- La sanitización por regex no reemplaza una revisión exhaustiva de todos los formatos posibles de secreto.
- El test Mermaid valida el dialecto usado por estos cuatro archivos, no todo el lenguaje Mermaid.

## Pendientes o no verificables

- Ejecutar carga prolongada y multiusuario si se necesita dimensionamiento; el E2E concurrente actual es focal, con 20 solicitudes simultáneas.
- Comportamiento 403 de una política específica; no se creó política focal.
- Índice/unicidad física de `ImageUid` en todos los tenants.
- Ejecución remota del nuevo check CI hasta que el commit sea publicado.
- Fidelidad semántica total de diagramas: la prueba cubre correspondencia estructural, no equivalencia formal de comportamiento.

## Rollback

Retirar controller y los dos registros DI, revertir service/repository y documentación/frontend. Para el refuerzo documental, retirar `Scrum411DocumentationContractTests`, `diagram-contract.json` y el filtro CI. No hay datos que revertir.
