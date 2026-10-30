# Operación local

Comando completo de este ejemplo, desde el coordinador:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:docs-validate-local -- -ConfigPath Docs/Architecture/Core/Opsxj/SCRUM-PENDIENTE-Validacion-Documental-Local/documentation-local.json
```

Para otro módulo, configurar su alcance junto a su documentación existente; no duplicar documentos. El contrato debe describir símbolos/diagramas/casos realmente implementados. La norma DOC-01..08 contiene la configuración. Preparar un candidato con -ExportPath .tmp/inventario.json no aprueba documentación ni modifica la aplicación.

La primera ejecución necesita SDK .NET 10, Node y dependencias Mermaid locales ya instaladas. Si faltan, se informa el bloqueo; no se instalan automáticamente. La utilidad se compila de forma incremental. La validación no hace fetch, reconstrucción de workspace, build de solución, llamadas HTTP ni consultas a bases de datos.

Si no cambian entradas, cached=true reutiliza el resultado sin ejecutar Roslyn/Mermaid. -Refresh fuerza comprobación. Para worktrees no adyacentes, -RepoMapPath apunta a JSON con nombre/ruta absoluta. El gate deriva los checkouts del cambio; docs-review resuelve los de cambios activos identificables. Una ejecución manual sin mapa usa los checkouts adyacentes y los identifica en el reporte; no representa automáticamente una revisión de commits históricos.

Límites: correspondencia estructural dentro del alcance explícito; no cobertura de todo el repositorio, totalidad de casos de uso ni fidelidad completa del comportamiento. Contexto externo, validaciones de negocio y configuración global deben revisarse y documentarse. Pendientes declarados bloquean PASS completo. La revisión de código del ejemplo cubre el inspector C#; las pruebas de Node y PowerShell se detallan por separado. No se validaron documentos de aplicación históricos en este cambio.

Reversión: revertir únicamente tooling/norma y su integración de cierre. No hay migraciones, datos, lógica de aplicación ni workflows que revertir. Los cambios previos sin marcador conservan su comportamiento.
