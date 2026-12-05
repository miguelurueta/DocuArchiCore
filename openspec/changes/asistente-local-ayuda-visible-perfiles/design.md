## Context

Ver proposal.md. El formulario portable se crea en plantillas.js; el servidor sirve archivos mediante rutas literales. Ayudas parciales están detrás de details. El último contrato SQL tiene cinco archivos y 00+02 en una conexión.

## Goals / Non-Goals

Ayudar a una persona sin conocimiento SQL a definir opciones/perfil con ejemplos visibles y manual local. Se preservan valores, validación, eventos, solicitudes y permisos; no se amplía asignación productiva ni se ejecuta SQL.

## Decisions

- D-01: ayuda-campos.js contiene texto único y renderizadores DOM con textContent para formulario y manual. Evitar copiar el manual en HTML/JS y mantener dos versiones. Nombres de nuevas funciones en español; LEG C# no aplica.
- D-02: explicaciones debajo de controles con aria-describedby y anclas al manual; permanecen visibles al diligenciar. Se conservan los bloques opcionales y las condiciones actuales. No cambiar elección de campos ni introducir modales.
- D-03: ayuda-perfiles.html local usa recurso relativo, estilos propios sin CDN y fallback noscript; disponible por archivo local y ruta GET exacta con CSP. Sin publicar datos de sesiones/configuración.
- D-04: prueba navegador contra harness HTTP con módulos reales/snapshot sintético para crear perfil OCR, revisar/exportar y comprobar manual file/HTTP, móvil y errores. Sin necesidad de Docker/DB para cambios de ayuda; regresión de bloqueo SQL existente.
- D-05: ejemplo completo adicional para Un módulo nuevo, con tablas contenedor/pantalla/perfil, nombres/ruta explícitamente de ejemplo y enlace en Definición. Comprobar los valores documentados en el constructor sin cambiar lógica ni crear suite permanente para texto.
- D-06: ampliar contenedor administrativo existente indicando su ValueNode sin incluirlo como nodo nuevo. Ejemplo de pantalla directa, subgrupo y pantalla anidada con tablas por campo; explicar que permisos de ancestros requieren revisión separada. Comprobar padre conservado, jerarquía y tres INSERT sin UPDATE en snapshot sintético.

## Risks / Trade-offs

Más longitud del formulario → ayudas concisas por campo, apartados opcionales y manual con índice. Deriva del texto → una fuente y prueba de cobertura por controles. Ruta estática nueva → lista exacta y pruebas de método/archivo inexistente, sin servidor de archivos genérico. Manual autónomo requiere JS local → noscript indica cómo habilitarlo.

## Migration Plan

Abrir proceso nuevo del asistente para servir las rutas; los paquetes previos no cambian. Reversión limitada a los recursos/enlaces y rutas añadidos. Evidencia en carpeta propia SCRUM pendiente, enlazando antecedentes. ERR-01..08 no aplican: recursos estáticos, sin modificación explícita al contrato/manejo de errores API. Revisar serialización/autorización existente por regresión sin certificarla de nuevo.
