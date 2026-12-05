# Manual: definir una vez, preparar por destino

## Inicio

Desde la raíz del coordinador:

```powershell
powershell.exe -NoProfile -ExecutionPolicy Bypass -File .\Tools\administracion-local\iniciar-asistente.ps1 -AbrirNavegador
```

La configuración privada y el proveedor aprobado siguen el [manual de la herramienta original](../SCRUM-PENDIENTE-asistente-html-powershell/01-Operacion.md). No agregar credenciales a las plantillas ni a los argumentos del navegador. El enlace de inicio contiene un secreto de un uso; no se copia a evidencia pública. Las conexiones se configuran en el equipo, no desde HTTP.

## 1. Definición reutilizable

La entrada predeterminada es **Plantillas de menús reutilizables**. El catálogo OCR incluido propone:

```text
Administrador                       (prerrequisito existente)
├── Contexto Histórico              (se conserva; orden declarado 20)
├── Terceros                        (se conserva; orden declarado 30)
│   └── Índice de homonimia          (se conserva)
└── Procesamiento documental        (se crea/reutiliza; orden 10)
    └── OCR de almacenamiento       (se crea/reutiliza; orden 10)
```

Puede descargar el catálogo sin consultar una DB. La autoría no requiere responsable ni destinatario; sí una sesión local válida para la validación del contenido.

Para otra opción, elegir **Un módulo nuevo**, cargar y abrir el constructor. Agregar nombre, código estable, padre, tipo, ruta interna, icono, orden y código del permiso de navegación. Repetir para más opciones; el motor usa colecciones y no necesita una rama especial por módulo. Los contenedores tienen ruta vacía. La raíz administrativa se provisiona por el SQL base; no se inventa automáticamente.

Un perfil es opcional. Incluirlo agrupa permisos pero no asigna personas. Definir un perfil permite crearlo o conservarlo si es equivalente; requerir exige que exista y conserva sus permisos adicionales con revisión. Para definiciones avanzadas se puede editar el JSON y validarlo antes de descargar. Los nombres/descripciones viajan con el archivo: no incluir datos personales o secretos.

**Validar y descargar JSON** genera el archivo portable normalizado. **Importar plantilla JSON** lee contenido elegido por el operador, no rutas del servidor. Se rechazan formatos futuros, campos desconocidos, claves duplicadas, ciclos, referencias ambiguas y tamaños excesivos. Un hash SHA256 identifica la definición; no es firma ni autorización.

## 2. Preparación en el destino

Seleccione **Preparar en un destino** y una conexión aprobada. No hay otra pregunta de ambiente. El asistente lee esquema y estado reales en esa base.

Buscar el login exacto del responsable o indicar un ID conocido de ese destino. La identidad debe existir. El responsable queda en creado_por/asignado_por donde esas tablas lo admiten; no es el login MySQL ni necesariamente un destinatario de permisos. Ingresar motivo para el informe privado.

Los nodos que falten muestran campos de **ID reservado** y **referencia DBA**. La reserva pertenece a este destino y no se exporta en la plantilla. No se calcula MAX+1. Si faltan reservas, puede revisar un borrador, pero el servidor bloquea su exportación SQL. Para códigos existentes equivalentes, reutiliza sus IDs reales; una reserva adicional es innecesaria y se rechaza. La condición de equivalencia incluye ruta, jerarquía y metadatos administrados: no sobrescribe discrepancias.

## 3. Asignación solo para prueba local

La conexión puede declarar purpose=test o purpose=deployment. La ausencia equivale a deployment. Para test también se exige host local y aislamiento dedicado ya aprobado. Localhost o root por sí solos no activan esta capacidad.

En una conexión test aparece **Asignar un usuario para probar**, desactivado por defecto. Para usarla debe existir un perfil en la plantilla, elegir su código y resolver un destinatario de esa base. Una asignación revocada permanece revocada salvo intención y confirmación explícitas. La UI no decide la autorización: el servidor también rechaza solicitudes directas fuera de test y revalida al exportar.

Los cambios de configuración se cargan al iniciar el asistente: editar el archivo de conexiones requiere reiniciarlo. El reinicio invalida los planes y sesiones previos; no se promete recarga automática de configuración. No cambiar purpose para habilitar una base real como «prueba» por conveniencia.

Sin asignación no se genera INSERT/UPDATE de adm_usuario_perfil. Con perfiles=[] tampoco se escriben adm_perfil ni adm_perfil_permiso. Crear navegación no concede permisos de las APIs OCR ni acredita login de React. Las asignaciones productivas requieren la API del ticket posterior.

## 4. Revisión y paquete

Revise destino, árbol final, acciones y permisos/perfiles. El árbol ya aplica los reordenamientos propuestos. Los cambios de un perfil compartido pueden afectar a sus miembros existentes sin que se elija un usuario nuevo; el informe muestra total y muestra máxima de 200, además de detalle por perfil y permisos adicionales.

Confirmar revisión, impacto compartido y reactivación cuando el plan lo exija. El plan vence a los 15 minutos y pertenece a la sesión. Si cambia el estado leído, regenerarlo; un conflicto 409 no se resuelve quitando guards del SQL ni reemplazando IDs globalmente.

El paquete conserva cuatro archivos: resumen HTML, ensayo SQL, verificación SQL y manifiesto. Añade módulo/versión, hash y alcance. La aplicación es manual del DBA: el ensayo termina en ROLLBACK; revisar una copia de aplicación con COMMIT final y repetir el archivo completo, deteniéndose al primer error. Un COMMIT después de un ensayo ya revertido no guarda cambios. precondiciones_ok=0 significa rechazo, aunque el cliente SQL no emita una excepción. Verificar desde otra conexión y desde el asistente.

La verificación distingue pendiente/coincidente/divergente y asignación no-solicitada. «Coincidente» confirma registros esperados, no autenticación, pantalla ni autorización de APIs. Los paquetes contienen auditoría privada: no versionar resultados reales con datos de personas.
