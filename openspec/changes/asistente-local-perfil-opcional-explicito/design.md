## Context

El catálogo ya declara perfiles:[] por defecto; el generador omite DML de perfiles cuando no hay declaraciones. El formulario presenta definir/requerir y un botón Incluir perfil, ocultando su opcionalidad en details. Las plantillas avanzadas admiten varios perfiles.

## Goals / Non-Goals

Hacer explícita la omisión de perfiles en la UI; preservar importaciones y perfil pendiente de edición. No revocar asignaciones ni modificar API, seguridad, SQL o DB. Las relaciones de navegación menú/permiso siguen necesarias.

## Decisions

- D-01: selector con ninguno/definir/requerir, panel abierto por defecto y datos visibles solo si se prepara perfil. Incluir perfil deshabilitado en ninguno; continuar no exige código/nombre.
- D-02: cambiar a ninguno elimina todas las declaraciones de perfil del JSON de esta propuesta y limpia asignación de prueba pendiente. No genera DELETE/UPDATE/revocación de perfiles de DB. Datos de menú/permisos se conservan.
- D-03: sincronizar modo/campos al cargar catálogo/importar; perfiles importados nunca se eliminan por el valor UI por defecto. Resumen muestra cantidad declarada. Borrador de campos no declara perfiles hasta pulsar Incluir perfil.
- D-04: prueba HTTP/navegador observa JSON, diff y SQL descargado, transiciones crear/reutilizar/ninguno e importación múltiple, más regresiones de ayuda/bloqueo/selector. Sin DB real ni DML aplicado. LEG C# y ERR no aplican: UI consumidora sin contrato/manejo HTTP modificado.

## Risks / Trade-offs

Plantilla múltiple importada → ninguno retira todas las declaraciones explícitamente y la ayuda lo explica; no modifica registros destino. Validación de JSON falla → conservar propuesta previa y mostrar error; no descargar silenciosamente un resultado distinto. Datos pendientes → indicar que el botón declara perfil, el selector no lo aplica por sí solo en definir/requerir. Normativa documental: revisión manual incremental PS/JS, carpeta propia y evidencias actuales; sin Roslyn/DOC v1.
