# Cambios técnicos

1. Se incorporan `-Resume` y `-AutoMerge` al comando `orchestrate:publish`.
2. La ruta de reanudación valida identidad/versión del estado y ordena nodos por `dependsOn`.
3. Se toma un snapshot remoto de PR, SHA de merge y check runs.
4. Se agrega huella `validation.dependencySha`, resultado seguro y siguiente acción.
5. `sync.md` se actualiza desde estado tras cada transición y los artefactos se versionan al estabilizarse.
6. La escritura atómica de estado usa backup temporal compatible con Windows.
