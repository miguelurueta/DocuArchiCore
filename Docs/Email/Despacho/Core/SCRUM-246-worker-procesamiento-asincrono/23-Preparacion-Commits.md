# Preparacion sobre main remoto y revision vinculada a commits

Se prepararon seis commits locales en `.local/p/76e3ba77829d`, sin publicar ni alterar las ramas principales. Los siete HEAD remotos base se consultaron directamente y se conservaron las dependencias reales. Abstractions no cambia. Se revisaron 77 conflictos, incluidos add/add y diferencias de formato; no se descarto el trabajo publicado de otros tickets.

Se preservan la sobrecarga antigua de IServiceDespachoCorreo, EMAIL_COMPANY_REQUIRED, CancellationToken opcional, diagnostico Cause y mapeo ColumnAttribute del motor Dapper, SatelliteRoot, controles de credenciales del checkout y suites CI de otros tickets. Los inventarios de SCRUM-244/245 se actualizaron con firmas extraidas de las clases compiladas. La extraccion de simbolos no se cuenta como una validacion.

La regresion integrada pasa 261 de 263 pruebas: cero fallidas y dos omitidas que requieren entorno externo. Node pasa 28 pruebas, preservando las de SCRUM-472. API compila; Core compila con una ruta temporal corta, porque las rutas largas de Windows impedian copiar diez documentos historicos ajenos a Email. La unidad temporal propia se retiro al terminar. No se modifico codigo para omitir esos documentos.

Los commits y las evidencias estan en [Evidencias/release-preparation](Evidencias/release-preparation/prepared-commits.json). Los PDFs se declaran binarios en Git para conservar sus bytes. La copia preparada se revisa como unidad; los hashes de esta revision no certifican el arbol local anterior ni CI remota.

La tarea 8.2 se completa con architecture-review.json vinculado a un commit concreto del coordinador, referencias de los cinco satelites y ocho requisitos ERR-01..08 con hashes de codigo, pruebas y resultado HTTP real en Production. La aprobacion de arquitectura del codigo no autoriza publicacion, merge, cierre de Jira ni activacion. El archivo de revision se incorpora en un commit separado que solo modifica esa evidencia, conforme al gate existente.

Quedan pendientes 1.4 y 8.3 por PRs/referencias remotas de implementacion y reconstruccion remota; 8.4/8.5 por CI/publicacion/integracion/cierre; y 9.10/10.4/10.7 por validacion operativa y despliegue. La conservacion de adjuntos sigue sin borrado automatico. Estado: 56 completas y 7 pendientes.
