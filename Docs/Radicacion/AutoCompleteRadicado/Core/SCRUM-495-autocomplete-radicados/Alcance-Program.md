# Alcance documental del registro en Program

El diff de SCRUM-495 en `DocuArchi.Api/Program.cs` añade una sola llamada: `builder.Services.AddBusquedaRadicados(builder.Configuration)`. No crea ni modifica métodos del bootstrap.

El archivo conserva su declaración `context` en documentation-local.json, por lo que sus bytes participan del análisis semántico y del sourceDigest. La exclusión justificada afecta al inventario del bootstrap histórico: la extensión modular nueva sí está incluida y documentada, con sus registros y pruebas de DI/host referidos en [cambios técnicos](03-Cambios-Tecnicos.md) y [pruebas](07-Pruebas.md). La exclusión no elimina Program del contexto ni declara verificado todo el host por inspección estática.

El gate de publicación contrasta archivos C# modificados con include/exclude; context por sí solo no cumple esa comprobación de alcance. La justificación hace explícita la frontera existente. El inventario permanece en 79 símbolos del componente y los cuatro diagramas canónicos conservan su alcance.
