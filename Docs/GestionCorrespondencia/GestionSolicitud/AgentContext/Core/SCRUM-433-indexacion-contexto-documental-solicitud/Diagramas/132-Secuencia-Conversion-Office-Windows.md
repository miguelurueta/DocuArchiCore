# Conversión Office y perfil temporal

Detalle interno, sin endpoint nuevo. Firmas y rutas completas en [04-Funciones.md](../04-Funciones.md). Las notas resumen condiciones reales y no equivalen a llamadas.

```mermaid
sequenceDiagram
participant code_LibreOfficeDocumentConverter as LibreOfficeDocumentConverter [code]
Note over code_LibreOfficeDocumentConverter: ConvertAsync recibe entrada, destino, modo, ejecutable y timeout del servicio existente
alt Ejecutable configurado ausente
code_LibreOfficeDocumentConverter->>code_LibreOfficeDocumentConverter: Fail(code: string, message: string): MiApp.Services.Service.DocumentProcessing.Office.Conversion.OfficeDocumentConverterResult
else Ejecutable disponible
Note over code_LibreOfficeDocumentConverter: Crea destino de artefactos, perfil único bajo temporal del sistema, fuera del árbol profundo
code_LibreOfficeDocumentConverter->>code_LibreOfficeDocumentConverter: ResolveExecutablePath(executablePath: string): string
code_LibreOfficeDocumentConverter->>code_LibreOfficeDocumentConverter: SanitizeLibreOfficeEnvironment(startInfo: System.Diagnostics.ProcessStartInfo): void
Note over code_LibreOfficeDocumentConverter: Process directo, ArgumentList, headless, ventana oculta, lectura concurrente stdout/stderr
alt Timeout o cancelación
Note over code_LibreOfficeDocumentConverter: Termina árbol propio, espera salida, cancelación del llamador se propaga, timeout devuelve OFFICE_CONVERSION_TIMEOUT
else Proceso terminado
alt ExitCode distinto de cero o no existe salida
Note over code_LibreOfficeDocumentConverter: Conserva fallback PDF/A solo si el modo y la entrada ya lo permiten, no aplica a DOC/docx de8019
Note over code_LibreOfficeDocumentConverter: Diagnóstico interno y OFFICE_CONVERSION_FAILED si no hay artefacto
else Artefacto real presente
Note over code_LibreOfficeDocumentConverter: Resultado con ruta derivada y MIME, no modifica el original
end
end
Note over code_LibreOfficeDocumentConverter: finally elimina solo el perfil temporal propio, IOException/UnauthorizedAccess de limpieza no ocultan la causa
end
```
