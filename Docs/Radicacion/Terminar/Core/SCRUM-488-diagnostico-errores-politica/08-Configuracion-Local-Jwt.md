# Arranque local JWT — IDX10703

El usuario reportó `SymmetricSecurityKey` con longitud cero al ejecutar la API desde Visual Studio. Los appsettings de API tenían `Jwt:Key` vacía. El runner real previo configuraba una clave efímera en su host propio; ese PASS no configuraba el proceso iniciado por Visual Studio.

Se habilitó User Secrets en `DocuArchi.Api.csproj` y se guardaron `Jwt:Key`, `Jwt:Issuer` y `Jwt:Audience` en el almacén privado del usuario, fuera del repositorio. La clave local se genera criptográficamente y se conserva entre arranques. Los valores existentes de issuer/audience se mantienen. No se escribieron secretos en appsettings ni launchSettings; se verificó que appsettings y csproj.user no cambiaron durante esta corrección.

El perfil de Visual Studio `http`/`https` ya declara Development. `WebApplication.CreateBuilder` carga automáticamente User Secrets en ese entorno. Detener la ejecución y volver a iniciar con F5 recompila la API con su UserSecretsId y carga la configuración local. Este ajuste no configuraba Production; su corrección posterior queda en [Configuración Production](09-Configuracion-Production.md). No hay clave predeterminada ni fallback automático en código.

Se compiló en una carpeta separada para no reemplazar los binarios que pudiera tener abiertos Visual Studio. La comprobación inició el Program real de API sobre Kestrel en Development, sin reemplazar `Jwt:Key` en el harness, materializó las opciones JWT y comprobó HTTP 401 sin token. Se desactivaron únicamente jobs ajenos a esta comprobación y no se consultaron documentos. [Resultado sanitizado](evidencias/jwt-local-desarrollo.json).

No se cambió el código de autenticación ni el contrato HTTP. El secreto es propio de esta estación y no se versiona. Este ajuste cambia el proyecto API y requiere actualizar su commit/manifiesto/checkpoint antes de la entrega final SCRUM-488; no acredita las modalidades live todavía pendientes.

## Continuación: listado de empresas desde React

El usuario reportó «No se encontraron empresas» con `VITE_API_URL=/` y proxy a `http://localhost:5022`. Se inspeccionó vite.config.ts: usa VITE_API_PROXY_TARGET; la variante TARGETR no participa. La ruta real es GET `/api/accout/SolicitaEstructuraEmpresa`.

La API tenía vacías las tres conexiones MySQL; las conexiones operativas existían en el appsettings.Development.json local de Core, que usaba el harness anterior. El controlador devuelve el mismo mensaje tanto ante ausencia de filas como cuando el repositorio falla y entrega Data nula; ese texto no demuestra que la tabla esté vacía. No se modificó ese contrato histórico.

Se completó el almacén User Secrets de la API únicamente para conexiones MySQL vacías, conservando cualquier conexión API no vacía y los secretos JWT. Se usaron los valores locales existentes de Core; no se versionaron ni mostraron credenciales. Los appsettings de ambos repositorios y la configuración React quedaron intactos.

Al inicio, localhost:5022 rechazaba la conexión (10061) y Vite:5173 respondía 500. Se inició temporalmente el Program real en Development sobre Kestrel:5022, con jobs de mantenimiento desactivados, y se comprobó 200 con una empresa tanto directamente como mediante Vite:5173. El servidor de verificación se cerró al terminar; para usar la pantalla, la API habitual debe permanecer ejecutándose con F5 en localhost:5022. [Resultado sanitizado](evidencias/empresas-local-desarrollo.json).

## Incidente posterior: proxy React a un puerto sin API

Después de preparar la publicación Production, el usuario reportó «Error inesperado al procesar la solicitud» desde React en http://localhost:5173/. Se encontró `VITE_API_PROXY_TARGET=https://localhost:7101` en el .env de React. La conexión directa a ese puerto falló con curl 7 (conexión rechazada), mientras el endpoint de empresas real en http://localhost:5022 respondía 200. La misma petición a través de Vite devolvía 500. El notificador React usa ese texto genérico cuando la respuesta no contiene un mensaje utilizable; el texto por sí solo no identifica una excepción del backend.

Se respaldó .env en .tmp y se cambió únicamente `VITE_API_PROXY_TARGET` a `http://localhost:5022`. Se conservaron VITE_API_URL, la variante TARGETR y los demás ajustes. Vite recogió el cambio: la comprobación posterior obtuvo HTTP 200 y una empresa real tanto en 5022 como a través de 5173. No se inició otro backend ni se modificaron IIS, Production o las bases. [Evidencia sanitizada](evidencias/proxy-react-local-corregido.json). Esta corrección acredita la ruta consultada; no certifica todos los módulos de React.
