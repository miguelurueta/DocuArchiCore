# Pruebas locales y evidencia

Las pruebas ejecutan Git, Roslyn y Mermaid locales. Los casos de publicación usan un doble de Node para aislar el gate, mientras el validador se prueba por separado con parser/compilador reales. No se llama a Jira, GitHub, APIs de aplicación ni bases de datos. No se agregaron jobs ni validadores a los comandos predeterminados de CI.

| Requisito | Comprobación |
|---|---|
| RQ-01 | Diagramas requeridos independientes del contrato; eliminar archivo y entrada bloquea. Alcance sin fuentes, rutas inválidas o exclusión sin motivo no puede aprobarse. |
| RQ-02 | Inventario Roslyn: interfaces/implementaciones, privados, DTOs required, constructores, funciones locales y sobrecargas con tipos homónimos. Cambiar propietario, firma, obligatoriedad o tabla produce error. |
| RQ-03 | Mermaid real detecta sintaxis inválida, llamadas con firma incorrecta, símbolos sin clasificación y actores sin motivo. Casos sin alternativas/referencias o requeridos omitidos fallan. |
| RQ-04 | Reutilización por fingerprint, invalidación por documentos o cuerpo del código y revisión de sourceDigest. Exportación devuelve inventory, nunca PASS. |
| RQ-05 | Gate arquitectónico real con Git temporal: contrato ausente/inválido, exclusión indebida, repos fuera del impacto, cobertura incompleta y error del runner bloquean. Casos históricos mantienen comportamiento. |
| RQ-06 | Pendientes bloquean. Reportes delimitan alcance y límites estructurales. No se afirma cobertura documental de aplicaciones históricas. |

Comandos de comprobación:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-documentation-local
npm.cmd --prefix Tools/jira-open test
openspec.cmd validate validacion-documental-local-opsxj --strict
git diff --check
```

El ejemplo contractual de esta carpeta tiene 46 símbolos C#, cuatro diagramas y dos casos de uso del inspector. Su validador local encontró inicialmente un error real de sintaxis Mermaid en una nota; se corrigió y se ejecutó de nuevo. La segunda ejecución sin cambios reutiliza evidencia por hashes. Los resultados finales y hashes se conservan en Evidencias; esa carpeta no participa en el fingerprint para evitar autorreferencia.

La suite OPSXJ existente se ejecuta como regresión local. Esto no implica agregar ejecución documental a GitHub. Los comandos nuevos de pruebas documentales son explícitos y no se añadieron al script test predeterminado.

Pendientes fuera del alcance: asociación de identificador SCRUM real, adopción de contratos por módulos históricos y adaptadores para formatos/estilos de endpoint no soportados. No se publicaron cambios ni se otorgó aprobación ligada a un commit; la implementación permanece en el árbol de trabajo.

## Resultados finales

- Pruebas documentales focales: 25/25 aprobadas; el caso del gate incluye diez escenarios internos.
- Tres casos adicionales de tipos no resueltos (puntero y restricciones genericas) rechazados correctamente.
- Suite completa OPSXJ: PASS, con 14 grupos PowerShell y 51 casos Node existentes.
- Generacion de tareas: PASS despues de incorporar referencias DOC y cierre local.
- Inspector: build sin errores ni advertencias; utilidad excluida de entradas MSBuild del host.
- Workflows y scripts/dependencias documentales usados por CI: sin cambios.
- Ejemplo del inspector: 46 simbolos, cuatro diagramas y dos casos; validacion local aprobada y cache vigente comprobada.
