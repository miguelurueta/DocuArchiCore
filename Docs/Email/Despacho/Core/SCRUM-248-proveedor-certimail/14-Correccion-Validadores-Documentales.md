# Correccion de los 13 fallos de validacion documental

Fecha: 2026-12-09. Resultado local: **337 correctas, cero fallidas y cinco omitidas**, en 342 casos. La [auditoria anterior](12-Auditoria-Integral-Email.md) conserva su resultado historico de 13 fallos; esta ejecucion lo supera para el alcance de los validadores, no para el cierre integral de Certimail.

## Correccion

El contexto Roslyn ahora incluye DapperCrudEngine.PreparacionCertificada.cs. Asi QueryOptions y la nueva capacidad SQL se resuelven desde las mismas fuentes, sin mezclar su definicion fuente con la del assembly de referencia.

Los inventarios historicos no se regeneraron ni se copiaron sobre SCRUM-244/245/246. El [contrato de composicion](historical-documentation-composition.json) declara altas y reemplazos exactos con su preimagen, y verifica hashes normalizados de 17 documentos/inventarios historicos, incluidos los nueve diagramas 246. Las firmas y metadatos nuevos se documentan en [el inventario propio de 248](13-Composicion-Validacion-Documental.md).

Se agregan dos fuentes, se actualiza el hash de IRepositorioCorreo y se declaran diez simbolos nuevos y cuatro cambios de dependencia de los parciales DapperCrudEngine. Los inventarios compilados agregan tres referencias para 244, tres para 245 y una para Worker 246. Todas se siguen comparando con el codigo compilado o analizado, no contra una expectativa generada durante la validacion.

No hay exclusiones comodin, bajas silenciosas, relajacion de igualdad ni omision de pruebas. El validador sigue rechazando cambios no documentados de firma, propietario, retorno, archivo, anotaciones y fuente. Los cuatro inventarios iniciales y los nueve diagramas conservan sus archivos originales.

## Verificacion ejecutada

- Exportacion explicita inicial: cuatro candidatos, usados solo como material de revision; no se cuentan como pruebas de aprobacion.
- Pruebas focales documentales: 29 correctas, cero fallidas u omitidas. Incluyen siete casos nuevos de rechazo: firma, propietario, simbolo ausente, hash de fuente alterado, preimagen obsoleta, alta duplicada y operacion de baja.
- Build de DocuArchiCore.sln: cero errores y 18 advertencias en esta ejecucion. Los conteos de advertencias de ejecuciones anteriores no se sustituyen retrospectivamente.
- Suite Email completa sin exportadores habilitados: 342 casos, 337 correctos, cero fallos y cinco omitidos. No sumar las 29 focales como cobertura independiente.
- Nueve diagramas de SCRUM-246: SHA256 originales verificados sin cambios.

Comandos: dotnet build DocuArchiCore.sln --no-restore -v quiet; dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-build --no-restore. Los flags de exportacion se retiraron y los ensayos HTTP/DA optativos se mantuvieron deshabilitados. Las omisiones de MySQL/Docker o entorno vivo se conservan como tales; esta correccion no ejecuto conexiones a DA ni envio de correo.

El [resumen de evidencia](Evidencias/20261209-correccion-validacion-documental.json) liga los resultados a los hashes de fuentes, composicion y TRX. Los logs y resultados completos permanecen en .local/r/scrum248-documentary-fix/. La validacion DOC local de 248 se registra adicionalmente en el estado del cambio, con hashes vigentes.

## Alcance y pendientes

Cambian unicamente pruebas y documentacion del coordinador. Se conserva la interfaz y el codigo productivo de Repository, Services, API, Models y DTOs. No se agrega otro Worker ni se activa Certimail. LEG de produccion y ERR HTTP no requieren una implementacion nueva porque no hay metodos productivos ni APIs modificados.

La tarea 6.8 queda completada. Quedan abiertos el contrato oficial, el transporte y la integracion, los escenarios externos omitidos, la preparacion reproducible de referencias locales y la verificacion de CI/reconstruccion final. El estado arquitectonico global continua pending; este resultado local no autoriza merge, despliegue ni cierre del SCRUM.
