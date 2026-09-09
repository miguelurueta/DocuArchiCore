# Diagrama entidad-relación de la base de datos

Fuente: `Docs/DataModel/StorageEngine-Tables.md`.

El diagrama incluye las 22 tablas definidas en el DDL consolidado y las 14 tablas
adicionales alcanzadas por sus claves foráneas. Las entidades cuyo nombre termina
en `[referenciada]` no tienen su definición `CREATE TABLE` en el archivo fuente;
solo se conoce la columna que participa en la relación.

```mermaid
erDiagram
    system1 {
        int IDENTI PK
        int id_gabinete
        string DISCO
    }
    disco_detalle {
        string GABINETE
        string DISCO
    }
    mercantil {
        int ID PK
        int ID_EXPEDIENTE
        int ID_UNIDAD_CONSERVACION
    }
    registro_producion_documental {
        int ID_REGISTRO_PRODUCION_DOCUMENTAL PK
        int remit_dest_interno_idremit_dest_interno FK
        int EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE FK
        string UNIDADCONSERVA FK
    }
    expediente_archivo {
        int ID_EXPEDIENTE PK
        int UNIDAD_CONSERVACION_ID_UNIDAD_CONSERVACION FK
        int Id_registro_proceso FK
        int Id_registro_procedimiento FK
        int ra_auto_registro_expediente_id_auto_registro FK
        string CODIGO_AREA_TRD FK
        int ID_FONDO FK
        int Id_tipos_ciclo_archivo FK
        string NOMBRE_CICLO_ARCHIVO FK
        int ID_TIPO_UNIDAD_DOCUMENTAL FK
        string NOMBRE_TIPO_UNIDAD_DOCUMENTAL FK
        int TIPO_UNIDAD_ID_TIPO FK
        string TIPO_UNIDAD_CONSERVACION FK
        int ID_SUB_AREA FK
        string NOMBRE_SUB_AREA FK
        int RA_TIP_EXPE_ID_TIPO_EXPEDIENTE FK
    }
    unidad_conservacion {
        int ID_UNIDAD_CONSERVACION PK
        string CODIGO_UNICO UK
        int ID_SUB_AREA FK
        string NOMBRE_SUB_AREA FK
        int ENTREPANO_ID_ENTREPANO FK
    }
    ra_cert_indice_expediente {
        int id_cert_indice_expediente PK
        int expediente_archivo_ID_EXPEDIENTE FK
        int registro_producion_documental_ID_REGISTRO_PRODUCION_DOCUMENTAL FK
    }
    logdocuarchi {
        int Id_log_docuarchi PK
    }
    series_documentales {
        int Id_Series PK
        int Ra_registro_instrumento_archivistico_id_instrumento FK
        int ra_m_sistema_meta_datos_id_sistema_meta_datos FK
    }
    subseries_documentales {
        int Id_SubSeries PK
        int Series_Documentales_Id_Series
        int Ra_registro_instrumento_archivistico_id_instrumento FK
    }
    ra_tipo_documento {
        int ID_TIPO_DOCUMENTO PK
    }
    tipos_doc_subseries {
        int Id_Tipos_Doc_SubSeries PK
        int SubSeries_Documentales_Id_SubSeries
    }
    ra_email_proveedor {
        int id_email_proveedor PK
        string codigo UK
    }
    ra_email_tipo_envio {
        int id_email_tipo_envio PK
        string codigo UK
    }
    ra_email_estado_catalogo {
        int id_email_estado_catalogo PK
        string codigo UK
    }
    ra_email_proceso {
        int id_email_proceso PK
        string codigo UK
    }
    ra_email_outbox {
        int id_email_outbox PK
        int id_email_proceso FK
        int id_email_outbox_origen FK
        string message_id UK
    }
    ra_email_idempotencia {
        int id_email_idempotencia PK
        int id_email_outbox FK
        string idempotency_key UK
    }
    ra_email_estado {
        int id_email_estado PK
        int id_email_outbox FK
    }
    ra_email_dlq {
        int id_email_dlq PK
        int id_email_outbox FK
    }
    ra_email_evidencia_certificada {
        int id_email_evidencia_certificada PK
        int id_email_outbox FK
    }
    ra_email_webhook_evento {
        int id_email_webhook_evento PK
        string event_id UK
    }

    remit_dest_interno_ref {
        int id_Remit_Dest_Int PK
        string nota "referenciada"
    }
    sub_areas_depart_radicacion_ref {
        int ID_SUB_AREA PK
        string Nombre_Area UK
        string nota "referenciada"
    }
    ra_registro_proceso_ref {
        int Id_registro_proceso PK
        string nota "referenciada"
    }
    ra_registro_procedimiento_ref {
        int Id_registro_procedimiento PK
        string nota "referenciada"
    }
    ra_auto_registro_expediente_ref {
        int id_auto_registro PK
        string nota "referenciada"
    }
    areas_depart_radicacion_ref {
        string Codigo_Area PK
        string nota "referenciada"
    }
    ra_de_fondo_documental_ref {
        int Id_fondo_documental PK
        string Nombre_fondo_documental UK
        string nota "referenciada"
    }
    ra_de_tipos_ciclos_archivo_ref {
        int Id_tipos_ciclo_archivo PK
        string Nombre_Tipo_ciclo_archivo UK
        string nota "referenciada"
    }
    tipos_unidad_documental_ref {
        int ID_TIPO_UNIDAD_DOCUMENTAL PK
        string NOMBRE_TIPO_UNIDAD_DOCUMENTAL UK
        string nota "referenciada"
    }
    tipo_unidad_conservacion_ref {
        int ID_TIPO_UNIDAD PK
        string NOMBRE_TIPO_UNIDAD UK
        string nota "referenciada"
    }
    ra_tipo_expediente_ref {
        int ID_TIPO_EXPEDIENTE PK
        string nota "referenciada"
    }
    entrepano_ref {
        int ID_ENTREPANO PK
        string nota "referenciada"
    }
    ra_registro_instrumento_archivistico_ref {
        int id_instrumento PK
        string nota "referenciada"
    }
    ra_m_sistema_meta_datos_ref {
        int id_sistema_meta_datos PK
        string nota "referenciada"
    }

    remit_dest_interno_ref ||--o{ registro_producion_documental : remitente
    expediente_archivo ||--o{ registro_producion_documental : contiene
    unidad_conservacion ||--o{ registro_producion_documental : conserva
    unidad_conservacion ||--o{ expediente_archivo : agrupa
    ra_registro_proceso_ref ||--o{ expediente_archivo : proceso
    ra_registro_procedimiento_ref ||--o{ expediente_archivo : procedimiento
    ra_auto_registro_expediente_ref o|--o{ expediente_archivo : autorregistro
    areas_depart_radicacion_ref ||--o{ expediente_archivo : area
    ra_de_fondo_documental_ref ||--o{ expediente_archivo : fondo_por_id
    ra_de_fondo_documental_ref ||--o{ expediente_archivo : fondo_por_nombre
    ra_de_tipos_ciclos_archivo_ref ||--o{ expediente_archivo : ciclo_por_id
    ra_de_tipos_ciclos_archivo_ref ||--o{ expediente_archivo : ciclo_por_nombre
    tipos_unidad_documental_ref ||--o{ expediente_archivo : tipo_por_id
    tipos_unidad_documental_ref ||--o{ expediente_archivo : tipo_por_nombre
    tipo_unidad_conservacion_ref ||--o{ expediente_archivo : unidad_por_id
    tipo_unidad_conservacion_ref ||--o{ expediente_archivo : unidad_por_nombre
    sub_areas_depart_radicacion_ref ||--o{ expediente_archivo : subarea_por_id
    sub_areas_depart_radicacion_ref ||--o{ expediente_archivo : subarea_por_nombre
    ra_tipo_expediente_ref ||--o{ expediente_archivo : tipo_expediente
    sub_areas_depart_radicacion_ref ||--o{ unidad_conservacion : subarea_por_id
    sub_areas_depart_radicacion_ref ||--o{ unidad_conservacion : subarea_por_nombre
    entrepano_ref ||--o{ unidad_conservacion : ubicacion
    expediente_archivo ||--o{ ra_cert_indice_expediente : certifica
    registro_producion_documental ||--o{ ra_cert_indice_expediente : indexa
    ra_registro_instrumento_archivistico_ref ||--o{ series_documentales : instrumento
    ra_m_sistema_meta_datos_ref ||--o{ series_documentales : metadatos
    ra_registro_instrumento_archivistico_ref ||--o{ subseries_documentales : instrumento
    ra_email_proceso ||--o{ ra_email_outbox : clasifica
    ra_email_outbox o|--o{ ra_email_outbox : origen
    ra_email_outbox ||--o| ra_email_idempotencia : deduplica
    ra_email_outbox ||--o{ ra_email_estado : historial
    ra_email_outbox ||--o| ra_email_dlq : fallo
    ra_email_outbox ||--o{ ra_email_evidencia_certificada : evidencia
```

