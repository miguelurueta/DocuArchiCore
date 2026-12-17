# Plan concreto de asignación, login y revocación — SCRUM-509

Estado al 2026-12-16: catálogo y concesiones SQL a ADMINISTRADOR aplicados y comprobados desde conexiones independientes. La cadena E2E-A quedó ejecutada y aprobada: [6 escenarios, 98 HTTP y limpieza auditada](../Evidencias/E2E/A/scrum509-e2ea-a3698b57483d4b7c/README.md); este plan acota su ejecución a un perfil y un scope propios, sin DDL ni procesamiento documental.

La [consulta RBAC](../Evidencias/Preflight/rbac-plan.json) identifica al actor administrativo 141 como miembro de ADMINISTRADOR y ADMIN_SEGURIDAD_RBAC, con las capacidades actuales de consulta, asignación, revocación, gestión de perfiles y asignación de usuarios. La destinataria 136 no tiene membresías activas; su relación histórica con el perfil 9 está inactiva. El usuario 140 pertenece a los dos perfiles E2E_RBAC_CONSULTA_A/B y no participa en este plan.

Las credenciales de 141 y 136 ya están disponibles en configuración privada y sus logins HTTP normales se comprobaron en el diagnóstico existente. No se publican contraseñas ni JWT. Por instrucción del usuario se registraron CONSULTAR/CONFIGURAR/OPERAR (IDs 23/24/25) y se concedieron al perfil ADMINISTRADOR (ID 1), cuyo miembro activo observado es 141. [Entradas, salidas y persistencia SQL](../Evidencias/Sql/Aplicacion-Docuarchi-20261216T211914Z-concesiones/RESUMEN.md). Estas concesiones permanentes no se revocan como parte de la limpieza del E2E.

| Elemento | Intervención propuesta |
|---|---|
| Base | docuarchi, MySQL local 5.1.37, puerto 3306; comprobar nuevamente esquema y estados antes de escribir. |
| Prerrequisito | Política y auditoría existentes compatibles. Esta fase de login/política/pausa no consume ra_docproc_storage_admin_operation y no crea tablas. La tabla de SCRUM-453 continúa siendo un prerrequisito separado para retry/backfill/resume. |
| Catálogo | Ya aplicado en docuarchi con actor 141; no volver a registrar ni ampliar concesiones permanentes durante la prueba. |
| Perfil propio | Crear por API un único código E2E509_STORAGE_<sufijo de ejecución>, inicialmente inactivo. Activarlo, asignarlo a 136 y registrar todos los IDs/códigos/correlaciones. No modificar perfiles reservados ni la relación histórica inactiva de 136. |
| Concesiones | Asignar/revocar los tres permisos nuevos mediante las APIs RBAC con motivo, estado esperado e Idempotency-Key; ejercer cada capacidad por separado y las tres combinadas. |
| Configuración de prueba | Host propio Production con las mismas fuentes de identidad y RBAC de docuarchi. BaseScopes de DA se define solo en el entorno de ese proceso como scrum509-rbac-<sufijo>. Workers y dispatcher deshabilitados. No editar los appsettings ni la configuración del proceso de Visual Studio. |
| Gabinete | CORRESPO, únicamente para seleccionar la política del scope nuevo. No enviar IDs de documentos, texto ni archivos. La política base del scope se mantiene ausente y el override propio se restaura a inherit/sin pausa. |
| Datos de procesamiento | GET/PUT policy y PUT pause exclusivamente del nuevo scope identificable. No crear operaciones durables, modificar documentos, ejecutar extracción ni backfill; los recorridos completos con proveedores reales ya están acreditados en E2E-R aislado. |

Cadena a comprobar: asignación API → nuevo login normal de 136 → claims reales emitidos → GET policy/PUT policy/PUT pause según capacidad → persistencia y auditoría → revocación API → rechazo con nuevo login. Conservar en memoria el JWT anterior y comprobar su vigencia documentada; no sustituirlo por el token recién emitido al comparar resultados. La cuenta 136 no recibe capacidades por SQL ni por membresías de perfiles reservados.

Autorización recibida del usuario: «autorizado», en respuesta al plan concreto. Alcance ejecutado: crear/activar el perfil propio, asociarlo temporalmente a 136, asignar/revocar sus capacidades mediante API y guardar política/pausa solo en el nuevo scope. La nueva autorización cubrió este ensayo; las dos aplicaciones SQL permanecen como antecedente separado. No se modifica la política de scopes existentes ni la relación histórica inactiva del perfil 9.

La matriz debe distinguir denegación por capacidad de rechazos posteriores por inexistencia o estado de un recurso. Un 404/409/500 posterior a la guarda no se presentará como ejecución de negocio aprobada. Se registrarán por separado las mutaciones de política/pausa admitidas y las rutas cuyo recurso durable apto no esté disponible; la prueba de extracción/retry real corresponde a los once casos E2E-R conservados.

Para el ensayo de reversión concurrente se usarán dos solicitudes reales del operador sobre la concesión del perfil propio: observar estado, cambiarlo desde la segunda solicitud y enviar la reversión con el estado esperado anterior. Debe obtenerse conflicto sin sobrescribir el estado ni borrar la auditoría. Esta simulación se limita a los recursos de la ejecución.

Restauración: revocar las concesiones creadas, revocar la membresía propia y desactivar el perfil mediante las APIs. Preservar sus filas y auditoría inactivas. El override CORRESPO del nuevo scope quedará en inherit y sin pausa si la revisión vigente sigue siendo la de esta ejecución; se conserva su fila y auditoría. No se promete recuperar ausencia de filas mediante borrados. El catálogo y las concesiones permanentes a ADMINISTRADOR permanecen instalados. Cualquier cambio concurrente ajeno suspende la restauración correspondiente y se registra.

Guardar snapshots antes/después desde conexiones independientes, JSON de entrada/salida saneado, HTTP/status/correlación, IDs, revisiones, evidencia de conflictos y hashes de fuentes/binarios. Verificar que las filas preexistentes y las membresías/permisos ajenos no cambien. Estas pruebas no acreditan por sí solas el E2E-D sobre documentos de negocio; su selección y condiciones se mantienen en [Plan-Datos-Existentes](Plan-Datos-Existentes.md).
