## Context

Ver proposal.md. plantillas.js mantiene una definición canónica y un constructor que solo incorpora campos con Agregar. El selector no tiene evento change. Descarga y avance validan el JSON existente aunque el formulario tenga un borrador diferente. El vídeo y SQL privados confirman OCR mientras se rellenaba una opción personalizada; no se copian a evidencias públicas.

## Goals / Non-Goals

Hacer visible el estado cargado y los borradores pendientes. Conservar incorporación explícita, imports, JSON avanzado y perfil opcional. Fuera de alcance: SQL aplicado, cambios HTTP, generador SQL, DB y C#; LEG-01..08 y ERR-01..08 no aplican a esta corrección UI.

## Decisions

- D-01: cargar el catálogo en change usando el mismo flujo serializado del botón. Se conserva Cargar para reiniciar voluntariamente; las importaciones muestran su origen. Ante fallo, conservar definición y selección anterior. Alternativa descartada: exigir un segundo clic sin protección.
- D-02: comparar campos de menú con su última incorporación exitosa. Aviso accesible y bloqueo de descargar/continuar mientras haya borrador significativo distinto; Agregar incorpora, Descartar limpia solo campos. Perfil pendiente se contrasta con la definición del editor. No incorporar automáticamente: alteraría la intención al conservar campos de la última opción.
- D-03: validar copias antes de actualizar el editor al agregar menú/perfil. El fallo conserva propuesta y borrador. La carga reinicia el marcador de incorporación para evitar dar por incorporados campos de otra plantilla.
- D-04: pruebas navegador/HTTP con snapshot sintético existente, inspección de SQL personalizado sin OCR, importación, borradores y regresión de perfil/ubicaciones. Documentación incremental en carpeta propia; revisión manual JS sin certificar Roslyn.

## Risks / Trade-offs

- Cambiar el punto de partida reemplaza la propuesta, como Cargar ya hacía; ayuda explícita y campos conservados como borrador evitan ocultar la intención.
- Los campos incorporados permanecen para crear un siguiente nodo; solo sus diferencias posteriores bloquean avance.
- SQL previamente descargado conserva su contenido: hay que regenerarlo en sesión nueva.

## Migration Plan

Distribuir los archivos UI juntos e iniciar una sesión nueva. Revertir archivos de esta corrección restaura el comportamiento previo; no hay migración DB ni publicación en esta tarea.
