# Consumo frontend de SCRUM-494

El backend mantiene POST copiar-datos y sus pares lógicos: remitente/tercero_externo/Destinatario_Externo_id_Dest_Ext y destinatario/remitente_interno/Remit_Dest_Interno_id_Remit_Dest_Int. La corrección cambia la procedencia acreditada de Id y añade la protección sugerir sin referencia cuando no puede aplicarse un par válido.

La captura obtiene campos de GET /api/PlantillaRadicado/listaPlantilla. Sus nombres REMITENTE_COR y Destinatario_Cor no deben sustituirse por los nombres REMITENTE/DESTINATARIO del preview al construir el contexto del adaptador. El primer intento del arnés usó esa metadata derivada incorrecta y no se considera fallo demostrado de UI. La repetición usó metadata HTTP real del mismo assembly de API.

El [puente del consumidor](Evidencias/puente-consumidor-real.json) aprobó diez previews reales: el normalizador puro original acepta el cuerpo, el adaptador mantiene las claves lógicas y los mappers originales construyen en memoria Remitente.id_Dest_Ext y Destinatario.id_Remit_Dest_Int con nombres e IDs coherentes. Las sugerencias conservan el par anterior completo, sin agregar texto nuevo a un ID anterior. El estado inicial del formulario es controlado en memoria; no se envió ningún alta ni hubo interacción de navegador.

Se inspeccionaron y ejecutaron sólo las funciones puras necesarias. El hook no se montó, los servicios HTTP de React no se ejecutaron y sus cinco archivos fuente quedaron con los mismos hashes. Este resultado es un puente de contrato con datos y metadata reales, separado de una E2E visual de selector/re-render.

[Prompt FE-04 autocontenido](Prompt-React-FE04.md): contrato, ejemplos anonimizados, flujo activo, pruebas, límites y criterios de aceptación para una implementación o verificación frontend independiente. Primero debe comprobar lo que ya cumple React y modificar sólo ante una necesidad reproducida; SCRUM-494 no ejecuta esa implementación frontend.

Los errores conservan Code/UserMessage, significado de message, HTTP y RequestId. El consumidor debe usar helpers existentes para mensajes funcionales y diagnóstico controlado, sin imprimir secretos o excepciones crudas. Un fallo técnico no se trata como referencia ausente ni como copia exitosa.
