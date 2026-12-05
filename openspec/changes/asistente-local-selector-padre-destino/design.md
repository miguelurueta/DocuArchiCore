## Context

plantillas.js ya mantiene menuDestino, consulta páginas de menú y permite un código padre manual. El catálogo se lee recién en Destino. La sesión inicial ya carga conexiones aprobadas. Comprobar-PadreAdministrativo vuelve a validar pertenencia ADM/visibilidad/jerarquía y Crear-ModeloDespliegueRbac comprueba dependencias al preparar.

## Goals / Non-Goals

Seleccionar ubicación de pantallas/subgrupos con nombres sin exigir conocer códigos. Mantener importación/reutilización JSON, edición avanzada y modelos SQL actuales. No crear pantallas ni permisos heredados, ni permitir nodos no administrativos como padres.

## Decisions

- D-01: selector opcional de conexión y botón explícito Consultar grupos en Definición; conexiones aprobadas reutilizadas de la sesión inicial. Reusar la misma conexión de Destino; no cargar DB al abrir la página automáticamente.
- D-02: selector de ubicación combina raíz, contenedores de la definición y contenedores consultados con cadena válida hasta Administrador. Mostrar ruta por nombres y códigos y contenido directo del grupo; DOM por textContent. Código manual se conserva para avanzados.
- D-03: catálogo ligado al connectionId; al cambiar conexión borrar antes de consultar, incluso si falla. Sin respuesta parcial paginada disponible para seleccionar. Reconsultar en Destino y backend valida referencias; JSON no incluye conexión ni IDs.
- D-04: helpers frontend con nombres españoles/comentarios; LEG C# no aplica. ERR no aplica porque se consume contrato existente sin cambiar errores/HTTP/API. Validación de errores existentes y datos stale por pruebas de navegador/HTTP.
- D-05: pruebas con harness multiconexión (incluye ciclos/huérfanos/ocultos/pantallas y páginas) más regresiones de ayuda/bloqueo. Lectura real opcional con configuración ya autorizada, sin persistir catálogo ni datos de personas.

## Risks / Trade-offs

Cambios externos posteriores a consulta → validación backend y nueva prevalidación SQL conservadas. Padre manual avanzado puede no aparecer en selector → indicar pendiente de comprobar, sin modificar código. Nombres de grupos no son únicos → incluir ruta/código. Permisos de ancestros no se deducen: conservar nota y revisión de perfiles. Falla DB → lista de ese destino queda vacía; raíz/propuesta siguen disponibles como definición, sin simular consulta exitosa.

## Migration Plan

Frontend nativo, sin migraciones. Nueva carpeta documental enlaza ayudas previas; manual actual se actualiza sin reemplazar evidencias históricas. Reabrir asistente para entrega. Reversión solo recursos UI/ayuda.
