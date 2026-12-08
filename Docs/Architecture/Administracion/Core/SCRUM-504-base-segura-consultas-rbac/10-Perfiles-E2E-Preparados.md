# Perfiles y preparación E2E de SCRUM-504

Se reutilizaron tres identidades y credenciales locales privadas. `Tools/e2e-agent/config.scrum504.local.json` está ignorado por Git; la configuración base y las contraseñas se conservaron. El contexto comprobado es empresa 2, módulo 12, nombre GESTOR y alias DA. El host dedicado arrancó en Production tras una entrega local administrada verificada.

| Perfil del runner | Usuario | Estado observado |
|---|---|---|
| rbacAdministrador | 141 | Login válido; doce permisos ADM exactos; consultas y auditoría disponibles. |
| rbacConsulta | 140 | Login válido; dos perfiles E2E activos; ADM_MENU_VER y ADM_RBAC_CONSULTAR; auditoría denegada. |
| rbacSinCapacidades | 136 | Login válido tras ampliar únicamente la vigencia hasta 2026-12-09; cero perfiles RBAC y ocho consultas denegadas con 403. |

El bootstrap canónico mantiene cuatro capacidades reservadas y el perfil ADMIN_SEGURIDAD_RBAC. Se aplicaron el esquema compartido (dos tablas y una vista) y el fixture lector: dos perfiles, tres enlaces a permisos y dos membresías para 140. El ensayo del lector se revirtió antes de confirmar el lote y verificarlo desde una conexión nueva. El usuario 136 no recibió asignaciones. No se concedieron las cinco capacidades de escritura futuras. Evidencia: [preparación aplicada](evidencias/preparacion-e2e-real.json).

`Sql/04-fixture-perfiles-e2e-ensayo.sql` conserva ROLLBACK y parámetros del lote original. Su cabecera «PREPARADO, NO APLICADO» identifica la revisión previa al lote; no describe el estado actual. No repetirlo sobre el destino instalado: sus precondiciones rechazan perfiles ya presentes. El DDL implica commit y no se presenta como reversible por ROLLBACK.

La configuración privada pasó a `preparacionEstado=lista` tras verificar esquema y host. La ejecución inicial de 44 pasos se conserva como histórica. Tras autorizar el usuario continuar con la ampliación propuesta, se cambió únicamente Fecha_Limite_Acceso de 136, de 2026-12-06 a 2026-12-09, y se verificó desde una conexión nueva. Pasaron los 71 pasos completos con tres logins reales, tanto por CLI como por la entrada node:test habilitada. La ampliación caduca en la fecha indicada; no es indefinida. Evidencias: [vigencia aplicada](evidencias/vigencia-identidad-negativa.json) y [matriz completa](evidencias/e2e-login-real-completo.json). Por separado pasaron 16 casos HTTP 401 y la transición controlada con JWT previo; el enlace lector temporalmente desactivado quedó restaurado. Ver [ejecución y límites](11-Ejecucion-E2E-Real.md).

La compatibilidad del backend se verificó adicionalmente con sus doce pruebas de integración en una base sintética separada del mismo servidor MySQL 5.1.37-community y MySql.Data 9.5/DapperCrudEngine. La base de prueba se eliminó tras validar su propietario; no se ejecutaron esos casos mutantes contra docuarchi.
