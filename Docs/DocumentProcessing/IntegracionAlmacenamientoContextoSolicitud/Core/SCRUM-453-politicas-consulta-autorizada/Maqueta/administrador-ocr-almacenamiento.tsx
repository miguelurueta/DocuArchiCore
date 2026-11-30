import { useEffect, useRef, useState } from "react";
import type { ReactNode } from "react";
import { createRoot } from "react-dom/client";
import { Alert, ConfigProvider, Drawer, Empty, Input, InputNumber, Switch, Tag, Tooltip } from "antd";
import esES from "antd/locale/es_ES";
import { esES as gridSpanish } from "@mui/x-data-grid/locales";
import { ApartmentOutlined, ArrowRightOutlined, CheckCircleOutlined, ClockCircleOutlined, CloseOutlined, CloudSyncOutlined, ControlOutlined, DatabaseOutlined, FileSearchOutlined, FileTextOutlined, FolderOutlined, HomeOutlined, InfoCircleOutlined, LockOutlined, PauseCircleOutlined, PlayCircleOutlined, ReloadOutlined, SearchOutlined, SettingOutlined, SafetyCertificateOutlined } from "@ant-design/icons";
import { AppButton } from "@react-ui/AppButton";
import { AppInputSelect } from "@react-ui/AppInputSelect";
import { AppModal } from "@react-ui/AppModal";
import { AppTabs } from "@react-ui/AppTabs";
import { AppDataTableMui } from "@react-ui/AppDataTableMui";
import type { AppDataTableMuiColumn } from "@react-ui/AppDataTableMui";
import type { StorageProcessingOperationAcceptedDto, UpdateStorageProcessingPolicyRequestDto } from "../Contratos/cliente-storage";
import { availabilityLabels, CABINETS, delay, diagnostic, effectivePolicy, initialIntents, initialPolicies, modeLabels, operationId, statusLabels } from "./modelo-demostracion";
import type { Cabinet, DemoRequest, Intent, Mode, Operation, Policies, Role, Scenario } from "./modelo-demostracion";
import "antd/dist/reset.css";
import "./maqueta-ocr.css";

type Tab = "policy" | "documents" | "backfill" | "operations";
type Notice = { type: "success" | "warning" | "error" | "info"; title: string; detail?: string };
type Confirmation = { kind: "policy" | "pause" | "backfill" | "retry" | "resume"; title: string; revision: number; intentId?: number; operation?: string; idempotencyKey?: string };
declare global { interface Window { __ocrDemo?: { requests: DemoRequest[]; operations: Operation[]; policies: Policies; intents: Intent[]; realNetwork: false } } }
const ROUTE = "/api/document-processing/storage";
function StateTag({ value }: { value: string }) {
  const color = ["completed", "ready"].includes(value) ? "green" : ["failed"].includes(value) ? "red" : ["paused", "partial", "obsolete"].includes(value) ? "orange" : "blue";
  return <Tag className="state-tag" color={color}>{statusLabels[value] ?? availabilityLabels[value] ?? value}</Tag>;
}
function BoxTitle({ icon, title, subtitle, aside }: { icon: ReactNode; title: string; subtitle: string; aside?: ReactNode }) {
  return <div className="box-heading"><span className="box-icon">{icon}</span><div><h2>{title}</h2><p>{subtitle}</p></div>{aside && <div className="box-heading-aside">{aside}</div>}</div>;
}

