# Corrección de perfiles por procesador — tareas autorizadas

El usuario autorizó registrar e implementar la corrección después del fallo real documentado en24. Esta ampliación pertenece a9.8 de SCRUM-433 y conserva la evidencia previa como diagnóstico, sin convertirla en un positivo.

## Diseño y compatibilidad

Seleccionar el catálogo según el formato del documento: DOC y formatos Office existentes usan Office; PDF e imágenes conservan OCR. La clave profileKey de política sigue siendo una cadena opaca con selección explícita: las claves Office existentes serán admitidas también por administración. No reutilizar un perfil PDF para ejecutar DOC ni crear perfiles OCR ficticios. Una clave de familia incompatible produce rechazo controlado; no se ignora silenciosamente la selección administrativa.

La política, preparación inicial/backfill, confirmación y recuperación, despacho, bloqueo transaccional, cupo, creación/reintento del hijo y comparación de versión deben reconocer el perfil seleccionado. Mantener exactamente la identidad/versionado OCR existente. Añadir huella Office con dominio propio y campos de perfil/motor que afectan extracción, sin persistir otra copia del texto. La extracción Office usa el perfil explícito de la intención y no una selección automática distinta. Conservar jobs/snapshots/idempotencia ya confirmados.

No cambia el esquema de tablas ni se necesita DDL. Se reutilizan profile_key/profile_version/policy_snapshot existentes y los catálogos Office ya instalados. No cambiar identidad física de documento ni fabricar páginas Office. Un conjunto incompatible o incompleto nunca se declara ready; la aceptación multiarchivo continúa como requisito separado de9.8.

El contrato HTTP conserva DTO, rutas, claims, sobres y códigos. Amplía las claves de perfil válidas del recurso administrativo de política; exige regresión de sus respuestas serializadas, autorización, sanitización, causa/correlación y Production. No cambia la API online de contexto para disparar indexación.

## Traspaso explícito a repos hermanos

Aplicar AGENTS.md del coordinador, que no se hereda automáticamente, y estas normas:

- [LEG-01..08](../../../../../Architecture/Core/REGLA-LEGIBILIDAD-METODOS.md): métodos nuevos/modificados, interfaces y constructores con nombres españoles y XML útil, revisión semántica por miembro/hash; conservar únicamente nombres impuestos por contratos compatibles con justificación. Sin renombrar todo el histórico.
- [DOC-01..08/radiografia-v1](../../../../../Architecture/Core/REGLA-VALIDACION-DOCUMENTAL-LOCAL.md): actualizar inventario, funciones, diagramas y flujo textual contra la implementación, con evidencia local vigente; sin nuevas tareas de documentación en CI.
- [ERR-01..08](../../../../../Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md): ampliar la validación de política manteniendo estados/Code/UserMessage/RequestId, causa interna y sanitización; ejecutar contrato HTTP/Production y registrar evidencia por requisito en architecture-review.json.apiErrorReview. No aprobar por compilación o prompt-review.

Models: huella compatible de perfil Office. Repository: consultas Office exactas y bloqueo/versionado/cupo de su configuración con DapperCrudEngine+QueryOptions. Services: selección por formato, política y uso del mismo perfil en admisión/despacho/hijo. Api solo se modifica si la composición existente lo requiere. Core: tareas, pruebas, runners y documentación de este incremento en esta misma carpeta SCRUM-433, enlazando sus antecedentes431/432 y procesamiento común.

Validar build y regresión OCR/Office, límites/versionado/cancelación/perfiles inexistentes o desactivados, HTTP administrativo con login/permisos existentes y compatibilidad. Reutilizar la E2E509/433 con8019: admisión→workerOffice real→texto/referencias→índice→reutilización con política apagada. Conservar entradas/salidas, SQL antes/después, hashes y cleanup. No modificar originales, cuentas, asignaciones, perfiles ni ejecutar SQL de esquema. CI remota por repo con código y reconstrucción inmutable siguen siendo obligatorias antes de merge/cierre.

## Resultado implementado

Tareas10.1–10.9 completadas localmente. Build sin errores,604/0,LEG112 y E2E Office/OCR aprobados con SQL independiente. El prerrequisito Windows se comprobó con el mismo DOC: perfil largo182caracteres no produjo archivo aunque ExitCode=0; perfil corto80sí produjo DOCX. Conversor existente con proceso directo/consola, perfil temporal corto único y limpieza en finally. El límite de conversión sigue perteneciendo al worker. [Resultados, contratos y límites](26-Resultado-Perfiles-Office-Y-Regresion.md).
