# Publicación e integración de SCRUM-496

Captura previa a integrar el coordinador: 2026-11-12T20:18:24.182503+00:00. Los cuatro satélites fueron publicados e integrados en el orden autorizado por el usuario, después de aprobar sus checks. El coordinador se integra únicamente con el CI final aprobado.

| Repo | PR integrado | Commit revisado | Merge | CI del PR |
|---|---|---|---|---|
| MiApp.Models | [#141](https://github.com/miguelurueta/MiApp.Models/pull/141) | `e672ffaae398b14bf62a8b4c94b896799cfba1d4` | `789f296a5837ee4c8ccaad66b55331367afdd981` | [PASS](https://github.com/miguelurueta/MiApp.Models/actions/runs/43291474471) |
| MiApp.Repository | [#224](https://github.com/miguelurueta/MiApp.Repository/pull/224) | `e9561143d4c617eff5e4583f4f051dfbc9a89db2` | `95b01efc20bac8e9f96db7d23b2f3b13f05f82c7` | [PASS](https://github.com/miguelurueta/MiApp.Repository/actions/runs/43294314801) |
| MiApp.Services | [#334](https://github.com/miguelurueta/MiApp.Services/pull/334) | `44e36128a77e8bb584fcbbaa0aae546ff0f67141` | `8912422aec2c714991b0f9be9ec32b6cff895360` | [PASS](https://github.com/miguelurueta/MiApp.Services/actions/runs/43295788842) |
| DocuArchi.Api | [#260](https://github.com/miguelurueta/DocuArchi.Api/pull/260) | `6b9e8717b8f992400f0f0b282eaa0747b404c5a3` | `13b79caaede3e18df451945c55921fbc6586dca7` | [PASS](https://github.com/miguelurueta/DocuArchi.Api/actions/runs/43297676379) |

El [reporte de árboles](Evidencias/Integracion/satellites-integrados.json) confirma que cada merge conserva exactamente el árbol Git del commit revisado. Models introduce dirección interna; Repository selecciona/revalida dentro de transacción; Services adapta consumidores y corrige metadata origen/destino; API compone el filtro seguro de diagnóstico. DTOs y Abstractions mantienen sus contratos y no abren PR vacíos.

## Unidad de validación final

La primera ejecución del coordinador seleccionó por fallback el manifiesto de SCRUM-242 porque no existía uno de SCRUM-496. El paso de validación documental SCRUM-472 no llegó a ejecutar sus pruebas: falló antes al compilar el proyecto completo contra dependencias antiguas, con CS0117/CS0246 de tipos Workflow manuales. Se conserva el [diagnóstico original](Evidencias/Integracion/ci-unidad-incorrecta-inicial.json).

El manifiesto propio `openspec/changes/scrum-496-prompt-be-06-correcci-n-de-plantilla-pre/build-manifest.json` fija los seis satélites y el commit funcional coordinadorb46fe108a78d46e0123993b6df4b7e0acac6c8af. Los cuatro commits de merge satélite tienen árboles idénticos a las versiones ya revisadas y probadas; DTOs/Abstractions mantienen sus SHA previos. Perfiles existentes: backend, docs y e2e-node. Este cambio selecciona la unidad correcta, conserva el workflow y las pruebas de SCRUM-472, y exige una ejecución final aprobada; validar el formato del manifiesto no sustituye ese resultado.

## Alcance y verificaciones

La [batería real](Evidencias/Validacion-Datos-Reales/00-Resultados.md) conserva11 combinaciones aprobadas, REAL-04 con calendario actual aceptado expresamente y la [prueba manual React](Evidencias/Validacion-Datos-Reales/12-frontend-validacion-manual.md) limitada al ciclo observado. La regresión React previa mantiene30 PASS/1 fallo de expectativa de aria-label; no se declara toda aprobada. Los videos no identifican despliegue ni capturan red.

La revisión LEG de36 miembros, ERR-01..08 y DOC se conservan ligadas a sus fuentes/evidencias; la actualización documental exige nuevo PASS local por sus propios hashes. DOC acredita correspondencia estructural, sin certificar todos los comportamientos. No se alteran calendario, datos, Workflow ni el radicado de prueba2600466700158/estado328 activo0.

El resultado final del coordinador queda en [PR771](https://github.com/miguelurueta/DocuArchiCore/pull/771) y su CI sobre la unidad correcta. Este documento no anticipa el merge ni el resultado de ese CI. El archivo del cambio es un paso posterior a la integración autorizada.


## Corrección del arranque del runner Node

La unidad correcta superó backend y SCRUM-472. Su siguiente fallo fue MODULE_NOT_FOUND al cargar scrum496Concurrencia.live.e2e.test.js: los imports partían de process.cwd() y, desde Tools/e2e-agent, duplicaban ese segmento. Cinco imports relativos al archivo resuelven la ubicación sin cambiar el cuerpo de la prueba ni su opt-in.

El fallo se reprodujo antes de corregirlo. Tras la corrección, la invocación desde la raíz y desde el paquete termina con exit0/una prueba omitida por opt-in; el comando exacto del workflow termina con exit0/127 módulos de prueba reportados. No son127 E2E reales nuevas ni una repetición de concurrencia sobre MySQL. La [evidencia de alcance](Evidencias/Integracion/correccion-arranque-runner-node.json) mantiene esa distinción y preserva resultados históricos.

El manifiesto avanza su coordinador.sha al commit funcional que contiene la corrección, para que el workspace inmutable ejecute ese mismo runner. Los seis satélites siguen fijados a las mismas versiones revisadas. Se exige nuevo CI remoto completo antes de integrar el coordinador.
