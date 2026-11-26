## Why

Actualizar el listado documental existente para conservar contexto autorizado, impedir que filtros sustituyan su relación confiable y ofrecer el menú que el usuario muestra en su grabación. La validación de permisos de cada operación corresponde a su módulo.

## What Changes

- Cinco opciones directas y en orden: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento, Reemplazar documento.
- Mantener Dynamic UI, envoltorio, aliases, endpoints, paginación y contexto; sin matriz nueva DocumentActions/permisos/propietarios/maestros.
- Conservar apertura fuera del menú y DELETE/CanDelete existentes. No grupo avanzado ni restaurar/eliminar versiones en el menú raíz.
- Encaminamiento de acciones hacia sus módulos; cada módulo valida autorización/contexto/restricciones y ejecución. Sin fallback nuevo a /action ni éxito falso.
- Preservar Q-01 de resolutores PR/DA/MIG, Q-02 de eliminación RA, Q-03/Q-05 de columnas ya aprobadas y aplicadas, y Q-04 de RBAC diferido. La corrección no elimina columnas ni ordena repetir SQL.
- Conservar PATCH exacto de tipología y aislamiento/lectura pura del listado. No implementar módulos o escritores propios dentro del listado.
- El ajuste vigente de la decisión 14 prevalece sobre la propuesta anterior de capacidades del documento 12 y la planificación 019. Historial preservado con hashes.

## Capabilities

### New Capabilities
- jira-scrum-503: Menú documental compatible, contexto y resolución propios, validación de cada operación por su módulo.

### Modified Capabilities
- None.

## Impact

- Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-503
- Contrato/menú actual: Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/14-Ajuste-Menu-Cinco-Opciones.md
- Repos backend: DTOs/Models para referencias y negociación; Repository para consulta/acceso; Services para resolutores/menú; API para HTTP/DI; Core para pruebas/documentación.
- React separado, sin cambios aquí. Cada módulo ejecutor conserva su autoridad.
- Aplican openspec/context/OPSXJ_BACKEND_RULES.md y normas locales LEG-01..08, ERR-01..08 y DOC-01..08; enlaces explícitos en design y traspasos.
- Estado: refinamiento/documentación corregidos; sin producción ni aceptación runtime.
