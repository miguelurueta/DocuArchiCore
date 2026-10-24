# Pruebas de observabilidad de publish

Suite focal:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:test-publish-measurement
```

Reutiliza el parser AST de PowerShell para probar el wrapper y los hooks reales, con un cuerpo controlado. Usa repositorios Git locales propios. Cubre: desactivado sin salida, modos publish/resume/auto_merge, JSON idéntico, una sola invocación, LASTEXITCODE conservado, error original, fallo de escritura, ambos fallos, sanitización, límites, destino no ignorado, contención y junctions. El runner general incluye esta suite.

El fixture existente `test-opsxj-orchestrate-publish-flow.ps1` ejecuta el dispatcher nativo, funciones de publicación y repositorios Git reales de prueba; Jira/GitHub son doubles existentes. Se amplió con medición en los tres modos y comparación de peticiones remotas Resume con/sin flag. Comprueba reportes, decisiones, ausencia de mutación extra de Git y conservación del rechazo `Resume -AutoMerge`.

Regresión adicional prevista/ejecutada según el informe: estado de consulta, estado persistido y archivo. Resultados, comandos, duraciones del runner y hashes finales se registran en `openspec/changes/opsxj-observabilidad-publish-opcional/evidence/implementation-validation.json` al completar la validación.

Estas pruebas no son una publicación real contra GitHub/Jira, no cambian visibilidad remota y no demuestran ahorro del 40–60 %. El ensayo de medición del próximo SCRUM producirá su propia evidencia. El éxito de una suite con doubles no se presenta como CI remoto aprobado.
