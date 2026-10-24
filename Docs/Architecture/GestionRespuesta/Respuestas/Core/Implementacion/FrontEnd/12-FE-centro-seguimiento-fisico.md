# 12 — Bandeja del centro y seguimiento físico en React

## ROL ESPERADO

Desarrollador y arquitecto senior React/TypeScript. Implementar en D:/imagenesda/React/DocuArchiCore.react, respetando AGENTS y componentes reales. Este archivo vive en el coordinador documental.

## CONTEXTO

Cuando se muestre progreso de formalización/cierre desde esta bandeja, reutilizar el panel y consulta de FE-11 descritos en [exploración React](../../Exploracion/Exploracion-Progreso-Formalizacion-React.md); no crear otra máquina de estados ni polling duplicado. El historial logístico de este corte mantiene sus datos y permisos separados.


Leer [guía y dependencias](../README.md), [decisiones aprobadas](../../Exploracion/Exploracion-Arquitectura-Formalizacion-Firma-Envio-Cierre.md) y [contraste](../../Exploracion/Contraste-Decisiones-Codigo-Prompts-Formalizacion-Despacho-Cierre.md).
Inspeccionar src/modules/gestionCorrespondencia/, componentes UI compartidos, servicios de almacenamiento y el núcleo preview existente antes de editar. Reutilizar las guías frontend que entregan los prompts backend; no derivar el DTO HTTP de modelos internos de C#.

## OBJETIVO Y DEPENDENCIAS

07–09; estados batch de 10 cuando esté habilitado; contratos base 01 y errores compartidos.

Implementar el recorrido descrito con datos reales y sin ampliar otras pantallas por conveniencia.

## ALCANCE Y COMPORTAMIENTO

1. Implementar bandeja paginada y filtrada del centro con consultas backend por ámbito autorizado. Reutilizar tablas, filtros, modales y estado de consultas existentes; no inventar un segundo cliente HTTP.
2. Mostrar formalización, despacho, entrega y cierre en campos separados. Exponer causa segura de pendiente de batch cuando exista; no contar un trabajo en cola como trámite terminado.
3. Capturar medio, transportadora, guía y fecha con catálogos/límites reales del contrato. No truncar guía45 o dirección/nombre120 cuando el backend persiste en guía interna. Datos legacy vacíos deben mostrarse como tales, sin inferir físico automáticamente.
4. Acciones según capacidades backend y estado: registrar despacho, cerrar manualmente, registrar devolución, corregir destino/nuevo despacho, consultar constancias. Ocultar/deshabilitar no sustituye autorización del servidor.
5. El centro ejecuta el cierre mediante núcleo compartido/adaptador cuando corresponda; exigir preparación vigente. El batch no se ejecuta desde el navegador ni depende de pantalla abierta.
6. Mostrar historial de cada intento con su guía, destino, fechas y resultado; nuevo despacho preserva anterior. Corregir dirección no cambia identidad del peticionario ni documento formalizado ni datos maestros.
7. Devolución posterior no reabre trámite. Confirmación/evento tardío se muestra para el envío correcto; no reasignarlo al último por orden visual.
8. Subir/consultar constancias con almacenamiento autorizado y contrato 08/04. Mostrar incorporación al expediente pendiente si está cerrado o hay fallo, sin fingir evidencia completa.
9. Manejar concurrencia manual/batch: al recibir ya terminado o versión obsoleta, refrescar contexto y mostrar resultado real; no forzar cierre ni volver a enviar automáticamente.
10. EMAIL-SERVICE fuera del alcance actual. No implementar tracking de proveedor ni alerta electrónica local; reservar integración futura por contrato sin mocks operativos.

## RESTRICCIONES CRITICAS

Integración Final aprobada (2026-10-24): consumir capacidades y preparación autorizada de 09; React no decide Normal/Final ni actividad destino. No exigir localmente estado 2, guía o entrega para todo cierre habitual. El circuito delegado del centro conserva su política física de despacho registrado, resuelta por backend. Mantener formalización, cierre y entrega separados; fallo de cierre permite reintentar solo terminación. Núcleo preview reutilizable y desacoplado. Probar cierre habitual permitido sin despacho, delegado físico incompleto bloqueado, entrega pendiente tras cierre y concurrencia con otro actor.


No SQL ni reglas de autorización en cliente. No secretos, alias confiables o identidad técnica en payloads editables. No normalizar campos nulos inventando datos. Validar contrato serializado y casing real. No introducir una librería si el repo ya tiene solución equivalente.
Usar errors[].UserMessage/códigos mediante el adaptador común existente, conservando comportamiento de módulos actuales; no comparar textos traducidos ni mostrar TechnicalDetail como mensaje al usuario. Diagnóstico seguro/correlación solo según capacidades vigentes; no logs de datos personales, tokens o documentos.
Aplicar accesibilidad: labels, foco, teclado, errores asociados, loading y estados vacíos. No modificar el núcleo de preview para que conozca páginas/comandos del dominio.
No crear mocks que puedan activarse como éxito en producción. Si backend falta, avanzar UI contractual en pruebas aisladas y registrar integración pendiente; no declarar flujo entregado.
No modificar prompts ni tickets de correo ni habilitar el proveedor.

## PRUEBAS OBLIGATORIAS Y ACEPTACION

Usuario fuera de área, permiso revocado, límite de guía/dirección, cierre manual/batch concurrente, devolución con trámite cerrado, reenvío sin modificar documento, evento de guía antigua, evidencia pendiente de incorporación, accesibilidad y refresh de estado.
Inventariar pruebas frontend existentes. Ejecutar typecheck/build, pruebas unit/focal de comportamiento y contract de mappers contra fixtures HTTP reales sanitizados; pruebas de componente con MSW u herramienta ya existente. E2E autorizado cuando los endpoints dependientes existan; incluir permisos, recuperación, concurrencia y accesibilidad.
No usar tests que solo repliquen implementación; verificar resultados visibles y solicitudes. Evidencia distingue doble de prueba de integración real. Una compilación no acredita funcionalidad.
Aceptar cuando los escenarios pasan, los consumidores existentes conservan comportamiento y el flujo es recuperable sin éxito simulado.

## DOCUMENTACION TECNICA Y ENTREGABLE FINAL

Actualizar documentación existente del módulo y crear guía específica de esta integración bajo docs/Architecture/GestionCorrespondencia/GestionRespuestaCore/ en el repo React, después de verificar convenciones locales. Documentar rutas de componentes, tipos/contratos, funciones y parámetros/retorno/errores, permisos, estados, accesibilidad, pruebas y limitaciones.
Incluir 01-Arquitectura.md, 02-Flujo-Integracion.md, 03-Contratos.md, 04-Estados-Errores.md, 05-Pruebas.md y diagramas Mermaid. Enlazar documentación técnica frontend de los backend dependientes, commits inspeccionados y resultados de pruebas.
No publicar, desplegar ni editar Jira por ejecutar este prompt.

