# Continuación del flujo SCRUM-488

## Correcciones incorporadas

Se retomaron los checkouts principales sobre la rama fuente, sin crear worktrees. API conserva los commits `0f7af005892c09ca2ed437ab917393f9f2610000` (UserSecretsId de Development) y `13e2f8a653c35bc3a5eb70599f82cfc402aa3bcc` (exclusión del perfil privado de Production). Los documentos [08](08-Configuracion-Local-Jwt.md) y [09](09-Configuracion-Production.md) conservan causas, decisiones y límites. No se incluyen credenciales en Git.

El usuario confirmó funcionamiento de React después de corregir el proxy. La continuación del flujo no cambia IIS, el perfil privado, el prompt local ni las configuraciones ajenas preexistentes.

## Pruebas con la API de Visual Studio abierta

El primer intento de repetir el runner encontró MSB3027/MSB3021: `DocuArchi.Api.exe` estaba bloqueado por la API que usaba el usuario. No se detuvo ese proceso. El wrapper versionado ahora usa `--artifacts-path .tmp/scrum488-live-artifacts`; los proyectos compilan allí sin sustituir los binarios del proceso habitual. Este directorio contiene artefactos de compilación, no un checkout ni otro worktree.

Se repitió el wrapper con LUZ.AGUILERA: una prueba Node aprobada, cero omitidas, cinco registros existentes y cuatro controles. [Informe vigente](evidencias/live-real-data.json), [proveniencia y hashes](evidencias/ejecucion-real.json) y [TRX](evidencias/real-data/real-data.trx). La evidencia anterior se conserva en [historial](evidencias/historial/antes-artefactos-aislados/ejecucion-real.json); sus rutas se interpretan en el contexto histórico de aquella ejecución. No se atribuye a ese historial el nuevo runner ni sus artefactos.

## Perfil alternativo y brecha comprobada

Se consultó el perfil de pruebas local existente `carolina`, sin cambiar sus credenciales ni archivos. El login real devolvió HTTP 200. El descubrimiento SELECT encontró cero registros propios en las cinco categorías: módulo 2 manual sin vínculo, manual con vínculo, gestionado, módulo 3 e inactivos. El runner exige una muestra propia no vacía y falló en esa precondición con `NotEmptyException`, antes de ejecutar escenarios de política. No es un PASS funcional ni demuestra un defecto del GET.

Se conservan [informe carolina](evidencias/live-real-data-carolina.json) y [TRX carolina](evidencias/real-data/real-data-carolina.trx), separados del resultado vigente de LUZ.AGUILERA. Su host fue dispuesto y su directorio de ejecución eliminado. No se fabricaron registros ni se modificaron las bases.

| Pendiente | Evidencia disponible | Falta para completar |
|---|---|---|
| 10.5 vínculo/lookup módulo 2 | Un éxito manual propio | Registros existentes con vínculo ausente y lookup vacío |
| 10.6 propiedad/identidad | Rechazo de propietario ajeno | Condiciones reales de identidad/asignación requeridas por el grupo |
| 10.7 preparación gestionada | Sin muestra propia activa | Respuesta, aprobación y destino gestionados con un perfil apto |
| 10.8 fallo real controlado | Pruebas focales/HTTP con dobles, clasificadas aparte | Fallo real de proveedor observado sin mutar datos ni afectar la API del usuario |
| 10.9 todos los éxitos | WorkflowConnectorSelection observado | Gestionado, módulo 3 y demás variantes exigidas |

Los grupos no se dan por completos por pasar la muestra manual. La revisión ERR-08 y la aceptación live permanecen pendientes. LEG volvió a pasar sobre 41 miembros y DOC sobre 333 símbolos, cuatro diagramas y un caso de uso, sin ampliar lo que acreditan. Se necesita una cuenta y registros existentes aptos para las condiciones restantes; crear datos, alterar identidades o cerrar tareas excedería el alcance de lectura autorizado.

## Publicación y cierre

Se actualizan el manifiesto candidato y el checkpoint development con los commits locales. Esto no equivale a `full_reconstruct` remoto ni a una atestación CI. La publicación de implementación, el checkpoint final y los merges permanecen sujetos a la revisión vigente y las tareas pendientes. Los repositorios no cambian de visibilidad durante esta continuación; la ventana pública autorizada se reserva a la etapa final de merge y debe revertirse al terminar.
