# Inventario incremental

Repo de todas las filas: DocuArchiCore. Clases/interfaces/constructores C#: no aplica. Firmas PS con parámetros reales; sin tipo declarado se indica expresamente y retornos son observados. No análisis Roslyn; revisión manual de las funciones completas afectadas y contexto.

| Tipo | Ruta relativa bajo Tools/administracion-local | Nombre exacto | Parámetros/tipos | Retorno observado | Descripción y dependencias |
|---|---|---|---|---|---|
| Función PS | src/ConfiguracionRbac.ps1 | Crear-NodoMenuPropuesto | Solicitud, Snapshot: sin tipo declarado | diccionario | Contrato cerrado sin PK manual; IdMenuPrincipal null en modelo; valida códigos/texto/charset |
| Función PS | src/DesplieguesRbac.ps1 | Crear-ModeloDespliegueRbac | Solicitud, Plantilla, Snapshot: sin tipo | diccionario | Rechaza reservas manuales, mantiene aplicable con IDs pendientes; referencias/orden existentes |
| Función PS | src/DesplieguesRbac.ps1 | Crear-PlanDespliegueRbac | Estado, Sesion, Solicitud: sin tipo | plan público | Reservas opcionales/vacías; rechaza no vacío antes de consultar; mantiene snapshot/fingerprint/TTL |
| Función PS | src/PlanRbac.ps1 | Crear-ModeloPlanRbac | Solicitud, Snapshot: sin tipo | diccionario | Recorridos previos sin reservas, padre antes de hijo; mismo control de permisos/asignación |
| Función PS | src/PlanRbac.ps1 | Crear-PlanRbac | Estado, Sesion, Solicitud: sin tipo | plan público | Preflight rechaza reservas no vacías; lecturas y autorización existentes |
| Función PS | src/ConsultasRbac.ps1 | Leer-EsquemaRbac | Conexion: sin tipo, Base: string, Transaccion: sin tipo | diccionario | Lee EXTRA e índices; exige PK auto y ValueNode único, conserva validación de tipos/FK/motores |
| Función PS | src/PaquetesSql.ps1 | Obtener-RegistrosPlan | Plan: sin tipo | array de registros | Omite IdMenuPrincipal solo en insertar menú; conserva keys ValueNode y FK por referencias |
| Función PS | src/PaquetesSql.ps1 | Crear-CondicionesSnapshotSql | Plan: sin tipo, Registros: object[] | array de condiciones SQL | Guards EXTRA/índice único/snapshot; omite comparación de PK no generada y no fija contador |
| Función PS | src/PaquetesSql.ps1 | Crear-SqlEnsayoRbac | Plan: sin tipo | string | Mensaje de no aplicable genérico; INSERT/guards existentes se benefician de registros sin PK |
| Función PS | src/PaquetesSql.ps1 | Exportar-PaqueteRbac | Estado, Sesion, Solicitud: sin tipo | diccionario de paquete | Conserva guard no aplicable con operación exigir-plan-aplicable; snapshot/archivo atómico intactos |
| Función PS | src/InformesHtml.ps1 | Crear-InformeHtmlRbac | Plan: sin tipo | string HTML | Procedimiento explica AUTO_INCREMENT y resolución por ValueNode; sin reservas |
| JS inline | asistente.html | construirSolicitud | Ninguno | objeto | No construye idReservado/referenciaReserva/reservas; mismos campos activos de recorrido |
| JS inline | asistente.html | comprobarCamposPaso | clave: string | undefined o Error | Elimina reglas de controles retirados; mantiene validación restante |
| Función JS inline | asistente.html | actualizarAyudaCambios | Ninguno | undefined | Texto de revisión no aplicable genérico; no exige ID previo |
| Metadatos JS inline | asistente.html | preguntas, ayudasCampos, casosOperacion | No aplica | Objetos de configuración | Textos de ayuda actualizados; sin campos/ayudas de reserva |
| Función JS | plantillas.js | cargarDestino | Ninguno | Promise | Conserva consulta de menú, capacidades/destino y reset; no construye inputs de reserva |
| Función JS | plantillas.js | planificar | Ninguno | Promise | Valida responsable/motivo/asignación; POST sin reservas |
| Función JS | plantillas.js | actualizarEstadoExportacion | Ninguno | undefined | Mantiene aplicable/confirmaciones; retira lógica de reserva manual |
| Función JS | plantillas.js | mostrarRevision | p: objeto plan | undefined | Texto revisable/no aplicable genérico; null de nuevo ID no interpreta borrador |

Eliminadas de plantillas.js: obtenerReservasPendientes y volverAReservasPendientes, handlers y controles de reserva. No campos de estado nuevos. EXTRA es metadato de esquema obtenido por SELECT, no campo enviado por el usuario.

Contexto de SQL/referencia inspeccionado: Crear-ReferenciaRbac(string Tabla,string Codigo), Convertir-ValorSqlRbac(Valor,string VersionServidor), Ordenar-NodosDespliegueRbac(object[] Nodos), Comparar-PlanAplicadoRbac(Estado,Sesion,Solicitud) y Resolver-ValorRegistroActual(Valor,Snapshot). Estas últimas funciones no cambian sus firmas; esperan registros que ahora omiten PK nuevo. Contexto HTTP/sanitización: ServidorLocal.ps1 y Diagnostico.ps1, sin cambios de firma/envelope.

Pruebas modificadas y fixtures se inventarían por hash en revision-local.json. Exclusiones: producción C#, repos hermanos, migración de esquemas/contadores reales, APIs BE-04, CI. La cobertura no se extiende a toda la aplicación ni a todos los destinos.
