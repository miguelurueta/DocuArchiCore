# SCRUM-432 — Persistencia de contexto documental

Se implementan cinco modelos de tabla, comandos internos y repositorios para guardar una proyeccion documental de solicitud. El lote mantiene contexto, asociaciones, referencias de fragmentos, eventos y checkpoint en una transaccion con revision optimista. No se copian texto, bytes, rutas ni URLs.

La base es [SCRUM-431](../SCRUM-431-base-contratos-contexto-documental/README.md). Su POST conserva contrato, autorizacion y proveedor parcial; este cambio no conecta la API al nuevo read model. El indexador y lector autorizado son fases dependientes. El repositorio recibe identidad resuelta y scope acreditados, no decide por si mismo entre Radicacion y Workflow.

El usuario aplico el SQL. Se comprobo el esquema con SELECT: docuarchi, MySQL 5.1.37-community, cinco InnoDB, 100 columnas, 22 indices y dos FK. El agente no ejecuta DDL. Despues se ejecuto persistencia real con un documento existente de CORRESPO y referencias fixture declaradas: 21 pasos aprobados, nueve contextos y nueve asociaciones propias conservadas, 29 eventos y dos checkpoints. Los fragmentos finales son cero por desvinculacion; las capturas intermedias prueban altas y reemplazos reales.

21 casos focales y 77 regresiones HTTP/composicion/adaptador de SCRUM-431 aprobados. CI remota de Models y Repository exitosa e integrada. La reconstruccion final de los siete repositorios paso en [50398062545](https://github.com/miguelurueta/DocuArchiCore/actions/runs/50398062545); plan y atestacion se conservan en Evidencias/CI. DOC/radiografia-v1 y LEG locales aprobados. [Integracion y estado operativo](10-Integracion-Continua.md).

[Funciones y rutas](04-Funciones-Resumen.md) · [Flujo TXT](Diagramas/Flujo-Tecnico-Operacion.txt) · [Visor](Diagramas/Visor.html) · [Pruebas](07-Pruebas.md).
