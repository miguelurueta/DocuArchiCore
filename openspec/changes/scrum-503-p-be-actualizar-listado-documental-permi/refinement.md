# Refinamiento SCRUM-503

Estado: en curso. La revisión estática y los inventarios locales no aprueban implementación ni certifican comportamiento HTTP. No se ha confirmado una respuesta a las consultas funcionales abiertas.

## Fuentes y resultado de descubrimiento

- Fuente funcional: `Docs/Architecture/ListaDcoumentosRadicado/Prompt/PROMPT-BE-ACTUALIZAR-LISTADO-DOCUMENTAL-PERMISOS-Y-ACCIONES.md` y las 827 líneas de su exploración consolidada, incluidas las aclaraciones posteriores a las matrices.
- Antecedente: SCRUM-405, listado operacional existente; SCRUM-500, tipología WF/RA ya incorporada a los checkouts principales. El documento 26 de SCRUM-500 conserva GR como propuesta dependiente.
- Evidencia de fuentes/HEAD: `Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/Evidencias/001-descubrimiento-fuentes.json`.
- Desarrollo frontend separado: `D:/imagenesda/React/DocuArchiCore.react`, main `4ae555098f169dceaef1b5899045f59ca12c327c`; se registra un cambio local ajeno y se conserva sin editar.
- La API principal conserva dos archivos locales modificados de configuración/IDE; se registran solo sus hashes para preservación.

## Decisiones ya establecidas

1. Actualizar las fronteras actuales de consulta/operacional y el contrato Dynamic UI; no crear otro listado.
2. Apertura sin permiso funcional adicional, propietario, firma o estado como barrera. Conservar autenticación y resolución técnica.
3. Contexto/origen independientes de CanDelete; cada acción obtiene su propia decisión de servidor.
4. Maestro general de reemplazo desde su flag GD: transversal, permite propiedad ajena sin exigir normal del módulo y conserva restricciones. No concede otras acciones.
5. Propiedad, actor, permiso y selección de versión se acreditan en backend. Los propietarios de archivo, versión, radicado y tarea no son intercambiables.
6. Tipología conserva permisos y contrato WF/RA de SCRUM-500. No añadir WorkflowAccessMode al PATCH ni forzar Radicación para GR.
7. Evaluación de acciones exclusivamente de lectura. No invocar PATCH, preparadores SQL/XML ni escritores para pintar el menú.
8. Sin React, almacenamiento físico, concesiones reales o DDL aplicado en este refinamiento. H03 del ejecutor PDF sigue como dependencia para conectarlo.

## Decisiones funcionales consultadas

| ID | Decisión | Estado y efecto |
|---|---|---|
| Q-01 | Resolutores propios de Producción, DocuArchi y Migración ahora o mantener los actuales | Pendiente. No se amplía el catálogo operacional ni se promete soporte de los tres por disponer de claims. |
| Q-02 | Eliminación de archivos ajenos en RA: política API actual, propiedad/maestro WF legado o política RA propia | Pendiente. No cambiar ni certificar equivalencia de la regla afectada. |
| Q-03 | Firma RA/COR/MIG: inclusión y fuentes o exclusión explícita | Pendiente. No emitir concesiones por analogía. |

## Cierres técnicos necesarios durante el diseño

- P-04: no se acreditó permiso de lectura de versiones. Diseñar propuesta concreta de fuente/códigos y comprobar esquema antes de proponer SQL; `PermisoHistorialCorrespodencia`, permisos de mutación y configuración no son equivalencias.
- P-05: identidad canónica, propietario y elegibilidad de versión deben contrastarse con el proveedor real antes de fijar ese puerto. No usar versiones del editor ni fabricar un historial.
- P-06: caracterizar maestros generales de restaurar/eliminar y la excepción WF por operación. El maestro de reemplazo no concede las acciones.
- P-07: resolver la divergencia WF entre maestro de perfil y maestro por usuario/gabinete e identidad DA/login; preservar las políticas propias DocuArchi.
- P-08: completar el contrato candidato de `05-Contratos-Api.md` y validar respuesta serializada/consumidores antes de aprobar nombres públicos nuevos.

## Puerta para implementación/publicación

El estado nativo inicial marca los cinco repositorios hermanos `traceability_only`; eso no refleja aún el impacto funcional del prompt. El diseño prevé modificaciones en API, DTOs, Services y Repository; Models queda condicionado por el contrato/modelos y fuentes aprobadas. Reconciliar PR Plan, sync y estado nativo después de cerrar el alcance, sin fabricar PRs vacíos ni adelantar acceptance.

No se registra arquitectura aprobada, ERR/LEG/DOC PASS ni tareas runtime completadas. La siguiente fase conserva Q-01..03 como decisiones requeridas, no como valores elegidos por omisión.
