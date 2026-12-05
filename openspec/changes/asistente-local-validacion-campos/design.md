## Context

planificar envía motivo vacío y el servidor rechaza por Obtener-TextoAsistente. Los controles no pertenecen a un formulario con submit; min/max/maxlength no bastan. ejecutar deshabilita controles: enfocar en catch antes del finally tampoco funciona.

## Decisions

### D-01 Validación por acción

Helpers locales validan texto sin controles, enteros/rango, patrones y dependencias. Mensaje controlado sin eco de valores privados. Cada error se vincula mediante aria-describedby y aria-invalid, abre details ancestros y enfoca tras habilitar. Al editar se limpia solo ese campo. Servidor mantiene autoridad final.

### D-02 Condiciones

Motivo obligatorio de 1..250 caracteres tras trim y sin controles; responsable entero 1..2147483647. Reservas vacías válidas para borrador: si se captura ID o referencia exigir ambos, rango entero y IDs distintos. Destinatario/perfil solo con asignación activada. Pantalla requiere ruta interna, contenedor no envía ruta. Perfil requerir ignora nombre; definir lo exige. No alterar contrato ni validadores PS.

### D-03 Evidencia

Pruebas UI con Chromium y servidor real de sesión/validación; destinos/lecturas simulados solo en navegador, sin DB ni DML. Capturar que errores locales no envían plan y entradas válidas conservan payload. Reusar pruebas de recarga. Documentación propia con alcance, contrato de interacción, inventario/diagramas manuales, resultados/hashes. ERR y LEG C# no aplicables: frontend sin cambios de manejo de errores HTTP.

## Risks

El frontend no puede acreditar existencia de usuarios, reservas reales o compatibilidad de DB: las comprobaciones del servidor permanecen. No inferir campo específico desde mensaje HTTP genérico. No preservar formularios tras F5 en este alcance.
