# Pruebas y evidencia

## Automatización

| Validación | Comando | Resultado |
|---|---|---|
| Restauración focal | `dotnet restore tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj` | Correcta |
| Build de API y dependencias | `dotnet build DocuArchi.Api.csproj --no-restore --disable-build-servers` | 0 errores; 307 advertencias heredadas, incluida NU1903 |
| Pruebas focales iniciales | `dotnet test ... --filter "FullyQualifiedName~ExpedienteCapabilitiesTests|FullyQualifiedName~ExpedientesApiTests"` | 25 aprobadas, 0 fallidas |
| Regresión focal final | `dotnet test ... --filter "ExpedienteCapabilitiesTests|ExpedientesApiTests|Scrum414DocumentationContractTests|CrearExpedienteTests|ExpedienteCreateModelTests|ExpedienteEditResponsableTests|InstrumentoArchivisticoScopeTests"` | 53 aprobadas, 0 fallidas; incluye puente compatible legado → async |
| Inventario E2E | `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope scrum-414 --format json` | Correcto; indicó crear escenario seguro específico |
| E2E real | `powershell -ExecutionPolicy Bypass -File Tools/e2e-agent/run-scrum414-real.ps1` | 1 aprobada, 0 fallidas; Swagger 200, ruta presente, 401 sin token y 200 autenticado |
| Contrato documental | `Scrum414DocumentationContractTests` | 3 aprobadas, 0 fallidas; integrado en el filtro de CI |
| OpenSpec | `openspec.cmd validate scrum-414-actualizacion-permisos-expedediente-radi --strict` | Válido |

La primera ejecución focal con `--no-restore` detectó assets ausentes; se restauraron dependencias y se repitió. La primera ejecución E2E detectó variables opcionales exigidas por el cargador compartido; el runner aislado las suministra desde el perfil genérico sin imprimir secretos.

## Resultado real sanitizado

```json
{
  "endpoint": "GET /api/gestion-expedientes/capabilities",
  "swagger": {
    "statusCode": 200,
    "routePresent": true,
    "declaredResponses": ["200", "400", "401", "403", "500"]
  },
  "unauthenticated": { "statusCode": 401 },
  "authenticated": {
    "statusCode": 200,
    "success": true,
    "data": {
      "puedeConsultar": true,
      "puedeRelacionar": true,
      "puedeCrear": true,
      "puedeEditar": true,
      "puedeVerInstrumentosGlobales": true,
      "scopeInstrumentos": "GLOBAL"
    },
    "meta": {
      "status": "success",
      "requestIdPresent": true
    },
    "errors": []
  },
  "claimProjection": {
    "registrar": true,
    "editar": true,
    "managerGestion": true
  }
}
```

La evidencia no contiene token ni credenciales. La matriz unitaria cubre seis combinaciones de claims y ambos alcances.

## Alcance de la prueba documental

La prueba verifica presencia, sintaxis estructural Mermaid y correspondencia de tipos, miembros, parámetros y retornos mediante reflexión. Esto no demuestra por sí solo fidelidad conductual completa ni cobertura de todos los casos de uso.
