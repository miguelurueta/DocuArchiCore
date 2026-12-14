# SCRUM-508 — HTTP y filas sobre datos existentes

Resultado: failed. Tabla: docuarchi.ra_usuario_preferencia_sidebar.

Credenciales y tokens ocultos. Las identidades y filas corresponden a las bases existentes, sin clonación ni datos sintéticos.

## HTTP 1: POST /api/accout/ValidaUserAplicacion

```json
{
  "id": 1,
  "startedAtUtc": "2026-12-14T13:35:19.982Z",
  "userId": null,
  "request": {
    "method": "POST",
    "path": "/api/accout/ValidaUserAplicacion",
    "headers": {
      "Content-Type": "application/json"
    },
    "body": {
      "IdEmpresa": 2,
      "IdModulo": 12,
      "User": "LUZ.AGUILERA",
      "Password": "[OCULTO]"
    }
  },
  "failure": {
    "type": "TypeError",
    "code": "UND_ERR_SOCKET",
    "message": "fetch failed"
  },
  "durationMs": 31
}
```

## SQL: before

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:35:18.6295589Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [],
  "totalTableRows": 0,
  "status": "passed"
}

```

## SQL: estado-final

```json
{
  "issueKey": "SCRUM-508",
  "observedAtUtc": "2026-12-14T13:35:20.4076848Z",
  "source": "existing_local_database",
  "server": [
    {
      "serverVersion": "5.1.37-community",
      "databaseName": "docuarchi",
      "port": 3306
    }
  ],
  "existingAccounts": [
    {
      "id_Remit_Dest_Int": 136,
      "Login_Usuario": "carolina.cruz",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 139,
      "Relacion_Da": 8
    },
    {
      "id_Remit_Dest_Int": 141,
      "Login_Usuario": "LUZ.AGUILERA",
      "Estado_Usuario": 1,
      "EMPRESA_GESTION_DOCUMENTAL_ID_EMPRESA": 2,
      "Relacion_Workflow": 137,
      "Relacion_Da": 4
    }
  ],
  "module": [
    {
      "ID_MODULO": 12,
      "TIPO_MODULO": "GESTOR DOCUMENTAL",
      "defaultDbAlias": "DA",
      "ESTADO_MODULO": 1,
      "RequiereSegundoFactor": 0
    }
  ],
  "table": "docuarchi.ra_usuario_preferencia_sidebar",
  "tableExistedAtStart": true,
  "directDataWrites": false,
  "databaseDDLExecuted": false,
  "tableExists": true,
  "tableDefinition": [
    {
      "Table": "ra_usuario_preferencia_sidebar",
      "Create Table": "CREATE TABLE \u0060ra_usuario_preferencia_sidebar\u0060 (\n  \u0060usuario_gestion_id\u0060 int(10) unsigned NOT NULL,\n  \u0060sidebar_color\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060sidebar_pattern\u0060 varchar(16) CHARACTER SET ascii COLLATE ascii_bin NOT NULL,\n  \u0060revision\u0060 int(11) NOT NULL,\n  \u0060created_at\u0060 datetime NOT NULL,\n  \u0060updated_at\u0060 datetime NOT NULL,\n  PRIMARY KEY (\u0060usuario_gestion_id\u0060),\n  CONSTRAINT \u0060fk_ra_usuario_preferencia_sidebar_usuario\u0060 FOREIGN KEY (\u0060usuario_gestion_id\u0060) REFERENCES \u0060remit_dest_interno\u0060 (\u0060id_Remit_Dest_Int\u0060)\n) ENGINE=InnoDB DEFAULT CHARSET=latin1"
    }
  ],
  "verificationSql": "SELECT usuario_gestion_id,sidebar_color,sidebar_pattern,revision,created_at,updated_at FROM ra_usuario_preferencia_sidebar WHERE usuario_gestion_id IN (136,141) ORDER BY usuario_gestion_id",
  "rows": [],
  "totalTableRows": 0,
  "status": "passed"
}

```
