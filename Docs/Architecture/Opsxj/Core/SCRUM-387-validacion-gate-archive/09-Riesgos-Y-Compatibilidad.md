# Riesgos y compatibilidad

## Compatibilidad

El contrato schema 2 mantiene evidencia histórica schema 1 sólo como referencia; nunca como autorización de merge. El manifest activo fija los heads reproducibles.

## Riesgos

- GitHub Actions puede no disponer de cuota o permisos para materializar la unidad.
- Una atestación con SHA, digest, perfiles o checks distintos bloquea el merge.
- Un manifest de archive usado fuera de un archive puede validar un snapshot obsoleto; por ello la clasificación depende del diff real.

## Rollback

Revertir la PR restaura el workflow y el manifest anteriores. No hay migración de datos, endpoint ni contrato de cliente que requiera rollback adicional.