function OcrStorageMockup() {
  const query = new URLSearchParams(window.location.search);
  const initialTab = ["policy", "documents", "backfill", "operations"].includes(query.get("tab") ?? "") ? query.get("tab") as Tab : "policy";
  const [tab, setTab] = useState<Tab>(initialTab);
  const [cabinet, setCabinet] = useState<Cabinet>("FACTURA");
  const [scope, setScope] = useState<"cabinet" | "base">("cabinet");
  const [policies, setPolicies] = useState(initialPolicies);
  const [mode, setMode] = useState<Mode>("inherit");
  const [custom, setCustom] = useState(false);
  const [profile, setProfile] = useState("ocr-estandar");
  const [megabytes, setMegabytes] = useState<number | null>(20);
  const [pages, setPages] = useState<number | null>(100);
  const [loadedRevision, setLoadedRevision] = useState(3);
  const [intents, setIntents] = useState(initialIntents);
  const [operations, setOperations] = useState<Operation[]>([]);
  const [selected, setSelected] = useState<Intent | null>(null);
  const [operationDetail, setOperationDetail] = useState<string | null>(null);
  const [showText, setShowText] = useState(false);
  const [term, setTerm] = useState("");
  const [search, setSearch] = useState<string | null>(null);
  const [statusFilter, setStatusFilter] = useState("all");
  const [documentInput, setDocumentInput] = useState("700002");
  const [batch, setBatch] = useState<number | null>(25);
  const [lookup, setLookup] = useState("");
  const [role, setRole] = useState<Role>("admin");
  const [scenario, setScenario] = useState<Scenario>("normal");
  const [settingsOpen, setSettingsOpen] = useState(false);
  const [confirmation, setConfirmation] = useState<Confirmation | null>(null);
  const [busy, setBusy] = useState(false);
  const [notice, setNotice] = useState<Notice | null>(null);
  const [conflictConsumed, setConflictConsumed] = useState(false);
  const [requestVersion, setRequestVersion] = useState(0);
  const requests = useRef<DemoRequest[]>([]);
  const generation = useRef(0);
  const actionInFlight = useRef(false);
  const policiesRef = useRef(policies);
  const selectedPolicyKey = scope === "base" ? "base" : cabinet;
  const selectedPolicy = policies[selectedPolicyKey];
  const effective = effectivePolicy(policies, cabinet);
  const displayedEffective = effectivePolicy(policies, selectedPolicyKey);
  const isAdmin = role === "admin";
  const hasTextAccess = role !== "none";
  const stale = loadedRevision !== selectedPolicy.revision;
  const dirty = mode !== selectedPolicy.mode || custom;
  const currentOperation = operations.find(operation => operation.operationId === operationDetail);
  const cabinetIntents = scenario === "empty" ? [] : intents.filter(row => row.gabinete === cabinet);
  const filtered = cabinetIntents.filter(row => statusFilter === "all" || row.status === statusFilter);
  const matches = search === null ? [] : cabinetIntents.filter(row => ["ready", "partial"].includes(row.availability) && row.text.toLocaleLowerCase().includes(search.toLocaleLowerCase()));
  const searchDiagnostics = cabinetIntents.flatMap(diagnostic);
  const trace = (method: string, suffix: string, body?: unknown) => { requests.current.push({ method, path: ROUTE + suffix, ...(body ? { body } : {}), at: new Date().toISOString() }); setRequestVersion(value => value + 1); };

  useEffect(() => { policiesRef.current = policies; }, [policies]);
  useEffect(() => {
    window.__ocrDemo = { requests: requests.current, operations, policies, intents, realNetwork: false };
  }, [operations, policies, intents, requestVersion]);
  useEffect(() => {
    // Representa ticks de worker, independientes de actualizar una consulta GET.
    const clock = window.setInterval(() => {
      setOperations(previous => {
        let changed = false;
        const next = previous.map(operation => {
        if (!["accepted", "pending", "running"].includes(operation.status)) return operation;
        const policy = effectivePolicy(policiesRef.current, operation.gabinete as Cabinet);
        if (!policy.effectiveEnabled || policy.effectivePaused) {changed = true;return { ...operation, status: "paused", revision: operation.revision + 1 };}
        const elapsed = Date.now() - operation.startedAtMs;
        if (elapsed < 2200) return operation;
        const status = elapsed > 12500 ? "completed" : "running";
        const processed = operation.kind === "retry" ? 0 : Math.min(operation.sampleCount, Math.floor((elapsed - 2000) / 1100));
        if (status === operation.status && processed === operation.processedCount) return operation;
        changed = true;
        return { ...operation, status, processedCount: status === "completed" ? operation.sampleCount : processed, revision: operation.revision + 1, updatedAt: new Date().toISOString(), finishedAt: status === "completed" ? new Date().toISOString() : null };
        });
        return changed ? next : previous;
      });
    }, 1000);
    return () => window.clearInterval(clock);
  }, []);
  useEffect(() => {
    const completed = new Set(operations.filter(operation => operation.kind === "retry" && operation.status === "completed").map(operation => operation.targetId));
    if (!completed.size) return;
    setIntents(previous => previous.map(row => completed.has(row.intentId) && row.status !== "completed" ? { ...row, status: "completed", availability: "ready", recoverable: false, revision: row.revision + 1, attempts: row.attempts + 1, lastErrorCode: null, text: "DOCUARCHI · TEXTO DE DEMOSTRACIÓN RECUPERADO\n\nEl mismo trabajo fue recuperado en este escenario simulado." } : row));
  }, [operations]);

  function changeCabinet(next: Cabinet) {
    generation.current++;setCabinet(next);setScope("cabinet");setMode(policies[next].mode);setLoadedRevision(policies[next].revision);
    setCustom(false);setNotice(null);setSearch(null);setTerm("");setSelected(null);setOperationDetail(null);setShowText(false);setConflictConsumed(false);
    if (isAdmin) trace("GET", "/policy?gabinete=" + next);
    if (isAdmin && tab === "documents") trace("GET", "/intents?gabinete=" + next + "&page=1&pageSize=25");
  }
  function changeScope(next: "base" | "cabinet") {
    generation.current++;setScope(next);const record = policies[next === "base" ? "base" : cabinet];setMode(record.mode);setLoadedRevision(record.revision);setCustom(false);setNotice(null);
    trace("GET", next === "base" ? "/policy" : "/policy?gabinete=" + cabinet);
  }
  function reloadPolicy() {
    setLoadedRevision(selectedPolicy.revision);setNotice({ type: "info", title: "Configuración actualizada", detail: "Conservamos tu edición. Revisa la diferencia antes de volver a guardar." });
    trace("GET", scope === "base" ? "/policy" : "/policy?gabinete=" + cabinet);
  }
  function openTab(next: string) {
    if (!isAdmin) return;
    setTab(next as Tab);setNotice(null);setSearch(null);
    if (next === "policy") trace("GET", scope === "base" ? "/policy" : "/policy?gabinete=" + cabinet);
    if (next === "documents") trace("GET", "/intents?gabinete=" + cabinet + "&page=1&pageSize=25");
  }
  function policyBody(): UpdateStorageProcessingPolicyRequestDto {
    return { ...(scope === "base" ? {} : { gabinete: cabinet }), mode, profileKey: custom ? profile.trim() : scope === "base" ? policies.base.profileKey : null, maxBytes: custom && megabytes ? megabytes * 1048576 : null, maxPages: custom ? pages : null, expectedRevision: loadedRevision };
  }
  async function confirmAction() {
    if (!confirmation || !isAdmin || actionInFlight.current) return;
    const command = confirmation, context = generation.current, key = selectedPolicyKey;
    actionInFlight.current = true;setBusy(true);setNotice(null);
    const suffix = command.kind === "policy" ? "/policy" : command.kind === "pause" ? "/pause" : command.kind === "retry" ? "/intents/" + command.intentId + "/retry" : command.kind === "backfill" ? "/backfills" : "/operations/" + command.operation + "/resume";
    const body = command.kind === "policy" ? policyBody() : command.kind === "pause" ? { ...(scope === "base" ? {} : { gabinete: cabinet }), paused: !selectedPolicy.paused, expectedRevision: command.revision } : command.kind === "backfill" ? { gabinete: cabinet, batchSize: batch, idempotencyKey: command.idempotencyKey } : { expectedRevision: command.revision, idempotencyKey: command.idempotencyKey };
    trace(command.kind === "policy" || command.kind === "pause" ? "PUT" : "POST", suffix, body);
    try {
      await delay(650);
      if (context !== generation.current) return;
      if (scenario === "failure") { setNotice({ type: "error", title: "No fue posible guardar el cambio", detail: "Inténtalo nuevamente. Identificador de solicitud: demo-solicitud-453. La configuración vigente se conserva." });return; }
      if ((command.kind === "policy" || command.kind === "pause") && scenario === "conflict" && !conflictConsumed) {
        setPolicies(previous => ({ ...previous, [key]: { ...previous[key], mode: "disabled", revision: previous[key].revision + 1 } }));
        setConflictConsumed(true);setNotice({ type: "warning", title: "Otra persona actualizó esta configuración", detail: "Tu edición sigue aquí. Actualiza la configuración vigente y revisa las diferencias antes de guardar." });return;
      }
      if (command.kind === "policy") {
        if (mode === "inherit" && scope === "base" || custom && (!profile.trim() || profile.length > 80 || !megabytes || megabytes < 1 || !Number.isSafeInteger(megabytes * 1048576) || !pages || pages < 1 || pages > 2147483647)) {setNotice({ type: "error", title: "Revisa el perfil y los límites", detail: "Usa una clave de perfil configurado y límites positivos válidos." });return;}
        if (command.revision !== selectedPolicy.revision) {setNotice({ type: "warning", title: "La revisión cambió", detail: "Actualiza la configuración antes de continuar." });return;}
        const desired = policyBody();
        setPolicies(previous => ({ ...previous, [key]: { ...previous[key], mode, profileKey: desired.profileKey ?? null, maxBytes: desired.maxBytes ?? null, maxPages: desired.maxPages ?? null, revision: command.revision + 1 } }));
        setLoadedRevision(command.revision + 1);setCustom(false);setNotice({ type: "success", title: "Política guardada en la maqueta", detail: "El cambio no inicia un recorrido de documentos existentes. Puedes solicitarlo en su sección." });
      } else if (command.kind === "pause") {
        if (command.revision !== selectedPolicy.revision) {setNotice({ type: "warning", title: "La revisión cambió", detail: "Actualiza la configuración antes de continuar." });return;}
        setPolicies(previous => ({ ...previous, [key]: { ...previous[key], paused: !previous[key].paused, revision: command.revision + 1 } }));setLoadedRevision(command.revision + 1);
        setNotice({ type: "success", title: selectedPolicy.paused ? "Pausa retirada en la maqueta" : "Pausa aplicada en la maqueta", detail: "Se conservaron modo, perfil y límites. Un trabajo que ya estaba ejecutándose puede terminar." });
      } else if (command.kind === "resume") {
        setOperations(previous => previous.map(operation => operation.operationId === command.operation ? { ...operation, status: effective.effectiveEnabled && !effective.effectivePaused ? operation.kind === "backfill" ? "pending" : "accepted" : "paused", revision: operation.revision + 1, startedAtMs: Date.now() - operation.processedCount * 1100 } : operation));
        setNotice({ type: "success", title: "Reanudación aceptada en la maqueta", detail: "Se conserva la misma operación y el avance acumulado." });setTab("operations");
      } else {
        const id = operationId(), paused = !effective.effectiveEnabled || effective.effectivePaused;
        const accepted: StorageProcessingOperationAcceptedDto = { operationId: id, status: paused ? "paused" : command.kind === "backfill" ? "pending" : "accepted", statusUrl: ROUTE + "/operations/" + id };
        const operation: Operation = { ...accepted, kind: command.kind === "retry" ? "retry" : "backfill", gabinete: cabinet, revision: command.kind === "retry" ? command.revision + 1 : 1, processedCount: 0, skippedCount: 0, failedCount: 0, checkpoint: command.kind === "backfill" ? "checkpoint-opaco-demostracion" : null, createdAt: new Date().toISOString(), updatedAt: null, finishedAt: null, startedAtMs: Date.now(), sampleCount: command.kind === "backfill" ? 8 : 1, targetId: command.intentId };
        setOperations(previous => [operation, ...previous]);setOperationDetail(id);setSelected(null);setTab("operations");
        if (command.kind === "retry") setIntents(previous => previous.map(row => row.intentId === command.intentId ? { ...row, status: paused ? "paused" : "ready", availability: "pending", revision: row.revision + 1 } : row));
        setNotice({ type: paused ? "warning" : "success", title: paused ? "Solicitud registrada en pausa" : "Solicitud aceptada en la maqueta", detail: "La aceptación no significa que el OCR haya terminado. Sigue el resultado en Operaciones de esta sesión." });
      }
    } finally { actionInFlight.current = false;setBusy(false);setConfirmation(null); }
  }
  function openDocument(row: Intent) { setSelected(row);setShowText(false);trace("GET", "/intents/" + row.intentId); }
  function readText(row: Intent) {
    trace("GET", "/documents/" + row.documentId + "/text?gabinete=" + cabinet + "&page=1&pageSize=25");
    if (scenario === "not-visible") {
      if (!isAdmin) setSelected(null);
      setShowText(false);setNotice({type:"warning",title:"El documento o gabinete no está disponible para tu sesión"});return;
    }
    setSelected(row);setShowText(true);
  }
  function runSearch() {
    if (term.trim().length < 3 || term.length > 200) {setNotice({ type: "warning", title: "Escribe entre 3 y 200 caracteres para buscar" });return;}
    trace("GET", "/search?" + new URLSearchParams({ gabinete: cabinet, query: term.trim(), page: "1", pageSize: "25" }));
    if (scenario === "not-visible") {setSearch(null);setNotice({type:"warning",title:"El documento o gabinete no está disponible para tu sesión"});return;}
    if (scenario === "budget") {setSearch(null);setNotice({ type: "warning", title: "La consulta supera el presupuesto permitido", detail: "Restringe el documento o reduce el alcance e inténtalo nuevamente. No se muestran resultados parciales." });return;}
    setNotice(null);setSearch(term.trim());
  }
  function readById() {
    if (!/^[1-9]\d*$/.test(documentInput) || !Number.isSafeInteger(Number(documentInput))) {setNotice({ type: "error", title: "Indica un identificador de documento válido" });return;}
    const row = cabinetIntents.find(item => item.documentId === Number(documentInput));
    if (scenario === "not-visible" || !row) {trace("GET", "/documents/" + documentInput + "/text?gabinete=" + cabinet);setNotice({ type: "warning", title: "El documento o gabinete no está disponible para tu sesión" });setSelected(null);return;}
    setNotice(null);readText(row);
  }
  function changeRole(next: Role) { generation.current++;setRole(next);setSettingsOpen(false);setNotice(null);setSelected(null);setOperationDetail(null);setSearch(null);setConfirmation(null);setTab("policy"); }
  const requestConfirmation = (kind: Confirmation["kind"], row?: Intent | Operation) => {
    if (!isAdmin) return;
    if (kind === "policy" && (!dirty || stale)) return;
    const id = row && "intentId" in row ? row.intentId : undefined;
    const operation = row && "operationId" in row ? row.operationId : undefined;
    setConfirmation({ kind, title: kind === "policy" ? "Revisar cambio de política" : kind === "pause" ? selectedPolicy.paused ? "Retirar pausa" : "Pausar procesamiento" : kind === "backfill" ? "Procesar documentos existentes" : kind === "retry" ? "Solicitar reintento" : "Reanudar operación", revision: row?.revision ?? loadedRevision, intentId: id, operation, ...(kind === "policy" || kind === "pause" ? {} : { idempotencyKey: crypto.randomUUID() }) });
  };

  const policyContent = <div className="policy-layout">
    <section className="surface policy-editor">
      <BoxTitle icon={<ControlOutlined />} title="Política de procesamiento" subtitle="Define cómo se procesa el contenido de este gabinete." aside={<Tag>Revisión {selectedPolicy.revision}</Tag>} />
      <div className="scope-switch" role="group" aria-label="Nivel de política"><button className={scope === "cabinet" ? "active" : ""} onClick={() => changeScope("cabinet")}>Gabinete seleccionado</button><button className={scope === "base" ? "active" : ""} onClick={() => changeScope("base")}>Política general</button></div>
      <div className="section-label">COMPORTAMIENTO {scope === "base" ? "GENERAL" : "DEL GABINETE"}</div>
      <div className="policy-options">
        {(["inherit", "enabled", "disabled"] as Mode[]).map(value => <label key={value} className={"policy-option " + (mode === value ? "selected " : "") + (scope === "base" && value === "inherit" ? "unavailable" : "")}>
          <input type="radio" name="policy-mode" value={value} checked={mode === value} disabled={busy || scope === "base" && value === "inherit"} onChange={() => {setMode(value);setNotice(null);}} />
          <span className="option-symbol">{value === "inherit" ? <ApartmentOutlined /> : value === "enabled" ? <CheckCircleOutlined /> : <CloseOutlined />}</span><strong>{modeLabels[value]}</strong><small>{value === "inherit" ? "Seguir la política general" : value === "enabled" ? "Permitir procesamiento aquí" : "Desactivar para este gabinete"}</small>
        </label>)}
      </div>
      <div className="effective-note"><InfoCircleOutlined /><span>{scope === "base" ? "La política general es la referencia para los gabinetes que heredan." : "La política general está " + (policies.base.mode === "enabled" ? "habilitada" : "deshabilitada") + ". Elige Heredar para seguirla."}</span></div>
      <div className="section-label profile-label">PERFIL Y LÍMITES AL GUARDAR</div>
      <div className="custom-toggle"><div><strong>Definir perfil y límites para este nivel</strong><p>{scope === "base" ? "El perfil configurado actual se conserva si no defines otro." : "Sin valores propios, se utilizarán el perfil y los límites de la política general."}</p></div><Switch aria-label="Definir perfil y límites" checked={custom} disabled={busy} onChange={setCustom} /></div>
      {custom ? <div className="fields-grid"><label className="field-wide">Clave del perfil configurado<Input aria-label="Clave del perfil" value={profile} maxLength={80} onChange={event => setProfile(event.target.value)} /></label><label>Tamaño máximo (MiB)<InputNumber aria-label="Tamaño máximo" min={1} precision={0} value={megabytes} onChange={setMegabytes} /></label><label>Páginas máximas<InputNumber aria-label="Páginas máximas" min={1} max={2147483647} precision={0} value={pages} onChange={setPages} /></label></div> : <div className="readonly-values"><div><span>Perfil efectivo actual</span><strong>{displayedEffective.profileKey ?? "Sin perfil"}</strong></div><div><span>Tamaño efectivo</span><strong>{displayedEffective.maxBytes ? displayedEffective.maxBytes / 1048576 + " MiB" : "Sin límite publicado"}</strong></div><div><span>Páginas efectivas</span><strong>{displayedEffective.maxPages ?? "Sin límite publicado"}</strong></div></div>}
      <div className="form-footer"><span>{dirty ? <><span className="unsaved-dot" />Cambios sin guardar</> : <><CheckCircleOutlined /> Configuración vigente</>}</span><div><AppButton variant="secondary" disabled={!dirty || busy} onClick={() => {setMode(selectedPolicy.mode);setCustom(false);setNotice(null);}}>Descartar</AppButton><AppButton disabled={!dirty || stale || busy} onClick={() => requestConfirmation("policy")} leftIcon={<CheckCircleOutlined />}>Revisar cambios</AppButton></div></div>
    </section>
    <aside className="policy-side">
      <section className="surface result-card"><div className="section-label">ESTADO VIGENTE</div><span className={"large-state " + (displayedEffective.effectiveEnabled ? "positive" : "neutral")}>{displayedEffective.effectiveEnabled ? <CheckCircleOutlined /> : <CloseOutlined />}{displayedEffective.effectiveEnabled ? "Habilitado" : "Deshabilitado"}</span><p>{scope === "cabinet" && selectedPolicy.mode === "inherit" ? "Este gabinete sigue la política general." : "Configuración definida para este nivel."}</p><div className="mini-divider" /><dl><div><dt>Configuración</dt><dd>{modeLabels[selectedPolicy.mode]}</dd></div><div><dt>Procesamiento</dt><dd>{displayedEffective.effectivePaused ? "En pausa" : displayedEffective.effectiveEnabled ? "Permitido por política" : "Deshabilitado"}</dd></div><div><dt>Revisión general</dt><dd>{displayedEffective.baseRevision}</dd></div></dl></section>
      {dirty && <div className="draft-preview"><span className="section-label">VISTA PREVIA SIN APLICAR</span><strong>{modeLabels[mode]}</strong><p>Se aplicará después de revisar y confirmar el cambio.</p></div>}
      <section className="surface pause-card"><div className="pause-heading"><span className="box-icon amber"><PauseCircleOutlined /></span><h3>Pausa operativa</h3></div><p>Detén nuevos despachos conservando la política. Los trabajos que ya iniciaron pueden terminar.</p>{policies.base.paused && scope === "cabinet" && <div className="inline-warning">La pausa general está activa y prevalece sobre este gabinete.</div>}<AppButton variant={selectedPolicy.paused ? "primary" : "outlined"} fullWidth disabled={busy || stale} leftIcon={selectedPolicy.paused ? <PlayCircleOutlined /> : <PauseCircleOutlined />} onClick={() => requestConfirmation("pause")}>{selectedPolicy.paused ? "Retirar pausa" : scope === "base" ? "Pausar todos los gabinetes" : "Pausar gabinete"}</AppButton></section>
      <div className="quiet-note"><InfoCircleOutlined /><span>Habilitar OCR no procesa documentos antiguos automáticamente. Esa solicitud se realiza en <button onClick={() => openTab("backfill")}>Procesar existentes</button>.</span></div>
    </aside>
  </div>;

  const columns: AppDataTableMuiColumn[] = [
    { field: "documentId", headerName: "Documento", minWidth: 150, flex: 1, renderCell: params => <span className="document-cell"><FileTextOutlined /><strong>{String(params.value)}</strong></span> },
    { field: "status", headerName: "Procesamiento", minWidth: 190, flex: 1, renderCell: params => <StateTag value={String(params.value)} /> },
    { field: "intentId", headerName: "Intención", minWidth: 100 },
    { field: "attempts", headerName: "Intentos", minWidth: 90 },
    { field: "revision", headerName: "Revisión", minWidth: 90 },
    { field: "actions", headerName: "", minWidth: 130, sortable: false, filterable: false, renderCell: params => <AppButton variant="link" size="sm" onClick={() => openDocument(params.row as Intent)}>Ver detalle <ArrowRightOutlined /></AppButton> },
  ];
  const textSearch = <section className="surface text-search"><BoxTitle icon={<FileSearchOutlined />} title="Buscar en el texto extraído" subtitle="La búsqueda incluye únicamente documentos permitidos y versiones vigentes." /><div className="search-controls"><Input aria-label="Texto para buscar" placeholder="Escribe al menos 3 caracteres. Ejemplo: DOCUARCHI" value={term} maxLength={200} onChange={event => setTerm(event.target.value)} onPressEnter={runSearch} prefix={<SearchOutlined />} /><AppButton onClick={runSearch}>Buscar texto</AppButton>{search !== null && <AppButton variant="ghost" onClick={() => {setSearch(null);setTerm("");}}>Limpiar</AppButton>}</div>{search !== null && <div className="search-results"><strong>{matches.length} coincidencias en fragmentos</strong>{searchDiagnostics.length > 0 && <Alert type="warning" title="Hay extracciones sin texto completo" description="La ausencia de coincidencias no significa que todos los archivos se hayan extraído correctamente." showIcon />}{matches.map(row => <button key={row.intentId} className="search-hit" onClick={() => readText(row)}><span>Documento {row.documentId}<ArrowRightOutlined /></span><p>{row.text.slice(0, 320)}</p></button>)}{!matches.length && <Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="No se encontraron coincidencias en los fragmentos disponibles." />}</div>}</section>;
  const documentsContent = <div className="stack">{textSearch}<section className="surface"><BoxTitle icon={<FileTextOutlined />} title="Procesamiento de documentos" subtitle="Consulta el estado de las intenciones registradas en el gabinete." aside={<Tag>{filtered.length} en esta página</Tag>} /><div className="table-toolbar"><AppInputSelect label="Estado" value={statusFilter} options={[{value:"all",label:"Todos los estados"},...['completed','dispatched','failed','ready','obsolete'].map(value => ({value,label:statusLabels[value]}))]} onChange={value => setStatusFilter(String(value))} /><AppButton variant="secondary" leftIcon={<ReloadOutlined />} onClick={() => trace("GET", "/intents?gabinete=" + cabinet + (statusFilter === "all" ? "" : "&status=" + statusFilter) + "&page=1&pageSize=25")}>Actualizar listado</AppButton></div><div className="table-overflow"><AppDataTableMui rows={filtered} columns={columns} getRowId={row => row.intentId} initialPageSize={25} pageSizeOptions={[25,50,100]} disableRowSelectionOnClick label="Intenciones de procesamiento" emptyMessage="No hay intenciones de procesamiento para este gabinete o filtro." localeText={gridSpanish.components.MuiDataGrid.defaultProps.localeText} /></div></section></div>;

  const backfillContent = <div className="backfill-layout"><section className="surface"><BoxTitle icon={<CloudSyncOutlined />} title="Procesar documentos existentes" subtitle="Registra un recorrido del gabinete para preparar los documentos que corresponda procesar." /><div className="backfill-body"><div className="selected-cabinet"><FolderOutlined /><div><small>Gabinete seleccionado</small><strong>{CABINETS.find(item => item.value === cabinet)?.label}</strong></div></div><label className="batch-field">Documentos por lote<InputNumber aria-label="Documentos por lote" min={1} max={100} precision={0} value={batch} onChange={setBatch} /><small>Entre 1 y 100. El recorrido conserva su avance entre lotes.</small></label><div className="steps"><div><b>1</b><span><strong>Registrar solicitud</strong><small>Se crea una operación que podrás seguir.</small></span></div><div><b>2</b><span><strong>Recorrer documentos</strong><small>Se preparan por lotes y se conserva el avance.</small></span></div><div><b>3</b><span><strong>Consultar el procesamiento</strong><small>El OCR continúa en segundo plano según la política.</small></span></div></div>{(!effective.effectiveEnabled || effective.effectivePaused) && <Alert type="warning" showIcon title="La solicitud quedará registrada en pausa" description="Para ejecutar el recorrido deben permitirlo la política, la pausa operativa y la configuración del servicio." />}<AppButton size="lg" disabled={!batch || batch < 1 || batch > 100} onClick={() => requestConfirmation("backfill")} leftIcon={<PlayCircleOutlined />}>Revisar solicitud de procesamiento</AppButton></div></section><section className="surface help-card"><h3>Antes de continuar</h3><p>Este recorrido es para los documentos almacenados en el gabinete seleccionado.</p><ul><li>La aceptación no significa que el texto ya esté listo.</li><li>Se respetan las versiones y los trabajos existentes.</li><li>Los documentos ya vigentes pueden omitirse.</li><li>El avance del recorrido se consulta en Operaciones.</li></ul><div className="quiet-note"><InfoCircleOutlined /><span>Recorrido completado significa que terminó la preparación. Consulta cada documento para conocer su extracción.</span></div></section></div>;

  const operationColumns: AppDataTableMuiColumn[] = [
    {field:"kind",headerName:"Solicitud",minWidth:190,flex:1,renderCell:params=><span className="document-cell"><CloudSyncOutlined /><strong>{params.value === "backfill" ? "Documentos existentes" : "Reintento de documento"}</strong></span>},
    {field:"status",headerName:"Estado",minWidth:140,renderCell:params=><StateTag value={String(params.value)}/>},
    {field:"processedCount",headerName:"Recorridos",minWidth:110},
    {field:"failedCount",headerName:"Incidencias",minWidth:110},
    {field:"actions",headerName:"",minWidth:140,sortable:false,filterable:false,renderCell:params=><AppButton variant="link" onClick={()=>{setOperationDetail(params.row.operationId);trace("GET","/operations/"+params.row.operationId);}}>Ver seguimiento</AppButton>},
  ];
  const operationsContent = <section className="surface"><BoxTitle icon={<ClockCircleOutlined />} title="Operaciones de esta sesión" subtitle="Solicitudes iniciadas o consultadas aquí. Conserva su identificador para volver a consultarlas." /><div className="operation-lookup"><Input aria-label="Identificador de operación" placeholder="Identificador de operación conocido" value={lookup} maxLength={32} onChange={event=>setLookup(event.target.value)} /><AppButton variant="secondary" onClick={()=>{if(!/^[a-f0-9]{32}$/.test(lookup)){setNotice({type:"warning",title:"El identificador debe tener 32 caracteres hexadecimales en minúsculas"});return;}trace("GET","/operations/"+lookup);if(operations.some(row=>row.operationId===lookup))setOperationDetail(lookup);else setNotice({type:"warning",title:"La operación no está disponible en tu ámbito actual"});}}>Consultar operación</AppButton></div>{operations.length ? <div className="table-overflow"><AppDataTableMui rows={operations.filter(row=>row.gabinete===cabinet)} columns={operationColumns} getRowId={row=>row.operationId} label="Operaciones de esta sesión" initialPageSize={25} pageSizeOptions={[25,50,100]} disableRowSelectionOnClick localeText={gridSpanish.components.MuiDataGrid.defaultProps.localeText}/></div> : <div className="operation-empty"><Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description="Todavía no has iniciado ni consultado operaciones en esta sesión." /><AppButton variant="secondary" onClick={()=>openTab("backfill")}>Procesar documentos existentes</AppButton></div>}<div className="table-note">Un recorrido completado puede dejar extracciones pendientes. Revisa sus documentos en la sección correspondiente.</div></section>;

  return <ConfigProvider locale={esES} theme={{token:{colorPrimary:"#2453c6",borderRadius:7,fontFamily:'"Segoe UI", Arial, sans-serif',colorText:"#23364d"}}}>
    <div className="ocr-shell" data-demo-writes={requests.current.filter(row=>row.method!=="GET").length}>
      <aside className="demo-sidebar"><div className="brand"><span className="brand-mark"><FileSearchOutlined /></span><strong>Docu<span>Archi</span></strong></div><div className="sidebar-label">ESPACIO DE TRABAJO</div><div className="nav-item subdued"><HomeOutlined />Inicio</div><div className="nav-item subdued"><FolderOutlined />Gestión documental</div><div className="sidebar-label administration-label">ADMINISTRACIÓN</div><div className="nav-item parent"><SettingOutlined />Administrador</div><div className="nav-item active"><FileSearchOutlined />OCR de almacenamiento<span className="active-marker"/></div><div className="sidebar-bottom"><SafetyCertificateOutlined /><div><strong>Maqueta de diseño</strong><span>Datos de ejemplo · Sin conexión</span></div></div></aside>
      <div className="demo-workspace"><header className="demo-navbar"><div><HomeOutlined /><span className="navbar-divider"/><span>Administración documental</span></div><div><span className="demo-pill">MAQUETA INTERACTIVA</span><span className="avatar">DA</span><span className="user-name">Equipo documental</span></div></header>
      <main className="demo-main"><div className="breadcrumbs">Administrador <span>/</span> OCR de almacenamiento</div><div className="page-heading"><div><div className="eyebrow">ADMINISTRACIÓN DEL PROCESAMIENTO</div><h1>OCR de almacenamiento</h1><p>Configura gabinetes, revisa extracciones y recupera documentos.</p></div><AppButton variant="outlined" leftIcon={<ControlOutlined />} onClick={()=>setSettingsOpen(true)}>Escenarios de maqueta</AppButton></div>
        {role !== "none" && <div className="context-bar">
          <span className="context-symbol"><DatabaseOutlined /></span>
          <div className="cabinet-select"><AppInputSelect label="Gabinete" value={cabinet} options={CABINETS} onChange={value=>changeCabinet(value as Cabinet)} /></div>
          {isAdmin ? <div className="context-states"><span><small>Política efectiva</small><strong className={effective.effectiveEnabled?"text-green":""}>{effective.effectiveEnabled?"Habilitada":"Deshabilitada"}</strong></span><span><small>Procesamiento</small><strong>{effective.effectivePaused?"En pausa":effective.effectiveEnabled?"Permitido por política":"Deshabilitado"}</strong></span><span><small>Revisión del gabinete</small><strong>{policies[cabinet].revision}</strong></span></div> : <span className="context-readonly"><LockOutlined /> Consulta documental autorizada</span>}
        </div>}
        {notice && <div className="page-notice" role="status"><Alert showIcon type={notice.type} title={notice.title} description={notice.detail} action={stale?<AppButton variant="secondary" size="sm" onClick={reloadPolicy}>Actualizar configuración</AppButton>:undefined}/></div>}
        {role === "none" ? <section className="surface denied"><LockOutlined /><h2>No tienes acceso a esta administración</h2><p>La navegación no sustituye la autorización de las operaciones.</p><AppButton variant="secondary" onClick={()=>setSettingsOpen(true)}>Cambiar escenario de maqueta</AppButton></section> : role === "reader" ? <div className="stack"><Alert type="info" title="Vista de consulta documental" description="El permiso de lectura no habilita políticas, intenciones administrativas ni recuperación." showIcon/><section className="surface direct-read"><h2>Consultar texto de un documento</h2><p>Usa un identificador obtenido del contexto documental autorizado.</p><div className="search-controls"><Input aria-label="Documento para consultar" value={documentInput} onChange={event=>setDocumentInput(event.target.value)} /><AppButton onClick={readById}>Consultar texto</AppButton></div></section>{textSearch}</div> : <AppTabs fullWidth className="ocr-tabs" variant="underline" activeKey={tab} onChange={openTab} items={[{key:"policy",label:"Políticas de gabinete",icon:<ControlOutlined />,children:policyContent},{key:"documents",label:"Documentos y OCR",icon:<FileTextOutlined />,children:documentsContent},{key:"backfill",label:"Procesar existentes",icon:<CloudSyncOutlined />,children:backfillContent},{key:"operations",label:"Operaciones",icon:<ClockCircleOutlined />,badge:operations.filter(row=>row.gabinete===cabinet).length||undefined,children:operationsContent}]} />}
        <footer className="demo-footer"><span><InfoCircleOutlined /> Maqueta navegable con componentes reales del frontend. Los cambios son de demostración.</span><span>OCR de almacenamiento · SCRUM-453</span></footer>
      </main></div>
    </div>

    <AppModal zIndex={1800} open={!!confirmation} title={confirmation?.title} width={640} containTabNavigation onClose={()=>{if(!busy)setConfirmation(null);}} closeOnEscape={!busy} closable={!busy} primaryAction={{label:confirmation?.kind==="policy"?"Confirmar política":confirmation?.kind==="pause"?"Confirmar pausa":confirmation?.kind==="backfill"?"Registrar procesamiento":confirmation?.kind==="retry"?"Solicitar reintento":"Confirmar reanudación",onClick:()=>void confirmAction(),loading:busy}} secondaryAction={{label:"Volver",onClick:()=>setConfirmation(null),disabled:busy}}>
      <div className="confirmation-body"><Tag color="blue">{scope === "base" && ["policy","pause"].includes(confirmation?.kind??"")?"Política general":cabinet}</Tag>
      {confirmation?.kind === "policy" ? <><p>Revisa exactamente lo que se aplicará antes de guardar.</p><div className="review-grid"><div><small>Configuración vigente</small><strong>{modeLabels[selectedPolicy.mode]}</strong><span>Revisión {loadedRevision}</span></div><ArrowRightOutlined /><div><small>Nueva configuración</small><strong>{modeLabels[mode]}</strong><span>{custom?"Perfil y límites propios":scope==="base"?"Perfil actual y límites generales definidos en este cambio":"Perfil y límites heredados"}</span></div></div><dl className="review-details"><div><dt>Perfil al guardar</dt><dd>{custom?profile:scope==="base"?policies.base.profileKey:"Heredado de la política general"}</dd></div><div><dt>Límites al guardar</dt><dd>{custom?megabytes+" MiB / "+pages+" páginas":"Sin límites propios adicionales"}</dd></div><div><dt>Pausa</dt><dd>Se conserva la pausa actual</dd></div></dl><Alert type="info" showIcon title="Guardar la política no inicia un recorrido de documentos existentes" /></> : confirmation?.kind === "pause" ? <><p>{selectedPolicy.paused?"Se retirará la pausa de este nivel. La pausa general y la configuración del servicio siguen aplicando.":"Los nuevos despachos afectados quedarán detenidos. Los trabajos que ya iniciaron pueden terminar."}</p><Alert type="info" showIcon title="Se conservan modo, perfil y límites" /></> : <><p>{confirmation?.kind==="backfill"?"Se registrará un recorrido de documentos existentes del gabinete. El OCR continuará en segundo plano según la política.":confirmation?.kind==="retry"?"Se solicitará recuperar la intención "+confirmation.intentId+". El servidor debe acreditar revisión, versión y estado recuperable.":"Se conservarán la operación original y el avance acumulado. La solicitud puede seguir en pausa si la política lo impide."}</p><div className="review-details"><div><span>Gabinete</span><strong>{cabinet}</strong></div>{confirmation?.kind==="backfill"&&<div><span>Documentos por lote</span><strong>{batch}</strong></div>}</div><Alert type="warning" showIcon title="La aceptación no significa que el OCR haya terminado" description="El avance y el resultado se revisan en Operaciones de esta sesión." /></>}
      </div>
    </AppModal>

    <Drawer className="ocr-drawer" title={<span><FileTextOutlined /> Documento {selected?.documentId}</span>} open={!!selected} onClose={()=>{setSelected(null);setShowText(false);}} size={window.innerWidth<600?"default":600}>
      {selected && <div className="stack"><div className="drawer-intro"><Tag>{cabinet}</Tag><StateTag value={isAdmin ? selected.status : selected.availability} /></div><dl className="metadata-grid">{isAdmin && <><div><dt>Intención</dt><dd>{selected.intentId}</dd></div><div><dt>Revisión</dt><dd>{selected.revision}</dd></div><div><dt>Intentos registrados</dt><dd>{selected.attempts}</dd></div></>}<div><dt>Disponibilidad del texto</dt><dd>{availabilityLabels[selected.availability]}</dd></div></dl>{selected.lastErrorCode&&<Alert type="warning" showIcon title={selected.availability==="partial"?"Hay texto parcial disponible":"La extracción no produjo texto disponible"} description={diagnostic(selected)[0]?.technicalDetail??"Revisa la disponibilidad antes de solicitar recuperación."}/>}<div className="drawer-actions">{hasTextAccess&&<AppButton variant="outlined" leftIcon={<FileSearchOutlined />} onClick={()=>readText(selected)}>Consultar texto</AppButton>}{isAdmin&&<Tooltip title={!selected.recoverable?"El estado actual no acredita un reintento recuperable":"La versión y el estado se validan en servidor"}><span><AppButton variant="primary" disabled={!selected.recoverable||selected.status!=="failed"} leftIcon={<ReloadOutlined />} onClick={()=>requestConfirmation("retry",selected)}>Solicitar reintento</AppButton></span></Tooltip>}</div>{showText&&<section className="text-result"><div className="text-result-heading"><h3>Texto extraído</h3><Tag color={selected.availability==="ready"?"green":"orange"}>{availabilityLabels[selected.availability]}</Tag></div>{scenario==="not-visible"?<Alert type="warning" title="El documento o gabinete no está disponible para tu sesión" showIcon/>:selected.availability==="obsolete"?<Alert type="warning" title="La extracción pertenece a una versión anterior" description="El texto anterior no se entrega. Actualiza el documento para revisar su versión vigente." showIcon/>:selected.text?<><div className="logical-file"><FileTextOutlined /> DIG{selected.documentId}.pdf <span>Página 1 · Fragmento 1</span></div><pre className="extracted-text">{selected.text}</pre></>:<Empty image={Empty.PRESENTED_IMAGE_SIMPLE} description={selected.availability==="failed"?"No hay texto disponible para esta extracción fallida.":"El texto todavía no está disponible."}/>}</section>}<details className="version-details"><summary>Ver referencias de la extracción</summary><dl><dt>Versión del contenido</dt><dd>{selected.contentVersion}</dd><dt>Versión del perfil</dt><dd>{selected.profileVersion}</dd><dt>Versión del extractor</dt><dd>{selected.extractorVersion}</dd></dl></details></div>}
    </Drawer>

    <Drawer className="ocr-drawer" title="Seguimiento de operación" open={!!currentOperation} onClose={()=>setOperationDetail(null)} size={window.innerWidth<600?"default":560}>
      {currentOperation&&<div className="stack"><div className="operation-status"><span className="box-icon"><CloudSyncOutlined /></span><div><h2>{currentOperation.kind==="backfill"?"Documentos existentes":"Reintento de documento"}</h2><StateTag value={currentOperation.status}/></div></div><dl className="metadata-grid"><div><dt>Gabinete</dt><dd>{currentOperation.gabinete}</dd></div><div><dt>Revisión actual</dt><dd>{currentOperation.revision}</dd></div></dl><label className="operation-id">Identificador de operación<Input readOnly value={currentOperation.operationId} aria-label="Identificador de esta operación"/></label><div className="operation-counters"><div><strong>{currentOperation.processedCount}</strong><span>{currentOperation.kind==="backfill"?"Recorridos":"Procesados"}</span></div><div><strong>{currentOperation.skippedCount}</strong><span>Omitidos</span></div><div><strong>{currentOperation.failedCount}</strong><span>Incidencias</span></div></div>{["accepted","pending","running"].includes(currentOperation.status)&&<div className="live-progress"><span/><p>El trabajo continúa en segundo plano. Puedes seguir usando el administrador.</p></div>}{currentOperation.status==="completed"&&<Alert type="success" title={currentOperation.kind==="backfill"?"Recorrido completado":"Recuperación completada"} description={currentOperation.kind==="backfill"?"Terminó la preparación del recorrido. Revisa Documentos y OCR para conocer la extracción de cada documento.":"Consulta el documento para revisar el texto disponible."} showIcon/>}{currentOperation.status==="paused"&&<Alert type="warning" title="Operación en pausa" description="Revisa la política y la pausa operativa antes de solicitar reanudación. El avance se conserva." showIcon/>}<AppButton variant="outlined" leftIcon={<ReloadOutlined/>} onClick={()=>trace("GET","/operations/"+currentOperation.operationId)}>Actualizar estado</AppButton>{["paused","failed"].includes(currentOperation.status)&&<AppButton leftIcon={<PlayCircleOutlined/>} onClick={()=>requestConfirmation("resume",currentOperation)}>Solicitar reanudación</AppButton>}<div className="quiet-note"><InfoCircleOutlined/><span>{currentOperation.checkpoint?"El recorrido conserva un punto de avance. Reanudar no inicia desde cero.":"Este seguimiento corresponde al recurso original, no a una nueva extracción independiente."}</span></div></div>}
    </Drawer>

    <AppModal zIndex={1800} open={settingsOpen} title="Escenarios de la maqueta" width={520} onClose={()=>setSettingsOpen(false)} primaryAction={{label:"Aplicar escenario",onClick:()=>{generation.current++;setSelected(null);setOperationDetail(null);setNotice(null);setSearch(null);setSettingsOpen(false);}}} secondaryAction={{label:"Restablecer demostración",onClick:()=>window.location.reload()}}>
      <div className="stack scenario-form"><Alert type="info" showIcon title="Controles de revisión del diseño" description="Los permisos y resultados se simulan localmente. No se ejecutan peticiones ni cambios en producción."/><AppInputSelect label="Perfil de demostración" value={role} options={[{value:"admin",label:"Administrador con lectura documental"},{value:"reader",label:"Solo consulta documental"},{value:"none",label:"Sin permiso de administración ni lectura"}]} onChange={value=>changeRole(value as Role)}/><AppInputSelect label="Situación a revisar" value={scenario} options={[{value:"normal",label:"Recorrido normal"},{value:"conflict",label:"Otra persona cambia la política al guardar"},{value:"failure",label:"Error de la operación al confirmar"},{value:"empty",label:"Listado sin intenciones"},{value:"budget",label:"Búsqueda excede el presupuesto"},{value:"not-visible",label:"Documento no disponible para la sesión"}]} onChange={value=>{setScenario(value as Scenario);setConflictConsumed(false);}}/></div>
    </AppModal>
  </ConfigProvider>;
}

createRoot(document.getElementById("root")!).render(<OcrStorageMockup />);
