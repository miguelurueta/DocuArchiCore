# Riesgos, límites y reversión

- **Aprobación no verificable por versión:** esquema de solicitudes observado no enlaza documento/versión ni aporta fuente confirmada del requisito obligatorio. Se informa bloqueo y requerida null; no se concede aprobación por fecha ni firmantes por esa solicitud. Hace falta resolver esa fuente para que 06 acepte formalización; no se creó una configuración ni migración inventada.
- **Firma opcional:** no se localizó permiso/configuración que la autorice. 0/NULL no obliga y no habilita opcional; 1 obliga, valores distintos bloquean.
- **EMAIL-SERVICE:** sigue diferido. Disponibilidad operativa false separada de obligación del canal; no se ejecuta ni configura proveedor.
- **Concurrencia:** referencia incluye contenido y fuentes disponibles, sin prometer transacción global. 06 debe releer y validar requisitos/versiones antes de aceptar y confirmar.
- **Entorno:** lectura real en Development y servidor HTTP de prueba Production con identidad controlada; además, E2E separado con API/login/JWT/SQL reales en Development. No se afirma despliegue, prueba de navegador, SQL Server ni certificado productivo.
- **Compatibilidad:** APIs anteriores, firmas originales y consumidor React se conservan; nuevas sobrecargas recuperan diagnóstico para esta consulta. Regresión focal y lectura real de correo distinguen comportamiento anterior/aditivo.
- **Datos y repos:** sin escrituras de negocio, migraciones o cambios de maestros. El cambio previo DocuArchi.Api.csproj.user se preserva fuera del ticket.

Reversión: retirar consumo de la ruta nueva y revertir componentes aditivos/DI/filtro Swagger y sobrecargas del ticket en orden inverso de dependencias. No borrar documentación ni evidencia histórica; no hay reversión de datos porque este corte no los modifica. No autoriza publicación, merge o despliegue si faltan gates del flujo.
