# Documento Tecnico Frontend

Frontend debe leer:

- `data.ContextoDocumental.IdTipoTramite`
- `data.ContextoDocumental.TipoPlantillaTramite`

Con esos campos puede construir la solicitud de Tipologias V2:

```json
{
  "contexto": "RADICACION",
  "idTipoTramite": 1,
  "tipoPlantillaTramite": "RADICACION ENTRANTE",
  "versionContrato": 2
}
```

Reglas:

- No deducir `TipoPlantillaTramite` desde plantilla default.
- No llamar Tipologias V2 si `TipoPlantillaTramite` viene null y el contrato V2 lo exige.
- Conservar tolerancia PascalCase/camelCase hasta que exista politica global confirmada.
