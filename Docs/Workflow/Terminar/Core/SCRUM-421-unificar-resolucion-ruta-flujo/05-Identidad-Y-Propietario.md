# SCRUM-421 — Identidad vigente y propietario (4.2)

TransitionConnectorResolver reutiliza IWorkflowPreviewAuthorizationService e IWorkflowTaskPreviewRepository. Ambas dependencias son obligatorias y ya están registradas en la composición modular API; no se agrega un constructor alternativo que omita autorización.

Cada llamada, incluida ResolveAsync usada por el motor, vuelve a resolver la identidad autenticada. Se conserva el resultado tipado de identidad ausente, ambigua o fallo técnico. Una identidad incompleta o grupo inválido no se reemplaza con datos del contexto. Usuario y alias del contexto deben coincidir con la identidad autenticada; EffectiveGroupId se deriva de la relación vigente, permitiendo cambios de grupo conforme al acuerdo funcional.

La lectura seleccionada activa usa el alias autenticado. Se exige una única fila y se valida su TaskId. El propietario efectivo conserva la regla del preview: usuario de flujo positivo tiene precedencia, pero contradicción con un usuario de estado positivo rechaza; en ausencia del primero se usa el usuario del estado. Propietario ausente o ajeno devuelve AccessDenied. Los rechazos ocurren antes de consultar conectores y no exponen listas parciales. Cancelación se propaga.

## Verificación

```powershell
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~WorkflowPreview|FullyQualifiedName~TransitionConnector|FullyQualifiedName~WorkflowTerminationPreparation" --logger "trx;LogFileName=scrum421-identity.trx" --results-directory .tmp/scrum421-identity
```

Resultado: **80 aprobadas, 0 fallidas, 0 omitidas**, exit code 0; compilación de las dependencias exitosa con advertencias preexistentes. Evidencia local: `.tmp/scrum421-identity/scrum421-identity.trx` y `.tmp/scrum421-identity.log`.

Las 11 pruebas nuevas en TransitionConnectorIdentityTests cubren rechazos de autorización sin lecturas posteriores, propietario ajeno/ausente/contradictorio, usuario y alias discrepantes, grupo inválido y revocación de identidad entre llamadas. Las pruebas anteriores ahora aportan las dependencias autenticadas obligatorias, sin introducir un modo de omitirlas en producción.

## Límite del avance

4.2 termina la autorización dentro de la capacidad común. No declara completadas 4.3–4.12 ni 6.1: aún falta unificar las proyecciones de tarea/contexto, comprobar la fuente dinámica, aplicar grupo a la consulta canónica de Ruta, consolidar filtros/normalización e integrar el resultado detallado en GET/preparación. El motor conserva su llamada actual y la modalidad gestionada no usa este resolvedor manual. Cambios locales sin publicación ni merge.
