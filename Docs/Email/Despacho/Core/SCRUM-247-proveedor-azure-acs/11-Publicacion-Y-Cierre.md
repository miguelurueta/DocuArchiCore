# Publicacion y cierre SCRUM-247

Estado de las tareas: **38 completadas, 0 pendientes**. Implementacion del adaptador ACS, composicion DI, pruebas y documentacion entregadas.

| Repositorio | PR | Commit mergeado |
|---|---|---|
| DocuArchi.Api | https://github.com/miguelurueta/DocuArchi.Api/pull/266 | 4bda047f6f59d810d1ca9d7930f66a948101721a |
| DocuArchiCore | https://github.com/miguelurueta/DocuArchiCore/pull/787 | 8f1369b71d4cd40811e725d4e3c3cce21f5f3de4 |
| MiApp.Services | https://github.com/miguelurueta/MiApp.Services/pull/340 | 70004eeb1f24926c9d9d3788bbc70f9e5258df5a |

Validacion local: 311 pruebas correctas, cero fallos y dos pruebas externas omitidas. Las 68 focales estan incluidas en la regresion. Documentacion del delta: 97 simbolos, cuatro diagramas Mermaid y esquema TXT con 17 firmas; cuatro casos de uso. Pasaron nueve mutaciones documentales, 37 pruebas de herramientas existentes, 25 del validador local y revision LEG de 16 miembros.

CI funcional completo: https://github.com/miguelurueta/DocuArchiCore/actions/runs/44606747406 (intento 2, success). CI del commit posterior de coordinacion: https://github.com/miguelurueta/DocuArchiCore/actions/runs/44608395696 (intento 2, success).

El orquestador interpreta un job auxiliar omitido como fallo aunque el gate agregado este aprobado. La operacion final uso el merge normal protegido de GitHub con SHA esperado y gate verificados; evidencia en Evidencias/core-merge-proof.json. No se cambiaron workflows ni se reescribieron checks.

Se corrigieron referencias historicas y filas obsoletas del inventario SCRUM-245. Los nueve diagramas de SCRUM-246 conservan sus hashes. Archivos del delta y responsabilidades: 02-Cambios-Tecnicos.md; inventario exacto: 07-Inventario-Tecnico.md; recorrido completo: Esquema-Flujo-Tecnico.txt y referencia integral previa.

Limites: las pruebas no envian correo externo, no certifican entrega ACS de esta version y no sustituyen la validacion del entorno real. El health check es pasivo. Las dos pruebas de API/base viva quedaron omitidas expresamente. La correspondencia estructural no prueba por si sola fidelidad completa del comportamiento ni cobertura de todo el backend.

Las ventanas publicas autorizadas se restauran a PRIVATE. La confirmacion final de privacidad y el estado de cierre del flujo se conservan en las evidencias operativas; no se confunden con una prueba de entrega remota.
