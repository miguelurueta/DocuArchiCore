# Guia frontend

Objetivo: permitir que UI decida si exige selector, marque tipologías requeridas y bloquee duplicados sin replicar reglas legacy.

| Paso | Accion UI | Endpoint | Entrada | Salida | Estado UI |
|---|---|---|---|---|---|
| 1 | Resolver contexto | datos del formulario | tramite/direccion | query estable | loading |
| 2 | Consultar | GET tipologias | `versionContrato=2` | política/lista | success/empty/error |
| 3 | Renderizar | local | `data` | selector y marcas | ready |

| Campo | Tipo | Requerido | Fuente | Regla | Uso UI |
|---|---|---|---|---|---|
| requiereTipologia | boolean | sí | config global | true solo valor 1 | exigir selección por archivo |
| contextoSolicitado/resuelto | string | sí | resolver | diagnóstico | detectar contexto |
| fuenteConfiguracion | string | sí | backend | no interpretar libremente | soporte |
| tipologias[].id | number | sí | ID canónico | >0 | enviar al flujo documental |
| obligatorio | boolean | sí | lista chequeo | independiente | indicador/completitud futura |
| unico | boolean | sí | lista chequeo | independiente | impedir repetición UI |

TypeScript:

```ts
type Tipologia = { id:number; descripcion:string; obligatorio:boolean; unico:boolean };
type TipologiasData = { requiereTipologia:boolean; contextoSolicitado:string; contextoResuelto:string; fuenteConfiguracion:string; tipologias:Tipologia[] };
const url = `/api/gestor-documental/tipologias-documentales?contexto=RADICACION&idTipoTramite=${id}&tipoPlantillaTramite=RADICACION%20ENTRANTE&versionContrato=2`;
```

Estados: loading, success, empty (lista vacía válida), validación 400, sin permisos 401/403, error técnico 500 con reintento. No persistir JWT, aliases ni datos sensibles. Frontend no debe enviar ni almacenar `ID_TIPO_DOCUMENTAL_CHEQUEO` ni inferir obligatoriedad desde una lista no vacía.
