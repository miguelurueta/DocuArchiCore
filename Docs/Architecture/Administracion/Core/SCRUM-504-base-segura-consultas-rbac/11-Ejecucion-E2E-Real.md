# Ejecución real de SCRUM-504

El backend arrancó en Production desde los repositorios canónicos después de `opsxj:orchestrate:local-delivery -- SCRUM-504 -Stage development -NonInteractive`. La entrega compiló la solución y conservó las modificaciones ajenas de configuración. Se guardaron commits locales; no se hizo push, merge remoto ni cambios a CI.

| Verificación | Resultado | Evidencia |
|---|---|---|
| Administrador, lector, ocho rutas, contratos, menú, paginación y unión de perfiles | 44 pasos verificados; matriz interrumpida antes del tercer perfil | [Login real parcial](evidencias/e2e-login-real-parcial.json) |
| Token ausente e inválido en ocho rutas | 16 casos correctos; envelope seguro en Production | [HTTP 401](evidencias/http-401-ocho-rutas-real.json) |
| JWT previo y permiso vigente | 200 antes, 403 tras retirar el permiso, JWT nuevo sin claim, 200 al restaurarlo | [Transición restaurada](evidencias/jwt-previo-revocacion-real.json) |
| Integración del backend sobre MySQL 5.1.37-community | 12/12 correctas, sin omisiones, en base sintética exclusiva eliminada | [Proveedor real](evidencias/integracion-mysql51-real.json) |

Las doce pruebas de integración son una nueva ejecución de casos ya incluidos en los 65 casos únicos previos; no suman doce pruebas únicas adicionales. Comprueban consultas reales, ocho rutas HTTP con servicio/repositorio, unión de orígenes, autoridad vigente, propagación de causa, rollback de mutación ante fallo del evento, idempotencia global, replay y concurrencia.

El tercer usuario, 136, tiene Estado_Usuario=1 pero Fecha_Limite_Acceso=2026-12-06. Su login devuelve HTTP 400 antes de emitir JWT. Se solicitó autorización para ampliar su vigencia hasta 2026-12-09 o utilizar otra identidad vigente. No se cambió la vigencia ni la contraseña; no se simula ese login ni se declara completa la matriz de tres perfiles.

La transición temporal del lector modificó únicamente el enlace ADM_RBAC_CONSULTAR de E2E_RBAC_CONSULTA_A creado en este ticket. La restauración se ejecutó en finally y se comprobó con HTTP y login nuevo. El administrador y el usuario negativo conservaron sus asignaciones.

Para repetir el recorrido completo después de resolver la identidad negativa y con el host dedicado activo:

```powershell
npm.cmd --prefix Tools/e2e-agent run e2e:scrum504 -- --config config.scrum504.local.json
```

El runner no instala esquema ni cambia vigencias. Las credenciales, tokens, logs privados y perfil del host permanecen fuera de Git. Las evidencias públicas contienen resultados y códigos controlados. La aceptación global sigue pendiente del tercer perfil y del cierre documental vigente; no se aprueban las APIs futuras de SCRUM-505/506.
