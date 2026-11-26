# Revisión estática de permisos de firma — SCRUM-503

Fecha: 2026-11-25. Solicitada por el usuario: «pero en la exploracion creo que estan los permisos revisa quirutucamente».

Se contrastó la exploración con los builders modernos, la evidencia histórica de esquema y los llamadores del servicio VB. No se ejecutó firma, acceso a base de datos ni mutación de permisos. Esta revisión no equivale a pruebas runtime ni aprobación de una nueva política.

## Permisos ya acreditados

| Ámbito | Fuente | Consumo comprobado |
|---|---|---|
| Workflow | `permisos_usuario_workflow.FIRMA_DIGITAL_DOCUMENTO_WF` | `WorkflowClaimsBuilder` emite `wf.firma.digital`. El legado valida la sesión WF cuando `modulo_funcion=1`. |
| Gestión Documental / Producción | `remit_dest_interno_perfil_produccion.FIRMA_DIGITAL_DOCUMENTO_GD` | `GestionDocumentalClaimsBuilder` emite `gd.firma.digital`. El legado valida la sesión GD cuando `modulo_funcion=2`. |
| DocuArchi | `permisos_usuarios_gabinetes.FIRMA_DIGITAL_DOCUMENTO_DA` | Fuente histórica de esquema por usuario/gabinete; el legado valida la sesión DA cuando `modulo_funcion=3`. Su integración moderna conserva ese ámbito. |

La exploración ya recoge estas fuentes en sus líneas 335–345. En la línea 395 pide resolver la equivalencia RA/COR/MIG antes de agregar códigos/campos; su tabla de decisiones conserva Q-03 pendiente. Las familias `UTIL_VER_RA_*`, `UTIL_VER_COR_*` y `UTIL_VER_MIG_*` son de versiones, no concesiones de firma.

## Radicación: reutilización WF y divergencia entre recorridos

- [Radicación simplificada](<D:/imagenesda/GestorDocumental/js/RadicadorSimplificado/Web_form_radicacion_simpilificada.js:348>) envía `module="1"` al componente de firma.
- [Radicación entrante individual](<D:/imagenesda/GestorDocumental/js/radicacion/WebFormRadicacionEntrante.js:1677>) y [consulta individual](<D:/imagenesda/GestorDocumental/js/radicacion/WebFormConsultaRadicacion.js:916>) también envían `1`.
- [Componente compartido](<D:/imagenesda/GestorDocumental/js/java_general/JS_firma_digital.js:245>) transmite ese valor como `modulo_funcion` al servicio.
- [WebServiceFirmaDigital](<D:/imagenesda/GestorDocumental/webservice/WebServiceFirmaDigital.asmx.vb:48>) comprueba `FIRMA_DIGITAL_DOCUMENTO_WF` para `1`. Esto acredita una reutilización WF en estos recorridos RA; no acredita un permiso RA independiente.
- La firma múltiple de [entrante](<D:/imagenesda/GestorDocumental/js/radicacion/WebFormRadicacionEntrante.js:239>) y [consulta](<D:/imagenesda/GestorDocumental/js/radicacion/WebFormConsultaRadicacion.js:337>) envía `module="5"`. El servicio inspeccionado solo comprueba permisos para `1`, `2` y `3`. No copiar la ausencia de comprobación como concesión moderna ni certificar equivalencia entre firma individual y múltiple. No se ejecutó una explotación de este recorrido.

## Correspondencia: política de respuesta distinta del menú documental

La [política moderna de preparación](<D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PoliticaPreparacionRespuesta.cs:29>) distingue firma obligatoria por configuración de trámite y firma opcional sin autorización acreditada. El [repositorio](<D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/Core/Preparacion/PreparacionRespuestaRepository.cs:74>) obtiene `util_firma_digital_protocolo_respuesta` del tipo de trámite y lee por separado el último firmante.

Esta configuración acredita la exigencia de firmar la respuesta; no demuestra una concesión del actor para firmar cualquier archivo del listado. El checkbox legado «Certificar digitalmente el documento de respuesta» tampoco prueba por sí solo ese permiso. La resolución de acceso mediante Workflow no sustituye esta distinción.

## Migración

En los catálogos/builders modernos y llamadores de firma revisados no se localizó un permiso de firma MIG independiente ni una equivalencia verificable con WF/GD/DA. El modelo legado de migración contiene `ESTADO_FIRMA_DIGITAL`, que representa estado del documento, no autorización del actor. La ausencia se limita a las fuentes inspeccionadas; no certifica inexistencia global.

## Efecto sobre Q-03

Corregir la formulación demasiado amplia de que no hay permisos: existen fuentes WF/GD/DA y reutilización WF comprobada en firma individual RA. La decisión pendiente consiste en fijar su equivalencia y ámbito para el contrato moderno, resolver la divergencia múltiple RA y acreditar COR/MIG antes de conceder la acción. No excluir ni crear flags automáticamente. No se registra una respuesta del usuario para Q-03.
