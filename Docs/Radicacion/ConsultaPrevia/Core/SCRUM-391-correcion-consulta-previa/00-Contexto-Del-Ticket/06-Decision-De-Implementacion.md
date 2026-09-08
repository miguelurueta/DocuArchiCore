# Decisión de implementación

Se eligió una extensión aditiva del DTO de respuesta y una resolución interna
en las capas ya responsables: repositorio para lecturas técnicas, servicio para
la lista blanca y validaciones, y controller existente para la frontera HTTP.

Esta decisión evita duplicar validaciones, ampliar el request o exponer la
estructura técnica del origen.
