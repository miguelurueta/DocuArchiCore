# Guia frontend

Objetivo: permitir que UI decida si exige selector, marque tipologías requeridas y bloquee duplicados sin replicar reglas legacy.

## Seguridad y permisos

Enviar Bearer mediante el cliente HTTP seguro. No enviar aliases: el backend los obtiene de claims. Tratar 401/403 como cierre de sesión o falta de permisos; nunca loguear token.

## Tabla de flujo frontend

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

## Request y response

El request es GET sin body. Parámetros obligatorios para RADICACION: `contexto`, `idTipoTramite`, `tipoPlantillaTramite`; añadir `versionContrato=2`. El response success completo está en `05-Contratos-Api.md`; `data.tipologias` puede estar vacío con HTTP 200.

## Valores que frontend debe conservar

Conservar durante la pantalla: `idTipoTramite`, dirección/contexto e IDs canónicos seleccionados. No conservar fuente de configuración como decisión de negocio; es informativa. Backend calcula las tres banderas y frontend no debe enviarlas de vuelta como autoridad.

## Estados UI

- Loading: deshabilitar carga/continuación mientras consulta.
- Success: poblar selector y reglas.
- Empty: mostrar que no hay tipologías configuradas; exigir selección solo según política y disponibilidad definida por producto.
- Error funcional 400: corregir contexto/entrada.
- 401/403: sesión/permisos.
- Error técnico 500: mensaje seguro y reintento.

## Manejo de errores

| HTTP | Código | Mensaje UI sugerido | Acción |
|---:|---|---|---|
| 400 | `TIPDOC-VAL-*` | Revise los datos del trámite. | corregir/no reintentar automático |
| 400 | `TIPDOC-CTX-*` | No fue posible resolver el contexto. | refrescar contexto |
| 401/403 | autenticación | Sesión inválida o sin permiso. | autenticar/ocultar acción |
| 500 | `TIPDOC-DB-QUERY-FAILED` | No fue posible consultar tipologías. | permitir reintento |

## Checklist de integración y debug

- Usar siempre `versionContrato=2` en pantallas nuevas.
- Confirmar que `data` sea objeto y `tipologias` arreglo.
- Usar `id`, nunca posición ni ID interno legacy.
- Registrar solo requestId ante soporte.
- Probar política true/false, lista empty, obligatorio y único.

Estados: loading, success, empty (lista vacía válida), validación 400, sin permisos 401/403, error técnico 500 con reintento. No persistir JWT, aliases ni datos sensibles. Frontend no debe enviar ni almacenar `ID_TIPO_DOCUMENTAL_CHEQUEO` ni inferir obligatoriedad desde una lista no vacía.
