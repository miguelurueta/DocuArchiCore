# Revision backend y secuencia de publicacion485+487

El usuario autoriza continuar y mergear con ventana publica temporal por el limite de GitHub Actions, restaurando PRIVATE al finalizar. React queda fuera de este cierre; su seguimiento externo conserva evidencia sin bloquear backend.

## Versiones y revision

Las cinco ramas canonicas locales no estan atrasadas respecto a main. Los commits previos adicionales de Repository/Services tambien corresponden a485, no son cambios ajenos. La revision LEG contra origin/main comprueba139miembros sin hallazgos. La publicacion incluye el consumidor compatible487 sin cerrar sus tareas globales4.3/4.5.

Orden: Models -> Repository -> Services -> API -> Core. Los cinco repos requieren PR y checks reales; el merge del predecesor se comprueba antes del siguiente. API/Models tienen cambios reales de487 y se declaran implementation_required en sync/state; no se usa su antigua clasificacion de trazabilidad para omitirlos. DTOs y Abstractions no cambian ni se abren al publico.

## Documentacion y contexto

Se preserva la separacion por SCRUM. Esta carpeta485 incorpora el inventario de las tres fuentes API/Models necesarias para integrar la combinacion y enlaza el inventario487. Sus13fuentes Workflow Services/Repository permanecen documentadas en su carpeta propia y se validan por separado con el mapa de contexto completo, incluido DTOs de solo lectura. Las exclusiones de485 son explicitas y justificadas; no son ausencia de revision. Los modelos/DTOs sin diff de487 son contexto historico y no generan PRs vacias.

La validacion estructural DOC no acredita cobertura conductual total. Se conservan las E2E de negocio ya ejecutadas, la aceptacion del marcador22.4 y las pruebas HTTP Production, rollback, sanitizacion, causa y correlacion de las suites. No se realizan nuevas altas, cierres o envios de negocio para publicar. No se atribuye fidelidad de interfaz a estas pruebas.

## Ventana de visibilidad

Utilizar Tools/jira-open/repo-visibility.ps1 con repositorios explicitos, PUBLIC antes de las validaciones/merge y PRIVATE en finally para cada repo, comprobando su estado final. Mantener los checks y los gates normales; no usar force, admin, skip ni tratar un fallo de cuota como PASS. Conservar evidencia de los comandos, PRs, checks y merges reales.

La revison final y20.5 se completan solamente tras fijar el contexto verificado.10.5 registra publicacion/medicion y10.6 entrega los resultados, sin confundirlos con validacion frontend. Los informes historicos y el paquete QA previo conservan sus versiones y hashes.


## Plan inmutable y verificacion Node

El build-manifest fija siete SHA: cinco ramas de integracion aprobadas y DTOs/Abstractions en sus bases sin cambios. Se valida el contrato y se verificara accesibilidad remota antes de las PRs. La unidad CI usa el snapshot funcional del coordinador; los metadatos posteriores no se convierten en otra implementacion. Unidades Node:121PASS/una omitida en29archivos. El intento sin filtro incluyo otros SCRUM y fallo12casos por credenciales/fixtures live ausentes y DLL Debug de OCR; no se presenta como PASS ni se corrigen esas areas. El perfil CI existente selecciona el ticket; las pruebas de negocio485 ya documentadas no se repiten.
