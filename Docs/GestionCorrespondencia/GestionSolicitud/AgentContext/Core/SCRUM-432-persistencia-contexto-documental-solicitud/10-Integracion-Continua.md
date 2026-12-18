# Integracion y cierre de SCRUM-432

Cada repositorio con codigo debe pasar CI remota antes del merge. Secuencia: Models → Repository → Core. Core valida la reconstruccion de siete repositorios mediante SHAs inmutables. Los controles DOC/LEG siguen siendo locales y no agregan jobs a CI.

| Repo | PR | Fuente revisada | CI | Estado |
|---|---|---|---|---|
| MiApp.Models | [157](https://github.com/miguelurueta/MiApp.Models/pull/157) | 7bd744e82a6191ecf6869f468a9f902bee3492a9 | [50389630412](https://github.com/miguelurueta/MiApp.Models/actions/runs/50389630412), success | Integrado en 70ea266f8167b74fb654b87640e9ec8b5de213e5 |
| MiApp.Repository | [241](https://github.com/miguelurueta/MiApp.Repository/pull/241) | 6ed4c49dd1801191bcf25122cfdf8c4333217241 | [50393909762](https://github.com/miguelurueta/MiApp.Repository/actions/runs/50393909762), success | Integrado en 224d8fbf09b1a069317e466d935818ea8f5ceb30 |
| DocuArchiCore | [820](https://github.com/miguelurueta/DocuArchiCore/pull/820) | 0939fc3891bf3fd8870eb83ed9ce999df263325f | [50398062545](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50398062545), success | Reconstruccion final aprobada; merge pendiente |

Los workflows de los satelites compilan el repo revisado sobre el workspace reconstruido; su paso de tests backend no se ejecuta por defecto. Las 21 pruebas focales, 77 regresiones y prueba MySQL con 21 pasos son evidencia local separada. La reconstruccion final no se declara aprobada hasta conservar su plan y atestacion remotos.

La instruccion actual del usuario, continua, retoma la integracion propuesta tras aclarar que esta entrega es persistencia interna. Se mantiene la condicion de CI exitosa antes de cada merge. No se ejecuta DDL: el usuario aplica los SQL.

La publicacion nativa concluyo correctamente. Se fijara el snapshot final con las 44 tareas completadas para que el cambio de tasks.md forme parte de la unidad validada. La ejecucion inicial 50397439535 se conserva como antecedente, sin usarla como aprobacion del nuevo snapshot.

Reconstruccion final aprobada: run 50398062545, HEAD enviado 355d63354d030dfe136aec035141a6e6e2f3a18b, snapshot funcional 0939fc3891bf3fd8870eb83ed9ce999df263325f, unidad sha256:57ac22fc379851bd1a9d276c05ee4e65c5be90f7de3827e95f7d4abef5d79fd3, manifiesto sha256:b030691c567b84d824877c422ca114b459af36962210c41132b1b12f8a2c6d41. Se verificaron los siete SHAs materializados y cada check requerido del plan. Las evidencias remotas quedan en Evidencias/CI/validation-plan.json y validation-attestation.json. Las pruebas vivas de MySQL siguen siendo una ejecucion local separada; el perfil node-e2e remoto no se presenta como OCR ni como lector preparado.
