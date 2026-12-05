# Operación del asistente local

SCRUM pendiente de asignación. Esta implementación es independiente de SCRUM-453.

## Preparación

Un responsable debe aprobar el DLL MySql.Data por versión y SHA256 y una versión
concreta del servidor MySQL. La combinación de aceptación se registra en
`evidencias/aceptacion.json`; no acredita otras versiones ni un servidor productivo.
El ejemplo de configuración no habilita una conexión por sí solo.

1. Disponer de Windows PowerShell 5.1 de 64 bits y un navegador Edge/Chrome.
2. Provisionar el DLL fuera de `bin/obj` de los proyectos productivos. No se descarga
   ni reemplaza automáticamente ningún proveedor. El doctor comprueba identidad,
   hash, versión del ensamblado y runtime antes de permitir lecturas.
3. Copiar `Tools/administracion-local/config/conexiones.example.json` a
   `conexiones.local.json` en la misma carpeta. Completar todas las referencias.
4. Solicitar una cuenta SELECT sin permisos de escritura ni GRANT OPTION. Debe
   poder leer el esquema administrativo y sus metadatos. No usar la cuenta DBA.
5. La referencia `isolationReference` debe acreditar una base física exclusiva de
   la organización. No declarar aislamiento por conocer solo el nombre del usuario.
   Una base compartida queda bloqueada: esta versión no tiene un filtro multiempresa.
6. El mecanismo autorizado de secretos entrega una cadena MySQL en la variable
   indicada por `secretEnvironmentVariable`. Debe coincidir con servidor y base
   configurados. Mantener las opciones TLS aprobadas en esa cadena. El iniciador no
   hereda las credenciales de la API ni cambia sus opciones TLS.
7. Ejecutar primero el doctor y después el iniciador:

```powershell
powershell.exe -NoProfile -File .\Tools\administracion-local\iniciar-asistente.ps1 -SoloDoctor
powershell.exe -NoProfile -File .\Tools\administracion-local\iniciar-asistente.ps1 -AbrirNavegador
```

Por indicación expresa del usuario, la conexión local puede reutilizar root.
La configuración privada debe declarar `allowPrivilegedLocalAccount: true` y
`privilegedAccountAuthorization` con la referencia de autorización. Solo se admite
para localhost/127.0.0.1/::1 y la identidad root comprobada por MySQL. Sin esta
excepción, las cuentas con escritura continúan bloqueadas. La variable de conexión
puede estar en el proceso o en las variables del usuario Windows; no contiene la
contraseña en el JSON. El asistente sigue ejecutando exclusivamente consultas.
Los metadatos informan `readOnly: false`, `queryOnly: true` y la autorización local,
y el plan/reporte muestran la excepción. No se crean cuentas ni se cambian grants.

Si la política corporativa exige firma, firmar los scripts según ese procedimiento.
El arnés de desarrollo usa `-ExecutionPolicy Bypass` exclusivamente en su proceso;
no cambia políticas del equipo. No es una instrucción para desactivar la política
corporativa del operador.

La URL contiene un secreto aleatorio de 256 bits en el fragmento. Caduca en 120
segundos y se usa una sola vez. El navegador lo elimina inmediatamente del historial;
la sesión conserva el CSRF en memoria y una cookie HttpOnly/SameSite Strict.
No copiar esa URL a capturas, tickets o chats. La sesión caduca tras 30 minutos de
inactividad. Para reiniciar, cerrar con Ctrl+C y ejecutar de nuevo el iniciador.
El puerto predeterminado es 8766; se puede elegir otro con `-Puerto`. Si está ocupado,
la herramienta termina. No registra URL ACL ni cambia reglas de firewall.

## Preguntas y resultado

La interfaz sigue la [maqueta terminal original](../../../../Architecture/Administracion/Core/Prototipos/asistente-rbac-terminal.html):
una pregunta por paso y etapas en la barra lateral. Continuar valida la pregunta;
Anterior y las etapas ya visitadas permiten volver conservando respuestas.
El primer paso muestra servidor/base y consulta los catálogos reales al avanzar.
Los logins de responsable y usuario se buscan exactamente; también se puede
indicar un ID conocido. La pregunta de reactivación aparece solo al comprobar
una relación revocada con el perfil seleccionado.

Revisar propuesta muestra resumen, árbol, cambios e impacto. Preparar paquete
abre las pestañas Resumen, Ensayo SQL, Verificación SQL y Manifiesto con los
archivos generados realmente. La descarga corresponde a la pestaña elegida.
Cambiar respuestas conserva los campos e invalida el plan anterior.

Cada campo editable tiene un resumen y el enlace **¿Qué significa y cómo lo
completo?**. Al abrirlo se explican su propósito, cómo rellenarlo, qué ocurre si
no se completa y las condiciones que debes considerar. Las ayudas se abren con
clic o con Tab/Enter; puedes leerlas y cerrarlas sin cambiar los valores.
También se explican el perfil fijo de OCR y sus permisos existentes/propuestos.
Las ayudas de reservas aclaran que escribir un ID no lo aparta en MySQL y que
un nodo nuevo sin reserva deja el paquete como borrador no aplicable.

En Operación, una guía visible explica **cuándo usar el caso seleccionado, qué
prepara, qué revisar y qué resultado obtendrás**. El enlace de comparación resume
las cuatro alternativas. La plantilla OCR informa también sus posibles cambios
de orden sobre Contexto Histórico y Terceros.

