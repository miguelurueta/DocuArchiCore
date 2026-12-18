# Riesgos y compatibilidad

La preparación de texto no está integrada: partial y PREPARED_CONTEXT_NOT_INTEGRATED son intencionales. Empty solo sigue a inventario autorizado completo. La API no sustituye el OCR ni demuestra vigencia de extracciones.

Se conserva RA/WF y el ID de respuesta opcional; no existe idSolicitud genérico. La autorización usa identidades distintas (Gestión, radicador, DocuArchi y Workflow), sin bypass de administrador. Una tarea cerrada o referencia discordante se rechaza y no cambia automáticamente de origen.

El inventario está acotado a 200 y la salida a maxDocuments; incompleto nunca se presenta como total global. La firma legacy de listado no permite cancelar SQL en vuelo. No se reconstruyen causas que una dependencia no entregue.

La configuración permanente debe conservar el mapeo BaseScopes propio del despliegue. Para la prueba aislada se reutilizó una clave persistida vinculada al documento; no se dejó una clave nueva ni se modificaron configuraciones personales. No se requiere SQL de instalación/rollback para esta base; rollback de código por repos dependientes en orden inverso tras revisar consumidores.

La nueva frontera es local a este endpoint. Se preservan handlers anteriores, firmas públicas y message raíz de identidad Workflow. El mensaje crudo de proveedor en su error se reemplazó por uno controlado y se conserva causa interna; regresión existente y HTTP Production ejecutadas.
