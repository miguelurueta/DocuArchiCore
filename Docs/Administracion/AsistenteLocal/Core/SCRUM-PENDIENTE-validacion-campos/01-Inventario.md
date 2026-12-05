# Inventario incremental y casos

Todas las filas: repo DocuArchiCore, tipo función JS en `Tools/administracion-local/plantillas.js`, clase/interfaz no aplica. Tipos indicados son observados en el código JS, no declaraciones TypeScript. Fuentes de contexto: validadores existentes en Diagnostico.ps1, ConfiguracionRbac.ps1, PlantillasRbac.ps1 y DesplieguesRbac.ps1; no se modifican. Pruebas y artefactos no forman parte del runtime. C# y repos hermanos fuera de alcance.

| Nombre exacto | Parámetros/tipos observados | Retorno | Descripción/dependencias |
|---|---|---|---|
| limpiarErrorCampo | campo: elemento DOM | undefined | Retira error propio y conserva otras descripciones aria |
| rechazarCampo | id, mensaje: string | Lanza Error | Identifica campo mediante campoId sin eco de entradas |
| nombreCampo | id: string | string | Obtiene etiqueta del control |
| textoCampo | id: string, maximo: number, opciones opcional/patron/formato | string o Error | Trim, obligatoriedad, longitud, controles y patrón; depende de rechazarCampo |
| sincronizarCondiciones | Ninguno | undefined | Ruta solo en pantalla; nombre solo en perfil definido |
| error | e: Error con campoId opcional | undefined | Muestra resumen y error asociado, abre details; no inventa campo de error HTTP |
| ejecutar | tarea: función async | Promise | Exclusión concurrente, limpieza, deshabilitación, captura y foco al volver a habilitar; depende de error/sincronizarCondiciones |
| numero | id: string, minimo=1, maximo=2147483647: number | number o Error | No confunde vacío con cero; comprueba entero y rango |
| desdeEditor | Ninguno | objeto JSON o Error | Asocia error sintáctico al editor avanzado |
| buscar | operador: boolean | Promise | Valida login antes de consultar; marca login si no es único; conserva endpoint/payload |
| planificar | Ninguno | Promise | Valida responsable/motivo y reservas por pareja, IDs únicos, asignación condicional; conserva POST existente |
| portableAgregar.onclick (lambda en ejecutar) | Ninguno | Promise | Campos del constructor, duplicados locales, evita editar JSON antes de fallos de campo |
| portableAgregarPerfil.onclick (lambda en ejecutar) | Ninguno | Promise | Código y nombre condicional; conserva semántica definir/requerir |

Listeners adicionales: input/change del host limpian errores propios; change de tipo/modo actualiza condiciones. La inicialización marca motivo/responsable como required; validación funcional explícita no depende de submit. `asistente.html` agrega clases de estilo para mensajes y borde aria-invalid, sin alterar inicializador ni funciones.

## Casos de uso

| Caso | Actor/precondición | Principal | Alternativa/error | Resultado y símbolos |
|---|---|---|---|---|
| UC-01 Preparar propuesta | Operador, sesión activa, definición/destino cargados | Completa responsable y motivo; prepara | Motivo vacío/controles o ID inválido: sin POST, marca campo | planificar → textoCampo/numero → rechazarCampo → ejecutar/error |
| UC-02 Borrador/reservas | Operador en destino con nodos nuevos | Deja ambas reservas vacías, o completa pareja | ID sin referencia, referencia sin ID, rango/duplicados: sin POST | Reservas vacías o parejas completas en payload existente |
| UC-03 Menú/perfil | Operador en definición | Captura campos activos; agrega y valida en servidor | Error local: conserva JSON; campo condicional inactivo no se exige | Listeners de agregar; validación de servidor intacta |
| UC-04 Corregir entrada | Operador tras error local | Edita campo y reintenta | Otro campo puede fallar a continuación | limpiarErrorCampo y ejecutar enfocan primer pendiente |
| UC-05 Asignación de prueba | Conexión habilitada y perfil de plantilla | Activa y captura destinatario | Desactivada no exige destinatario; sin perfil no permite propuesta | planificar conserva asignacion null por defecto |

Autorización y DTO: no endpoint nuevo ni cambio de contrato. `solicitar`/CSRF y sesión se conservan. Las validaciones frontend no conceden acceso ni sustituyen las autorizaciones del servidor. Revisión de firmas manual JS, sin pretensión de análisis Roslyn.
