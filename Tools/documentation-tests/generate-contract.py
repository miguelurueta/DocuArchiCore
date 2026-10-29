import json
from pathlib import Path
root=Path.cwd()
docs=root/'Docs/Email/Despacho/Core/SCRUM-244-controlador-correo'
symbols=json.loads((root/'.tmp/scrum244-compiled-symbols.json').read_text(encoding='utf-8'))
sources=json.loads((docs/'review-scope.json').read_text(encoding='utf-8'))
def write(file,text): (docs/file).write_text(text.strip()+'\n',encoding='utf-8')
def sym(type,name=None):
    found=[s for s in symbols if s['type'].endswith('.'+type) and (s['kind']=='type' if name is None else s['name']==name)]
    if name == "SolicitarEnvioAsync": found=[x for x in found if "idEmpresa: int" in x["signature"]]
    assert len(found)==1,(type,name,len(found))
    return found[0]
def node(id,type=None,label=None,category='code'):
    s=sym(type) if type else None
    return dict(id=category+'_'+id,category=category,label=label or (type+' [code]'),**(dict(symbol=s['id']) if s else {}))
def concept(id,label): return node(id,label=label+' [concept]',category='concept')
def external(id,label): return node(id,label=label+' [external]',category='external')
manifest=dict(schemaVersion=1,sources=sources,symbols=symbols,relations=[],diagrams=[])
for impl,interface in [('ServicioDespachoCorreo','IServiceDespachoCorreo'),('RepositorioCorreo','IRepositorioCorreo'),('ServicioColaCorreo','IServicioColaCorreo'),('MessageBus','IMessageBus'),('AzureServiceBusMessageBus','IMessageBus'),('IdempotencyKeyFactory','IIdempotencyKeyFactory'),('ClaimValidationService','IClaimValidationService'),('CurrentUserService','ICurrentUserService'),('DisabledEmailRecipientExistenceValidator','IEmailRecipientExistenceValidator')]:
    manifest['relations'].append(dict(kind='implements',**{'from':sym(impl)['type'],'to':sym(interface)['type']}))
for impl,dep in [('ControladorCorreo','IServiceDespachoCorreo'),('ControladorCorreo','IClaimValidationService'),('ServicioDespachoCorreo','IRepositorioCorreo'),('ServicioDespachoCorreo','IServicioColaCorreo'),('ServicioDespachoCorreo','IIdempotencyKeyFactory'),('ServicioColaCorreo','IMessageBus'),('ClaimValidationService','ICurrentUserService')]:
    manifest['relations'].append(dict(kind='constructor',**{'from':sym(impl)['type'],'to':sym(dep)['type']}))
def diagram(file,title,kind,nodes,body,description,calls=[]):
    manifest['diagrams'].append(dict(file='Diagramas/'+file,kind=kind,nodes=nodes,calls=calls))
    declared=[]
    for n in nodes:
        if kind=='sequence': declared.append('  participant '+n['id']+' as '+n['label'])
        elif kind=='class': declared.append('  class '+n['id']+'["'+n['label']+'"]')
        else: declared.append('  '+n['id']+'["'+n['label']+'"]')
    header={'sequence':'sequenceDiagram','class':'classDiagram'}.get(kind,'flowchart TD')
    trace=['| Símbolo del diagrama | Repositorio | Archivo relativo | Clase o interfaz |','|---|---|---|---|']
    for n in nodes:
        if n['category']=='code':
            s=next(s for s in symbols if s['id']==n['symbol'])
            trace.append(f"| {n['id']} | {s['repo']} | `{s['file']}` | `{s['type']}` |")
        else: trace.append(f"| {n['id']} | No aplica | No aplica | {n['category']}: {n['label']} |")
    write('Diagramas/'+file,f'# {title}\n\n{description}\n\nConvención y alcance: [01-Resumen](../01-Resumen.md). Firmas y propiedades: [inventario](../07-Inventario-Tecnico.md).\n\n```mermaid\n{header}\n'+ '\n'.join(declared)+'\n'+body.strip()+'\n```\n\n## Trazabilidad\n\n'+'\n'.join(trace))
def call(src,dst,type,name):
    s=sym(type,name); line=f'{src}->>{dst}: '+s['signature']
    return line,dict(owner=dst,symbol=s['id'],line=line)

