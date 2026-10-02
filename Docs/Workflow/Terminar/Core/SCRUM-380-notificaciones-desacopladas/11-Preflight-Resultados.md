# Resultados del preflight operativo

Fecha de ejecución: 2026-10-02.

## Alcance comprobado

Se ejecutó una consulta de metadatos de solo lectura sobre los tres aliases MySQL presentes en la configuración local de la API. La consulta contó, dentro del esquema seleccionado por cada alias, estas tablas requeridas:

- `ra_email_proceso`;
- `ra_email_proveedor`;
- `ra_email_tipo_envio`;
- `ra_email_configuracion_empresa`.

No se registraron connection strings, credenciales, correos ni valores de configuración sensibles.

| Ambiente | Alias | Accesibilidad | Tablas requeridas presentes | Resultado | Remitente por empresa |
|---|---|---:|---:|---|---|
| Local configurado | `DA` | Sí | 0/4 | No apto: esquema de correo ausente | No verificable |
| Local configurado | `WFR` | Sí | 0/4 | No apto: esquema de correo ausente | No verificable |
| Local configurado | `WF` | Sí | 0/4 | No apto: esquema de correo ausente | No verificable |
| Otros ambientes | No suministrado | Pendiente | Pendiente | No evaluado | No evaluado |

## Interpretación

El SQL funcional `10-Preflight-Operativo.sql` no se ejecutó contra esos tres esquemas porque las cuatro tablas de correo no existen allí. Intentarlo solo produciría un error de tabla ausente y no aportaría una validación de catálogo. En consecuencia:

- no se ha confirmado que `NOTIFICACION_TAREA_WORKFLOW` exista o esté activo en una base operativa;
- no se ha confirmado `AZURE_ACS` ni `NORMAL` en una base operativa;
- no se ha comprobado la cardinalidad de remitentes para ninguna empresa;
- no se declara aprobado ningún ambiente para habilitar la notificación.

Para completar la validación operativa se necesita el alias/base que realmente aloja el esquema de correo y el `idEmpresa` autorizado del ambiente. Sobre esa base se debe ejecutar `10-Preflight-Operativo.sql` sustituyendo únicamente el valor de `@scrum380_id_empresa`.
