# Frontera frontend — SCRUM-493

El backend conserva los contratos de Anexar expediente y Relacionar radicados de Consulta Previa. El consumidor existente en `D:/imagenesda/React/DocuArchiCore.react` fue inspeccionado de sólo lectura; este ticket no modifica, publica ni valida interacción React.

La UI sigue enviando DTOs previos con radicados, Confirmar, Modo y TipoRelacion cuando corresponda. No debe enviar tabla física, alias de base o identidad interna. Mantener confirmación explícita y respetar Aplicado/DuplicadoEvitado/RequiereConfirmacion según el DTO. Preview no reserva el estado del documento.

El diagnóstico técnico seguro está disponible en Network mediante meta.Metadata. Su presencia en Console necesita comportamiento propio del consumidor; el backend no lo promete. Un resultado de commit incierto requiere consultar el estado persistido antes de reintentar, porque un error de transporte no acredita reversión.

La prueba real de este ticket usa API completa Kestrel Production, login real y MySQL existente con fixtures propios aprobados. No se atribuye aceptación visual ni despliegue IIS. Antecedente de configuración/selecciones y su prompt frontend: [SCRUM-492](../SCRUM-492-consultas-consulta-previa/06-Documento-Tecnico-Frontend.md).