nodes=[external('Client','Cliente HTTP autenticado'),node('Controller','ControladorCorreo'),node('Service','IServiceDespachoCorreo'),concept('Dispatch','UC-01 Solicitar despacho'),concept('Replay','UC-02 Repetir solicitud equivalente'),concept('Reject','UC-03 Rechazar solicitud'),concept('Failure','UC-04 Informar fallo persistido o técnico'),concept('Cancel','UC-05 Propagar cancelación')]
diagram('01-Casos-De-Uso.md','Casos de uso implementados','flow',nodes,'''
external_Client --> code_Controller
code_Controller --> code_Service
code_Controller --> concept_Dispatch
code_Controller --> concept_Replay
code_Controller --> concept_Reject
code_Controller --> concept_Failure
code_Controller --> concept_Cancel
''','Los cinco casos son variantes del único endpoint POST /api/correo/enviar; no son APIs adicionales. Detalle de actores, precondiciones, alternativas y resultados en [02-Modelo-De-Requerimientos](../02-Modelo-De-Requerimientos.md).')

nodes=[external('Client','Cliente HTTP'),node('Controller','ControladorCorreo'),node('Claim','IClaimValidationService'),node('Service','ServicioDespachoCorreo'),node('Repository','IRepositorioCorreo'),node('Factory','IIdempotencyKeyFactory'),node('Queue','IServicioColaCorreo')]
lines=[];calls=[]
def c(src,dst,t,m):
    line,entry=call(src,dst,t,m);lines.append(line);calls.append(entry)
c('external_Client','code_Controller','ControladorCorreo','EnviarAsync')
lines += ['alt request nulo','code_Controller-->>external_Client: [concept] 400 EMAIL_REQUEST_INVALID','else request presente']
c('code_Controller','code_Controller','ControladorCorreo','ContainsHeaderInjection')
lines += ['alt CRLF en encabezados','code_Controller-->>external_Client: [concept] 400 EMAIL_CRLF_INVALID','else sin CRLF']
c('code_Controller','code_Claim','IClaimValidationService','ValidateClaim')
lines += ['Note over code_Controller,code_Claim: T=string; claimName=defaulalias; después claimName=emp','alt alias inválido o empresa no entera positiva','code_Controller-->>external_Client: [concept] 401 EMAIL_ALIAS_REQUIRED o EMAIL_EMPRESA_REQUIRED','else claims válidos']
c('code_Controller','code_Service','ServicioDespachoCorreo','SolicitarEnvioAsync')
c('code_Service','code_Service','ServicioDespachoCorreo','Validate')
lines += ['alt solicitud inválida u opciones inválidas','code_Service-->>code_Controller: [concept] AppResponses error','else solicitud válida']
for method in ['ObtenerProcesoAsync','ObtenerProveedorAsync','ObtenerTipoEnvioAsync','ObtenerRemitentesEmpresaAsync','ObtenerEnvioPorIdempotenciaAsync']: c('code_Service','code_Repository','IRepositorioCorreo',method)
lines += ['Note over code_Service,code_Repository: Validar cada resultado y detener ante fallo; remitente único activo de emp','alt idempotencia existente']
c('code_Service','code_Factory','IIdempotencyKeyFactory','EsEquivalente')
lines += ['code_Service-->>code_Controller: [concept] replay equivalente o EMAIL_IDEMPOTENCY_CONFLICT','else solicitud nueva']
c('code_Service','code_Repository','IRepositorioCorreo','RegistrarDespachoAtomicoAsync')
lines += ['alt duplicado concurrente','Note over code_Service,code_Repository: ObtenerEnvioPorIdempotenciaAsync y Replay del ganador','else persistencia confirmada']
c('code_Service','code_Queue','IServicioColaCorreo','PublicarAsync')
lines += ['alt excepción de publicación','code_Service-->>code_Controller: [concept] EMAIL_QUEUE_PUBLISH_ERROR con persisted y recoveryRequired','else publicación aceptada']
c('code_Service','code_Repository','IRepositorioCorreo','ActualizarEstadoOutboxAsync')
lines += ['Note over code_Service,code_Repository: ENVIANDO; si success=false registra warning y conserva éxito','code_Service-->>code_Controller: [concept] éxito de publicación','end','end','end','end']
c('code_Controller','code_Controller','ControladorCorreo','MapStatus')
lines += ['Note over code_Controller: MapStatus solo si result.success=false; añade meta.RequestId y xRequestId','code_Controller-->>external_Client: [concept] 200 o 400/409/503/500 según primer AppError','end','end','end','Note over code_Controller,code_Service: OperationCanceledException se propaga; no tiene HTTP fijo definido aquí','Note over code_Controller: Excepción inesperada captura ILogger.LogError(ex,...) y retorna 500 seguro']
diagram('02-Secuencia.md','Secuencia de despacho y alternativas','sequence',nodes,'\n'.join(lines).replace(';', ','),'Las etiquetas son firmas declaradas completas, incluyendo retorno Task. Los argumentos efectivos se describen en las notas. La llamada genérica ValidateClaim<T> se instancia con string para ambos claims. Las validaciones de existencia de buzón son opcionales y se detallan en el flujo completo.',calls)

