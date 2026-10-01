## Context

Véase `proposal.md` para la motivación. El cambio funcional `scrum-379-conectores-finales` ya está archivado y su snapshot inmutable no admite nuevas pruebas o workflows. Este seguimiento solo modifica el coordinador y debe producir un nuevo manifiesto/evidencia sin reescribir el archivo histórico.

## Context Reference

`openspec/context/multi-repo-context.md` identifica las referencias entre `DocuArchiCore`, API, Services, Repository, Models y DTOs. Los cinco repositorios ejecutores se usan como fuentes compiladas y de lectura para validar documentación; permanecen en sus revisiones publicadas y no reciben cambios.

Se aplican las restricciones pertinentes de `openspec/context/OPSXJ_BACKEND_RULES.md`: preservar `Controller -> Service -> Repository`, contratos `AppResponses`, interfaces existentes, errores sanitizados y pruebas .NET. No se crean endpoints, DTOs, modelos, servicios ni repositorios.

## Goals / Non-Goals

**Goals:**

- Mantener un inventario explícito de seis diagramas y documentos obligatorios.
- Resolver referencias `CODE:` contra ensamblados compilados, incluyendo propietario, sobrecarga, parámetros, retorno y nulabilidad.
- Diferenciar actores externos y conceptos mediante `EXT:` y `CONCEPT:`.
- Ejecutar el contrato documental dentro del gate `docs` de CI.
- Seleccionar el manifiesto asociado al ticket de la rama antes de usar un fallback no relacionado.

**Non-Goals:**

- Cambiar el comportamiento Normal/Final.
- Reabrir o editar el cambio archivado de implementación.
- Habilitar selección gestionada, catálogo de eventos u outbox persistente.
- Afirmar que una validación estructural demuestra fidelidad conductual total.

## Decisions

1. **Contrato JSON junto a los diagramas.** `diagram-contract.json` enumera archivos y símbolos requeridos. Se prefirió sobre descubrir diagramas dinámicamente porque un archivo borrado debe causar fallo.
2. **Reflexión sobre ensamblados compilados.** La prueba usa `Type`, `MethodInfo` y `NullabilityInfoContext`. Se descartó búsqueda textual porque no distingue propietario, sobrecargas o firmas reales.
3. **Subconjunto Mermaid validado localmente.** El parser reconoce únicamente las construcciones usadas por los seis diagramas y falla con archivo/línea lógica. Se evita una dependencia adicional de renderizado; el alcance y la limitación quedan documentados.
4. **Seguimiento OpenSpec separado.** El cambio archivado original permanece inmutable. Este cambio contiene su propio manifiesto, evidencia y ciclo de PR, aunque comparte la referencia Jira SCRUM-379.
5. **Selección de manifiesto por ticket.** Cuando ningún manifiesto cambia en el diff, CI busca `scrum-<n>` en la rama, prefiere cambio activo y luego el archivo más reciente; solo después usa el fallback global.

## Risks / Trade-offs

- [El parser Mermaid no equivale a un renderizador completo] → Restringir la gramática admitida, documentarla y validar todas las formas utilizadas.
- [Los repositorios satélite evolucionan y rompen firmas documentadas] → El contrato falla contra los ensamblados materializados por el manifiesto.
- [Una rama contiene más de un ticket] → Usar la primera coincidencia y conservar el error existente cuando varios manifiestos son modificados explícitamente.
- [El contexto multirrepositorio generado está desactualizado] → No usar sus SHAs como manifiesto; el nuevo `build-manifest.json` será la fuente inmutable.

## Migration Plan

1. Registrar propuesta, diseño, tareas y manifiesto del seguimiento.
2. Ejecutar validación focal y gate documental agregado.
3. Publicar el commit y dejar que CI materialice el nuevo snapshot.
4. Si el gate falla, revertir exclusivamente los commits del seguimiento; el cambio funcional archivado permanece intacto.
