# Alcance y clasificación antes de publicación

El inicio automático registró API/DTOs/Models/Repository/Services como impactados pero traceability_only mientras no existía implementación. El usuario confirmó el alcance backend de preparación y ordenó continuar su implementación. Se implementó ese mismo alcance en los cinco repos ya identificados, sin incorporar otras capacidades, React, correo operativo, confirmación ni reversión.

Antes de la primera publicación se corrigió la clasificación de los cinco a implementation_required tanto en sync.md como en orchestration-state.json. Se verificaron contenido transferido, commits y hashes; la clasificación no se infirió de cualquier divergencia ajena. El estado original completo se conserva en 05-Plan-Orquestacion-Inicial.json. Los cambios de arquitectura/reversión/contexto histórico que aparecieron concurrentemente en Core y el cambio de DocuArchi.Api.csproj.user permanecen fuera de estos commits.

La composición mantiene secuencia compatible: DTOs y Models son raíces; Repository depende de ambos, Services de sus contratos y lecturas, API de Services y Core integra el conjunto. Publicación solo de repos permitidos por el gate; no implica aprobación ni merge automático de las dependencias.
