# Pruebas

La prueba `test-opsxj-orchestrate-publish-flow.ps1` cubre compatibilidad histórica y reanudación con repos Git y GitHub simulados:

- PR fusionado conserva implementación y SHA.
- Nodo sin PR/merge/diff queda trazable.
- Services espera DTOs.
- SHA nueva reinicia CI una vez.
- CI fallido se conserva y una reanudación posterior se recupera.
- Auto merge rechaza checks pendientes y fusiona solo checks exitosos.
- Reintentos no duplican CI, PR ni metadata.
