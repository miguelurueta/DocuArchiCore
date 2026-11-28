# SCRUM-488: checkout con github.token

Instrucción posterior del usuario: usar `github.token`. Los workflows de Core, Repository, Services y API dejan de seleccionar el PAT configurado para el checkout. Usan el token automático de Actions, con `contents: read` y sin persistirlo en la configuración Git. No se copia la credencial local de gh ni se cambian secretos de GitHub.

`github.token` se limita al repositorio del workflow; un repositorio privado diferente requiere una credencial propia con acceso. Es la limitación descrita por [actions/checkout](https://github.com/actions/checkout#checkout-multiple-repos-private). Por eso la ventana pública autorizada para CI/merge debe incluir los siete repositorios requeridos por el catálogo: Core, API, Models, Repository, Services, DTOs y Abstractions. Los dos últimos conservan su papel de contexto/dependencia sin cambios de código ni PR funcional. La ventana se cierra devolviendo los siete a privados.

Antes de materializar, el workflow prueba cada remoto mediante Git anónimo, sin credential helper ni encabezados heredados. Si es público, sigue sin usar MULTIREPO_READ_TOKEN aunque ese secreto esté configurado o rechazado. Si permanece privado, exige una credencial de lectura, la limita al URL exacto del remoto, enmascara su codificación y verifica el acceso; un fallo detiene CI. El token automático no se instala como credencial global para otros repositorios. La credencial adicional es opcional y no se usa durante la ventana pública completa.

La ejecución local de los bloques PowerShell reales cubrió 25 casos focales: cinco bloques y cinco condiciones (público sin secreto, público con secreto no utilizable, privado sin secreto, privado con credencial válida y privado con credencial rechazada). Git y catálogo son dobles explícitos; estas pruebas verifican decisión, alcance y no exposición del secreto. Los cinco YAML se analizaron correctamente. La validación remota debe comprobar el checkout, reconstrucción y build reales antes de merge; las focales no se presentan como CI remoto aprobado.

Esta continuación solo modifica configuración CI; no cambia métodos C#, contrato HTTP, datos, permisos de la API ni mensajes funcionales. Permanecen las evidencias de aplicación de 173 .NET/24 integraciones Docker y 182 React, con su alcance original. Los nuevos commits se fijan en build-manifest y requieren reconstrucción por sus SHAs exactos. Los fallos anteriores se conservan en [13-Estado-Entrega-Y-CI](13-Estado-Entrega-Y-CI.md) como antecedente de autenticación.

No se añade validación documental local a CI. La revisión DOC del coordinador sigue siendo local; ERR/LEG de la implementación se conservan sobre los mismos archivos C# revisados.

Reconstrucción local de la continuación: restore y build Release PASS con los siete SHAs del manifiesto. [Reporte](evidencias/ci-github-token/reconstruccion.json), [25 casos focales](evidencias/ci-github-token/access-results.json) y [hashes de workflows](evidencias/ci-github-token/revision-workflows.json).

## Checkout y enlace temporal histórico

La primera corrida corregida autenticó y descargó los commits: Core llegó a HEAD `64f14d45c5f2edf85293077725801214c5828b1f`. Después falló la limpieza de actions/checkout al ejecutar `git submodule foreach`: el árbol histórico contiene el gitlink `.tmp/DocuArchiCore.Front` sin URL en .gitmodules. Excluir la carpeta mediante sparse-checkout no corrigió ese recorrido. Se conserva el defecto histórico y no se borra su directorio ni se inventa una URL de submódulo.

La acción propia `.github/actions/checkout-core` realiza la descarga con Git y github.token. Está fijada por SHA completo en los siete pasos de checkout de los cinco workflows. Usa encabezado temporal en el entorno del proceso Git, desactiva la interacción, hace fetch sin recorrer submódulos, valida ref/destino, exige destino vacío y comprueba HEAD exacto y ausencia de credenciales en .git/config. El entorno se restaura mediante finally; no ejecuta el recorrido de submódulos de la limpieza de actions/checkout.

Se ejecutaron seis regresiones adicionales: dos checkouts con Git real contra un espejo local del commit histórico con gitlink roto (destino raíz y subcarpeta), más rechazo de token ausente, ref no válida, ruta fuera del workspace y destino no vacío. Se conserva el árbol y se verifica que no se persistan credenciales. El token del espejo es sintético; estas regresiones no acreditan autorización en GitHub. La prueba remota posterior debe validar el token real del job, checkout y build antes de merge.

El alcance operativo sigue siendo la ventana pública autorizada. La ejecución cruzada completamente privada requiere acceso adecuado a la acción compartida y a las dependencias; github.token no adquiere permisos sobre repositorios privados ajenos al workflow.

La reconstrucción con la acción propia y los siete commits finales pasó restore/build Release en 87,6 s. [Reconstrucción actual](evidencias/ci-github-token/reconstruccion-checkout.json), [revisión y hashes actuales](evidencias/ci-github-token/revision-checkout.json), [seis regresiones](evidencias/ci-github-token/checkout-results.json) y [script reproducible](evidencias/ci-github-token/test-checkout.ps1). Los reportes anteriores se conservan como historia.
