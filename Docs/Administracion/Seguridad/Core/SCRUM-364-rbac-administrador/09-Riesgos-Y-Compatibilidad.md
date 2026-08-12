# Riesgos y compatibilidad

## Riesgos abiertos

- No hay evidencia del DBA de que el esquema RBAC se haya aplicado en un
  ambiente de prueba ni de su segunda ejecución idempotente.
- La API local en `http://localhost:5000` permitió ejecutar login, menú y los
  dos escenarios E2E documentados. Aún faltan las demás identidades de la
  matriz, Homonimia y las pruebas de aislamiento por alias.
- FE-01 no está implementado en el repositorio React disponible; no es posible
  probar rutas, guardas ni manipulación del frontend.
- No hay identidades de prueba confirmadas para revocación y aislamiento entre
  aliases/tenants.

## Compatibilidad verificada localmente

- La emisión de `perm` mantiene claims legacy y agrega solo permisos
  administrativos activos y distintos.
- El menú conserva los ancestros necesarios de un hijo autorizado.
- Una caída de RBAC no concede acceso administrativo.
- La E2E confirmó que permisos declarados desde body, query o headers no
  elevan la autorización del JWT para la operación de Contexto Histórico.

El riesgo residual impide declarar el cambio aprobado hasta ejecutar la matriz
live completa con evidencia sanitizada.

## Rollback

SCRUM-364 no cambia código de producción ni aplica SQL; su rollback consiste
en retirar el commit de pruebas y documentación si fuera necesario. El rollback
del esquema y de perfiles RBAC sigue el procedimiento controlado del DBA y no
puede ejecutarse desde la aplicación.
