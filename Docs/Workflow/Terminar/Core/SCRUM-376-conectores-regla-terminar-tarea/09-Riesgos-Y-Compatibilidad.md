# Riesgos y compatibilidad

- Las tablas heredadas no contienen grupo explícito; el grupo efectivo debe resolverse desde
  el contexto de tarea antes de exponer un endpoint.
- `DapperCrudEngine` no acepta `CancellationToken`; el repositorio verifica cancelación antes
  y después de cada lectura hasta que el motor soporte propagación nativa.
- No existe aún endpoint de preview en este corte; no se crea un controller alterno.
- La terminación, cambios de estado, scripts legacy, eventos y notificaciones permanecen fuera
  de SCRUM-376.
- Que exista un conector en el preview no habilita una escritura: SCRUM-377 debe comprobar
  autorización, tarea activa, token, topología atómica, tabla D-05 y todas sus reglas antes
  de mutar. G-01/G-04 ausentes o una preparación no confiable obligan a rechazar sin efectos.

## Delimitación SCRUM-420

- Retirar el límite de las colecciones de conectores no modifica los 23 límites de
  unicidad/ambigüedad del módulo.
- Preview queda fuera de este ajuste; sus consultas y semántica no se alteran.
- La evolución de `tokenVersion` permanece como deuda separada y no se resuelve
  ampliando la colección.
- La ejecución es autoritativa: un identificador recibido del cliente sólo puede
  continuar si aparece en el conjunto completo recalculado para la tarea y el usuario.
