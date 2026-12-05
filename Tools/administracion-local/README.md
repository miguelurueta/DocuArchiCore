Corrección vigente de collations: validaciones binarias y conteo de comprobaciones completadas antes de aplicar. Regenerar paquetes anteriores y verificar estado tras un error. [Incidente, operación y evidencia](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-collations/README.md).

SQL compacto vigente: comprobaciones por tabla y una acumulación por condición. Conserva la operación autónoma. [Medición y evidencia del incremento](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-compacto/README.md).

# SQL autónomo — actualización de operación

Cada SQL es autónomo y puede ejecutarse en una conexión distinta. Configure responsable y destinatario en el bloque editable del archivo que va a ejecutar. 00-prevalidacion.sql es un diagnóstico opcional y cierra su transacción. Elija 02-ensayo.sql para revertir (ROLLBACK) o 02-aplicacion.sql para guardar (COMMIT): cada alternativa inicia su transacción y vuelve a validar; no requiere ejecutar ni repetir 00. Ejecute el archivo completo en una conexión dedicada sin transacciones pendientes, con parada al primer error; si falla, ejecute ROLLBACK y no continúe hasta COMMIT. 03-verificacion.sql tiene su propio bloque de personas: use los valores aplicados. Regenerar paquetes anteriores; no mezclar fragmentos de distintos paquetes.

[Documentación y evidencia propias](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-autonomo/README.md).

# Asistente local de Administración

Manual de usuario: abrir [ayuda-perfiles.html](ayuda-perfiles.html) o usar **Abrir manual paso a paso de menús y perfiles** en la ventana. La ayuda permanece visible debajo de cada campo del recorrido **Plantillas de menús reutilizables**, con ejemplos y enlaces al mismo contenido del manual. Incluye un ejemplo para construir el perfil de consulta OCR. El HTML funciona sin servidor conservando `ayuda-campos.js` en su misma carpeta; admite impresión/PDF desde el navegador. [Documentación de este incremento](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ayuda-visible-perfiles/README.md).

