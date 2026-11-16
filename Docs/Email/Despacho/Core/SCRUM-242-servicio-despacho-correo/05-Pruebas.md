# Evidencia de pruebas

Fecha: 2026-09-09. Cambios locales aun no publicados ni ligados a un commit final.

Comando ejecutado (se retiro EMAIL_TEST_MYSQL_CONNECTION solo del proceso para impedir uso de una DB externa):

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --verbosity quiet --logger 'trx;LogFileName=scrum242.trx'
```

Resultado: 42 aprobadas, 0 fallidas, 1 omitida. Compilaron Models, DTOs, Abstractions, Repository, Services y el proyecto de pruebas. Adicionalmente se ejecuto dotnet build ../DocuArchi.Api/DocuArchi.Api.csproj --no-restore --verbosity quiet /clp:ErrorsOnly: compilacion completa de API correcta, 0 errores y 18 advertencias.

Evidencia conservada: [Evidencias/scrum242.trx](Evidencias/scrum242.trx). Resultado previo de 39 pruebas excluia MySQL y fue anterior a agregar cobertura DI/transaccional; no sumar ambas ejecuciones como pruebas distintas.

Casos nuevos: validar contenido/CRLF sin efectos; publicacion solo tras persistencia atomica con mismos IDs; error de cola sanitizado conservando identidad; no publicar cuando falla persistencia; replay sin degradacion ni escritura; conflicto de contenido; perdedor concurrente; partial success configurable; cancelacion post-persistencia sin publicar; consulta de estados sin escritura; DI deshabilitado por defecto y rechazo al habilitar sin publicador; resolucion sin duplicados; tres QueryOptions en una sola operacion; clave determinista independiente del orden/IDs y sensible a contenido/alias. Se incluyen pruebas de regresion existentes del contrato y servicio anterior.

MySQL real: prueba extendida para fallo en tercer INSERT con rollback de las tres tablas, reintento posterior correcto y ocho registros concurrentes con un solo ganador. Omitida porque Docker no esta disponible; no afirmar rollback o concurrencia real verificados. Se debe ejecutar en CI con MySQL desechable antes de aceptar/publicar.

E2E: el primer inventario fallo por ausencia del paquete commander. Tras npm.cmd --prefix Tools/e2e-agent ci --ignore-scripts --no-audit --no-fund, se ejecuto npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-242 --format json. Resultado: local_read_only, findings=0, specificCoverageFound=false. No existe broker implementado ni endpoint nuevo de este servicio: no se ejecutaron publicacion real, ACK/NACK, recuperacion ni entrega de correo. Los mocks cubren la orquestacion, no esas garantias. No se creo un endpoint ficticio para habilitar E2E.

Advertencias de compilacion existentes incluyen nulabilidad/plataforma y avisos NuGet NU1510/NU1903. No se actualizaron paquetes compartidos como parte de este ticket.

## Validacion MySQL real - 2026-09-10

Se encontro MySQL 8.0.45 portatil ya disponible en TEMP/email-mysql-8.0.45/mysql-8.0.45-winx64/bin. Se ejecuto:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/EmailRepository.Tests/Run-LocalMySql.ps1 -MySqlBin "<TEMP>/email-mysql-8.0.45/mysql-8.0.45-winx64/bin"
```

Resultado final: **43 aprobadas, 0 fallidas, 0 omitidas**. El lanzador creo una base nueva en un puerto local libre, ejecuto las pruebas y detuvo exclusivamente su servidor. No utilizo las bases MySQL instaladas ni requirio descargar software.

El test real verifica rollback cuando falla el tercer INSERT, reintento correcto tras retirar el fallo y ocho escrituras concurrentes con una sola ganadora. Incluye regresion del servicio legado, restricciones de catalogos y unicidad persistente. Evidencia: [Evidencias/email-mysql.trx](Evidencias/email-mysql.trx). La omision por Docker registrada arriba describe la ejecucion anterior, ya superada mediante esta alternativa.

Validacion OpenSpec estricta aprobada despues de concretar la secuencia de PR. La integracion real con broker/recuperacion continua pendiente del E2E Azure de EMAIL-05/SCRUM-245.

## Revalidacion local - 2026-10-22

