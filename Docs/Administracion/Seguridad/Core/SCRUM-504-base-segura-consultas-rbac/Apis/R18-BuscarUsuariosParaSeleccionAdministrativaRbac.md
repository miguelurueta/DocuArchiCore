# R18 — Buscar usuarios para selección administrativa

## Objetivo y contrato

GET `/api/administracion/seguridad/rbac/usuarios`. Método: `BuscarUsuariosParaSeleccionAdministrativaRbacAsync`.
JWT de Gestión acreditado y `perm=ADM_RBAC_CONSULTAR`, con autoridad vigente en la misma unidad antes de revelar recursos. Filtros: Page, PageSize, Buscar, Activo. Page>=1, PageSize 1..100 (defecto 25), Buscar<=120, Modulo<=80 cuando aplique. Rechazar filtros reconocidos incompatibles con la ruta; no aceptar alias, actor autenticado, SQL u orden del cliente.

Buscar literal por ID/login; orden Login, UsuarioId. Activo filtra Estado_Usuario=1. Incluye personas sin perfiles y no expone nombre personal, área, correo ni datos documentales.

Resultado: `AppResponses<RbacUsuarioSeleccionDto[]>`, `data` arreglo y `meta.Total/Page/PageSize/RequestId` en PascalCase interno. success/message/data/meta/errors conservan casing y significado. Total refleja el filtro completo, no el tamaño de página. R17 ordena Codigo/Id del permiso.

Firma contrastada con Roslyn:

```text
BuscarUsuariosParaSeleccionAdministrativaRbacAsync(filtro: MiApp.DTOs.DTOs.Administracion.Seguridad.Rbac.RbacConsultaFiltroDto, cancellationToken: System.Threading.CancellationToken): System.Threading.Tasks.Task<Microsoft.AspNetCore.Mvc.IActionResult>
```

## Caso de uso UC-10

Actor: operador de Gestión con capacidad vigente. Precondición: ámbito aislado configurado y esquema disponible. Flujo: autenticación, política, contexto, validación de filtros, unidad RepeatableRead, autoridad actual, existencia de perfil cuando aplica, COUNT y página por DapperCrud, mapping y envelope. Alternativa: resultado vacío 200. Errores: 400 filtros inválidos, 401 autenticación ausente, 403 capacidad/ámbito denegado, 404 perfil inexistente para R17, 503 fuente no disponible, 500 inesperado controlado. No se crean vínculos ni perfiles.

## Diagnóstico y pruebas

Fábrica/frontera existentes preservan causa y diagnóstico seguro con Stage/Operation/TechnicalCode/TechnicalDetail y RequestId en Production. No publicar SQL, datos personales adicionales ni excepciones crudas. Pruebas: RbacAmpliacionContratoTests y RbacAmpliacionMysqlTests, ejecutadas con proveedor real y fixture aislado; reporte en `evidencias/ampliacion-mysql51-real.json` del cambio OpenSpec. El resultado no certifica UI.

## Diagramas propios

- [01-Casos-De-Uso.md](../Diagramas/BuscarUsuariosParaSeleccionAdministrativaRbac/01-Casos-De-Uso.md).
- [02-Secuencia.md](../Diagramas/BuscarUsuariosParaSeleccionAdministrativaRbac/02-Secuencia.md).
- [03-Estados.md](../Diagramas/BuscarUsuariosParaSeleccionAdministrativaRbac/03-Estados.md).
- [04-Clases.md](../Diagramas/BuscarUsuariosParaSeleccionAdministrativaRbac/04-Clases.md).
