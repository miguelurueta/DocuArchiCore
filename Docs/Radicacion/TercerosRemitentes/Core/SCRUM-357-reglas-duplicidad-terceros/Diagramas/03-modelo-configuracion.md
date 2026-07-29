# Modelo de Configuracion

```mermaid
erDiagram
    plantilla_validacion ||--o{ campos_plantilla_validacion : configura
    plantilla_validacion ||--o{ ra_tercero_regla_duplicidad : tiene
    ra_tercero_regla_duplicidad ||--o{ ra_tercero_regla_duplicidad_campo : define
    campos_plantilla_validacion ||--o{ ra_tercero_regla_duplicidad_campo : referencia
    ra_tercero_duplicidad_normalizador ||--o{ ra_tercero_regla_duplicidad_campo : normaliza
    ra_tercero_duplicidad_comparador ||--o{ ra_tercero_regla_duplicidad_campo : compara

    plantilla_validacion {
        int Id_Plantilla_Validacion
        string Nombre_Plantilla
        int Estado_Plantilla
    }

    campos_plantilla_validacion {
        int Id_campo_Plantilla
        int Plantilla_Validacion_Id_Plantilla_Validacion
        string Nombre_Campo
        int Unico_campo
        int Visible_Campo
    }

    ra_tercero_regla_duplicidad {
        int id_regla_duplicidad
        int plantilla_validacion_id_plantilla_validacion
        string codigo_regla
        string accion
        int prioridad
        int activo
    }

    ra_tercero_regla_duplicidad_campo {
        int id_regla_duplicidad_campo
        int id_regla_duplicidad
        int id_campo_plantilla
        string codigo_normalizador
        string codigo_comparador
        int requiere_unico_campo
        int activo
    }
```
