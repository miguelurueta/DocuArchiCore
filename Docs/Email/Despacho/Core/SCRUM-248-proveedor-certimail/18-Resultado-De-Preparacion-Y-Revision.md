# Resultado: preparacion reproducible, escritores y aplicabilidad

Fecha: 2026-12-10. Los tres puntos solicitados quedaron aplicados; no equivalen a integrar el transporte Certimail ni a cerrar el SCRUM.

## 1. Copia limpia comprobada

Se descargaron siete SHA inmutables desde los remotos autorizados en una carpeta nueva, inicialmente sin bin, obj, .local, node_modules ni archivos de trabajo no registrados. Las referencias se generaron desde fuentes Git canonicas y se compararon los 378 enlaces de DLL por SHA256 con la preparacion independiente de la carpeta principal. No se copiaron artefactos ni perfiles privados del equipo original.

El build, la suite Email completa y los validadores locales 247/248 pasaron en la descarga nueva. Los informes registran los SHA y distinguen las pruebas omitidas. NuGet/npm pueden reutilizar cache de paquetes, con locks y hashes; SDK y versiones estan fijados. Esta prueba ya no depende de una carpeta de DLL preparada manualmente. Las DLL y los perfiles no se versionan.

El ensayo encontro y corrigio rutas largas de Windows y diferencias de literales multilinea por CRLF/LF. Se mantuvieron hashes binarios exactos: no se ignoraron fallos ni se reescribieron las fuentes principales. Los intentos anteriores se conservan en los logs privados. La normalizacion de sourceDigest es explicita y solo para CRLF de C#; cache y binarios mantienen integridad exacta.

## 2. Revision de los tres escritores

La primitiva de preparacion, el INSERT CRUD y el UPDATE CRUD fueron contrastados con fuentes/callers y una base MySQL desechable. La carrera de dos procesos y el rollback de la primitiva siguen pasando. El ensayo demuestra que, si se usa el INSERT CRUD por fuera de ella, un mensaje preparado puede terminar con tres registros equivalentes; el UPDATE no lo corrige ni condiciona estado/intento. No hay unicidad global por destinatario en el esquema actual.

No hay callers productivos de los CRUD en Services/API. La guarda arquitectonica detecta nuevos usos directos antes de incorporarlos; no sustituye un indice de base ni cubre SQL externo/dinamico. El lote inicial tampoco normaliza o deduplica destinatarios: esa responsabilidad permanece en el preparador futuro conforme al contrato. El proveedor sigue bloqueado, y 4.5 no se considera completada.

## 3. Aplicabilidad depurada

Nueve condiciones se cerraron con justificacion explicita: 1.3, 4.1, 4.2, 4.3, 4.7, 5.2, 5.3, 6.3 y 7.3. No se crearon endpoints, DTO, modelos, frontend o manejo de errores ficticios. DI y sus pruebas permanecen pendientes porque el contrato podria exigir cliente/opciones nuevas. Si se requieren cambios de esquema/modelo, se reabren las decisiones correspondientes.

El detalle esta en [17-Aplicabilidad-De-Tareas.md](17-Aplicabilidad-De-Tareas.md); la preparacion, en [15-Validacion-Desde-Copia-Limpia.md](15-Validacion-Desde-Copia-Limpia.md); y los escritores, en [16-Revision-De-Escritores-De-Evidencia.md](16-Revision-De-Escritores-De-Evidencia.md).

## Evidencia y limites

El [JSON de evidencia](Evidencias/20261210-preparacion-revision-y-aplicabilidad.json) conserva SHAs, conteos, hashes, snapshot remoto probado y limites. Los logs completos y las copias temporales se conservan localmente. Los nueve diagramas 246 mantienen sus hashes originales. Los resultados locales no equivalen a CI remoto verde, migracion a MySQL 5.1, entrega unica ni evidencia juridica consolidada. Sin escrituras en DA, envios, cambios de Jira o nuevos jobs CI.

Resultado de la copia limpia: 338 correctas, 0 fallidas y 5 omitidas, de 343 casos. Progreso OpenSpec: 33/46.
