# Traspaso de SCRUM-506

Alcance: R10/R11 asignar/reactivar y revocar permisos de perfiles. API, DTOs, Models, Repository y Services implementan las rutas homólogas Administracion/Seguridad/Rbac confirmadas por Jira; Core coordina fuentes, pruebas y documentación. Abstractions/Web/React quedan sin cambios.

Normas explícitas desde Core, que no se heredan por ubicación en repos hermanos:

- [AGENTS.md](../../../../../AGENTS.md).
- [ERR-01..08](../../../Core/REGLA-DIAGNOSTICO-ERRORES-API.md): contrato new_api, AppResponses real, código/mensaje/contexto seguro en Production, causa y cadena completas, resultados fallidos sin excepción, rollback secundario, sanitización antes de truncado y correlación con logs. Exigir código, aserciones y resultados ejecutados por requisito con SHA256 en architecture-review.json.apiErrorReview; un PASS textual o build no acepta comportamiento.
- [LEG-01..08](../../../Core/REGLA-LEGIBILIDAD-METODOS.md): verbos/objeto en español, Async, XML útil por método/firma/constructor, parámetros reales y retorno. Revisar significado y excepciones de compatibilidad por miembro/hash, sin renombrar historia intacta.
- [DOC-01..08](../../../Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): alcance/contexto/exclusiones, inventario Roslyn, cuatro diagramas, casos de uso y evidencia local vigente; no añadir tareas CI ni certificar runtime por correspondencia estructural.
- [Reglas backend](../../../../../openspec/context/OPSXJ_BACKEND_RULES.md); prevalece la composición modular AddAdministracion existente, sin registrar otra vez políticas ni dependencias en Program.cs.

Reutilizar SCRUM-504/505: contexto acreditado, autorización viva, unidad/cerrojo, registro durable y fábrica de errores. La familia perfil_permiso escribe adm_rbac_gestion_evento; adm_rbac_evento permanece histórico, según contrato compartido vigente de SCRUM-504. No repetir bootstrap ni DDL ni usar logs documentales con gabinete/ruta ficticios.

Preservar los tres archivos locales ajenos registrados en evidencias/contexto-repos-inicial.json. Ejecutar mutaciones exclusivamente en fixtures aislados. Tokens/credenciales no se incluyen en evidencias ni logs. Los commits concretos revisados figuran en [commits-implementacion.json](evidencias/commits-implementacion.json). Evidencia: [258 pruebas](evidencias/mysql51-resultados.json), [22 solicitudes con login real](evidencias/e2e-http-produccion.json), [DOC local](evidencias/documentacion-local.json), [LEG por miembro](evidencias/legibilidad-verificada.json) y [archivos ajenos preservados](evidencias/archivos-ajenos-preservados.json). La aceptación ERR por requisito y SHA256 está en [architecture-review.json](../../../../../openspec/changes/scrum-506-rbac-be-04-asignar-y-revocar-permisos-de/architecture-review.json). Estos commits son locales; no implica publicación ni merge.
