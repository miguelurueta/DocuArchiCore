# Email attachment operational checks

Default invocation is a read-only configuration inventory. It emits only allowlisted fields and controlled error codes. JSON comments are supported. Do not pass secrets as command-line arguments.

`python Tools/email-attachments-ops/reconstruct-local-email.py` prepares a private local reconstruction under `.local/r/<run-prefix>` from seven Git HEAD archives plus hashed Email overlays and build metadata. It does not change the source projects, publish commits, start the API or copy the private email test profile. `--resume <full-run-id>` requires the matching saved ownership report and unchanged baseline HEADs. This is local working-tree evidence, not a remote release reconstruction. See `22-Reconstruccion-Aislada.md` in SCRUM-246 documentation for the existing validation runners and verified results.

```powershell
dotnet run --project Tools/email-attachments-ops/EmailAttachmentOps.csproj -- `
 --config ../DocuArchi.Api/appsettings.json --alias DA --check-db
```

`--check-db` reads server version and Email schema metadata. It does not modify the selected database.

`--plan-worker-broker-tests` reads the isolated queue counters and owned loopback MySQL fixture fingerprint. `--run-worker-broker-tests` creates a GUID-tagged temporary Azure queue, exercises the production consumer/processor against real local MySQL with a simulated provider, and removes only its own synthetic rows and verified queue. It sends no emails and preserves the original queue/DLQ, historic Outbox and attachments. Requires namespace-level Manage/Send/Listen, explicit isolation confirmation, and the exact local fixture on 127.0.0.1:33460/email_s246_local. Reports and ownership journals are stored privately under `.local/email-tests/worker-broker`. See `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/20-Worker-Azure-Aislado.md` for results, limits and cleanup safeguards. These two modes cannot combine with other diagnostic modes.

`--check-azure` is a separate read-only network mode. It reads Service Bus queue metadata/runtime counts and peeks at most one message without inspecting its contents or acquiring a message lock. It also queries ACS for a random nonexistent operation without initiating an email. This ACS request is diagnostic only: neither a 404 nor a timeout certifies credentials, sender authorization or send capability. No messages are published, consumed or settled. SDK retries are disabled and requests have bounded timeouts. Reports exclude resource names, credentials, addresses, response bodies and exception messages. Queue isolation still requires operator confirmation; an empty queue does not prove exclusive use. This mode cannot be combined with database/scanner/native-test modes.

```powershell
dotnet Tools/email-attachments-ops/bin/Debug/net10.0/EmailAttachmentOps.dll --config .local/email-tests/email.local.json --check-azure
```

## Explicit one-shot real email test

`--send-local-decreto-test` sends the explicitly user-authorized DECRETO 1080 PDF snapshot, pinned to its exact filename, 5,192,571-byte size and SHA256 in `SelectedPdfTrial`. It parses the PDF, scans it, preserves the five previous Outbox identities and uses its own durable `acs-attachment-decreto1080-journal.json`. It never opens arbitrary requested paths or enables a production business authorizer. `--inspect-local-decreto-test` verifies stored integrity and an owned local backup without sending. See `25-Prueba-Decreto-1080.md` for results.

`--send-local-large-attachment-test` sends one independent synthetic 4 MiB PDF using the configured test recipient, existing local fixture and real scanner/store/broker/Worker/ACS. It validates the PDF with a real parser and preserves the four previous Outbox identities and two historical DLQ messages. Its own durable `acs-attachment-4mib-journal.json` blocks repeat sends. `--inspect-local-large-attachment-test` performs post-send integrity checks and an owned same-disk backup without sending. The persistent activation flags and previous journals are unchanged. These explicit modes cannot combine with other operations. Evidence: `24-Prueba-Adjunto-4MiB.md` in SCRUM-246 documentation.

`--prepare-local-email-test` requires operator-confirmed queue isolation in the private profile, an empty active queue and DLQ, no sessions/forwarding, and the owned loopback MySQL fixture `email_s246_local` on port 33460 with no Outbox rows. It replaces only the known synthetic sender for company 2 with the configured test sender. It does not call ACS or publish messages.

`--send-local-email-test` performs those same checks, then exclusively creates and flushes `.local/email-tests/real-send-journal.json` before dispatch. It sends one synthetic request without attachments through real ServicioDespachoCorreo, Repository/Dapper, AzureServiceBusMessageBus, EmailDispatchWorkerHostedService, AzureServiceBusEmailConsumer, ProcesadorMensajeCorreo and AzureCommunicationServicesEmailProvider. It does not start the HTTP API or recovery Worker. The publication CAS consumes version 1; a process-local processing limit of 2 permits one provider acquisition. Concurrency is 1 and prefetch is 0. Broker activation is process-local; profile/IIS flags stay unchanged.

The journal blocks every subsequent send invocation, including after interruption or an uncertain result. A blocked invocation writes a separate report so it preserves the original evidence. Do not delete the journal, reset Outbox state or replay the DLQ as a substitute for reconciling possible provider acceptance. An uncertain result is not a successful delivery and does not prove that no email was sent.

`--inspect-local-email-test` reads the saved run identity, its exact local Outbox row and peeks at the matching DLQ message. It never sends, acquires or settles a message. The controlled reports contain synthetic identifiers and state only. A mailbox receipt requires user confirmation; an initial ACS acceptance alone is insufficient.

`--diagnose-local-email-test` reads that same owned local Outbox row and compares its sender/recipient with the private profile and active company sender. It reconstructs the real provider's request with the real ACS SDK and an offline transport that throws before every HTTP dispatch. No external HTTP request or database write is possible through that transport. It reports only preparation/signing-header booleans, not the request, addresses, credentials or exception text. This verifies local request preparation; it cannot reconstruct the historical exception, certify remote authorization or prove mailbox delivery.

## ACS resolution and corrected test

`--diagnose-azure-network` compares native DNS resolution for the configured Azure hosts and unsigned HTTPS to the ACS root. `Set-LocalAzureDns.ps1` defaults to a read-only plan; `-Apply` creates two exact-host NRPT rules with public resolvers after checking ownership/conflicts and administrator rights. It preserves adapter DNS settings and saves owned rule identities privately. `-Undo` removes only those saved rules after checking their identity and namespace. No DNS suffix-wide rule or static Azure IP is installed. These rules are local to the test PC.

`--inspect-acs-management` uses an existing Visual Studio identity without interactive login, selecting an already accessible directory with subscriptions if necessary. It reads the matching ACS resource, its linked domains and sender usernames. It never writes Azure or prints tokens. A unique matching username produces a private correction plan using `fromSenderDomain`.

`--correct-local-acs-sender` verifies that plan against the configured endpoint and corrects only company 2 in the owned MySQL fixture and Testing:SenderEmail in the private profile. It saves the profile backup under the ignored directory and leaves historical Outbox snapshots unchanged. SenderEmail is the full authorized username plus `fromSenderDomain`; a region segment must not be added to that value.

`--prepare-local-acs-diagnostic` / `--send-local-acs-diagnostic` provide a distinct, once-only synthetic message while verifying the first historical Outbox/DLQ remains protected. `--prepare-corrected-local-acs-test` / `--send-corrected-local-acs-test` similarly protect both historical runs and use their own `acs-corrected-journal.json`. Active queue must be empty; existing DLQ messages must match exactly the saved historical identities. The corrected test polls the real returned ACS operation until terminal status. Reentry stays blocked and never overwrites the successful result report.

The corrected run completed with Outbox 3 ENVIADO and ACS Succeeded. Subject: `DocuArchi SCRUM-246 - ACS corregido`. The user subsequently confirmed receipt in the separate evidence; the original runtime report retains its pre-confirmation value. Full evidence: `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/17-Resolucion-ACS.md`.

## Real attachment test on the local fixture

`--prepare-local-attachment-test` verifies the owned attachment directory, required Email schema columns, ClamD scanning of the actual synthetic PDF, an EICAR detection control held in memory, and durable storage write/read. It exports the reviewable fixture to `.local/email-tests/attachment-fixture/Prueba-Adjuntos-DocuArchi.pdf`. The temporary storage probe is uniquely owned and immediately removed; committed/prepared attachments are not deleted.

`--send-local-attachment-test` has its own durable `acs-attachment-journal.json`. It requires the previous two quarantined Outbox/DLQ identities and the successful Outbox 3 to remain unchanged. It enables attachments only in its own process, prepares an opaque reference using the real FileEmailAttachmentStore and ClamAvEmailAttachmentScanner, persists and verifies the attachment row/manifest, then runs the real Worker/ACS pipeline. The source adapter returns only the fixed synthetic PDF for the exact fixture identity/context (company 2, user 9, TEST, email_local). It cannot open a cabinet path or business document and is never registered by the API.

`--inspect-local-attachment-test` reads that exact persisted Outbox/attachment after the sending process exits, verifies bytes/hash/manifest with the real store and confirms all three earlier Outbox identities/states. It also creates/verifies a backup of only the owned `.bin`/`.json` pair under `.local/email-tests/attachments-backup/outbox-4`. The backup is on the same local disk; disaster recovery and sharing across servers remain unverified.

The real test produced Outbox 4 ENVIADO and ACS Succeeded. Asunto: `DocuArchi SCRUM-246 - Prueba con adjunto PDF`. File: `Prueba-Adjuntos-DocuArchi.pdf` (714 bytes). Recipient confirmation that the file arrived and opens is recorded separately when provided. No general attachment/broker flag was enabled, no historical email was replayed and no retention deletion was performed. RetentionDays is currently inventory metadata; there is no implemented TTL cleanup just from filling that field. A policy choice and safe cleanup implementation are required before claiming an automated retention lifecycle.

`--check-scanner` sends an in-memory synthetic PDF through the actual attachment scanner, then sends the harmless EICAR test pattern directly to the local ClamD INSTREAM protocol as a positive detection control. No test antivirus file is written to disk. Both results are returned as allowlisted booleans; they do not certify every malware family or production readiness.

The configured local test instance uses `.local/email-tests/email.local.json` (ignored by Git), a dedicated MySQL 8 on loopback port 33460, and ClamD on loopback port 33310. This profile is explicitly supplied to the tool; the API loads it only when DOCUARCHI_EMAIL_CONFIG_FILE explicitly points to its absolute path. Keep it private: it contains only newly generated local-test credentials.

```powershell
dotnet Tools/email-attachments-ops/bin/Debug/net10.0/EmailAttachmentOps.dll --config .local/email-tests/email.local.json --alias email_local --check-db --check-scanner
```

`Start-LocalEmailDependencies.ps1` and `Stop-LocalEmailDependencies.ps1` start/stop the owned local processes, checking saved PID, executable and start time. They do not install Windows services. The current portable MySQL binary resides in the pre-existing temporary MySQL installation; if that installation is removed, startup fails explicitly and needs reprovisioning. Refresh ClamAV signatures before later test sessions using the local `freshclam.conf` and the verified portable `freshclam.exe` (`--quiet` suppresses progress output). Neither script enables broker consumption, attachments or real email delivery.

`--run-isolated-native-tests` is a separate, explicit test mode. It requires a local MySQL server and CREATE/DROP DATABASE privileges. It copies Email structure into a uniquely named `email_s246_test_<hex>` database on that server, creates only synthetic fixtures, adds missing manifest columns only there and exercises the real repository/service/Worker. It starts an owned API process with a private ephemeral JWT key and no external consumers, using port 5022 if free. It never uses a real actor's login or a production signing key.

This mode stops its own API and removes only the database it created. Source schema is fingerprinted before and after. Report: `Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/Evidencias/native-da-latest.json`. Synthetic file/runtime artifacts remain in `.tmp/native-da/<runId>`.

Actual document authorization, antivirus, external broker, provider delivery and recipient mailbox are not tested by simulated dependencies. See `07-Pruebas-Entorno-DA.md` for scope and results.

## Central Email configuration structure

`DocuArchiCore/appsettings.json` now has an `EmailDispatch` section with empty Azure values and activation flags disabled. It serves as the central definition requested by the user. Existing database/session/logging sections were preserved.

| Key below EmailDispatch | What to enter |
|---|---|
| Broker:FullyQualifiedNamespace | Service Bus namespace hostname; inventory value, not the authentication mechanism used by the current adapter. |
| Broker:QueueName | Exact physical name of the exclusive test queue. |
| AzureAcs:Endpoint | Communication Services endpoint, not the Service Bus endpoint. |
| Testing:ServiceBusQueueIsolated | Record whether exclusivity was verified; this metadata flag does not itself enforce isolation. |
| Testing:SenderEmail | Sender approved by Azure and to be configured in ra_email_configuracion_empresa for the authenticated company. |
| Testing:RecipientEmail | Controlled mailbox where real receipt will be checked. |

Keep actual Broker:ConnectionString and AzureAcs:ConnectionString or AccessKey in `.local/email-tests/email.local.json`, which Git ignores, or in private environment variables. The central JSON intentionally contains empty secret values. The existing local profile was extended with empty Azure keys without replacing its generated local database credentials or scanner settings.

The Testing fields are planning data, not consumed automatically by the current dispatcher. The actual sender remains database-driven; setting Testing:SenderEmail does not authorize or select it. The Email application runs in DocuArchi.Api, whose configuration is separate. The API now supports an explicit private profile through DOCUARCHI_EMAIL_CONFIG_FILE; see Docs/Email/Despacho/Core/SCRUM-246-worker-procesamiento-asincrono/12-Configuracion-Privada-IIS.md. Supply the profile separately to the operational tool. Environment variables and command-line arguments retain precedence. Merely filling the central template does not activate the Worker.
# Ensayo HTTP E2E local de SCRUM-246

`--config <perfil-privado> --run-local-http-e2e` ejecuta un único envío con PDF sintético al destinatario de pruebas configurado. Requiere la base local y la cola exclusiva de los ensayos anteriores. Usa el controlador real sobre Kestrel local, JWT temporal validado y los servicios reales hasta ACS. Comprueba HTTP 401/200, trazabilidad, idempotencia, manifiesto, estado de Outbox y liquidación del broker. Excluye el arranque completo de la API, login y frontend. La recepción en la bandeja requiere confirmación del usuario.

El diario `http-e2e-attachment-journal.json` bloquea reenvíos; no borrarlo ni reutilizar este comando para repetir correos. Resultado: `.local/email-tests/http-e2e-attachment-result.json`. No imprime credenciales ni cambia la autenticación principal.
