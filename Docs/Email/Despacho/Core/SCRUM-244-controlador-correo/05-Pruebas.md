# Pruebas automáticas de documentación

Revisión local: 2026-10-21. Infraestructura reutilizada: xUnit en `tests/EmailRepository.Tests`, ProjectReference a bibliotecas reales y enlaces existentes al controlador/DI. La prueba anterior de SCRUM-242 permanece. No se afirma E2E HTTP, MySQL ni broker con estas pruebas.

## Ejecución desde DocuArchiCore

```powershell
npm.cmd --prefix Tools/documentation-tests ci --ignore-scripts --no-audit --no-fund
npm.cmd --prefix Tools/documentation-tests test
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --filter FullyQualifiedName~DocumentationDiagramsContractTests --verbosity minimal
```

Después de restaurar dependencias se puede añadir `--no-restore` a dotnet. `node Tools/documentation-tests/validate-diagrams.mjs` comprueba solo Mermaid/clasificación; no sustituye a la prueba compilada.

## Qué se valida

- Inventario explícito de siete archivos requeridos, independiente de los encontrados: seis Mermaid y una vista textual. Exactamente un bloque Mermaid cerrado por documento Markdown.
- Gramática Mermaid con versión fijada y package-lock. Su AST detecta nodos implícitos sin clasificación. ASCII tiene firmas verificadas, pero no se presenta como Mermaid.
- Tipos, interfaces, métodos, constructores y propiedades con metadatos compilados. Comparación de miembros declarados del propietario, sin heredar métodos de otras clases.
- Parámetros, orden, nombres, genéricos, nulabilidad, out/ref, opcionalidad y retorno de cada sobrecarga. También required y DataAnnotations de propiedades.
- Roslyn del SDK fijado asocia métodos con archivos, reconoce constructores primarios y extrae Fail y CleanRecipients. Se excluyen miembros sintetizados por el compilador.
- Relaciones implements y dependencias de constructor, ruta POST, Authorize/ApiController y límite 512000.
- El inventario Markdown debe incluir todas las firmas. Las llamadas de secuencia tienen propietario y firma exacta. Solo se excluyen de resolución nodos/mensajes external o concept explícitos.

Las pruebas negativas Node trabajan sobre copias temporales: archivo ausente, sintaxis inválida, clase alterada, parámetro alterado, propietario incorrecto y nodo implícito. xUnit comprueba propietario, parámetro, retorno y método inexistentes; dos sobrecargas verifican que no se acepte una combinación falsa de parámetros y retorno.

## Resultados locales

| Comprobación | Resultado |
|---|---|
| Parser e inventario | 7 archivos requeridos; 6 Mermaid válidos |
| Pruebas Node | 7 aprobadas, 0 fallidas: 6 negativas y 1 de sintaxis YAML de CI |
| xUnit de documentación SCRUM-242 y SCRUM-244 | 7 aprobadas, 0 fallidas, 0 omitidas |
| Inventario contrastado | 32 tipos, 410 entradas, incluidas 2 funciones locales |
| git diff --check | Sin errores de whitespace |

El comando xUnit compila los proyectos implicados; no sustituye a un build completo de la API. La restauración mostró advertencias preexistentes NU1510 y NU1902/NU1903 en SSH.NET/System.Security.Cryptography.Pkcs; no se cambian paquetes productivos. Evidencia TRX local: `.tmp/scrum244-documentation-results/scrum244-documentation.trx`.

## CI

Se actualizan `multirepo-backend-build.yml` y `reusable-multirepo-backend-build.yml`. La ruta pesada ejecuta los contratos para perfiles backend o docs. Si un cambio documental reutiliza validación previa y no necesita esa ruta, documentation-contracts reconstruye las dependencias del manifiesto y ejecuta las mismas pruebas. Su fallo impide pasar validation-gate.

`Tools/documentation-tests/test-reconstructed-workspace.ps1` ejecuta documentos y tests directamente desde el head presentado y resuelve fuentes/bibliotecas reconstruidas mediante SatelliteRoot y SCRUM244_SATELLITE_ROOT. No copia documentos viejos sobre el head; un archivo eliminado permanece ausente.

Comprobación publicable contra snapshots limpios de main: 12 xUnit aprobadas (7 documentales y 5 del controlador), 7 Node aprobadas, OpenSpec estricto válido y manifiesto válido para siete repositorios. Las primeras cifras de este documento corresponden al filtro documental; no incluyen el filtro adicional ControladorCorreoTests.

GitHub Actions tiene un bloqueo de cuenta observado el 2026-10-21: los jobs no arrancan por pagos fallidos o límite de gasto. No es un fallo ejecutado de estas pruebas. CI remoto permanece pendiente; no se atribuye un resultado verde ni se cambian repositorios a públicos para evitarlo.

Esta entrega no altera API, seguridad, contratos ni persistencia: según el alcance documental, no requiere repetir E2E funcional. Se conserva el registro histórico ligado a su snapshot. La composición productiva de cola y las respuestas automáticas del host quedan fuera de la evidencia local de esta entrega; no se presentan como verificadas nuevamente.

## Actualización deliberada del contrato

Las pruebas normales nunca regeneran el contrato. Para exportar una propuesta desde código modificado:

```powershell
$env:SCRUM244_EXPORT_SYMBOLS = '1'
try {
  dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --filter FullyQualifiedName~Required_diagrams_match_compiled_symbols_and_mermaid_grammar --verbosity minimal
} finally {
  Remove-Item Env:SCRUM244_EXPORT_SYMBOLS -ErrorAction SilentlyContinue
}
python Tools/documentation-tests/generate-contract.py
```

Ese modo solo exporta a `.tmp/scrum244-compiled-symbols.json`: no constituye validación aprobada. Revisar el diff, actualizar manualmente casos/comportamiento y ejecutar los comandos normales sin la variable. No usar regeneración automática para ocultar discrepancias.

**La prueba valida existencia y correspondencia estructural; no demuestra por sí sola fidelidad completa del comportamiento ni cobertura de todos los casos de uso.** Límites y componentes pendientes en 09-Riesgos-Y-Compatibilidad.md.
