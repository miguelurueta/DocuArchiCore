# Riesgos y despliegue

- Recompilar consumidores .NET por long→long? en respuesta y update interno; conservar request y casing JSON.
- Pertenencia/plantilla cambian400→403 deliberadamente; demás errores previos conservan400 y catch HTTP500. React16 pruebas aprobado.
- La lectura previa de otro activo no garantiza exclusión entre filas distintas. La prueba concurrente sólo acredita el update condicional de la misma fila.
- Recuperación puede crear una tarea y después perder el update DA. No se introduce transacción distribuida, compensación ni garantía de creación exactamente una vez.
- Commit confirmado con fallo de limpieza se distingue en Metadata; antes de repetir creación comprobar persistencia para evitar duplicados.
- Sobrecargas compartidas preservan las firmas/SQL/reglas anteriores. Otros endpoints no se consideran corregidos por esta implementación. La causa interna agregada al update base no cambia su JSON ni SQL.
- Sin DDL productivo. Las alteraciones SQL del E2E se limitan a contenedores propios etiquetados y desechables.
- Publicación completada: cuatro satélites y coordinador mergeados, reconstrucción final aprobada, archivo verificado en main y Jira Finalizado. Evidencia separada en evidencias/closure.json. Los riesgos técnicos anteriores permanecen vigentes.
