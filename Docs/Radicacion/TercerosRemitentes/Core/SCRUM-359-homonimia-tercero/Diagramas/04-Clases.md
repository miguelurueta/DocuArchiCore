# Clases

```mermaid
classDiagram
  class TerceroGuardarRequestDto {
    int IdScript
    Dictionary Campos
    bool ConfirmarHomonimia
    string CodigoConfirmacionHomonimia
  }
  class TerceroOperacionResponseDto {
    int IdScript
    int IdRegistro
    TerceroDuplicidadResultadoDto Duplicidad
    TerceroDuplicidadResultadoDto Homonimia
  }
  class TercerosPlantillaValidacionService
  class TercerosDuplicidadValidacionService
  class TercerosDuplicidadReglasRepository
  TercerosPlantillaValidacionService --> TercerosDuplicidadValidacionService
  TercerosDuplicidadValidacionService --> TercerosDuplicidadReglasRepository
```
