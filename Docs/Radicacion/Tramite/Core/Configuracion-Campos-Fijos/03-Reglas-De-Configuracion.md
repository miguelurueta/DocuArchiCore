# Reglas De Configuracion

## Seccion

```json
{
  "Radicacion": {
    "CamposFijos": {
      "Asunto": {
        "Alias": "Asunto",
        "MaxLength": 60,
        "Equivalentes": [ "ASUNTO" ]
      },
      "Anexos_Cor": {
        "Alias": "Anexos del Radicado",
        "MaxLength": 60,
        "Equivalentes": [ "ANEXOS_COR" ]
      }
    }
  }
}
```

## Precedencia

1. Configuracion valida en `Radicacion:CamposFijos`.
2. Defaults internos de compatibilidad.
3. Longitud fisica o de detalle de plantilla para campos no gobernados.

## Longitud Efectiva

```csharp
longitudEfectiva = Math.Min(longitudFisica, longitudFuncionalConfigurada);
```

Valores `MaxLength` nulos, cero o negativos se ignoran y caen al default seguro del campo. La politica no trunca datos: la validacion falla de forma controlada cuando el valor supera la longitud efectiva.

## Cambio Sin Recompilar

Para ampliar o reducir la longitud funcional de `Asunto` o `Anexos_Cor`, ajustar `MaxLength` en configuracion y reiniciar el proceso de API si el entorno no aplica recarga automatica de configuracion.

En desarrollo local la misma seccion debe existir en `appsettings.Development.json`, porque ese archivo puede sobreponer la configuracion base de `appsettings.json`.
