# Correspondencia con la maqueta de Administración

Referencia: [asistente-rbac-terminal.html](../../../../Architecture/Administracion/Core/Prototipos/asistente-rbac-terminal.html).
Implementación: `Tools/administracion-local/asistente.html`.

Se reutilizan los estilos de la maqueta, incorporados en el HTML autónomo. No se
requiere abrir el prototipo, cargar CSS externo ni iniciar React para usar la
herramienta. El prototipo conserva sus datos ficticios y su carácter histórico;
la implementación utiliza las conexiones y lecturas del servidor local.

| Elemento de referencia | Implementación real |
|---|---|
| Marco de terminal y cabecera PS | Mismos estilos, tipografía, colores y disposición |
| Barra lateral de etapas | Paso activo, etapas visitadas y navegación hacia atrás |
| Una pregunta por pantalla | Conexión, operación y preguntas condicionales por recorrido |
| Servidor y base visibles | Metadatos aprobados de GET /local/conexiones, sin DSN ni contraseña |
| Anterior y Continuar | Conservan respuestas; validan el paso antes de avanzar |
| Responsable y usuario | Búsqueda exacta real o ID conocido; validación final en backend |
| Ubicación propuesta | Árbol derivado del catálogo real y nombre introducido |
| Perfil compartido | Total real de usuarios afectados y confirmación de esa revisión |
| Pregunta de revocación | Aparece al consultar una relación revocada con el perfil elegido |
| Revisión | Resumen, árbol, diferencias, auditoría y advertencias del plan canónico |
| Pestañas de archivos | Resumen, Ensayo SQL, Verificación SQL y Manifiesto reales |
| Texto y SQL en vista previa | Datos tratados como texto; descarga del archivo seleccionado |
| Formato adaptable | Escritorio, 320 px, teclado y esquema de color claro/oscuro |
| Ayuda de cada campo | Resumen breve y explicación desplegable con propósito, instrucciones, omisión y condiciones |
| Guía para elegir operación | Cuándo usarla, qué prepara, qué revisar, resultado y comparación de los cuatro casos |
| Ayuda de los tipos de cambio | Explicación humana de los casos presentes y del estado del plan; detalle técnico separado para DBA |

El recorrido inicial de nuevo menú tiene once pasos. Un contenedor omite Ruta
React; una relación revocada agrega su pregunta. Verificar omite responsable,
motivo y propuestas de modificación. Las etapas se calculan a partir de las
respuestas, no de una lista visual independiente del contrato.

Cambiar respuestas invalida plan, confirmaciones y paquete visible; mantiene los
campos para volver a revisar. Un 409 conserva el borrador y muestra el RequestId.
Los botones se bloquean durante la solicitud y un clic repetido no duplica la
exportación. El archivo de ensayo mantiene ROLLBACK: la UI no ejecuta SQL.

Evidencia visual del fixture de aceptación:

- [Escritorio, primer paso](evidencias/interfaz-maqueta-escritorio.png).
- [Primer paso a 320 px](evidencias/interfaz-maqueta-320.png).
- [Revisión](evidencias/interfaz-maqueta-revision.png).
- [Esquema oscuro](evidencias/interfaz-maqueta-oscuro.png).
- [Ayudas detalladas de reservas](evidencias/ayudas-reservas-escritorio.png).
- [Ayudas de reservas a 320 px](evidencias/ayudas-reservas-320.png).
- [Guía de operaciones](evidencias/ayuda-casos-operacion.png).
- [Tipos de cambio a 320 px](evidencias/ayuda-tipos-cambio-320.png).

Las capturas muestran datos sintéticos de QA. El resultado y límites de la
ejecución real del servidor PowerShell/MySQL están en `evidencias/aceptacion.json`;
una captura por sí sola no acredita los recorridos ni el comportamiento del backend.
