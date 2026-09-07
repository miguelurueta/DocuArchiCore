# SQL, despliegue y rollback

SCRUM-392 no crea tablas ni modifica esquema. El script funcional gobernado permanece en `Docs/Architecture/ListaDcoumentosRadicado/Exploracion/configuracion-permisos-visor-consulta.sql`; no se duplica aquí para evitar divergencia.

## Prechecks

1. Confirmar MySQL 5.1 y existencia de tablas/columnas usadas.
2. Verificar las claves únicas utilizadas por `ON DUPLICATE KEY`.
3. Detectar duplicados previos de implementación `consulta`, defaults y perfil LECTOR.
4. Confirmar que el script no asigna usuarios masivamente.
5. Registrar o respaldar las filas objetivo antes del cambio.

Si un precheck falla, no se ejecuta parcialmente el seed.

## Aplicación y verificación

- Ejecutar en transacción cuando el engine de tablas lo soporte.
- Crear/actualizar `consulta`, sus defaults read-only y LECTOR independiente.
- Mantener `override > perfil activo > default > deny` y luego intersectar con `{pdf.view,pdf.zoom}`.
- Ejecutar dos veces: debe conservar exactamente una implementación/perfil y cero asignaciones masivas.
- Verificar `pdf.view=true`; permisos mutables, descarga, impresión y firma en false.

## Consultas runtime

| Alias | Estructuras | Protección |
|---|---|---|
| `defaulalias` | `ra_rad_estados_modulo_radicacion`, `tipo_doc_entrante` | filtros parametrizados/proyección explícita |
| `defaulalias` | `detalle_gabienete` | `CAMPO_RADICADO=1`, límite 2 y allowlist |
| `defaulaliaswf` | `rutas_workflow` | id parametrizado, límite 2 y regex |
| `defaulaliaswf` | `DAT_ADIC_TAR*` | sufijo sólo desde catálogo validado |
| `defaulaliaswf` | `configuracion_gabinete` | id parametrizado y límite 2 |

Un fallo del engine retorna 500 sanitizado; jamás se interpreta como ausencia.

## Rollback

1. Retirar/deshabilitar primero el endpoint.
2. Revertir API, Services, Repository, DTOs y Models en orden inverso de dependencia.
3. Restaurar las filas desde la evidencia previa; no borrar asignaciones creadas después por negocio.
4. Confirmar permisos de RADICACION, WORKFLOW, DOCUARCHI y PRODUCCION.
5. Ejecutar regresión del listado y visor existentes.

No hay rollback de esquema. Si las tablas legacy no ofrecen atomicidad, aplicar unidades idempotentes y verificar cada una antes de continuar.
