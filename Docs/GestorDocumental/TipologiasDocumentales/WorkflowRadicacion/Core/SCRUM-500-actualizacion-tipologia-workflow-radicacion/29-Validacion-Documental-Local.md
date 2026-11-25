# Validación documental local — SCRUM-500

Resultado vigente tras [32](32-Revision-ERR-Y-Causa-JSON.md): [281](Evidencias/281-validacion-documental-final-err.json), con 61 fuentes, 1.263 símbolos, cinco diagramas y seis casos. [282](Evidencias/282-checkpoint-aceptacion-err-leg-doc.json) conserva fuentes/revisiones y límites. Los reportes 256/260/266 y sus checkpoints son históricos, ligados a sus documentos y fuentes anteriores; no se reutilizan para aprobar esta ampliación.

El alcance se declara en [documentation-local.json](documentation-local.json) y en el manifiesto del cambio OpenSpec. Son 61 archivos productivos completos de cinco repositorios, sin exclusiones internas; las fuentes de contexto y referencias locales están identificadas por separado. El [inventario](27-Inventario-Tecnico.md) contiene 1.263 símbolos, y el [contrato](diagram-contract.json) vincula cinco diagramas, seis casos de uso y la frontera PATCH con esas firmas.

La revisión documental contrasta el convertidor, Controller/DI, servicio/mapeo, acreditación transaccional, coordinación/recuperación SQL/XML y construcción de permisos. Se corrigieron estados históricos de implementación y las etapas/operaciones y proyección de error del contrato publicado. Program.cs se inspeccionó manualmente para autenticación y JSON; su hash se conserva en 28 y se comprueba de nuevo al conservar el reporte. No se declara cobertura de todas sus rutas.

Comando local, usando el checkout efectivo de la API mediante el mapa local:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/GestorDocumental/TipologiasDocumentales/WorkflowRadicacion/Core/SCRUM-500-actualizacion-tipologia-workflow-radicacion/documentation-local.json -RepoMapPath .tmp/scrum500-doc-repomap.json -ReportPath .tmp/scrum500-local-documentation-report.json -Refresh
```

La extracción inicial fue un candidato, no un PASS. La [incidencia 255](Evidencias/255-incidencia-validacion-documental-concurrente.json) conserva el rechazo por cambios documentales durante el análisis; se estabilizaron los documentos antes de repetirlo. El resultado de aquella repetición se conserva en [256](Evidencias/256-validacion-documental-local.json), y su checkpoint, en [257](Evidencias/257-checkpoint-documentacion-local.json).

Al añadir la [guía de integración frontend](30-Integracion-Frontend-Workflow-Radicacion.md) se cambiaron entradas documentales: fuentes React inspeccionadas y hashes en [259](Evidencias/259-exploracion-integracion-frontend.json), resultado de ese estado en [260](Evidencias/260-validacion-documental-con-integracion-frontend.json) y checkpoint en [261](Evidencias/261-checkpoint-integracion-frontend-documentada.json). 256/257 y 260/261 se conservan como historia y no certifican ampliaciones posteriores. La guía frontend se revisa manualmente contra TypeScript; el inventario Roslyn de ese estado incluía 60 archivos C#; no acredita compilación ni pruebas React.

Después de la [revisión semántica LEG](31-Revision-Semantica-LEG.md) y la corrección de la descripción del flag de Producción, el resultado documental se renueva en [266](Evidencias/266-validacion-documental-tras-revision-leg.json), con checkpoint [267](Evidencias/267-checkpoint-aceptacion-leg.json). La corrección del analizador tiene documentación propia del área OPSXJ y regresiones independientes; el inventario productivo DOC de ese cierre incluía 60 fuentes. Solo un reporte con status=passed y hashes vigentes acredita el control local.

| Norma | Evidencia del alcance |
|---|---|
| DOC-01 | Configuración explícita por repositorio/archivo, inventario de archivos completos, contexto separado y revisión global manual acotada en 28 |
| DOC-02 | Cuatro diagramas canónicos exigidos por el validador y recuperación SQL/XML adicional declarada |
| DOC-03 | Nodos code/external/concept clasificados y con motivos; código enlazado a tipos Roslyn |
| DOC-04 | 1.263 símbolos, incluidos 32 constructores, 205 métodos, tres funciones locales, propiedades y campos; firmas y 17 relaciones contrastadas |
| DOC-05 | Tabla de nueve columnas con rutas, propietario, firma, descripción y relaciones; atributos/DeclaredRequired separados del binding funcional |
| DOC-06 | Seis casos con alternativas, errores, resultados y límites; autorización global y DTO de salida contrastados explícitamente en 28 |
| DOC-07 | Revisión ligada a sourceDigest; validador oficial independiente, Mermaid y huellas de entradas; reporte fuera del alcance documental y copia inmutable en Evidencias |
| DOC-08 | Comando, alcance, resultado y límites conservados; no se agregan tareas a CI |

Aplican [DOC-01..08](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md), [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md). El control local acredita correspondencia estructural y consistencia documental; no certifica fidelidad completa ni todos los casos de uso. LEG/ERR e integración final conservan sus revisiones independientes. Las matrices E2E reales 6.14/6.15 siguen incompletas; las 69 pruebas focalizadas de 252 no las sustituyen. No se modifica código productivo, almacenamiento ni datos reales por este cierre documental.
