# Pruebas y Criterios de Cierre Delete

## Casos funcionales obligatorios
1. Shared activo bloquea con `DEL-BIZ-SHARED-ACTIVE`.
2. Producción+radicado activo bloquea con `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`.
3. Sin ambigüedad de causal/código por regla dueña.
4. Compensación persistida retorna `DEL-FS-COMPENSATION-PERSISTED`.
5. Falla de persistencia retorna `DEL-FS-COMPENSATION-FAILED`.

## Casos de contrato
1. Mantiene `success/message/data/meta/errors`.
2. `errors[].code` es opcional y presente en bloqueos.
3. `meta.requestId` presente en errores y éxito.
4. `meta.status` conserva semántica y mapeo HTTP.

## Casos de seguridad
1. Mensaje técnico redacta paths absolutos.
2. No se exponen stacktraces en respuesta pública.

## Estado ejecución local
1. Cambios de pruebas implementados.
2. `dotnet build`/`dotnet test` bloqueados por lock externo sobre `MiApp.DTOs.dll` en `obj\Debug\net10.0`.
