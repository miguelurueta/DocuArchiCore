# SCRUM-493 — Anexar expediente y relacionar radicados

Las acciones de Consulta Previa resuelven ambos documentos mediante la capacidad compartida de [SCRUM-491](../SCRUM-491-resolucion-documental-compartida/01-Resumen.md) y usan su identidad completa, incluida la tabla real entrante o saliente. Se conserva la base de lectura/configuración de [SCRUM-492](../SCRUM-492-consultas-consulta-previa/01-Resumen.md).

Al confirmar, la misma conexión y transacción revalidan identidades y expediente, bloquean el conjunto pertinente y verifican el resultado antes del commit. Agrega evita duplicados concurrentes; remplaza conserva sólo el padre solicitado del hijo exacto. Fallos y cancelación conservan causa primaria y secundarios; un commit incierto no se reintenta automáticamente.

Se conservan rutas, DTOs públicos, permisos, preview y tipos de relación. El contexto adicional es interno. Copiar datos y sus referencias especiales mantienen su lógica previa; el cambio específico de esas referencias corresponde a SCRUM-494. No se modifica React.

Verificación final: **116 pruebas controladas**, **13 integraciones de fallos sobre MySQL real** y **18 verificaciones HTTP con login real y API completa Production** aprobadas. Los 14 fixtures por ejecución fueron eliminados y el oráculo del ámbito anterior coincide. Esto acredita el backend local probado, sin certificar UI React o despliegue IIS.

[Cambios técnicos](02-Cambios-Tecnicos.md), [contratos](05-Contratos-Api.md), [casos](02-Modelo-De-Requerimientos.md), [inventario](04-Funciones.md), [diagramas](Diagramas/01-Casos-De-Uso.md), [pruebas](05-Pruebas.md) y [traspaso](Traspaso-Implementacion.md). La revisión documental y la integración remota conservan evidencia propia; aprobar pruebas no equivale a declarar el merge.
