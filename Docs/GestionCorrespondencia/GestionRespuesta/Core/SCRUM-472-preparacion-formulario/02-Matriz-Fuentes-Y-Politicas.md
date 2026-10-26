# Matriz de fuentes, políticas y verificación

**Antecedente de diseño, conservado por trazabilidad.** Las columnas «Verificación futura» y «Estado de evidencia» de la tabla P-01..16 describen el momento de planificación, no el estado actual de la implementación. Para valores efectivos y nulabilidad, consultar la matriz actual contrastada con código en [06-Documento-Tecnico-Frontend.md](06-Documento-Tecnico-Frontend.md); para firmas y fuentes, [07-Inventario-Tecnico.md](07-Inventario-Tecnico.md). Los límites aún vigentes son aprobación/versionado no acreditado, integración React y ejecutores posteriores.

Diseño D-03..07 / RQ-03..10. Matriz previa a código; no certifica valores de BD ni reglas modernas aún no verificadas. El catálogo `ra_tipo_respuesta` no determina por sí mismo canal, firma o estado de formalización.

Actualización de implementación: se verificó por SELECT el esquema y valores 0/1 del canal y la nulabilidad de firma/correo en Development (`Evidencias/04-Esquema-Solo-Lectura-Development.json`). El resolvedor adopta únicamente 0/1, rechaza otros y preserva NULL real de firma. Sin fuente verificada para firma opcional o requisito/versión de aprobación, no habilita la opción ni supone aprobación; informa bloqueo. Las observaciones de planificación de la tabla se conservan; el resultado implementado vigente está en 02-Cambios-Tecnicos y 05-Contratos-Api.

| Caso | Fuente/campo/valor | Resultado exigido | Verificación futura | Estado de evidencia |
|---|---|---|---|---|
| P-01 | Legacy `Retorna_estado_envio_respuesta`, relación plantilla-radicado -> `tipo_doc_entrante.resp_correo_fisico_electronico=0` | Legacy: centro inicial true/no editable, correo inicial false/editable. Verificar aplicabilidad y permisos modernos antes de adoptar. | Casilla centro obligatoria no puede desmarcarse; correo opcional solo si política real lo permite. | Fuente y rama inspeccionadas; equivalencia moderna pendiente. |
| P-02 | Misma fuente, rama legacy Else | Legacy: correo inicial true/no editable, centro false/editable. No habilitar todo entero no cero como regla moderna. | Casos de valores válidos verificados y rechazo/bloqueo de desconocidos. | Falta dominio completo y mapeo moderno. |
| P-03 | Configuración canal ausente, inconsistente o valor desconocido | Bloqueo funcional explícito, sin elección permisiva. | No hay defaults de correo/centro ni ID fabricado. | Requisito aprobado; origen/validación a completar. |
| P-04 | Fallo técnico de lectura de política | Fallo técnico preservado hasta HTTP, no ausencia/NULL/0. | Resultado fallido sin excepción y excepción: diagnóstico seguro correlacionado. | Brechas detectadas en consultas existentes. |
| P-05 | `util_firma_digital_protocolo_respuesta=1` | Firma PDF aplicable, obligatoria, inicial true y no editable. | No puede desactivarse desde cliente ni por indisponibilidad de ejecutor. | Regla aprobada; proyección real a verificar. |
| P-06 | Mismo campo 0 o NULL válido leído | No exigir firma. No habilitar opcional sin autorización/configuración verificada. | Separar NULL real de fallo; no convertir nullable a default int. | Modelo actual int no acredita NULL. |
| P-07 | Mismo campo distinto de 0/1/NULL | Configuración inválida, bloqueo seguro. | Valor desconocido no concede firma opcional ni suprime obligación. | Regla aprobada. |
| P-08 | Evidencia de permiso/configuración de firma opcional | Solo si existe y es vigente puede ofrecerse elección. | Casos permitido/denegado/revocado y ausencia de evidencia. | No localizada: no inventar una nueva opción de configuración. |
| P-09 | `util_envio_correo_certificado` | Modalidad de correo independiente de firma PDF y de activar canal. | Cambiar este campo no cambia las otras dos decisiones. | Campo inspeccionado; significado de todos sus valores pendiente. |
| P-10 | EMAIL-SERVICE diferido | Estado operativo separado de obligación del trámite. No simular envío/certificación. | Preparación sin ejecutor disponible ni llamada al proveedor. | Límite explícito del paquete. |
| P-11 | Principal ausente/inválido tras consulta exitosa | Mostrar formulario, condición visible y bloqueo de elegibilidad electrónica futura; principal solo lectura. | Corrección fuera del formulario, recarga y actualización de referencia. | Consulta de correo mezcla algunas ausencias de configuración; adaptar. |
| P-12 | Solicitud vigente pendiente, incluso opcional | Aprobación visible y bloqueo sin operationId. | Solicitud sin decisión no crea operación ni oculta formulario. | Regla aprobada; consultar solicitudes reales. |
| P-13 | Aprobación obligatoria sin solicitud/decisión positiva vigente | Bloqueo funcional. | No considerar ausencia de pendientes como aprobada. | HasPendingApprovalAsync no basta. |
| P-14 | Decisión con fecha, anulada/desfavorable/desactualizada/desconocida | No asumir positiva; verificar documento/versión, vigencia y política. | Anulación con fecha, versión anterior, múltiples aprobadores y fallo de lectura. | Códigos/agregación y referencia verificable dependen de 01 y escritores. |
| P-15 | Candidato previo de formato | Preselección solo si sigue autorizado y la decisión es inequívoca. | Revocado no seleccionado; múltiples candidatos requieren elección; cero bloquea. | No usar certificado default para escoger persona. |
| P-16 | Catálogo `ra_tipo_respuesta.estado=1` | Tipos reales; ausencia no equivale a error ni permite fabricar opciones. | Vacío exitoso vs fallo de Dapper. | QueryOptions inspeccionado; fallo actual devuelve []. |

Cada política pública debe representar valor inicial, aplicabilidad, obligatoriedad, posibilidad de edición y razón funcional conforme a 01. No asignar valores públicos definitivos a filas cuya equivalencia sigue pendiente. La confirmación está deshabilitada en esta entrega para todas las filas.

## Cierre necesario de B-02

Lecturas de esquema/catálogos y escritores en entorno autorizado, sin consultas de escritura: dominio válido de canal/modalidad, configuración real de firma opcional si existe, solicitudes/decisiones/vigencia/versiones y relación de plantilla/destinatario. Registrar resultado sanitizado y fuentes; no copiar datos personales. No inventar columnas o aprobar migraciones para evitar esta verificación.