nodes=[node('Controller','ControladorCorreo'),node('Service','ServicioDespachoCorreo'),concept('Request','Solicitud recibida'),concept('Invalid','Rechazo 400 o 401'),concept('Delegating','Servicio invocado'),concept('Persisted','Outbox EN_COLA persistido'),concept('Sending','Publicación aceptada; intento ENVIANDO'),concept('Recovery','503; persistido; requiere recuperación'),concept('Replay','Replay; conserva estado previo'),concept('Error','Error mapeado 400/409/500/503'),concept('Cancelled','Cancelación propagada')]
diagram('03-Estados.md','Estados observables del despacho','flow',nodes,'''
code_Controller --> concept_Request
code_Controller --> code_Service
code_Service --> concept_Delegating
concept_Request -->|null, CRLF, claims| concept_Invalid
concept_Request -->|válida| concept_Delegating
concept_Delegating -->|idempotencia equivalente| concept_Replay
concept_Delegating -->|validación, catálogo, remitente o persistencia fallida| concept_Error
concept_Delegating -->|commit correcto| concept_Persisted
concept_Persisted -->|PublicarAsync sin excepción| concept_Sending
concept_Persisted -->|publicación falla| concept_Recovery
concept_Delegating -->|OperationCanceledException| concept_Cancelled
concept_Persisted -->|OperationCanceledException| concept_Cancelled
''','Estados conceptuales del flujo, no un enum de C#. Fuente: ServicioDespachoCorreo.SolicitarEnvioAsync y ControladorCorreo.EnviarAsync (ver secuencia e inventario). ENVIANDO no significa entregado. Un replay puede devolver un estado distinto del inicial. Cancelar después del commit no revierte por sí mismo la persistencia.')

types=['ControladorCorreo','IClaimValidationService','ClaimValidationService','ICurrentUserService','IServiceDespachoCorreo','ServicioDespachoCorreo','IRepositorioCorreo','RepositorioCorreo','IServicioColaCorreo','ServicioColaCorreo','IMessageBus','MessageBus','AzureServiceBusMessageBus','IIdempotencyKeyFactory','IdempotencyKeyFactory','SolicitudEnvioCorreoDto','RespuestaEnvioCorreoDto','CorreoDestinatarioDto','EmailQueueMessageV1']
nodes=[node(t,t) for t in types]
body=[]
for r in manifest['relations']:
    a=r['from'].split('.')[-1];b=r['to'].split('.')[-1]
    if a in types and b in types:body.append(f'code_{a} '+('..|>' if r['kind']=='implements' else '-->')+f' code_{b}')
body+=['code_ControladorCorreo --> code_SolicitudEnvioCorreoDto','code_ControladorCorreo --> code_RespuestaEnvioCorreoDto','code_SolicitudEnvioCorreoDto --> code_CorreoDestinatarioDto','code_ServicioColaCorreo --> code_EmailQueueMessageV1']
diagram('04-Clases.md','Clases, interfaces e implementaciones','class',nodes,'\n'.join(body),'Las relaciones implements y dependencias de constructor se comprueban con metadatos compilados. Se muestran las dependencias de negocio; ILogger, IOptions, ASP.NET y SDK de Azure se mantienen como infraestructura externa. Firmas completas, constructores y funciones privadas en el inventario.')

