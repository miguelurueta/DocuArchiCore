# Fuentes del recorrido autorizado en docuarchi

Copias exactas del runner local y del lector SQL utilizados, conservadas para inspección junto al resultado. No forman parte del arranque de la API ni de CI. Su ubicación de ejecución fue `<Core>/.tmp/`; los `require` y la ruta del lector SQL se resuelven desde allí. No ejecutarlas directamente desde esta carpeta ni tratarlas como una autorización para otro recorrido.

El comando autorizado ejecutado desde Core fue:

```powershell
node .tmp/scrum506-real-e2e.cjs SCRUM-506:perfil-6:permiso-1:autorizado
```

La primera ejecución se detuvo por la representación binaria de SHA1 del proveedor. Se corrigió su lectura y se continuó el mismo recorrido y las mismas claves guardadas con:

```powershell
node .tmp/scrum506-real-e2e.cjs SCRUM-506:perfil-6:permiso-1:autorizado --resume
```

Las copias reflejan esa versión corregida. `--resume` tiene una guarda estricta para aquel estado de interrupción, dos solicitudes previas y coincidencia del evento con la huella de la clave. No inicia otro ciclo ni cambia la intención autorizada. El lector SQL contiene exclusivamente SELECT y cierra cada transacción de lectura con rollback; las mutaciones se realizaron por R10/R11.

Dependencias locales: entrega development verificada de SCRUM-506, configuración privada preexistente de conexión/login, runtime .NET, MySql.Data 6.9.12 y módulos existentes de Tools/e2e-agent. Credenciales, JWT, claves idempotentes y logs privados no se incluyen. El resultado público muestra únicamente huellas de las claves, solicitudes/respuestas sanitizadas, metadatos del vínculo y hashes del resto de las tablas RBAC.

[Resultado](../e2e-base-real-autorizada.json) · [Informe](../e2e-base-real-autorizada.html) · [Alcance y recuperación](../../07-E2E-Base-Real-Autorizada.md).
