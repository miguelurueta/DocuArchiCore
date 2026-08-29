# Alcance y límites

## Incluido

- Resolver internamente la referencia de `remitente` hacia un tercero externo.
- Resolver internamente la referencia de `destinatario` hacia un usuario
  interno activo.
- Devolver la referencia únicamente para los pares permitidos por lista blanca
  y manteniendo el tipo de radicación solicitado.
- Conservar el preview como operación de solo lectura.

## Excluido

- Nuevos endpoints, parámetros de entrada o cambios en el controller.
- Recibir del cliente alias, tablas, columnas, IDs, rutas o consultas.
- Exponer columnas técnicas en el endpoint de detalle de SCRUM-352.
- Crear, modificar o eliminar registros durante el preview.

Si una precondición falla —ID ausente, tercero inexistente o usuario inactivo—
se conserva el campo visible de SCRUM-353 y se omite `referencia`.
