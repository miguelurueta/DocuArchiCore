# Exploración: `EXPEDIENTE_CREATE_FAILED` al crear expediente

Seguimiento 2026-10-21: [SCRUM-426: discovery y plan de diagnóstico](../../../GestorDocumental/Expedientes/Core/SCRUM-426-expediente-corregir-control-error/SCRUM-426-Discovery-Y-Plan.md). Su alcance es mejorar observabilidad; todavía no acredita la corrección ni la reproducción causal del incidente histórico.

## Estado de la investigación

- Fecha de exploración: 2026-10-18.
- Endpoint: `POST /api/gestion-expedientes`.
- Estado: causa exacta pendiente de reproducción.
- Alcance: diagnóstico de solo lectura; no se modificaron código, esquema ni datos.
- RequestId investigado: `400000a4-0000-ff00-b63f-84710c7967bb`.

## Contrato observado

```json
{
  "success": false,
  "message": "EXPEDIENTE_CREATE_FAILED",
  "data": null,
  "meta": {
    "Status": "error",
    "RequestId": "400000a4-0000-ff00-b63f-84710c7967bb"
  },
  "errors": [
    {
      "Type": "Infrastructure",
      "Code": "EXPEDIENTE_CREATE_FAILED",
      "Message": "No fue posible crear el expediente.",
      "UserMessage": "No fue posible crear el expediente.",
      "Field": "create"
    }
  ]
}
```

## Diagnóstico consolidado

`EXPEDIENTE_CREATE_FAILED` es el error de seguridad genérico que retorna
`CrearExpedienteUseCase` cuando una excepción no controlada atraviesa el flujo.
No identifica por sí mismo la causa raíz.

Las validaciones conocidas producen códigos específicos (`403`, `400`, `404` o
`422`). El `500` indica una excepción técnica ocurrida en alguna de estas etapas:

```text
Cliente
  |
  v
Controller POST /api/gestion-expedientes
  |
  v
CrearExpedienteUseCase
  |
  +--> authorize
  +--> scope
  +--> retention
  +--> lookup
  +--> transaction
         |
         +--> bloquear/leer consecutivo
         +--> INSERT expediente_archivo
         +--> actualizar consecutivo
         +--> INSERT ra_log_expediente
         +--> crear índice XML
         +--> COMMIT
```

El servicio escribe en `ILogger` el `RequestId`, la etapa (`Stage`) y la
excepción original, pero la respuesta HTTP los oculta correctamente.

## Evidencias reales verificadas

| Control | Resultado observado | Interpretación |
|---|---:|---|
| Filas en `ra_consecutivo_expediente_archivo` | `1` | La secuencia existe. |
| Consecutivo actual | `627` | El siguiente consecutivo lógico sería `628`. |
| Próximo código calculado | `2600000628` | Formato aplicado por el repositorio en 2026. |
| Coincidencias de `2600000628` | `0` | No existe colisión previa de código único. |
| Ruta configurada | `D:/imagenes/file_exp_electronico/` | Existe una única ruta base. |
| Carpeta física | Existe | No aplica `EXPEDIENTE_XML_BASE_PATH_NOT_FOUND`. |
| ACL visible | Control total para `Everyone` | No se observa una restricción general de carpeta. |
| Próximo `AUTO_INCREMENT` observado | `610` | Candidato físico de una nueva inserción. |
| `000000610.xml` | No existe | No hay colisión XML para ese candidato. |
| `000000611.xml` | No existe | Tampoco existe para el siguiente candidato. |
| Expedientes creados el 2026-10-18 | `0` | El intento no quedó persistido. |
| Logs de creación API del 2026-10-18 | `0` | El log transaccional tampoco quedó persistido. |
| Esquema de `expediente_archivo` | Compatible con el `INSERT` actual | No falta una columna utilizada por el repositorio. |

La ausencia simultánea de expediente y log es coherente con el `ROLLBACK` del
repositorio. No se encontró creación parcial asociable al intento.

## Causas descartadas en esta instancia

