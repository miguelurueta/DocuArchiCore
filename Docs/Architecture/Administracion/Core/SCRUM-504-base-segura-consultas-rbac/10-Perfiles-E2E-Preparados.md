# Perfiles y preparación E2E de SCRUM-504

Se reutilizaron tres identidades y credenciales locales privadas. `Tools/e2e-agent/config.scrum504.local.json` está ignorado por Git; la configuración base y las contraseñas se conservaron. El contexto comprobado es empresa 2, módulo 12, nombre GESTOR y alias DA. El host dedicado arrancó en Production tras una entrega local administrada verificada.

| Perfil del runner | Usuario | Estado observado |
|---|---|---|
| rbacAdministrador | 141 | Login válido; doce permisos ADM exactos; consultas y auditoría disponibles. |
| rbacConsulta | 140 | Login válido; dos perfiles E2E activos; ADM_MENU_VER y ADM_RBAC_CONSULTAR; auditoría denegada. |
| rbacSinCapacidades | 136 | Persona activa, sin perfiles RBAC; login HTTP 400 porque el acceso venció el 2026-12-06. Vigencia conservada, decisión del usuario pendiente. |

El bootstrap canónico mantiene cuatro capacidades reservadas y el perfil ADMIN_SEGURIDAD_RBAC. Se aplicaron el esquema compartido (dos tablas y una vista) y el fixture lector: dos perfiles, tres enlaces a permisos y dos membresías para 140. El ensayo del lector se revirtió antes de confirmar el lote y verificarlo desde una conexión nueva. El usuario 136 no recibió asignaciones. No se concedieron las cinco capacidades de escritura futuras. Evidencia: [preparación aplicada](evidencias/preparacion-e2e-real.json).

`Sql/04-fixture-perfiles-e2e-ensayo.sql` conserva ROLLBACK y parámetros del lote original. Su cabecera «PREPARADO, NO APLICADO» identifica la revisión previa al lote; no describe el estado actual. No repetirlo sobre el destino instalado: sus precondiciones rechazan perfiles ya presentes. El DDL implica commit y no se presenta como reversible por ROLLBACK.

La configuración privada pasó a `preparacionEstado=lista` tras verificar esquema y host. La primera ejecución viva completó 44 pasos con administrador/lector y unión de perfiles, y se detuvo en el login vencido de 136. No se declara PASS integral. Por separado pasaron 16 casos HTTP 401 y la transición controlada con JWT previo; el enlace lector temporalmente desactivado quedó restaurado. Ver [ejecución y límites](11-Ejecucion-E2E-Real.md).

La compatibilidad del backend se verificó adicionalmente con sus doce pruebas de integración en una base sintética separada del mismo servidor MySQL 5.1.37-community y MySql.Data 9.5/DapperCrudEngine. La base de prueba se eliminó tras validar su propietario; no se ejecutaron esos casos mutantes contra docuarchi.
