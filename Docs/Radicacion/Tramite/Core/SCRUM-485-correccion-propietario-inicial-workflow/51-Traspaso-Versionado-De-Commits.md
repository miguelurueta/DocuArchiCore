# Traspaso versionado de commits 485 y consumidor compatible 487

Alcance vigente por instrucci?n del usuario ?react no?: continuar ?nicamente el cierre backend. React queda como seguimiento externo no resuelto y no bloquea ese cierre; no se declara aceptaci?n frontend. [Decisi?n de alcance](Evidencias/alcance-cierre-backend-sin-react.json). Persisten20.5/10.5/10.6 por integraci?n en ramas/PR can?nicas y revisi?n final del backend;156/159. Las observaciones anteriores conservan su contexto hist?rico.

Se prepara transporte local de los commits ya probados, sin cambiar ramas/índices originales, editar React o publicar. Complementa el [candidato conjunto49](49-Integracion-Compatible-Y-Paquete-QA.md) y conserva el [bloqueo de aceptación del consumidor50](50-Captura-302-Y-Bloqueo-Consumidor-React.md). La comprobación de lectura mantiene el mismo hash del parser React; no hay evidencia de corrección externa.

## Contenido y dependencias

El directorio `.tmp/s485int-1793966973998/traspaso-versionado` contiene cinco bundles Git incrementales, un manifiesto de bases/HEAD/árboles/commits/hashes, propiedades comunes de compilación y una copia separada de documentación y OpenSpec de cada SCRUM. Los binarios QA permanecen en la carpeta de49; no se presentan los bundles como paquete IIS.

| Repositorio | Commits del rango | Alcance |
|---|---:|---|
| MiApp.Models | 1 | Dependencia compatible487 |
| MiApp.Repository | 2 | Productor485 y consumidor487, separados |
| MiApp.Services | 2 | Productor485 y consumidor487, separados |
| DocuArchi.Api | 1 | Composición compatible487 |
| DocuArchiCore | 2 | Pruebas485 y487; documentación se entrega aparte |

Los cambios API/Models pertenecen a487 y son requisitos de la combinación; no quedan cubiertos por el impacto `traceability_only` del plan exclusivo485. DTOs y Abstractions no tienen bundles porque no cambiaron; sus HEAD exactos se fijan en el manifiesto. Orden orientativo: Models, Repository, Services, API y pruebas Core, conservando los prerrequisitos y compilando la combinación completa.

Cada bundle requiere la base que declara el manifiesto. `HEAD` exportado identifica el commit probado; no se sustituye por una rama remota supuesta. La verificación del transporte importa base y bundle en repositorios locales nuevos y comprueba el SHA y árbol resultantes. Esto acredita integridad Git; no ejecuta el backend ni sustituye las pruebas funcionales.

## Uso del paquete

Leer `LEEME.md` y `manifest.json` dentro del directorio del traspaso. Usar clones de revisión con la base indicada disponible, comprobar el bundle e importar su `HEAD` a una rama nueva de revisión. Inspeccionar el rango antes de incorporar cambios. No aplicar automáticamente sobre checkouts compartidos con trabajo pendiente.

La copia documental bajo `coordinacion/` conserva carpetas propias485/487 y sus evidencias. No está incluida en los dos commits de pruebas Core: debe revisarse e incorporarse expresamente al contexto final. La copia es una instantánea de preparación, no el certificado de una publicación posterior. Las referencias locales y los hashes documentales deben revalidarse con el mapa de repositorios y binarios reales del destino; no reutilizar los PASS de otro contexto por su nombre.

El paquete no copia configuraciones privadas, estado de sesión ni `.opsxj`. Los arneses locales y fixtures de negocio requieren su contexto autorizado propio; esta entrega no pretende reconstruir la base de datos histórica ni ejecutar nuevas altas, envíos o cierres. Reutiliza los parches y pruebas preservados y conserva explícitas sus omisiones.

## Estado del flujo

La creación y comprobación del transporte es preparación independiente de20.5. No levanta la detención: persisten corrección/aceptación externa del consumidor React, elegibilidad legítima separada, adopción en ramas/PR canónicas y revisión final. No se cierran10.5/10.6 ni las tareas globales pendientes de487. React30.8–30.11 conserva el cierre externo de modalidad. Progreso156/159.

En traspasos de implementación conservar [ERR-01 a ERR-08](../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md), [LEG-01 a LEG-08](../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md) y [DOC-01 a DOC-08](../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md). Esta preparación no cambia métodos C# ni contratos/errores API. No se ejecuta push, merge, publicación Jira o despliegue.
