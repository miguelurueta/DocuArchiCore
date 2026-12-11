# Pruebas del incremento

Estado al 2026-11-23: incremento local implementado y probado; publicacion parcial en PR borrador; sin activacion del transporte Certimail.

Resultado ejecutado: 102 pruebas correctas y cero omitidas: 21 unitarias nuevas, 1 prueba integrada con multiples escenarios MySQL y 80 regresiones de SCRUM-246/247 y proteccion de resultados inciertos. Build de DocuArchiCore.sln: cero errores y 38 advertencias existentes.

La prueba integrada usa dos procesos del sistema operativo, instancia MySQL 8.0.45 desechable y puerto aleatorio. Comprueba ganador unico en esa primitiva, replay, lote completo, conflicto con evidencia inactiva, rollback al fallar la segunda insercion, clave/remitente/reserva no coincidentes y aislamiento de alias. Los datos son sinteticos. MySQL 5.1 de DA solo se inspecciono previamente en lectura; no se afirma validar escrituras en esa version.

Fuentes: tests/EmailRepository.Tests/CertifiedPreparationUnitTests.cs, CertifiedPreparationMySqlTests.cs y tests/EmailCertifiedPreparation.Probe/Program.cs. El helper es exclusivo de pruebas, no otro Worker. Run-LocalMySql.ps1 conserva su uso previo y agrega filtro y nombre de base opcionales.

Evidencia privada local: .local/r/scrum248-implementation/{unit,mysql-integration,solution-build,regression}.log y TestResults/scrum248-persistence/*.trx. El runner detuvo su servidor desechable. Sin API, Worker ni transporte externo.

Verificacion posterior del auxiliar: el proyecto de tests referencia el helper con ReferenceOutputAssembly=false para compilarlo automaticamente; la busqueda de su binario respeta Debug/Release. Evidencias finales: tests-final.log, mysql-final.log y TestResults/scrum248-persistence/scrum248-final.trx. El resultado de esta repeticion se registra en implementation-progress.json al terminar.
