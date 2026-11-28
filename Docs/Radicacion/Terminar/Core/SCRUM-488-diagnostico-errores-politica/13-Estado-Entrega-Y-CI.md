# SCRUM-488: estado de entrega y CI

Esta sección conserva el estado de la primera ventana final. La instrucción posterior de usar github.token y su corrección de workflows se documentan en [14-CI-Github-Token](14-CI-Github-Token.md); las fallas registradas aquí son evidencia histórica, no una validación de los workflows corregidos.

La implementación y sus mensajes detallados están subidos a las ramas SCRUM-488. La validación local mantiene 173/173 pruebas .NET en Docker, incluidas 24 integraciones Production, y 182/182 React; LEG de 42 miembros y DOC de 334 símbolos/cuatro diagramas. La [reconstrucción Release por siete commits exactos](evidencias/reconstruccion-final.json) y el checkpoint development Debug aprobaron. Esta evidencia no sustituye CI remoto ni certifica datos productivos, navegador o MySQL legado.

| Repositorio | Fuente revisada | PR / estado remoto |
|---|---|---|
| MiApp.Models | b2e13eec0598d3da7bd078335d872e31da66f094 | [#150](https://github.com/miguelurueta/MiApp.Models/pull/150) mergeado; CI completo aprobado. Merge: 2f98bdd1560cd75017df8b7b0257db8b2836458c. |
| MiApp.Repository | fd6c22e44eae0ac6fee67513add36c7bd555b5dd | [#234](https://github.com/miguelurueta/MiApp.Repository/pull/234) abierto; CI falló en Checkout DocuArchiCore por autenticación, antes de compilar. |
| MiApp.Services | 50b127aeaac09523fa4dcad85927857db321182e | Rama subida; PR pendiente del merge de Repository. |
| DocuArchi.Api | 13e2f8a653c35bc3a5eb70599f82cfc402aa3bcc | Rama subida; PR pendiente del merge de Services. Configuraciones personales fuera de Git. |
| DocuArchiCore | Snapshot funcional 171d24626a20b757c7ebf1a1cabc2453e8e1551f; metadatos posteriores en la rama del ticket | [#798](https://github.com/miguelurueta/DocuArchiCore/pull/798) abierto; CI falló en el checkout por autenticación, antes de compilar. |

Evidencias: [CI y merge de Models](evidencias/ci-final/models-merge.json), [fallo de Repository](evidencias/ci-final/repository-checkout-auth.json), [fallo de Core](evidencias/ci-final/core-checkout-auth.json). Los dos fallos de descarga impiden aprobar los merges restantes. La credencial configurada localmente para el orquestador también devolvió HTTP 401; la sesión guardada de GitHub CLI sí permitió consultas y el merge de Models. No se alteraron credenciales guardadas ni secretos de Actions.

La ventana pública se abrió al comenzar CI/merge final, después de revisar código, pruebas, documentación, reconstrucción y dependencias. Se cerró al quedar bloqueado CI por autenticación; los cinco repositorios de implementación volvieron a privados. [Confirmación por repositorio](evidencias/ci-final/ventana-visibilidad.json). El contexto DTOs conserva su commit y no recibe un PR funcional.

Para reanudar se requiere resolver MULTIREPO_READ_TOKEN de Core y Repository y repetir sus jobs fallidos. El workflow central lo utiliza en `.github/workflows/reusable-multirepo-backend-build.yml`. Se solicitó al usuario elegir entre renovar la credencial de lectura o autorizar reutilizar la sesión gh, que posee permisos de escritura; no se propagó esa credencial sin respuesta. La secuencia pendiente es Repository → Services → API → Core, seguida del checkpoint final. Este último exige que los commits estén contenidos en origin/main; no se declara terminado ni archivado SCRUM-488.

La fuente efectiva del prompt se conserva por bytes con SHA256 `57492c2b9da5f604808fbeca1bcb947abf9b7fca0250b5b4970a99b3b74ab9ba`. Su atributo Git local a la carpeta desactiva conversión de finales de línea solo para `prompt-origen.md`. El prompt personal y los reportes locales de exploración se respaldaron durante los comandos que exigían un árbol limpio y se restauran con verificación de sus hashes originales.
