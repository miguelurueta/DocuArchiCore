# Casos De Uso

```mermaid
flowchart LR
  Usuario[Usuario radicador] --> Editar[Editar tercero]
  Editar --> Correo[Modificar campo no participante]
  Editar --> Nombre[Modificar nombre empresarial]
  Editar --> Identificacion[Modificar identificacion]
  Correo --> Exito[Guardar sin duplicidad/homonimia]
  Nombre --> Homonimia[Revisar candidatos homonimos]
  Identificacion --> Duplicidad[Bloquear duplicidad fuerte]
```

