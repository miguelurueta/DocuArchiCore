# Referencias compiladas y copia limpia

Fecha: 2026-12-10. La preparacion es una accion explicita, separada del validador DOC. No inicia la API o Worker y no lee appsettings privados.

## Preparacion

En el coordinador, ejecutar:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/documentation-tests/prepare-email-references.ps1
```

Requiere el SDK exacto de global.json, Git, PowerShell, Node/npm y los siete repositorios hermanos. Rechaza cambios productivos sin registrar y obtiene los seis arboles fuente mediante checkout-index de Git en una carpeta temporal, con core.autocrlf=false y core.eol=lf. No reescribe las fuentes principales ni copia archivos ignorados. Restaura con --locked-mode usando NuGet.config; compila Release desde esos arboles canonicos con PathMap estable, sin SourceLink, consultas Git de version ni PDB dependientes de ruta. Obtiene las referencias ASP.NET del targeting pack resuelto por MSBuild y las DLL de la API compilada. Solo copia los nombres declarados en los perfiles 247/248 bajo .local/documentation-email de cada repositorio. No usa DLL descargadas de otra maquina ni sube binarios a Git.

Los perfiles optan por sourceDigestLineEndings=lf: el digest de revision normaliza solamente CRLF de fuentes .cs para soportar checkouts Windows/Linux; no elimina espacios ni normaliza DLL. El modo predeterminado de los demas perfiles sigue siendo exact. Los fingerprints de cache conservan bytes exactos y se invalidan ante cualquier cambio. Los nuevos digests se contrastan manualmente con simbolos y comportamientos existentes; el preparador nunca reescribe review.sourceDigest.

## Descarga limpia

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File Tools/documentation-tests/test-email-clean-checkout.ps1 -ManifestPath openspec/changes/scrum-248-comunicacion-certicamara-email-service/build-manifest.json
```

El destino predeterminado es una carpeta nueva y corta en la raiz de la unidad temporal (por ejemplo C:/ev/xxxxxxxx), destinada solo a verificar; evita limites de copia de documentos de MSBuild en Windows. Puede elegirse otra ruta corta autorizada con WorkspaceRoot. Se rechaza una carpeta existente o dentro del workspace de desarrollo. Se valida el manifiesto contra el catalogo y se descargan los siete SHA exactos mediante fetch superficial desde sus remotos autorizados. Antes de compilar, se exige ausencia de bin, obj, .local y node_modules. El acceso a repositorios privados utiliza el mecanismo Git del operador; no se incluyen tokens en argumentos, logs o manifiestos.

La copia nueva genera sus referencias, instala dependencias documentales desde package-lock, restaura y compila, ejecuta la suite Email y valida los documentos 247/248. No se copian perfiles, credenciales, artefactos ni node_modules de la carpeta principal. Puede reutilizarse la cache global de paquetes de NuGet/npm, con versiones y hashes fijados; eso no es una copia de binarios de aplicacion.

El parametro opcional ExpectedPreparationReportPath permite comparar todos los SHA256 de las referencias entre dos ubicaciones. Los resultados se conservan bajo validation-logs del destino. Las pruebas HTTP/DA optativas se deshabilitan; sus omisiones deben aparecer en el reporte. Docker/MySQL no se usan para esta comprobacion de copia limpia; el ensayo de escritores tiene su propio MySQL desechable.

Este proceso no modifica main, proyectos o referencias de produccion ni CI. Es una prueba de reproducibilidad, no una activacion ni un despliegue. El resultado ejecutado se registra en la evidencia del incremento al completarse.

La prueba real detecto dos diferencias de entorno antes de pasar: el recorrido de rutas largas de PowerShell y los literales multilinea compilados con CRLF/LF diferentes. Se usa Git para inspeccionar el arbol y materializar fuentes canonicas, manteniendo la comparacion exacta de DLL; no se ignoran hashes que no coinciden. Los intentos y sus resultados se conservan en los logs privados.

El build completo tambien requiere una ruta base corta: MSBuild no pudo copiar ocho documentos de arquitectura bajo la ruta larga de TEMP. Se conserva el contenido de la solucion y se usa una carpeta corta nueva; no se excluyen documentos ni se mueve la carpeta principal.
