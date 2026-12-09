# SCRUM-504 — Base segura y consultas RBAC

Implementación y validación local completas: ocho GET y soporte compartido en API/DTOs/Models/Services/Repository. No se implementan comandos de SCRUM-505/506 ni pantalla de SCRUM-507.

Consultar [resumen](01-Resumen.md), [cambios](02-Cambios-Tecnicos.md), [contratos](05-Contratos-Api.md), [pruebas y límites](05-Pruebas.md) y [consumo frontend](06-Documento-Tecnico-Frontend.md). Fuentes previas: [plan](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-plan-implementacion-rbac/README.md), [referencias históricas](../../../../Architecture/Administracion/Core/Referencias-Base-RBAC/README.md) y [BE-04/SQL histórico](../../../../Architecture/Administracion/Core/SCRUM-PENDIENTE-api-permisos-perfil/README.md).

SQL manual independiente en Sql/: prevalidación, esquema, bootstrap en ensayo y reversión por manifiesto. No ejecutar DDL/DML en destinos reales como consecuencia de abrir esta documentación. El runtime falla cerrado sin ámbito acreditado/capacidades actuales.

Validación documental: compilar primero la API, preparar referencias locales con Preparar-Referencias-Documentales.ps1 y ejecutar opsxj:docs-validate-local con documentation-local.json. Las referencias locales quedan en .tmp y no se versionan. Una aprobación estructural no demuestra fidelidad completa ni reemplaza los pendientes de aceptación.

Revisión de nombres descriptivos y consumidores: [matriz LEG de métodos](07-Nombres-Descriptivos.md).

Revisión quirúrgica del soporte existente: [E2E reutilizables y cobertura pendiente](08-Revision-E2E-Reutilizable.md).

Suite construida sobre ese soporte: [E2E de consultas RBAC, configuración y comandos](09-E2E-Consultas-RBAC.md). La ejecución contra el destino real sigue separada de las pruebas locales del runner.

Configuración local con tres identidades existentes: [perfiles preparados y estado aplicado](10-Perfiles-E2E-Preparados.md).

Resultados actuales: [ejecución real completa con tres perfiles](11-Ejecucion-E2E-Real.md).

## Ubicación y antecedentes del componente

Esta implementación pertenece a `Docs/Administracion/Seguridad/Core`, junto a la documentación existente de [SCRUM-361: persistencia RBAC](../SCRUM-361-rbac-administrador/01-Resumen.md), [SCRUM-362: permisos y claims](../SCRUM-362-permisos-claim-base-administracion/01-Resumen.md) y [SCRUM-364: pruebas integrales RBAC](../SCRUM-364-rbac-administrador/01-Resumen.md). SCRUM-504 conserva su propia carpeta, contratos, pruebas y evidencias.

Las referencias contenidas dentro de los JSON de ejecuciones anteriores identifican las ubicaciones de aquella ejecución. Se conservaron sus bytes y hashes; la correspondencia entre la ubicación anterior y la actual se registra en `openspec/changes/scrum-504-rbac-01-base-segura-y-consultas-administ/evidencias/reubicacion-documentacion.json`.

## Índice funcional ampliado

[Objetivos de las ocho APIs y de las 54 funciones/constructores](03-Resumen-Funcional-Apis-Y-Funciones.md). Cada API tiene su ficha en `Apis/` y sus cuatro diagramas propios registrados como obligatorios en `Diagramas/`. [Contrato técnico completo para React](06-Documento-Tecnico-Frontend.md).

[Índice de los 32 diagramas por API: casos de uso, secuencia, estados y clases](Diagramas/README.md).

[Revisión de compatibilidad real de la maqueta con AppTable y los contratos](12-Compatibilidad-Maqueta-AppTable.md): adaptaciones del control y brechas funcionales pendientes para reproducir la maqueta completa.

[Ampliación backend: catálogo contextual, usuarios, conteos y compatibilidad](13-Ampliacion-Consultas-Backend.md). React permanece sin cambios.
