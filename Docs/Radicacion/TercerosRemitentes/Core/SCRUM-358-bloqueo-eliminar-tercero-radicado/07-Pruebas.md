# Pruebas

## Pruebas Focales

Build implicito:

```powershell
dotnet build tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj
```

El build se ejecuto de forma implicita mediante:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "TercerosPlantillaValidacionRepositoryTests|TercerosPlantillaValidacionServiceTests"
```

El comando ejecuta restore/build de los proyectos referenciados antes de correr los tests. No se ejecuto un `dotnet build` separado porque no agrega cobertura adicional frente al build obligatorio de `dotnet test` para este cambio focal.

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "TercerosPlantillaValidacionRepositoryTests|TercerosPlantillaValidacionServiceTests"
```

Estado: ejecutado correctamente en esta rama.

Resultado:

```text
Correctas! - Con error: 0, Superado: 49, Omitido: 0, Total: 49
```

Evidencia:
- `TramiteDiasVencimiento.Tests.dll (net10.0)`.
- Total: 49 pruebas focales.
- Fallos: 0.
- Duracion reportada: 507 ms.

Notas:
- La primera ejecucion en sandbox fallo por permiso al escribir `MiApp.Repository/obj/.../MiApp.Repository.dll`.
- Se reejecuto fuera del sandbox con el mismo comando y finalizo correctamente.
- Persisten warnings preexistentes de restore/vulnerabilidad NuGet y nulabilidad, sin fallos de prueba.

## Cobertura Agregada

`TercerosPlantillaValidacionRepositoryTests.SolicitaPlantillasRadicacionConReferenciaAsync_RetornaPlantillasConRelacion` valida:

- consulta inicial a `ra_script_actividades`;
- consulta de la plantilla dinamica por `Destinatario_Externo_id_Dest_Ext`;
- ausencia de filtro principal por `remit_dest_interno_id_remit_dest_int`.

## Regresion Cubierta

El caso cubre que un radicado con tercero externo se detecte aunque el id no este en la columna interna.

## Pruebas No Ejecutadas

E2E live no requerido para este fix focal. El comportamiento queda cubierto por test unitario de repository y por pruebas existentes del service para bloqueo por plantillas relacionadas.