- Tabla de consecutivo vacía.
- Colisión del próximo `CODIGO_UNICO`.
- Ruta XML base inexistente.
- Archivo XML ya existente para los próximos IDs inspeccionados.
- Columna faltante evidente en `expediente_archivo`.
- Persistencia parcial del expediente o del log transaccional.

## Hipótesis todavía abiertas

Estas hipótesis no deben presentarse como causa confirmada hasta reproducir el
payload con el mismo usuario:

1. Excepción de consulta en `scope`, `retention` o `lookup`.
2. Restricción, conversión o dato incompatible durante el `INSERT`.
3. Error al insertar `ra_log_expediente`.
4. Error puntual de escritura/movimiento del XML bajo la identidad real del API.
5. Binario ejecutado distinto del código fuente local inspeccionado.
6. Diferencia de configuración o base de datos entre el proceso que respondió y
   la instancia local consultada.

## Brecha de observabilidad confirmada

No se encontró el `RequestId` en los archivos de log disponibles ni en los
eventos consultados. Además, `stdoutLogEnabled` está desactivado en el
`web.config` de la API. Por ello, el contrato HTTP permite correlacionar el
fallo, pero no recuperar retrospectivamente su excepción ni su `Stage`.

El evento que debe capturarse en la reproducción tiene esta forma lógica:

```text
Create expediente failed
RequestId: <request-id>
Stage: <authorize|scope|retention|lookup|transaction>
Exception: <tipo y mensaje original>
ErrorCode: EXPEDIENTE_CREATE_FAILED
```

## Protocolo para retomar la investigación

### Información mínima obligatoria

1. Payload JSON exacto enviado a `POST /api/gestion-expedientes`.
2. Usuario autenticado utilizado en el intento.
3. Fecha y hora aproximada de la petición.
4. `RequestId` completo retornado por la API.
5. Confirmación del proceso que atendió la petición: TTY, IIS o IIS Express.

### Procedimiento recomendado

1. Levantar la API en una TTY externa conservando la salida completa.
2. Confirmar que el binario corresponde al commit local esperado.
3. Ejecutar primero las consultas/listados usados por el frontend.
4. Repetir exactamente el `POST` con el mismo usuario y payload.
5. Correlacionar respuesta y consola mediante `RequestId`.
6. Registrar el `Stage`, tipo de excepción, mensaje interno y stack trace.
7. Verificar después de la falla:
   - `expediente_archivo`;
   - `ra_consecutivo_expediente_archivo`;
   - `ra_log_expediente`;
   - índice XML esperado.
8. Clasificar la causa como contrato, regla de negocio, persistencia,
   configuración, filesystem o desfase de despliegue.
9. Solamente después del diagnóstico confirmado, crear o vincular el SCRUM de
   corrección y definir sus pruebas E2E.

## Plantilla para capturar el próximo intento

```text
Fecha/hora:
Usuario:
Commit/API ejecutada:
Host y modo de ejecución: TTY | IIS | IIS Express
Endpoint: POST /api/gestion-expedientes
Payload JSON:
HTTP status:
RequestId:
Stage registrado por backend:
Excepción interna:
Resultado en expediente_archivo:
Resultado en ra_log_expediente:
Resultado XML:
```

## Archivos de código relevantes

- `Controllers/GestorDocumental/Expedientes/GestionExpedientesCreateModelController.cs`
  en el repositorio `DocuArchi.Api`: traducción del error no reconocido a HTTP
  `500`.
- `Service/GestorDocumental/Expedientes/CrearExpedienteUseCase.cs` en
  `MiApp.Services`: etapas, captura global, log estructurado e inicialización XML.
- `Repositorio/GestorDocumental/Expedientes/ExpedienteWriteRepository.cs` en
  `MiApp.Repository`: transacción, inserción, consecutivo, log y rollback.

## Criterio de cierre

La exploración solo puede cerrarse cuando una reproducción controlada produzca
una correlación inequívoca entre:

```text
payload + usuario + RequestId + Stage + excepción + estado DB/XML
```

Hasta entonces, la conclusión válida es: **excepción backend no clasificada con
rollback exitoso y detalle causal no recuperable por la configuración actual de
logs**.
