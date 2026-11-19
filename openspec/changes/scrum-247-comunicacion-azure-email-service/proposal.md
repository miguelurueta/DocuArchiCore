## Why
SCRUM-246 ya entrega AzureCommunicationServicesEmailProvider y protecciones contra reenvios inciertos. SCRUM-247 consolida ese proveedor: la validacion de contenido persistido, separacion del mapper, timeout acotado, telemetria especifica y salud pasiva necesitan un delta verificable.

## What Changes
- Reutilizar IEmailProvider, IEmailAttachmentProvider, EmailProviderResult y EmailAcsOptions.
- Extraer AzureCommunicationEmailMapper con interfaz y validacion antes de invocar ACS.
- Incorporar limites locales compatibles, timeout vinculado y telemetria sin informacion sensible.
- Incorporar AzureCommunicationHealthCheck pasivo y composicion modular.
- Mantener cuarentena de resultados desconocidos, remitente persistido y adjuntos existentes.
- Pruebas y documentacion propia de SCRUM-247, con validacion documental solo local.

## Capabilities
### New Capabilities
- jira-scrum-247: endurecimiento compatible del adaptador ACS existente.
### Modified Capabilities
- None. Los contratos anteriores se preservan.

## Impact
Jira: https://contasoftcompany.atlassian.net/browse/SCRUM-247
Implementacion: MiApp.Services, DocuArchi.Api y DocuArchiCore.
MiApp.Repository, MiApp.Models, MiApp.DTOs y Abstractions son contexto/dependencias sin delta funcional. Sin frontend, nuevos endpoints, DDL, Certimail, webhooks ni activacion de consumidores.
Normas: openspec/context/OPSXJ_BACKEND_RULES.md y AGENTS.md; LEG-01..08, DOC-01..08 y aplicabilidad ERR-01..08 documentadas en design.md.
