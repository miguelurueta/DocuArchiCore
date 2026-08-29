# Reglas críticas

1. Solo están habilitados los pares visibles `remitente` y `destinatario` de la
   lista blanca del diseño.
2. Los IDs se consultan internamente; no se reciben en el request.
3. Un tercero externo debe existir y un remitente interno debe estar activo.
4. Si una referencia no es válida, se omite `referencia` sin alterar el valor
   visible del campo.
5. El preview no ejecuta escrituras, transacciones de escritura ni expone
   columnas técnicas por el endpoint de detalle.