nodes=[external('Http','ASP.NET autenticación y límite 512000 bytes'),node('Controller','ControladorCorreo'),node('Service','ServicioDespachoCorreo'),node('Repository','RepositorioCorreo'),node('Queue','ServicioColaCorreo'),node('Bus','IMessageBus'),concept('Claims','Validar defaulalias y emp'),concept('Input','Límites; contenido; destinatarios normalizados y deduplicados'),concept('Existence','Validación de buzón opcional; implementación por defecto Unsupported'),concept('Catalogs','Proceso activo; radicado y entidad; proveedor y tipo activos'),concept('Sender','Remitente único activo de emp; FromEmail selector; FromName desde configuración'),concept('Idempotency','Clave SHA256 aislada por empresa; replay o conflicto'),concept('Persist','Transacción outbox + reserva + estado EN_COLA'),concept('Publish','Publicar; actualizar ENVIANDO; no entrega final'),concept('Result','HTTP según MapStatus; RequestId; xRequestId'),concept('Errors','Errores tempranos; dependencia; cancelación; excepción')]
diagram('05-Flujo-Tecnico-Completo.md','Flujo técnico completo dentro del alcance','flow',nodes,'''
external_Http --> code_Controller
code_Controller -->|request presente y sin CRLF| concept_Claims
concept_Claims -->|claims válidos| code_Service
code_Service --> concept_Input
concept_Input --> concept_Existence
concept_Existence --> concept_Catalogs
concept_Catalogs --> concept_Sender
concept_Sender --> concept_Idempotency
concept_Idempotency -->|nuevo| concept_Persist
concept_Idempotency -->|equivalente o conflicto| concept_Result
concept_Catalogs --> code_Repository
concept_Sender --> code_Repository
concept_Persist --> code_Repository
concept_Persist -->|confirmado| code_Queue
code_Queue --> code_Bus
code_Bus --> concept_Publish
concept_Publish --> concept_Result
code_Controller -->|rechazo o excepción| concept_Errors
code_Service -->|rechazo o excepción| concept_Errors
concept_Errors --> concept_Result
''','El controlador no usa SQL ni publica mensajes. El servicio coordina validación, catálogos, remitente institucional, idempotencia y persistencia antes de publicar. El detalle de firmas y alternativas está en 02-Secuencia. No incluye almacenamiento de adjuntos, entrega al proveedor, webhooks ni DLQ.')

nodes=[node('DI','EmailServiceCollectionExtensions'),node('Local','MessageBus'),node('Azure','AzureServiceBusMessageBus'),node('Queue','ServicioColaCorreo'),concept('Options','EmailDispatch:Broker:UseAzureServiceBus'),external('AzureBroker','Azure Service Bus'),concept('Memory','ConcurrentDictionary local; no consumidor real en esta rama'),concept('Outside','Worker y proveedores registrados; revisión funcional fuera de SCRUM-244')]
diagram('06-Flujo-Series-Instrumento.md','Componentes y selección del transporte de correo','flow',nodes,'''
code_DI --> concept_Options
concept_Options -->|false| code_Local
concept_Options -->|true| code_Azure
code_Queue -->|transporte local| code_Local
code_Queue -->|transporte Azure| code_Azure
code_Local --> concept_Memory
code_Azure --> external_AzureBroker
code_DI --> concept_Outside
''','Se conserva el nombre histórico del archivo para no romper enlaces. Su contenido anterior de series de instrumento archivístico no pertenecía a SCRUM-244 y era explícitamente conceptual: se sustituye por componentes verificados del despacho. La inspección del registro DI no demuestra entrega real de correo ni funcionamiento del Worker.')
write('Diagramas/07-Flujo-Tecnico-ASCII.txt','''SCRUM-244: vista textual complementaria, no Mermaid.
[external] Cliente -> ASP.NET [Authorize], RequestSizeLimit(512000)
-> [code] DocuArchi.Api/Controllers/Email/Despacho/ControladorCorreo.cs
   EnviarAsync: null / CRLF -> 400; defaulalias / emp -> 401; cancelación -> propaga
-> [code] MiApp.Services/Service/Email/ServicioDespachoCorreo.cs
   SolicitarEnvioAsync: validación -> catálogos -> remitente -> idempotencia
   existente equivalente -> replay; diferente -> conflicto; nuevo -> persistir
-> [code] MiApp.Repository/Repositorio/Email/RepositorioCorreo.Despacho.cs
   RegistrarDespachoAtomicoAsync: outbox + reserva + estado EN_COLA
-> [code] MiApp.Services/Service/Email/Queue/ServicioColaCorreo.cs
   PublicarAsync -> IMessageBus.PublishAsync<T>
   [concept] fallo -> EMAIL_QUEUE_PUBLISH_ERROR + persisted + recoveryRequired
   [concept] aceptado -> actualizar ENVIANDO; no demuestra entrega
-> [code] ControladorCorreo.MapStatus / meta.RequestId / meta.Metadata.xRequestId

La vista Mermaid 02-Secuencia.md contiene las firmas completas verificadas.
Esta vista textual se exige por inventario; no tiene gramática Mermaid.
''')
text_refs=[sym('ControladorCorreo','EnviarAsync'),sym('ServicioDespachoCorreo','SolicitarEnvioAsync'),sym('RepositorioCorreo','RegistrarDespachoAtomicoAsync'),sym('ServicioColaCorreo','PublicarAsync'),sym('IMessageBus','PublishAsync'),sym('ControladorCorreo','MapStatus')]
with (docs/'Diagramas/07-Flujo-Tecnico-ASCII.txt').open('a',encoding='utf-8') as f:
    f.write('\nReferencias estructurales verificadas:\n')
    for s in text_refs: f.write('[code] '+s['repo']+'/'+s['file']+' :: '+s['type']+' :: '+s['signature']+'\n')
