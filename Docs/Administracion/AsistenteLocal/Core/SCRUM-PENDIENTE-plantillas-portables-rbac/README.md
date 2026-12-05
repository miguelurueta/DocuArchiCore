# Plantillas reutilizables de menús administrativos

Documentación propia de la extensión del asistente HTML/PowerShell. SCRUM pendiente de asignación. Antecedente: [asistente original](../SCRUM-PENDIENTE-asistente-html-powershell/00-Indice.md). [Tareas y estado](../../../../../openspec/changes/asistente-local-plantillas-portables-rbac/tasks.md).

| Documento | Contenido |
|---|---|
| [04-Operacion.md](04-Operacion.md) | Pasos del operador, exportación e importación, destino, reservas y prueba opcional |
| [05-Contrato-Local.md](05-Contrato-Local.md) | Dos endpoints locales nuevos, recursos fijos y formato de catálogo |
| [06-Arquitectura-Y-Diagramas.md](06-Arquitectura-Y-Diagramas.md) | Flujo real, secuencia por endpoint, datos y estados |
| [07-Pruebas-Y-Limites.md](07-Pruebas-Y-Limites.md) | Comandos, alcance y límites de las verificaciones |
| 08-Inventario.md | Inventario generado de funciones/firmas actuales y revisión manual |

Los documentos 01, 02 y 03 conservan el análisis y las decisiones anteriores; el contrato vigente de implementación se resume aquí y en el design.md del cambio. Sus hashes históricos no certifican las fuentes posteriores. La versión actual transporta definiciones y crea/reutiliza equivalentes; no aplica upgrades automáticos sobre datos diferentes ni instala un historial de módulos en DB.

La API productiva BE-04 permanece en [su carpeta independiente](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-api-permisos-perfil/README.md), pendiente de otro ticket. El asistente no la implementa ni la necesita para preparar menús.
