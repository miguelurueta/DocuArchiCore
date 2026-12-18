# Integracion y cierre de SCRUM-432

Cada repositorio con codigo debe pasar CI remota antes del merge. Secuencia: Models → Repository → Core. Core valida la reconstruccion de siete repositorios mediante SHAs inmutables. Los controles DOC/LEG siguen siendo locales y no agregan jobs a CI.

| Repo | PR | Fuente revisada | CI | Estado |
|---|---|---|---|---|
| MiApp.Models | [157](https://github.com/miguelurueta/MiApp.Models/pull/157) | 7bd744e82a6191ecf6869f468a9f902bee3492a9 | [50389630412](https://github.com/miguelurueta/MiApp.Models/actions/runs/50389630412), success | Integrado en 70ea266f8167b74fb654b87640e9ec8b5de213e5 |
| MiApp.Repository | [241](https://github.com/miguelurueta/MiApp.Repository/pull/241) | 6ed4c49dd1801191bcf25122cfdf8c4333217241 | [50393909762](https://github.com/miguelurueta/MiApp.Repository/actions/runs/50393909762), success | Integrado en 224d8fbf09b1a069317e466d935818ea8f5ceb30 |
| DocuArchiCore | [820](https://github.com/miguelurueta/DocuArchiCore/pull/820) | Snapshot final pendiente | Pendiente | Dependencias integradas; reconstruccion final pendiente |

Los workflows de los satelites compilan el repo revisado sobre el workspace reconstruido; su paso de tests backend no se ejecuta por defecto. Las 21 pruebas focales, 77 regresiones y prueba MySQL con 21 pasos son evidencia local separada. La reconstruccion final no se declara aprobada hasta conservar su plan y atestacion remotos.

La instruccion actual del usuario, continua, retoma la integracion propuesta tras aclarar que esta entrega es persistencia interna. Se mantiene la condicion de CI exitosa antes de cada merge. No se ejecuta DDL: el usuario aplica los SQL.

La publicacion nativa concluyo correctamente. Se fijara el snapshot final con las 44 tareas completadas para que el cambio de tasks.md forme parte de la unidad validada. La ejecucion inicial 50397439535 se conserva como antecedente, sin usarla como aprobacion del nuevo snapshot.