En Revisión, **¿Qué significa cada tipo de cambio y qué debo revisar?** explica
solo los tipos presentes en el plan: conservar, insertar, reordenar, reactivar,
mantener una revocación o verificar. El estado del plan se explica con palabras:
un borrador carece de los IDs necesarios para aplicar sus cambios; una propuesta
revisable está lista para revisión y exportación; verificar consulta datos.
La confirmación del usuario valida el objetivo y alcance de la propuesta. La
revisión técnica de los registros y del SQL corresponde al DBA.

| Recorrido | Información solicitada | Resultado |
|---|---|---|
| Nuevo menú | Conexión, usuario exacto/ID, operador, motivo, padre, tipo, nombre, ValueNode, ruta, icono, orden, reserva, permiso y perfil | Plan de nodo, permiso y relaciones completas |
| OCR completo | Usuario, operador, motivo y reservas para los dos nodos si aún no existen | Preset de Procesamiento documental/OCR y perfil ADMIN_MENU_CONSULTA |
| Asignar perfil | Perfil existente, usuario, operador, motivo y reactivación individual si procede | Solo propuesta de relación usuario/perfil |
| Verificar | Usuario y perfil existente | Lectura posterior; no exporta modificaciones |

El login se consulta exactamente, con un parámetro SQL. Cero coincidencias no
crea un usuario; varias coincidencias bloquean la elección. El ID pertenece a
`remit_dest_interno`. Escribir el ID del operador documenta la auditoría propuesta;
no autentica a ese operador en DocuArchi.

El padre debe ser un contenedor ADM activo bajo ADM-PR-00. Las rutas de pantalla
son internas bajo `/dashboard/administrador/`. Un contenedor no tiene ruta.
La reserva de IDs se obtiene del DBA y lleva referencia de aprobación. Sin ella se
puede exportar un borrador con SQL deshabilitado. Nunca se calcula MAX + 1.

Antes de exportar se revisan filas, árbol, datos existentes y diferencias. Al ampliar
un perfil se muestra el total real de usuarios activos, con una muestra máxima de
200 IDs. La confirmación pertenece a esa revisión, no a cualquier cambio futuro.
Una asignación revocada se mantiene revocada a menos que se solicite y confirme su
reactivación individual. No se desactiva el perfil global ni se borra la historia.

## Paquete y aplicación manual

La salida predeterminada es `%LOCALAPPDATA%\DocuArchi\AsistenteLocal\paquetes`.
El iniciador establece acceso exclusivo al usuario local en la carpeta. Elegir una
carpeta privada dedicada con `-Salida`; no una carpeta compartida o del servidor web.
La API HTTP no recibe rutas de archivos.

Cada exportación publica atómicamente una carpeta con:

| Archivo | Uso |
|---|---|
| 01-resumen.html | Reporte estático privado, abre sin servidor, con diferencias y antecedentes |
| 02-ensayo.sql | Script completo de ensayo, precondiciones y ROLLBACK final |
| 03-verificacion.sql | Consultas SELECT para comprobar los datos |
| manifiesto.json | Versión de plantilla, revisión, fingerprint y SHA256 de los tres archivos |

El hash del manifiesto se entrega en la respuesta de descarga, fuera del propio
manifiesto para evitar una dependencia circular. Un paquete no acredita aplicación.

El DBA conserva respaldo de las filas previas, confirma base/versión y reserva una
ventana sin cambios administrativos concurrentes. Las precondiciones protegen el
estado observado, pero no sustituyen esa coordinación. El cliente SQL debe detenerse
al primer error: nunca usar una opción equivalente a `--force`.

Ejecutar el ensayo completo. `precondiciones_ok = 0` implica que no se autoriza DML:
revisar el estado y regenerar el plan. El ensayo termina en ROLLBACK. Si el resultado
se aprueba, preparar una copia con COMMIT final y volver a ejecutar todo el script.
Un COMMIT posterior a un ROLLBACK ya ejecutado no guarda nada. Ante error, ROLLBACK
y detener la ejecución. Verificar desde otra conexión antes de declarar aplicación.

La repetición equivalente conserva IDs y auditoría existente. Restaurar una copia
previa exige SQL específico revisado por el DBA; no existe un botón de revertir
que elimine indiscriminadamente permisos o accesos anteriores.

## Verificación y límites

El asistente vuelve a consultar los datos y distingue `pendiente`, `coincidente` y
`divergente`. Un conflicto 409 conserva las respuestas del formulario y exige
preparar una revisión nueva. El plan vence en 15 minutos; las descargas pertenecen
a la sesión que exportó el paquete.

Los resultados no certifican login, JWT, menú HTTP, ruta React ni autorización API.
El usuario debe iniciar sesión de nuevo en Gestor Documental. Workflow/Contenedor
pueden excluir nodos ADM. Las APIs de almacenamiento conservan su autorización
`gd.manager.configuracion`; el asistente no concede ese permiso automáticamente.

Los errores muestran mensaje seguro y RequestId. Los logs locales incluyen ese
RequestId, etapa, operación, estado y duración; no registran SQL, DSN, contraseña,
login, motivo ni mensajes crudos del proveedor. No publicar paquetes reales o logs
con información operativa. Las capturas de aceptación usan únicamente el fixture.