manifest['diagrams'].append(dict(file='Diagramas/07-Flujo-Tecnico-ASCII.txt',kind='text',nodes=[],textSymbols=[s['id'] for s in text_refs]))
(docs/'diagram-contract.json').write_text(json.dumps(manifest,ensure_ascii=False,indent=2)+'\n',encoding='utf-8')

# The inventory stores the exact exported signature; it is compared against fresh compiler metadata by the test.
rows=['# Inventario técnico verificado de SCRUM-244','',f"Inventario explícito de {len(sources)} tipos y {len(symbols)} entradas, obtenido de metadatos compilados y AST de C#. Rutas relativas a cada repositorio, no a DocuArchiCore. Incluye todos los miembros declarados (públicos y privados), constructores, propiedades y las dos funciones locales del servicio. No incluye miembros heredados de frameworks ni métodos sintetizados por el compilador.",'','La revisión funcional de RepositorioCorreo se limita a las llamadas del despacho; las demás firmas se inventarían sin afirmar cobertura funcional. Los tipos y métodos presentes en el registro DI fuera del flujo se enumeran como límite en 01-Resumen.','', '| Tipo | Repositorio | Ruta del archivo | Clase o interfaz | Nombre exacto | Parámetros y tipos | Retorno | Descripción | Relaciones o dependencias |','|---|---|---|---|---|---|---|---|---|', '| Endpoint POST | DocuArchi.Api | Controllers/Email/Despacho/ControladorCorreo.cs | ControladorCorreo | POST /api/correo/enviar | SolicitudEnvioCorreoDto?; CancellationToken; autorización [Authorize]; claims defaulalias y emp | Task<ActionResult<AppResponses<RespuestaEnvioCorreoDto>>> | Solicitar despacho; límite 512000 bytes | IServiceDespachoCorreo; IClaimValidationService; ILogger<ControladorCorreo> |']
relationships={s['type']:[] for s in sources}
for r in manifest['relations']:relationships[r['from']].append(r['kind']+': '+r['to'])
descriptions={'type':'Tipo implementado; comportamiento según alcance.','method':'Método declarado; firma compilada.','constructor':'Constructor declarado o implícito; no es endpoint.','property':'Propiedad; tipo, required y DataAnnotations en firma.','function':'Función local analizada por Roslyn; no es API pública.'}
behaviors={
 'EnviarAsync':'Valida request/claims, propaga cancelación, delega y traduce respuesta HTTP.',
 'ContainsHeaderInjection':'Comprueba CRLF en los campos de encabezado enumerados en el controlador.',
 'ContainsCrLf':'Detecta retorno de carro o salto de línea; null no contiene CRLF.',
 'MapStatus':'Selecciona HTTP según el primer AppError con Code; aplica precedencia documentada.',
 'Error':'Construye AppResponses de validación con mensaje constante, RequestId y AppError.',
 'SolicitarEnvioAsync':'Coordina validación, remitente, idempotencia, persistencia y publicación; no entrega correo.',
 'ConsultarEstadosAsync':'Valida identificadores y delega consulta de estados; no está expuesto en este controlador.',
 'Validate':'Valida límites/contenido, normaliza y deduplica destinatarios; devuelve código o null.',
 'Fail':'Función local de SolicitarEnvioAsync: registra el código para observabilidad y crea Failure.',
 'CleanRecipients':'Función local de Validate: rechaza controles, detecta inválidos y normaliza/deduplica listas.',
 'Replay':'Compara equivalencia y devuelve respuesta original o conflicto idempotente.',
 'Reference':'Resuelve referencia funcional por proceso si no fue suministrada.',
 'Clean':'Convierte texto blanco en null y recorta texto no blanco.',
 'Control':'Comprueba presencia de caracteres de control.',
 'Required':'Valida texto no blanco, límite y ausencia de controles.',
 'Optional':'Permite null; para valores presentes valida límite y controles.',
 'Address':'Valida MailAddress canónico y dominio con punto.',
 'Response':'Proyecta outbox al DTO de respuesta de despacho.',
 'Success':'Construye respuesta exitosa con indicadores de replay/idempotencia.',
 'Failure':'Construye error funcional seguro; ver implementación propietaria para mensajes.',
 'Crear':'Calcula clave determinista a partir del alias y contenido canónico.',
 'EsEquivalente':'Compara contenido canónico según modo estricto.',
 'Canonical':'Serializa contenido de entrega y campos de presentación condicionados por strict.',
 'Recipients':'Normaliza y ordena destinatarios para comparación idempotente.',
 'ObtenerRemitentesEmpresaAsync':'Consulta hasta dos remitentes activos de empresa para detectar selección ambigua.',
 'RegistrarDespachoAtomicoAsync':'Valida tres entidades coherentes y usa motor transaccional para commit conjunto.',
 'ActualizarEstadoOutboxAsync':'Actualiza el estado persistido del outbox mediante motor de datos.',
 'ObtenerEnvioPorIdempotenciaAsync':'Consulta outbox por clave idempotente para replay o recuperación de carrera.',
 'ObtenerProcesoAsync':'Consulta catálogo activo por código de proceso.',
 'ObtenerProveedorAsync':'Consulta catálogo activo por código de proveedor.',
 'ObtenerTipoEnvioAsync':'Consulta catálogo activo por código de tipo de envío.',
 'PublicarAsync':'Valida envelope persistido y delega publicación a IMessageBus.',
 'ValidateClaim':'Obtiene un claim del contexto; devuelve éxito o resultado inválido.',
 'GetClaimValue':'Lee el primer claim del principal HTTP por su tipo.',
 'AddEmailDispatchEngine':'Registra repositorio, opciones, servicios, transporte y componentes condicionales.',
 'AddEmailDispatchService':'Registra opciones validadas y servicio de despacho con TryAddScoped.',
 'AddEmailDispatchRepositories':'Registra IRepositorioCorreo/RepositorioCorreo y health check con TryAddScoped.',
 'IsValid':'Comprueba consistencia de límites configurados; no valida una solicitud.',
 'ValidateAsync':'Contrato de validación opcional de existencia; implementación Disabled devuelve Unsupported.',
 'CreateClient':'Crea ServiceBusClient con ConnectionString; rechaza configuración ausente.',
 'DisposeAsync':'Libera sender y cliente de Azure Service Bus.'}
