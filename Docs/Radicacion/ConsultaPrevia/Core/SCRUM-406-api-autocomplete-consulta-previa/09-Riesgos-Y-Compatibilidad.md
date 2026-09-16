# Riesgos Y Compatibilidad

## Compatibilidad

Cambios aditivos; Query y estructura conservan contratos existentes. Fecha sigue como date.

## Riesgos

Microsoft.OpenApi 2.3.0 reporta NU1903. Consultas LIKE sobre textos extensos pueden ser costosas; se mitiga con mínimo de búsqueda y límite 50. La cancelación se comprueba antes/después, no dentro de la llamada Dapper actual.

## Rollback

Retirar los registros DI y metadata autocomplete revierte la capacidad sin migración de datos. Los providers no modifican información.
