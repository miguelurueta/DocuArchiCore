# PROMPT 16 - Lock files de NuGet y restore bloqueado reproducible

## Metadata

| Campo | Valor |
| --- | --- |
| Fuente de decisión | Modelo RNF-04, matriz de reproducibilidad y fase 6 |
| Tipo | Dependencias .NET reproducibles |
| Prioridad | 6 |
| Dependencia | Prompts 10 a 13; integrar con Prompt 14 en CI |
| Ámbito | Proyectos aplicables, configuración NuGet, CI y documentación |

## Prompt

````text
Actúa como implementador senior de .NET, NuGet y CI reproducible. Crea un cambio OpenSpec independiente para completar la reproducibilidad de dependencias del modelo multi-repo.

Lee `global.json`, `NuGet.config`, todos los proyectos backend requeridos por `repo-catalog.json`, el perfil canónico del Prompt 13 y los workflows del Prompt 14.

## Objetivo

El mismo manifiesto Git y el mismo SDK deben restaurar el mismo grafo de paquetes localmente y en CI. Un lock file desactualizado o una fuente no autorizada debe fallar de manera visible antes de declarar exitosa la integración.

## Reglas

1. Determinar por inspección qué proyectos aplicables requieren `packages.lock.json`; no crear archivos vacíos ni modificar dependencias de negocio sin justificación.
2. Versionar lock files correctos y configurar restore bloqueado mediante una política central compatible con todos los repositorios/proyectos involucrados.
3. Local y CI deben usar el mismo modo bloqueado, fuentes autorizadas y SDK.
4. El cambio intencional de dependencias debe actualizar lock files de forma explícita y revisable.
5. El cache de CI puede acelerar, pero nunca reemplaza el lock file como fuente de verdad.
6. Incluir hash/identidad de los lock files o su política dentro del perfil/reporte de validación cuando corresponda.

## No alcance

- No cambiar feeds privados, secretos ni permisos sin autorización administrativa.
- No publicar paquetes internos ni migrar contratos a NuGet; eso es evolución posterior.
- No ocultar un restore no determinista con `--ignore-failed-sources` u opciones equivalentes.

## Pruebas obligatorias

- restore bloqueado exitoso con lock válido;
- lock desactualizado falla;
- fuente de paquete no autorizada falla;
- local y CI usan el mismo flag/modo;
- cambio de dependencia documentado actualiza lock de forma intencional;
- el perfil backend del Prompt 13 informa el resultado y el Prompt 14 lo publica en la atestación.

Documentar el procedimiento de actualización de dependencias, comandos oficiales y riesgos para repositorios satélite. Entregar el resultado de restore/build de los proyectos afectados y las limitaciones que requieran coordinación con administradores de feeds.
````
