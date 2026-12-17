# Reconstrucción local de integración — SCRUM-509

PASS: siete SHA materializados en un directorio temporal dedicado, restore bloqueado mediante NuGet.config y compilación Release. Duración nativa: 104496 ms. Services/API ya fusionados; Core usa el snapshot funcional inmutable 96a353076dc57118b0729c157c8be9270bbc3b07, previo a su merge final.

[Manifiesto ejecutado](manifiesto-ejecutado.json), [reporte nativo](resultado-native.json), [salida original](salida-native.log), [comandos](commands.json) y [resumen](resumen.json). El perfil nativo difiere ejecución de API/pruebas: se ejecutó adicionalmente el binario Release reconstruido, con dos logins normales y catorce HTTP, Swagger 200/once operaciones/nueve permisos, filas comparadas iguales y host detenido. No se declara repetida la suite .NET ni E2E-R/A/D por esta reconstrucción.

[Smoke HTTP real](../../E2E/Diagnostico-Existente/scrum509-reconstructed-readonly-33f8c1af-199b-4c3b-9fdf-bf37e1099d32/resultado.json). El primer intento del smoke se detuvo en un 500/IDX10703 porque el clon limpio no contiene la clave JWT privada; se conserva como antecedente. El intento aprobado suministró la configuración Production existente solo al entorno del host propio: sin cambios de archivos, tokens fabricados ni comandos de procesamiento.
