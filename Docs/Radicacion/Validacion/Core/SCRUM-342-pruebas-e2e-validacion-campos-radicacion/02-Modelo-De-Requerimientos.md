# Modelo De Requerimientos

## Objetivo Funcional

Demostrar con evidencia reproducible que la validacion dinamica de radicacion resuelve campos destino desde datos reales, sin hardcodear respuestas ni omitir autenticacion.

## Actores

- Usuario autenticado de radicacion.
- API `DocuArchi.Api`.
- Base de datos MySQL configurada por alias `DA` o variable de entorno E2E.
- Agente `Tools/e2e-agent`.

## Precondiciones

- `DocuArchi.Api` levantada en `E2E_BASE_URL` o `http://localhost:5000`.
- Variables `E2E_USER` y `E2E_PASSWORD` configuradas.
- Connection string disponible por `SCRUM342_MYSQL_CONNECTION_STRING`, `SCRUM341_MYSQL_CONNECTION_STRING` o `appsettings`.
- Existe script activo en `ra_script_actividades` con relacion en `rel_campos_val_radic`.
- Existe registro fuente en la tabla de plantilla de validacion.

## Postcondiciones

- Se genera evidencia JSON en `Tools/e2e-agent/reports/scrum-342-validacion-dinamica-contract-live/summary.json`.
- No se crean ni modifican registros productivos desde la prueba.

## Reglas De Negocio

- El campo destino marcado por metadata debe coincidir con la relacion fuente/destino activa.
- El endpoint debe devolver destinos en `data.campos`.
- Cada destino asignado debe retornar `SoloLectura=true`.
- Cada destino asignado debe retornar `Origen=VALIDACION_DINAMICA`.
- `IdScript` invalido debe retornar error funcional controlado.
- Una llamada sin token no debe ejecutar exitosamente la asignacion.

## Casos De Uso

| Caso | Descripcion | Resultado Esperado |
|---|---|---|
| E2E-01 | Descubrir escenario real | Script, plantilla, fuente y destino resueltos desde DB |
| E2E-02 | Consultar plantilla | Destino dinamico unico marcado |
| E2E-03 | Asignar campos | HTTP 200, `success=true`, destino con valor |
| E2E-04 | Enviar `IdScript` invalido | HTTP 400, codigo funcional |
| E2E-05 | Enviar sin token | HTTP 401 o respuesta controlada |

## Flujo

1. El agente E2E valida variables de entorno y connection string disponible.
2. El agente consulta MySQL para descubrir script activo, plantilla de radicacion, tabla de validacion, primary key y fila fuente.
3. El agente autentica contra la API real y obtiene JWT.
4. El agente consulta `GET /api/PlantillaRadicado/listaPlantilla`.
5. El agente valida que el destino dinamico configurado sea el unico marcado como destino.
6. El agente llama `POST /api/PlantillaRadicado/validacion-dinamica/asignar-campos`.
7. El agente valida campos destino, `soloLectura`, `origen`, longitud y normalizacion.
8. El agente ejecuta negativos de `IdScript` invalido y llamada sin token.
9. El agente escribe evidencia sanitizada.

## Restricciones

- No usar mocks.
- No exponer password, token ni connection string.
- No modificar backend ni frontend para forzar exito.
- No ejecutar contra datos productivos sensibles.

## Fuera De Alcance

- No modificar controladores, servicios, DTOs, modelos ni repositorios productivos.
- No crear endpoint alterno de pruebas.
- No sembrar datos en DB.
- No cubrir UI Playwright dentro de este SCRUM.
- No registrar el valor real de campos destino en evidencia versionada.

## Criterios De Aceptacion

- La prueba live se ejecuta con `RUN_SCRUM342_LIVE_E2E=1`.
- El reporte registra base URL, escenario descubierto, request sanitizado, response sanitizado, `requestId` cuando exista y negativos.
- El resultado de la prueba queda documentado con comando exacto.