El manual incluye [Permisos: reglas y ejemplos](ayuda-perfiles.html#politica-visibilidad): once reglas de visibilidad, un ejemplo para cada una y los límites detectados de padres ocultos/ciclos. También está enlazado desde Definición. [Revisión documental y evidencia](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-politica-visibilidad-menu/README.md).

Para entender las relaciones, comienza con [Usuario → Perfil → Permisos → Nodos](ayuda-perfiles.html#guia-relaciones). Sigue un único ejemplo con Ana/Luis, tablas nodo–permiso/perfil–permiso/usuario–perfil, resultados visibles y correspondencia con el constructor actual. [Revisión de esta consolidación](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-guia-relaciones-rbac/README.md).

El ejemplo también identifica [las siete tablas y cuándo pueden cambiar](ayuda-perfiles.html#guia-tablas-afectadas), con una matriz para omitir/crear/reutilizar perfiles y asignación de prueba. `remit_dest_interno` se consulta sin modificar usuarios. [Evidencia de esta ampliación](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-tablas-ejemplo-administracion/README.md).

Incluye [diagrama de integridad](ayuda-perfiles.html#guia-integridad) y [orden real de escritura](ayuda-perfiles.html#guia-orden-escritura). El diagrama distingue seis FK funcionales, ocho de auditoría y la relación lógica IdPadre, contrastadas con metadatos de la base configurada. [Fuente, alcance y evidencia](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-integridad-orden-escritura/README.md).

Para ampliar un grupo existente, en **Agregar una opción personalizada** elija **Instalación para consultar ubicaciones**, pulse **Consultar grupos de la base de datos** y seleccione su ubicación por nombre. Se completa el código padre y se muestran sus opciones; los grupos nuevos de la definición también están disponibles. La conexión elegida se conserva y se reconsulta en Destino. [Documentación del selector y pruebas](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-selector-padre-destino/README.md).

**Definición del perfil** incluye **No incluir perfil**, predeterminado para plantillas sin perfiles; permite preparar solamente menú y permisos de navegación. Crear/reutilizar requiere pulsar Incluir perfil. Elegir ninguno después retira todos los perfiles de la propuesta y limpia asignación de prueba pendiente, sin revocar registros de la base. Importar conserva perfiles declarados. [Documentación y pruebas de perfil opcional](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-perfil-opcional-explicito/README.md).

Herramienta independiente de la API: HTML/CSS/JavaScript nativo servido por
Windows PowerShell 5.1 x64. No utiliza React, Node, DI, ProjectReference ni
bin/obj de la API. La carpeta está excluida de build/publish del proyecto raíz.

El servidor consulta MySQL con una cuenta **SELECT** y prepara archivos SQL y
un reporte HTML. El DBA revisa y ejecuta los archivos manualmente. No existe
endpoint para aplicar SQL ni se crean/reparan tablas al iniciar.

Excepción autorizada por el usuario: se admite root local con opt-in por conexión
(`allowPrivilegedLocalAccount` y `privilegedAccountAuthorization`). Sin ese opt-in
la cuenta con escritura se rechaza. Las operaciones siguen limitadas al catálogo
SELECT, y los metadatos no presentan root como cuenta de solo lectura.
La variable de credencial se busca en el proceso y después en el usuario Windows.

## Preparación por el responsable del ambiente

1. Provisionar un MySql.Data compatible y aprobado, fuera de bin/obj productivos.
2. Copiar `config/conexiones.example.json` a `config/conexiones.local.json`.
3. Completar path/hash/versión del proveedor, runtime y versiones de MySQL
   realmente probadas, junto con la referencia de aprobación.
4. Completar host/base esperados, referencia de aislamiento físico y nombre de
   variable de entorno de la credencial SELECT. No poner la credencial en JSON.
5. Establecer la variable en la sesión del operador por el mecanismo autorizado.
   No pasar contraseñas como argumentos ni versionar los archivos locales.

```powershell
powershell.exe -NoProfile -File .\Tools\administracion-local\iniciar-asistente.ps1
```

El iniciador proporciona la URL local con un secreto de arranque de un uso.
Abrirla en Chrome/Edge. `-AbrirNavegador` permite apertura explícita. Para otro
puerto usar `-Puerto 8766`. Cerrar con Ctrl+C; no se cambian firewall ni URL ACL.
El secreto de arranque no se debe copiar a reportes ni publicar en capturas.

Solo se usan conexiones preconfiguradas con aislamiento demostrado. Una base
compartida sin ámbito comprobable queda bloqueada. Tener un login escrito en el
formulario no equivale a autenticar a esa persona en el producto.

## Documentación propia

[Índice técnico](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-asistente-html-powershell/00-Indice.md).
El SCRUM está pendiente de asignación; no se reutiliza SCRUM-453. Antecedentes:
[manual RBAC](../../Docs/Architecture/Administracion/Core/MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md)
y [OpenSpec](../../openspec/changes/asistente-local-administracion-html-powershell/README.md).

## Verificación de desarrollo

`tests/aceptacion.mjs` provisiona un MySQL Docker exclusivo, inicia el servidor
PowerShell con cuenta SELECT y aplica los paquetes mediante otro cliente DBA.
Node/Docker/Playwright solo se utilizan para QA. La matriz probada y sus hashes
están en la carpeta documental propia; no se declaran aprobados otros runtimes,
proveedores o motores por tener un archivo de configuración válido.

Ver [pruebas y límites](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-asistente-html-powershell/03-Pruebas.md)
para reproducir HTTP Production, SQL, navegador, exportación y exclusión SDK.

## Menús reutilizables

El paquete vigente contiene seis archivos (templateVersion4). Configure personas en cada SQL.00 es diagnóstico opcional cerrado; ejecute directamente02-ensayo o02-aplicacion, cada uno con transacción y validación propias.03 declara sus personas. Puede usar conexiones distintas; no mezcle fragmentos ni use una conexión con transacciones pendientes. [Operación y evidencia](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-autonomo/README.md).

El SQL nuevo limita sus precondiciones a la operación y dependencias; actividad ajena al alcance no bloquea exportación. Conserva ensayo ROLLBACK y aplicación manual DBA. Ver [alcance acotado, mediciones y límites](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-sql-alcance-acotado/README.md).

Los menús nuevos usan `AUTO_INCREMENT`: no se solicitan IDs ni reservas DBA.
Padres, hijos y permisos se relacionan por `ValueNode` dentro del SQL generado.
Ver el [procedimiento vigente y sus pruebas](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-menus-auto-increment/README.md).

La entrada principal permite definir/importar/exportar catálogos y preparar cada destino sin destinatario. [Manual de la extensión](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-plantillas-portables-rbac/README.md). Las conexiones pueden declarar purpose=test/deployment; ausencia=deployment. Solo test local aislado admite asignación opcional y desactivada por defecto. No se cambia automáticamente la configuración privada. La API productiva BE-04 corresponde a otro ticket.
## Extensión integrada Perfiles y permisos

En Plantillas, los modos **Crear o conservar equivalente** y **Reutilizar perfil existente** ofrecen instalación de consulta, búsqueda y selección por nombre/código/estado. Elegir completa código/nombre/descripción como borrador; Incluir perfil lo declara y el destino final revalida. No se presume equivalencia por aparecer en la lista ni se asignan personas. [Selector y evidencia](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-selector-perfil-existente/README.md).

Si hay casillas marcadas sin preparar su acción, ambos accesos a revisión bloquean el avance y explican qué falta. El resumen ofrece el botón de lote correspondiente; no convierte selecciones en cambios automáticamente. Ver [corrección y evidencia del caso](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-seleccion-permisos-sin-preparar/README.md).

La administración utiliza vistas **Asignados / Disponibles para agregar / Retirados / Cambios pendientes**, búsqueda y módulo, páginas de25, casillas y acciones por lote. Seleccionar no prepara cambios; el resumen persistente muestra propuesta sin aplicar y límite100. Buscar/paginar conserva cambios y Deshacer retira una acción. Ver [incremento UX y sus evidencias](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-ux-permisos-perfil/README.md).

En Área de trabajo está disponible **Perfiles y permisos**: crear un perfil sin menús, elegir permisos existentes o agregar/quitar/reactivar sus relaciones. Reutiliza este iniciador, sesión, conexiones, revisión y paquetes; no requiere otra aplicación ni una API productiva. Para cambios reales de relación, el DBA debe revisar/provisionar previamente el DDL de auditoría propuesto; la herramienta solo lo comprueba y no instala tablas. Perfil vacío no requiere eventos ficticios. Ver [documentación propia](../../Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-perfiles-independientes/README.md) y la sección del manual `ayuda-perfiles.html#perfiles-independientes`.

