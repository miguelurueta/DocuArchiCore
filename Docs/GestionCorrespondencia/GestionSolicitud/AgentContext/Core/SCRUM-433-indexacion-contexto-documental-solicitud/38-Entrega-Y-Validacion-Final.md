# Entrega y validación de SCRUM-433

## Resultado implementado

Indexación y seguimiento durable del contexto documental mediante servicios y workers existentes. Revalida actor, ACL, pertenencia, versiones y cobertura; conserva referencias comunes y elimina las obsoletas. IdRespuestaRadicado sigue opcional y la tabla de respuesta aporta solo sus cuatro campos válidos. Página OCR acreditada hasta el índice, null cuando se desconoce; perfiles Office/OCR coherentes. Sin API, tabla o cola OCR nueva. [Funciones y rutas](04-Funciones-Resumen.md), [contrato](05-Contratos-Api.md), [recorrido técnico](Diagramas/Flujo-Tecnico-Operacion.txt).

## Código y revisión

Models #158, Repository #242, Services #352 y Api #279 integrados con CI aprobada. Las 39 fuentes productivas coinciden con las E2E acreditadas; configuración privada de Api intacta y excluida. Core entrega pruebas/runners/documentación y la corrección 9.15 del transporte CI, compatible con el formato anterior. [Integración](36-Integracion-Y-CI.md), [transporte y diagnóstico real](37-Correccion-Transporte-Plan-CI.md).

La unidad de código Core c371de1fe4ff1aa4c978b1c67d200bef57830135dd8f6a1dd0deaca076e1eae9 aprobó [CI 51154627350](https://github.com/miguelurueta/DocuArchiCore/actions/runs/51154627350) y el CI independiente de tooling 51154627380. Funcional 5b2f3f079d7be6226f0b04eed6e755900416ff95, head 09ba537502d02676de0aa4c2b147927ed986e7fa. Siete revisiones exactas verificadas; perfiles backend/docs/e2e-node/opsxj y gate inmutable aprobados. [Resultado y pasos](Evidencias/CI-Core/Unidad-Validada-40/resultado-ci.json), [atestación remota](Evidencias/CI-Core/Unidad-Validada-40/validation-attestation.json), [restauración canónica](Evidencias/CI-Core/Unidad-Validada-40/local-preflight.json), [plan](Evidencias/CI-Core/Unidad-Validada-40/validation-plan.json). Las nueve pruebas documentales SCRUM-472 del TRX archivado aprobaron; no se presentan como E2E de negocio.

## Pruebas de negocio con datos reales

- OCR multipágina: documentos9701/9702, cinco fragmentos/10.906 caracteres; reconciliación automática, SQL independiente y replay. [Entradas/salidas/tablas](21-Admision-Y-Reconciliacion.md).
- Office y multiarchivo: resultados reales de8019 y8258/8259; contexto42 partial con cuatro referencias/1.051 caracteres. [Office](26-Resultado-Perfiles-Office-Y-Regresion.md), [multiarchivo](27-Validacion-Multiarchivo-Real.md).
- Duplicados/tardíos/CAS, reemplazo/borrado efectivos10077 y desvinculación/revocación real con restitución. Contexto43 volvió a partial/revisión9, dos documentos y cuatro referencias originales; HTTP403 al revocar y seis archivos intactos. [Eventos](30-Aceptacion-Eventos-Duplicados-Y-Tardios.md), [reemplazo/borrado](33-Plan-Invalidacion-Real-CORRESPO-10077.md), [permisos/vínculo](35-Aceptacion-Desvinculacion-Y-Revocacion-DotNet.md).

La regresión amplia611 y la focal132 se solapan y no se suman. Los E2E reales conservan sus comandos, JSON, SQL y tablas propias; el perfil Node de CI usa pruebas aisladas y no sustituye esas ejecuciones. No se repitieron mutaciones de negocio durante el cierre CI.

## Límites y cierre pendiente

Cobertura partial sigue siendo partial; no se rebajan umbrales ni se inventa extracción completa. Integración de productores y lectura preparada de434/435/454 conserva su alcance separado. El primer CI rechazado por límite de outputs sigue archivado. No se declaró aprobado.

64/66 tareas de implementación/revisión completadas;8.1/8.2son terminales post-publish conforme a la plantilla. La documentación y los estados de tarea del cierre cambian el snapshot coordinador: se fijará y validará esa revisión final, antes de aprobar merge Core #822. La aprobación arquitectónica global se volverá a ligar al commit final. Core no está integrado y el SCRUM aún no está cerrado.

## Resultado definitivo de cierre

Snapshot funcional0b69d2b355a9dd5bf53579cb4d3f7ee0282e29bd, head4fb206524aba37f762680f0eb8b631bd71c14faa: [CI51162278142](https://github.com/miguelurueta/DocuArchiCore/actions/runs/51162278142) y tooling51162278079aprobados. Unidad b8c217055d2699e5949324c12160304a648a819d3d6bbad6ba4e500fb2aba991; siete revisiones exactas, cuatro perfiles y gate inmutable aprobados. [Resultado real](Evidencias/CI-Core/Unidad-Final-41/resultado-ci.json), [atestación](Evidencias/CI-Core/Unidad-Final-41/validation-attestation.json), [preflight](Evidencias/CI-Core/Unidad-Final-41/local-preflight.json), [plan](Evidencias/CI-Core/Unidad-Final-41/validation-plan.json).

Publicación reanudada en modo de solo lectura: cuatro satélites merged, Core ready_to_merge, status ready. [Salida normalizada](Evidencias/CI-Core/Unidad-Final-41/publicacion-reconciliada.json). Las tareas terminales8.1/8.2quedaron ejecutadas y entregadas:66/66locales. Este comprobante y sus casillas posteriores a validación se conservarán en el archivo sin alterar el head ya validado. Core #822 permanece abierto, pendiente de autorización de merge; después corresponde entrega local final/archivo y cierre Jira conforme al flujo.

## Integración autorizada

Core [#822](https://github.com/miguelurueta/DocuArchiCore/pull/822) integrado el 2026-12-22T21:02:49Z en `97e8943c6f336f5a721c7d430b7592badc3eeb5e`; conserva el árbol del head validado `4fb206524aba37f762680f0eb8b631bd71c14faa`. [Comprobante](Evidencias/Publicacion/merge-core.json). Los cinco PR de implementación están integrados con sus CI aprobadas. El archivo y la entrega local final se tramitan mediante el flujo del coordinador.
