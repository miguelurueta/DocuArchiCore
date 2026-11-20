# Observabilidad y riesgos

Los reportes de validación conservan el SHA donde se ejecutaron sus comandos. La continuidad se comprueba contra el historial y las diferencias reales, sin reetiquetar ejecuciones como si se hubieran repetido en otro commit. Los logs de los gates y su estado de fallo se mantienen.

La lista permitida es cerrada y solo incorpora metadatos del cambio activo. Estos archivos no son pruebas de comportamiento por sí mismos: las fuentes, pruebas, hashes y resultados de ERR/LEG y la revisión general mantienen controles independientes. No se amplía a Docs, tareas, diseño o código. No se cambia la política de CI ni se aceptan checks omitidos.

Para revertir, retirar la excepción y el parámetro interno y volver a su semántica anterior; no hay migración ni escrituras de base de datos.

La recuperaci?n de checks remotos y el gate actual de CI se detallan en [Continuidad CI](07-Continuidad-CI.md), con 18 aserciones adicionales y regresiones renovadas.
