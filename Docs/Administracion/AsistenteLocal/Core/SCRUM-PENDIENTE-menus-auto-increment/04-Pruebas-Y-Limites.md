# Pruebas y límites

Comandos realmente ejecutados y resultados/hashes vigentes se registran en evidencias/revision-local.json. Las ejecuciones iniciales que detectaron incompatibilidades del fixture no se usan como PASS; se corrigió el fixture y se volvió a ejecutar.

## Matriz

| Comando | Alcance |
|---|---|
| powershell.exe -NoProfile -ExecutionPolicy Bypass -File Tools/administracion-local/tests/plantillas-componentes.ps1 | 28 casos: plan sin reservas aplicable, INSERT sin PK, rechazo manual, relaciones, perfiles, topología, charset y límites |
| node Tools/administracion-local/tests/aceptacion.mjs | MySQL Docker 5.7.44, DDL real, regresión de recorridos/seguridad, SQL aplicado solo al fixture; portabilidad y navegador habilitados por ASISTENTE_QA_PORTABILIDAD=1 y ASISTENTE_QA_PLAYWRIGHT/CHROME |
| node Tools/administracion-local/tests/bloqueo-sql.mjs | Navegador/HTTP reales con snapshot sintético; exportación sin reservas, confirmaciones, cuatro archivos/descarga, ROLLBACK; no aplicación de SQL |
| node Tools/administracion-local/tests/validacion-campos.mjs | Campos vigentes y ausencia de reservas; validación/CSRF reales, catálogo/envío de planes interceptados solo en navegador |
| node Tools/administracion-local/tests/recuperacion-sesion.mjs | Recarga/dos instancias/CSRF/expiración, sin DB |
| node Tools/administracion-local/tests/errores-portables-http.mjs | Ocho causas serializadas Production con correlación y sanitización, result-failure y secundaria |
| node Tools/administracion-local/tests/errores-http.mjs | Cuatro causas de ruta previa Production |
| node Tools/administracion-local/tests/componentes.mjs | Sintaxis, diagnóstico/causas en memoria y exportación atómica |
| node Tools/administracion-local/tests/ayudas-campos.mjs | Ayudas actuales sin controles retirados, teclado, 320px y esquema oscuro |

El fixture original usaba ra_menu_principal sin AUTO_INCREMENT ni UNIQUE. Ahora tests/fixtures/ra-menu-principal.sql reproduce el DDL completo aportado. El bootstrap RBAC usado exclusivamente en Docker ajusta el tipo de FK a unsigned, igual al PK real. Los ensayos prueban consumo de contador al ROLLBACK, replay sin duplicados/auditoría alterada, destino B con contador distinto, padre/hijo por código y topología inversa alfabética, conflictos y guards que rechazan esquema sin auto o sin índice único. Ningún DSN/usuario real se usa en esas pruebas.

## Normas y límites

ERR-01..08: aplican al contrato local ampliado y validación de esquema. Revisión de consumidor/código precede aprobación; no se declara cumplimiento por compilación/OpenSpec. apiErrorReview contiene exactamente ocho entradas con explicaciones y referencias hash. Envelope, códigos/estados y message conservados; cambios deliberados de entradas manuales documentados.

LEG-01..08 C#: no aplica, no hay C# productivo nuevo/modificado. Funciones PS afectadas conservan nombres españoles y SYNOPSIS útil; la revisión semántica contrasta entradas, retornos y efectos. DOC-01..08: contraste manual incremental PS/JS, inventario/diagramas/casos/contrato y evidencia vigente. No se adopta una certificación Roslyn inexistente para este stack. Se registra comando/resultado/alcance y hashes; hashes no demuestran fidelidad total del comportamiento.

No se ejecuta DML sobre bases reales ni se hace commit/merge/publicación. MySQL probado: 5.7.44; no certifica otras versiones/motores. Los IDs generados pueden tener huecos y diferir entre destinos. El aislamiento/ventana DBA y detenerse ante error siguen siendo requisitos del procedimiento SQL. ROLLBACK de ensayo no se convierte en aplicación mediante COMMIT posterior. Guard 0 significa rechazo aunque el cliente no emita excepción.

Las pruebas de navegador con snapshot simulado no certifican SQL: ese comportamiento se comprueba por separado en Docker. Verificación coincidente comprueba registros, no login/React/autorización de negocio. Planes/sesiones antiguos no se migran; se inicia proceso nuevo para cargar módulos actualizados. Evidencias anteriores permanecen históricas; esta implementación usa sus propios resultados actuales.