## Relaciones probables no declaradas como claves foráneas

El DDL contiene columnas con semántica relacional, pero no declara restricciones
para ellas. Por ello no se mezclan con las relaciones confirmadas del diagrama:

- `subseries_documentales.Series_Documentales_Id_Series` → `series_documentales.Id_Series`.
- `tipos_doc_subseries.SubSeries_Documentales_Id_SubSeries` → `subseries_documentales.Id_SubSeries`.
- Los campos `mercantil.ID_EXPEDIENTE` e `ID_UNIDAD_CONSERVACION` parecen apuntar a
  `expediente_archivo` y `unidad_conservacion`.
- `ra_email_proceso.proveedor_envio_defecto` y `tipo_envio_defecto` parecen usar los
  códigos de `ra_email_proveedor` y `ra_email_tipo_envio`.
- `ra_email_outbox.estado_envio` y las tablas de seguimiento parecen usar el código
  de `ra_email_estado_catalogo`.
- `ra_email_webhook_evento` se correlaciona con el outbox mediante identificadores de
  mensaje, pero el DDL no declara una clave foránea.

## Cobertura y límite

Este es el modelo completo que puede demostrarse con el DDL versionado. No equivale
a una introspección de la instancia en ejecución: las cadenas de conexión del
repositorio están vacías y el sistema usa tablas dinámicas (por ejemplo, gabinetes
y plantillas), que pueden existir únicamente en una base desplegada.
