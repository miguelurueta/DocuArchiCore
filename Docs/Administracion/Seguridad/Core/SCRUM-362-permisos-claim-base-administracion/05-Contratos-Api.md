# Contratos de autenticacion y JWT

No se agrega ni renombra una API HTTP. Se mantiene el login actual y su `AppResponses<object>`; el cambio es aditivo dentro del JWT devuelto por ese contrato.

| Elemento | Antes | Despues |
|---|---|---|
| Tipo de claim de permiso | `perm` legacy repetible | El mismo `perm` con legacy + `ADM_*`. |
| Usuario sin perfil RBAC | Login/claims legacy | Mismo comportamiento, cero `ADM_*`. |
| Fuente RBAC no disponible | No integrada en login | Login legacy, cero `ADM_*`, sin detalles tecnicos expuestos. |
| Datos de autorizacion del cliente | No autorizados | Siguen prohibidos. |

Ejemplo conceptual de payload JWT decodificado (no se registra ni se persiste el token):

```json
{
  "usuarioid": "27",
  "defaulalias": "DA",
  "perm": ["ga.manager.produccion", "ADM_MENU_VER", "ADM_CTX_HIST_CONSULTA"]
}
```

Los permisos administrativos no se duplican en otra claim ni se sustituyen por `ADMINISTRADOR`. Los errores de la fuente RBAC son internos: no cambian el status HTTP exitoso de un login legacy valido ni exponen `ex.Message`, SQL, rutas, tokens o cadenas de conexion.
