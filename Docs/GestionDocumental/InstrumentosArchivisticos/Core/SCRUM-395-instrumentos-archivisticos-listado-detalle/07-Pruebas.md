# SCRUM-395 — Pruebas y evidencia

## Resultado

| Validación | Comando | Resultado |
|---|---|---|
| Build integral | `dotnet build DocuArchiCore.sln --no-restore --verbosity minimal` | PASS, 0 errores; 9 advertencias preexistentes |
| Pruebas focales | `dotnet test tests\\TramiteDiasVencimiento.Tests\\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "InstrumentoArchivisticoQuery|InstrumentoArchivisticoScope" --verbosity minimal` | PASS, 9/9 |
| E2E manager | `scenario:run --scenario scrum-395-instrumentos-manager` | PASS |
| E2E restringido | `scenario:run --scenario scrum-395-instrumentos-organigrama` | PASS |

## Evidencia E2E real sanitizada

Fecha: 2026-09-11, API integrada local `http://localhost:5001`. No se almacenan usuarios, claves ni tokens.

| Perfil | Request | HTTP | Scope | Datos reales observados | requestId | Resultado |
|---|---|---:|---|---|---|---|
| Manager | listado activos | 200 | `GLOBAL` | 3 instrumentos activos; organigramas 1, 3 y 6 | `0HNOG9EJ45FBK:00000002` | PASS |
| Manager | detalle dinámico ID 3 | 200 | `GLOBAL` | instrumento 3 | `0HNOG9EJ45FBK:00000003` | PASS |
| Restringido | listado activos | 200 | `ORGANIGRAMA` | 1 instrumento del organigrama backend 1 | `0HNOG9D5EHHC7:00000002` | PASS |
| Restringido | detalle dinámico ID 3 | 200 | `ORGANIGRAMA` | mismo instrumento permitido | `0HNOG9D5EHHC7:00000003` | PASS |

El runner capturó `data[0].idInstrumento` para el detalle y registró hasta cinco filas permitidas en `responseDataSample`; el cliente no envió `organigramaId`, scope ni alias.

## Archivos de evidencia

- Manager: `Tools/e2e-agent/reports/api-e2e-scenario-scrum-395-instrumentos-manager-20260911T213335Z-scrum-395-instrumentos-manager/api-e2e-scenario-scrum-395-instrumentos-manager-20260911T213335Z.summary.json`.
- Restringido: `Tools/e2e-agent/reports/api-e2e-scenario-scrum-395-instrumentos-organigrama-20260911T213335Z-scrum-395-instrumentos-organigrama/api-e2e-scenario-scrum-395-instrumentos-organigrama-20260911T213335Z.summary.json`.

Los reportes contienen contrato de salida, HTTP, `meta.status`, códigos funcionales, `requestId`, duración y muestra real sanitizada.

## Prueba automática de documentación

Comando ejecutado:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~InstrumentosArchivisticosDocumentationContractTests" --verbosity minimal
```

Resultado: PASS, 3/3 pruebas. Valida el inventario explícito de cuatro diagramas requeridos, bloques Mermaid y su gramática estructural admitida, etiquetas `CODE/EXT/CONCEPT`, tipos, propietarios de métodos, selección de sobrecarga, parámetros, retornos y propiedades DTO mediante metadatos de assemblies compilados. Está integrado al perfil `docs` de `.github/workflows/reusable-multirepo-backend-build.yml`.

La prueba detecta ausencia, bloque Mermaid incompleto, construcción no reconocida dentro de la convención usada, símbolo/assembly inexistente, método en propietario incorrecto y firma divergente. Esta verificación demuestra existencia y correspondencia estructural; por sí sola no prueba fidelidad conductual completa ni que estén documentados todos los casos de uso. Esa fidelidad se revisó adicionalmente contra código y E2E.
