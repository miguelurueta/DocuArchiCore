# Refinamiento SCRUM-503

Estado: menú y responsabilidades corregidos por instrucción expresa del usuario. El usuario autoriza iniciar implementación. Primer bloque aplicado en tres hermanos y probado según evidencia 021; no se ha ejecutado E2E real.

## Corrección vigente

El usuario aporta la grabación del menú e indica que cada módulo valida por sí solo. Se observaron las cinco entradas: Eliminar documento, Cambiar tipología, Firma digital, Versiones del documento y Reemplazar documento.

[Decisión 14](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/14-Ajuste-Menu-Cinco-Opciones.md) y [contrato 05](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/05-Contratos-Api.md) son la base activa. Se retira del listado DocumentActions y sus estados de permisos/elegibilidad/conexión, los evaluadores nuevos de políticas de acción y la preparación detallada de escritores de módulo. No se agrega UserClaims para reconstruir permisos en React.

MenuActions son planas y documento_menu las referencia en el orden del video. Apertura fuera de este menú; restaurar/eliminar versión dentro de su módulo. Contexto canónico se conserva como referencia, nunca autorización transferida. CanDelete/DELETE existentes se mantienen sin gobernar otras acciones.

### Aclaración posterior: Producción requiere expediente

El usuario confirma que Producción siempre requiere expediente y que cada módulo realiza sus validaciones. Se retira la pregunta del agente sobre acceso a Producción sin expediente y su bloqueo de 1.2. El listado entrega datos/referencias y los descriptores del menú; no duplica validaciones de negocio o de permisos de los módulos. Conserva autenticación, aislamiento y compatibilidad existentes. El resolutor de Producción trabaja sobre el contexto con expediente del módulo de origen. Ver [decisión 17](../../../Docs/ListaDocumentosRadicado/Operacional/Core/SCRUM-503-listado-documental-permisos-acciones/17-Aclaracion-Produccion-Expediente-Y-Limites-Del-Listado.md) y evidencia 024; no se añaden reglas de negocio al listado ni se cambia código por esta reconciliación documental.

## Decisiones conservadas

| Acuerdo | Vigencia |
|---|---|
| Q-01 | Resolutores propios Producción/DocuArchi/Migración aprobados para referencias del listado; Producción parte del contexto con expediente de su módulo. Sin módulos completos ni duplicación de sus validaciones. |
| Q-02 | Preservar política actual de eliminación RA, pipeline/DELETE existentes. |
| Q-03 | Firma propia RA/MIG/COR aprobada. Columnas existentes según 015; validación/consumo corresponde al módulo de firma, no a una matriz de listado. |
| Q-04 | RBAC documental normalizado diferido a segunda versión; perfiles actuales conservados. |
| Q-05 | Seis columnas de historial aprobadas y aplicadas; 015 verificó las nueve firma/historial. No borrarlas ni repetir ALTER. Consumo corresponde al módulo de versiones. |

Apertura conserva autenticación/resolución técnica sin nuevo permiso funcional. Maestro general y excepciones WF se validan en su módulo, sin transferir flags o propietarios por el listado. PATCH SCRUM-500 no se amplía a GR/otros módulos por inferencia. Listar no ejecuta PATCH/preparadores/SQL-XML/archivo/auditoría de escritura.

## Fuentes y trazabilidad

Los documentos 08/09/10/11 y evidencias 001..019 conservan sus inspecciones/acuerdos históricos. Las exigencias de capacidades y tareas anteriores quedan superadas en los puntos incompatibles por esta corrección. Copia exacta de once documentos/artefactos anteriores con rutas/hashes en Refinamiento-Historico/2026-11-25-antes-ajuste-menu/manifest.json dentro de la carpeta del SCRUM.

Evidencia 020 conserva la inspección del video y comprobaciones estáticas del ajuste. No acredita HTTP, build, E2E ni ERR/LEG/DOC de implementación. Los hashes de fuentes React en 018 permiten comprobar su procedencia sin cambiar la seguridad de Git por propiedad del checkout.

## Trabajo técnico pendiente

- 1.2: fijar referencias canónicas de los nuevos orígenes desde fuentes verificadas del documento 11.
- 2.2: identificar contratos/handlers reales de destino para cinco acciones, manteniendo validación en cada módulo. Falta de integración se declara, sin inventar endpoints.
- 1.3: reconciliar PR Plan/sync/estado nativo con impacto reducido antes de abrir archivos/PRs funcionales.
- Implementar y probar contrato/menú/contexto en fase autorizada de código; mantener configuraciones privadas y cambios ajenos.
- E2E reales con entorno/datos/mutaciones acordados y supervisión del usuario; no reutilizar casos reales previos automáticamente.

La documentación/tareas adelantadas no implican una nueva aprobación de capacidades retiradas. No se exige otra confirmación para corregir los artefactos autorizados. LEG/ERR/DOC se incluyen explícitamente en cada traspaso a repos hermanos y se validan con evidencia vigente antes de publicar.