Se ejecuto `dotnet build DocuArchiCore.sln --no-restore`: compilacion aprobada con 0 errores y 31 advertencias. Tambien se ejecutaron 42 pruebas focales de ServicioDespachoCorreo, transaccion, publicador, remitentes y contratos de diagramas: 42 aprobadas, 0 fallidas. Esta revalidacion no sustituye el E2E contra Azure Service Bus porque el entorno no tiene configuracion del broker, sesion Azure CLI ni credenciales de API/base de pruebas cargadas.

## Validacion automatica de documentacion

Comando ejecutado:

```powershell
dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter FullyQualifiedName~DocumentationDiagramsContractTests --verbosity quiet
```

Resultado: 1 aprobada, 0 fallidas, 0 omitidas. La prueba exige los cuatro diagramas, verifica bloques Mermaid basicos y resuelve referencias `code:` contra metadatos compilados, incluyendo pertenencia del metodo y firma canonica.

Esta prueba valida existencia y correspondencia estructural. No demuestra por si sola fidelidad completa del comportamiento ni cobertura total de casos de uso. Los componentes externos pendientes de EMAIL-05/SCRUM-245 no son afirmados como implementados.


## Revalidacion vigente - 2026-10-29

Suite MySQL desechable: 142 correctas, 0 fallos, 2 pruebas optativas omitidas (144 total). Evidencia: [TRX actual](Evidencias/scrum242-revalidacion-2026-10-29.trx). Las omisiones corresponden a HTTP/DB live que requieren credenciales optativas; las evidencias anteriores de SCRUM-245 se conservan con sus limites.

Contrato documental reforzado: 14 correctas, 0 fallos y 0 omisiones. [TRX documental](Evidencias/scrum242-documentacion-2026-10-29.trx). Este subconjunto se solapa con la suite, no se suma. Incluye Mermaid real para cuatro archivos requeridos, tipos/metodos compilados, sobrecarga principal, parametros/nombres/nulabilidad/retornos y propietario de las llamadas de secuencia. Casos negativos: archivo ausente, sintaxis invalida, parametro, retorno y propietario incorrectos.

Comandos: `powershell.exe -NoProfile -ExecutionPolicy Bypass -File tests/EmailRepository.Tests/Run-LocalMySql.ps1 -MySqlBin <MySQL-8.0.45-bin>`; `dotnet test tests/EmailRepository.Tests/EmailRepository.Tests.csproj --no-restore --filter FullyQualifiedName~DocumentationDiagramsContractTests`. Instalar previamente las dependencias fijadas con `npm.cmd --prefix Tools/documentation-tests ci`. El script `node Tools/documentation-tests/validate-scrum242-diagrams.mjs` comprueba sintaxis y archivos; las firmas/propietarios se comprueban en .NET. La CI existente ya invoca ese subconjunto .NET.

OpenSpec estricto aprobado. Las cuatro evidencias Azure verificadas se reutilizan sin presentarlas como nueva ejecucion, con hashes en shared-evidence-review.json. Ver 11-Cierre-Y-Trazabilidad.md. La compilacion y CI propias se registraran al finalizar.

Compilacion completa vigente: `dotnet build DocuArchiCore.sln --no-restore --verbosity quiet`, 0 errores y 224 advertencias existentes. Tras agregar los casos de firmas se repitio la suite completa: 142 aprobadas, 0 fallidas, 2 optativas omitidas, 144 total. El TRX vigente corresponde a esa ultima ejecucion y contiene tambien los 14 contratos documentales; no sumar subconjuntos ni ejecuciones anteriores.


### Compatibilidad del snapshot con main

La primera CI propia paso build y los 14 contratos de correo, pero detecto que el manifiesto heredado de SCRUM-245 no incluia contratos StorageProcessing de SCRUM-452 ya mergeados en main. Se fijaron las dependencias mergeadas actuales; la comparacion Git confirma cero cambios en las carpetas de correo y DapperCrudEngine.Dispatch.cs. Se repitieron restore bloqueado y MySQL: 142 correctas, 0 fallos y 2 optativas omitidas. El TRX vigente corresponde a esta ultima ejecucion. Ver dependency-refresh-evidence.json. No se implementa ni se omite el control de SCRUM-452/472.

Control comun SCRUM-472 con los pins actuales: restore bloqueado correcto y 9 pruebas documentales aprobadas. Comando: `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~Scrum472DocumentationContractTests`; localmente se acortaron rutas de entrada/salida para MAX_PATH. La compilacion completa inicial tenia 224 advertencias; ese contador pertenece a su corte, no se extrapola a otros snapshots.
