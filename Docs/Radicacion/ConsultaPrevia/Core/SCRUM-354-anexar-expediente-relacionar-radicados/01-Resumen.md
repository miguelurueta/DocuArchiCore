# Resumen

SCRUM-354 agrega dos acciones modernas a Consulta Previa de Radicado:

- Anexar el radicado destino al expediente del radicado origen.
- Relacionar radicados con modo `agrega` o `remplaza`.

La API funciona en modo seguro por defecto: si `confirmar` no es `true`, valida contra datos reales y responde que requiere confirmación sin persistir.

