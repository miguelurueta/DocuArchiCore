# Riesgos Y Operacion

## Riesgos reducidos

- Fallos tardios de archive por estrategia PR incompleta.
- Cierre bloqueado por squash merge.
- Cambios parciales cuando falla la validacion de merge.
- Guard de tooling dependiente de texto fragil en PR o commits.

## Riesgos residuales

- Si `sync.md` no contiene PR real, el fallback por GitHub no puede operar.
- Si no hay `GITHUB_TOKEN` ni `gh`, la consulta de PR mantiene las limitaciones existentes.
- Si el cambio no esta materializado en la rama base, archive debe ejecutarse desde la rama del cambio como antes.

## Recomendacion operativa

Para cambios de tooling OPSXJ:

1. crear o actualizar `tooling-governance.json`;
2. mantener `sync.md` con URLs reales de PR;
3. validar `publish` antes de abrir PRs satelite;
4. ejecutar `orchestrate:archive` despues del merge del PR final.