for s in symbols:
    sig=s['signature'].replace('|','&#124;')
    if s['kind'] in ('method','constructor','function'):
        params=sig[sig.index('(')+1:sig.rindex(')')]; ret=sig[sig.rindex('): ')+3:]
    else: params='No aplica'; ret='No aplica'
    description=behaviors.get(s['name'],descriptions[s['kind']])
    if s['name'] in ['PublishAsync','AckAsync','NackAsync']:
        description=('Contrato genérico de transporte; ver implementación.' if s['type'].endswith('.IMessageBus') else 'Bus local: publica en ConcurrentDictionary; Ack elimina y Nack no realiza operación.' if s['type'].endswith('.MessageBus') else 'Azure: Publish envía envelope; Ack/Nack lanzan NotSupportedException porque el lock pertenece al consumidor.')
    kind=('Interfaz' if s['name'].startswith('I') and s['name'][1:2].isupper() else 'Clase') if s['kind']=='type' else s['kind']
    rows.append('| '+' | '.join([kind,s['repo'],'`'+s['file']+'`','``'+s['type']+'``',s['name'],params or 'No aplica',ret,description+' Firma: '+sig,'; '.join(relationships[s['type']]) or 'No aplica'])+' |')
rows+=['','## Propiedades, obligatoriedad y validaciones de los DTO','', 'C# `required` exige inicialización y presencia en la deserialización compatible; no equivale por sí solo a validación de contenido no vacío. `?` expresa nulabilidad. Las DataAnnotations y las reglas de ServicioDespachoCorreo.Validate se aplican en capas distintas. No hay propiedad de adjuntos ni de alias/empresa en SolicitudEnvioCorreoDto.','', '| Repositorio / DTO | Propiedad | Tipo y atributos exactos | Obligatoriedad | Validación implementada |','|---|---|---|---|---|']
rules={
'CodigoProceso':'No blanco, máximo 80, sin controles; catálogo activo.', 'EntidadNegocio':'No blanco, máximo 100, sin controles; reglas workflow/usuarios según proceso.',
'IdEntidadNegocio':'No blanco, máximo 100, sin controles.', 'NumeroRadicado':'Opcional salvo proceso documental o RequiereRadicado; máximo 80, sin controles.',
'ReferenciaFuncional':'Opcional, máximo 150, sin controles; se genera si falta.', 'CorrelationId':'Opcional en Service si GenerateCorrelationIdIfMissing; máximo 120; ASCII alfanumérico o -_.:. DTO required.',
'IdempotencyKey':'[Required], [MaxLength(180)] en DTO; Service acepta vacío y genera clave; prefijo por empresa y SHA256.',
'FromEmail':'Opcional; formato MailAddress; selector de remitente activo de emp.', 'FromName':'Entrada legacy, máximo 255, sin controles; no define el remitente persistido.',
'To':'No null ni vacío; destinatarios válidos; límites de EmailDispatchOptions; deduplicación global.', 'Cc':'No null; vacío por defecto; límite MaxCcRecipients.', 'Bcc':'No null; vacío por defecto; límite MaxBccRecipients.',
'Subject':'No blanco ni controles; límite MaxSubjectLength (máximo configurable 500).', 'HtmlBody':'HtmlBody o TextBody no blanco; límite MaxHtmlBodyLength.', 'TextBody':'HtmlBody o TextBody no blanco; límite MaxTextBodyLength.',
'ProveedorEnvio':'Opcional, máximo 50, sin controles; default de proceso; AZURE_ACS o CERTIMAIL activo.', 'TipoEnvio':'Opcional, máximo 50, sin controles; NORMAL o CERTIFICADO activo.',
'RequiereCertificado':'Se combina con proceso y tipo; proveedor debe permitir certificado.', 'Email':'[Required], [EmailAddress], máximo 255; MailAddress, dominio con punto, sin controles; normalización minúscula.', 'Name':'Opcional, máximo 255, sin controles.'}
for s in symbols:
    if s['kind']=='property' and s['repo']=='MiApp.DTOs':
        is_input=s['type'].endswith(('.SolicitudEnvioCorreoDto','.CorreoDestinatarioDto'))
        required='Sí (C# required)' if '; required;' in s['signature'] else 'No; ver reglas de capa' if is_input else 'No aplica: salida/envelope'
        rule=rules.get(s['name'],'Sin validación declarativa adicional; ver uso en 05-Contratos-Api.') if is_input else 'Contrato de salida o transporte; no atribuirle validación de entrada del endpoint.'
        rows.append('| '+' | '.join([s['repo']+' / '+s['type'].split('.')[-1],s['name'],s['signature'],required,rule])+' |')
write('07-Inventario-Tecnico.md','\n'.join(rows))
print(f'Generados {len(symbols)} símbolos, {len(sources)} tipos, {len(manifest["diagrams"])} diagramas requeridos.')
