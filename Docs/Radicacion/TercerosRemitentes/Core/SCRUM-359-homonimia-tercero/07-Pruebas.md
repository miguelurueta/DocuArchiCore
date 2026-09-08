# Pruebas

## Ejecutadas

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacionServiceTests"
```

Resultado: 39 superadas, 0 fallidas.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosDuplicidadValidacionServiceTests|TercerosPlantillaValidacionServiceTests"
```

Resultado: 40 superadas, 0 fallidas.

Reejecucion posterior al endurecimiento de confirmacion de homonimia:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacionServiceTests|TercerosDuplicidadValidacionServiceTests"
```

Resultado: 43 superadas, 0 fallidas.

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: compilacion correcta, 0 errores. Persisten warnings preexistentes del proyecto.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "TercerosPlantillaValidacionControllerTests|TercerosPlantillaValidacionDependencyInjectionTests"
```

Resultado: 13 superadas, 0 fallidas.

## Cobertura Nueva

- Homonimia sin confirmacion retorna revision y no persiste.
- Homonimia confirmada permite persistir solo si envia `Homonimia.CandidatosRevisados`.
- Homonimia confirmada sin candidatos revisados retorna `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` y no persiste.
- Homonimia confirmada con candidato no detectado retorna `TERCEROS_HOMONIMIA_CONFIRMACION_INVALIDA` y no persiste.
- Duplicidad fuerte no se puede saltar con confirmacion de homonimia.
- Ausencia de `ITercerosDuplicidadValidacionService` retorna error controlado y no persiste.
- Controller/contrato conserva AppResponses y permisos.
- DI modular existente sigue registrando servicios del modulo.

## Pendiente

- Pruebas especificas de edicion confirmada.

## E2E Real De Fortaleza De Regla

Archivo: `Tools/e2e-agent/test/scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js`.

El E2E consulta candidatos reales en `destinatario_externo` que ya tengan sufijo juridico o sigla empresarial (`S.A.`, `SAS`, `S.A.S.`, `LTDA`, `CIA`, `ESP`), descubre metadata real por `idScript`, valida que exista la regla `HOMONIMIA_NOMBRE_EMPRESARIAL`, intenta crear variantes equivalentes quitando o cambiando el sufijo, espera `TERCEROS_HOMONIMIA_REQUIERE_REVISION`, confirma una variante y limpia los registros creados.

Evidencia esperada: `Tools/e2e-agent/reports/terceros-homonimia-empresarial-live/summary.json`, con detalle de candidato base, variante probada, status HTTP, `metaStatus`, regla, cantidad de candidatos detectados, registros creados y limpieza.

Comando ejecutado:

```powershell
$env:RUN_TERCEROS_HOMONIMIA_EMPRESARIAL_E2E='1'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js
```

Resultado: 1 prueba superada, 0 fallidas.

Detalle real de la primera corrida con candidatos sin sufijo, conservado como evidencia de regresion detectada:

| Base real | Variante probada | HTTP | metaStatus | Candidatos | Persistio |
|---|---|---:|---|---:|---|
| EMSA | EMSA S.A. | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| ELECTRIFICADORA DEL META | ELECTRIFICADORA DEL META S.A. | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| CAMARA DE COMERCIO DE VILLAVICENCIO | CAMARA DE COMERCIO DE VILLAVICENCIO S.A. | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| EMSA | EMSA S.A. confirmado | 200 | TERCEROS_HOMONIMIA_CONFIRMADA | 0 | Si, limpiado |

Cleanup verificado: el registro creado `337` fue eliminado y no quedo en `destinatario_externo`.

## Ajuste De Candidatos Reales Con Sufijo

La E2E fue ajustada para no tomar nombres limpios como `EMSA`, sino empresas existentes que ya contienen sufijos o siglas juridicas en `destinatario_externo`.

Candidatos reales encontrados para esta politica:

| Id | Nombre real | Tipo |
|---:|---|---|
| 67 | DISTRUBUCIONES TOPALXE LTDA | LTDA |
| 92 | PROVENTO S.A.S | S.A.S. |
| 125 | Contasoft Company S A S* | S.A.S. |
| 150 | ROJAS HERMANOS SAS | SAS |
| 151 | ALMACENES DURAN DEL META S.A.S. | S.A.S. |
| 152 | TAX META S. A. | S.A. |
| 153 | LOPEZ BUENO & CIA. LTDA. | CIA/LTDA |
| 196 | Claro Colombia S A | S.A. |

La prueba prioriza variantes como `TAX META S. A.` -> `TAX META`, `PROVENTO S.A.S` -> `PROVENTO S.A.`, `ROJAS HERMANOS SAS` -> `ROJAS HERMANOS S.A.` y `LOPEZ BUENO & CIA. LTDA.` -> `LOPEZ BUENO S.A.S.` para validar normalizacion de sufijos y siglas.

Comando ejecutado despues del ajuste:

```powershell
$env:RUN_TERCEROS_HOMONIMIA_EMPRESARIAL_E2E='1'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js
```

Resultado: 1 prueba superada, 0 fallidas.

Detalle real con candidatos que ya tienen sufijo/siglas:

| Base real | Variante probada | HTTP | metaStatus | Candidatos | Persistio |
|---|---|---:|---|---:|---|
| TAX META S. A. | TAX META | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| Claro Colombia S A | CLARO COLOMBIA | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| PROVENTO S.A.S | PROVENTO S.A. | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| TAX META S. A. | TAX META confirmado | 200 | TERCEROS_HOMONIMIA_CONFIRMADA | 0 | Si, limpiado |

Cleanup verificado: el registro creado `338` fue eliminado y no quedo en `destinatario_externo`.

## Reejecucion Con Confirmacion Estricta De Candidatos

Despues de corregir la confirmacion para exigir `Homonimia.CandidatosRevisados`, se reejecuto la E2E real:

```powershell
$env:RUN_TERCEROS_HOMONIMIA_EMPRESARIAL_E2E='1'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum000TercerosHomonimiaEmpresarial.live.e2e.test.js
```

Resultado: 1 prueba superada, 0 fallidas.

Detalle real:

| Base real | Variante probada | HTTP | metaStatus | Candidatos | Persistio |
|---|---|---:|---|---:|---|
| TAX META S. A. | TAX META | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| Claro Colombia S A | CLARO COLOMBIA | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| PROVENTO S.A.S | PROVENTO S.A. | 409 | TERCEROS_HOMONIMIA_REQUIERE_REVISION | 1 | No |
| TAX META S. A. | TAX META confirmado con candidato revisado | 200 | TERCEROS_HOMONIMIA_CONFIRMADA | 0 | Si, limpiado |

Cleanup verificado: el registro creado `339` fue eliminado y no quedo en `destinatario_externo`.
