import { useMemo, useRef, useState } from "react";
import { createRoot } from "react-dom/client";
import { QueryClient, QueryClientProvider } from "@tanstack/react-query";
import { MemoryRouter, useLocation } from "react-router-dom";
import {
  Alert,
  Avatar,
  ConfigProvider,
  Empty,
  Input,
  Result,
  Tag,
  Tooltip,
} from "antd";
import {
  AuditOutlined,
  CheckCircleOutlined,
  EditOutlined,
  InfoCircleOutlined,
  KeyOutlined,
  LockOutlined,
  PlusOutlined,
  ReloadOutlined,
  SafetyCertificateOutlined,
  TeamOutlined,
  UserAddOutlined,
  UserOutlined,
} from "@ant-design/icons";
import {
  AllCommunityModule,
  ModuleRegistry,
  type ColDef,
} from "ag-grid-community";
import { AppButton } from "@ui/AppButton/AppButton";
import { AppInput } from "@ui/AppInput/AppInput";
import { AppInputSearch } from "@ui/AppInputSearch/AppInputSearch";
import { AppInputSelect } from "@ui/AppInputSelect/AppInputSelect";
import { AppCheckbox } from "@ui/AppCheckbox/AppCheckbox";
import { AppModal } from "@ui/AppModal/AppModal";
import { AppTabs } from "@ui/AppTabs/AppTabs";
import { AppToolbar } from "@ui/AppToolbar/AppToolbar";
import AppTable from "@ui/AppTable/AppTable";
import Sidebar from "@dashboard/components/Sidebar";
import type { MenuNode } from "@dashboard/types/menu";
import "antd/dist/reset.css";
import "@fortawesome/fontawesome-free/css/all.min.css";
import "./maqueta-rbac.css";

ModuleRegistry.registerModules([AllCommunityModule]);

// Harness aislado de diseño. No importa autenticación, servicios ni clientes HTTP.
type Profile = {
  id: string;
  name: string;
  description: string;
  active: boolean;
  protected?: boolean;
  permissions: string[];
  users: number[];
};
type Permission = {
  id: string;
  name: string;
  description: string;
  module: string;
};
type Person = {
  id: number;
  name: string;
  login: string;
  area: string;
  initials: string;
};
type AuditEvent = Record<string, unknown> & {
  id: string;
  date: string;
  action: string;
  target: string;
  actor: string;
  reason: string;
  requestId: string;
};
type Scenario =
  | "normal"
  | "readonly"
  | "denied"
  | "error"
  | "loading"
  | "empty"
  | "conflict";
type Operation = {
  kind:
    | "new"
    | "edit"
    | "activate"
    | "deactivate"
    | "grant"
    | "revoke"
    | "addUser"
    | "removeUser";
  profileId: string;
  permissionId?: string;
  personId?: number;
};
const BASE = "/dashboard/administrador/seguridad/rbac";
const PEOPLE: Person[] = [
  {
    id: 101,
    name: "Ana Demo",
    login: "ana.demo",
    area: "Gestión documental",
    initials: "AD",
  },
  {
    id: 102,
    name: "Carlos Demo",
    login: "carlos.demo",
    area: "Archivo central",
    initials: "CD",
  },
  {
    id: 103,
    name: "Elena Demo",
    login: "elena.demo",
    area: "Atención al ciudadano",
    initials: "ED",
  },
  {
    id: 104,
    name: "Luis Demo",
    login: "luis.demo",
    area: "Control interno",
    initials: "LD",
  },
];
const PERMISSIONS: Permission[] = [
  {
    id: "ADM_OCR_ALMACENAMIENTO_CONSULTA",
    name: "Consultar OCR de almacenamiento",
    description: "Visibilidad del menú OCR de almacenamiento.",
    module: "Procesamiento documental",
  },
  {
    id: "ADM_CTX_HIST_CONSULTA",
    name: "Consultar Contexto Histórico",
    description: "Consultar el panel administrativo del módulo.",
    module: "Contexto Histórico",
  },
  {
    id: "ADM_CTX_HIST_CONFIG",
    name: "Consultar configuración",
    description: "Consultar configuración efectiva de OCR, Office y storage.",
    module: "Contexto Histórico",
  },
  {
    id: "ADM_CTX_HIST_AUDITORIA",
    name: "Consultar auditoría de configuración",
    description: "Consultar snapshots y cambios de configuración.",
    module: "Contexto Histórico",
  },
  {
    id: "ADM_CTX_HIST_OPERAR",
    name: "Ejecutar operaciones de Contexto Histórico",
    description: "Operaciones administrativas controladas.",
    module: "Contexto Histórico",
  },
  {
    id: "ADM_TERCEROS_HOMONIMIA_CONSULTA",
    name: "Consultar índice de homonimia",
    description: "Consultar diagnóstico y progreso del índice.",
    module: "Terceros / Homonimia",
  },
  {
    id: "ADM_TERCEROS_HOMONIMIA_OPERAR",
    name: "Operar índice de homonimia",
    description: "Iniciar y reanudar procesos del índice.",
    module: "Terceros / Homonimia",
  },
];
const initialProfiles = (): Profile[] => [
  {
    id: "GESTOR_DOCUMENTAL",
    name: "Gestor documental",
    description: "Consulta y seguimiento de los procesos documentales.",
    active: true,
    permissions: [
      PERMISSIONS[0].id,
      PERMISSIONS[1].id,
      PERMISSIONS[2].id,
      PERMISSIONS[5].id,
    ],
    users: [101, 102, 103],
  },
  {
    id: "CONSULTA_DOCUMENTAL",
    name: "Consulta documental",
    description: "Acceso de consulta para equipos de apoyo.",
    active: true,
    permissions: [PERMISSIONS[0].id, PERMISSIONS[1].id],
    users: [101, 104],
  },
  {
    id: "AUDITOR_DOCUMENTAL",
    name: "Auditor documental",
    description: "Revisión de configuración y trazabilidad del módulo.",
    active: true,
    permissions: [PERMISSIONS[1].id, PERMISSIONS[3].id],
    users: [104],
  },
  {
    id: "OPERADOR_ARCHIVO",
    name: "Operador de archivo",
    description: "Perfil en preparación. Sus relaciones se conservan.",
    active: false,
    permissions: [PERMISSIONS[5].id, PERMISSIONS[6].id],
    users: [102],
  },
];
const initialEvents = (): AuditEvent[] => [
  {
    id: "DEMO-004",
    date: "2026-12-06T15:32:00",
    action: "Permiso asignado",
    target: "Gestor documental · Consultar índice de homonimia",
    actor: "Operador demo",
    reason: "Ampliación de consulta aprobada para el equipo.",
    requestId: "demo-rbac-004",
  },
  {
    id: "DEMO-003",
    date: "2026-12-06T14:45:00",
    action: "Usuario asignado",
    target: "Gestor documental · Elena Demo",
    actor: "Operador demo",
    reason: "Incorporación al equipo de gestión documental.",
    requestId: "demo-rbac-003",
  },
  {
    id: "DEMO-002",
    date: "2026-12-05T11:20:00",
    action: "Perfil desactivado",
    target: "Operador de archivo",
    actor: "Operador demo",
    reason: "Preparación del perfil antes de su habilitación.",
    requestId: "demo-rbac-002",
  },
  {
    id: "DEMO-001",
    date: "2026-12-05T09:10:00",
    action: "Perfil creado",
    target: "Gestor documental",
    actor: "Operador demo",
    reason: "Configuración inicial del equipo documental.",
    requestId: "demo-rbac-001",
  },
];
function menuNode(
  id: number,
  title: string,
  path: string,
  icon: string,
): MenuNode {
  return {
    IdMenuPrincipal: id,
    NombreModulo: title,
    ValueNode: `DEMO-${id}`,
    ToltipNode: title,
    UrlNode: path,
    PageName: "",
    VisibleNode: 1,
    NodoPlantillaRadicado: "",
    TipoPlantilla: "",
    IdPlantilla: 0,
    UrlExterna: "",
    UrlContent: "",
    ValueContent: "",
    ValueCard: "",
    ValueCardConten: "",
    TIpoModulo: "ADM",
    AcesoDirecto: 1,
    IdPadre: 0,
    Orden: id,
    Icono: icon,
    children: [],
  };
}
const MENU = [
  menuNode(
    1,
    "Perfiles y permisos",
    `${BASE}/perfiles`,
    "fa-solid fa-shield-halved",
  ),
  menuNode(2, "Usuarios y acceso", `${BASE}/usuarios`, "fa-solid fa-users"),
  menuNode(3, "Catálogo de permisos", `${BASE}/permisos`, "fa-solid fa-key"),
  menuNode(
    4,
    "Auditoría",
    `${BASE}/auditoria`,
    "fa-solid fa-clock-rotate-left",
  ),
];
const formatDate = (value: string) =>
  new Intl.DateTimeFormat("es-CO", {
    dateStyle: "medium",
    timeStyle: "short",
  }).format(new Date(value));
const person = (id?: number) => PEOPLE.find((p) => p.id === id);
const permission = (id?: string) => PERMISSIONS.find((p) => p.id === id);
const normalize = (s: string) =>
  s
    .normalize("NFD")
    .replace(/[\u0300-\u036f]/g, "")
    .toLowerCase();
const statusTag = (active: boolean) => (
  <Tag
    className="status-tag"
    color={active ? "success" : "default"}
    icon={active ? <CheckCircleOutlined /> : <LockOutlined />}
  >
    {active ? "Activo" : "Inactivo"}
  </Tag>
);

function RbacMockup() {
  const location = useLocation();
  const page = location.pathname.split("/").at(-1) ?? "perfiles";
  const queryScenario = new URLSearchParams(window.location.search).get(
    "scenario",
  );
  const scenarios: Scenario[] = [
    "normal",
    "readonly",
    "denied",
    "error",
    "loading",
    "empty",
    "conflict",
  ];
  const [scenario, setScenario] = useState<Scenario>(
    scenarios.includes(queryScenario as Scenario)
      ? (queryScenario as Scenario)
      : "normal",
  );
  const [profiles, setProfiles] = useState(initialProfiles);
  const [events, setEvents] = useState(initialEvents);
  const [selected, setSelected] = useState("GESTOR_DOCUMENTAL");
  const [tab, setTab] = useState("permissions");
  const [profileSearch, setProfileSearch] = useState("");
  const [filter, setFilter] = useState("");
  const [moduleFilter, setModuleFilter] = useState("all");
  const [permissionFilter, setPermissionFilter] = useState("all");
  const [selectedPerson, setSelectedPerson] = useState(101);
  const [operation, setOperation] = useState<Operation | null>(null);
  const [reason, setReason] = useState("");
  const [accepted, setAccepted] = useState(false);
  const [saving, setSaving] = useState(false);
  const [conflict, setConflict] = useState(false);
  const [draftName, setDraftName] = useState("");
  const [draftCode, setDraftCode] = useState("");
  const [draftDescription, setDraftDescription] = useState("");
  const [draftUser, setDraftUser] = useState<number>();
  const [notice, setNotice] = useState("");
  const [auditDetail, setAuditDetail] = useState<AuditEvent | null>(null);
  const busy = useRef(false);
  const current = profiles.find((p) => p.id === selected) ?? profiles[0];
  const active = profiles.filter((p) => p.active);
  const readOnly = scenario === "readonly";
  const loading = scenario === "loading";
  const empty = scenario === "empty";
  const canChange =
    !readOnly && !loading && scenario !== "denied" && scenario !== "error";
  const operationProfile =
    profiles.find((p) => p.id === operation?.profileId) ?? current;
  const remainingProfiles = profiles.filter(
    (p) =>
      p.id !== operation?.profileId &&
      p.active &&
      p.users.includes(operation?.personId ?? -1),
  );

  const originsFor = (personId: number, permissionId: string) =>
    profiles.filter(
      (p) =>
        p.active &&
        p.users.includes(personId) &&
        p.permissions.includes(permissionId),
    );
  const userProfiles = profiles.filter((p) => p.users.includes(selectedPerson));
  const userPermissions = PERMISSIONS.filter(
    (p) => originsFor(selectedPerson, p.id).length > 0,
  );
  const personDetails = person(selectedPerson)!;

  const openOperation = (next: Operation) => {
    const target = profiles.find((p) => p.id === next.profileId) ?? current;
    setOperation(next);
    setReason("");
    setAccepted(false);
    setConflict(false);
    setDraftName(next.kind === "new" ? "" : target.name);
    setDraftCode(next.kind === "new" ? "" : target.id);
    setDraftDescription(next.kind === "new" ? "" : target.description);
    setDraftUser(next.personId);
  };
  const closeOperation = () => {
    if (!busy.current) setOperation(null);
  };
  const operationTitle = !operation
    ? ""
    : {
        new: "Crear perfil",
        edit: "Editar perfil",
        activate: "Activar perfil",
        deactivate: "Desactivar perfil",
        grant: "Asignar permiso",
        revoke: "Revocar permiso",
        addUser: "Asignar usuario al perfil",
        removeUser: "Revocar perfil al usuario",
      }[operation.kind];
  const confirmationLabel = !operation
    ? ""
    : {
        new: "Crear perfil vacío",
        edit: "Guardar cambios",
        activate: "Confirmar activación",
        deactivate: "Confirmar desactivación",
        grant: "Confirmar asignación",
        revoke: "Confirmar revocación",
        addUser: "Confirmar asignación",
        removeUser: "Confirmar revocación",
      }[operation.kind];
  const isDanger =
    operation &&
    ["deactivate", "revoke", "removeUser"].includes(operation.kind);
  const isMetadata = operation?.kind === "new" || operation?.kind === "edit";
  const duplicateCode =
    operation?.kind === "new" &&
    profiles.some((p) => p.id === draftCode.trim());
  const validMetadata =
    !isMetadata ||
    (draftName.trim().length > 2 &&
      draftName.trim().length <= 120 &&
      (operation.kind !== "new" ||
        (/^[A-Z][A-Z0-9_]{2,79}$/.test(draftCode) && !duplicateCode)));
  const noMetadataChange =
    operation?.kind === "edit" &&
    draftName.trim() === operationProfile.name &&
    draftDescription.trim() === operationProfile.description;
  const validUser =
    operation?.kind !== "addUser" ||
    Boolean(draftUser && !operationProfile.users.includes(draftUser));
  const canConfirm =
    reason.trim().length >= 8 &&
    reason.length <= 250 &&
    accepted &&
    validMetadata &&
    validUser &&
    !noMetadataChange &&
    !saving &&
    !conflict;

  const confirmOperation = () => {
    if (!operation || !canConfirm || busy.current) return;
    busy.current = true;
    setSaving(true);
    const command = { ...operation };
    const memberId = command.personId ?? draftUser;
    const note = reason.trim();
    window.setTimeout(() => {
      if (scenario === "conflict") {
        setConflict(true);
        setSaving(false);
        busy.current = false;
        return;
      }
      let target = operationProfile.name;
      let action = operationTitle;
      setProfiles((previous) => {
        if (command.kind === "new")
          return [
            ...previous,
            {
              id: draftCode.trim(),
              name: draftName.trim(),
              description: draftDescription.trim(),
              active: false,
              permissions: [],
              users: [],
            },
          ];
        return previous.map((p) => {
          if (p.id !== command.profileId) return p;
          if (command.kind === "edit")
            return {
              ...p,
              name: draftName.trim(),
              description: draftDescription.trim(),
            };
          if (command.kind === "activate" || command.kind === "deactivate")
            return { ...p, active: command.kind === "activate" };
          if (command.kind === "grant")
            return {
              ...p,
              permissions: [
                ...new Set([...p.permissions, command.permissionId!]),
              ],
            };
          if (command.kind === "revoke")
            return {
              ...p,
              permissions: p.permissions.filter(
                (id) => id !== command.permissionId,
              ),
            };
          if (command.kind === "addUser")
            return { ...p, users: [...new Set([...p.users, memberId!])] };
          return { ...p, users: p.users.filter((id) => id !== memberId) };
        });
      });
      if (command.kind === "new") {
        if (scenario === "empty") setScenario("normal");
        setSelected(draftCode.trim());
        setTab("permissions");
        target = draftName.trim();
        action = "Perfil creado";
      }
      if (command.permissionId)
        target += ` · ${permission(command.permissionId)?.name}`;
      if (memberId) target += ` · ${person(memberId)?.name}`;
      const id = `demo-${Date.now()}`;
      setEvents((previous) => [
        {
          id,
          date: new Date().toISOString(),
          action,
          target,
          actor: "Operador demo",
          reason: note,
          requestId: id,
        },
        ...previous,
      ]);
      setNotice(`${action}: ${target}. Cambio simulado en esta maqueta.`);
      setSaving(false);
      busy.current = false;
      setOperation(null);
    }, 600);
  };

  const catalogRows = useMemo(
    () =>
      PERMISSIONS.filter(
        (p) =>
          (moduleFilter === "all" || p.module === moduleFilter) &&
          normalize(`${p.name} ${p.id}`).includes(normalize(filter)),
      ).map((p) => ({ ...p, assigned: current.permissions.includes(p.id) })),
    [filter, moduleFilter, current],
  );
  const permissionRows = (empty ? [] : catalogRows).filter(
    (p) =>
      permissionFilter === "all" ||
      (permissionFilter === "assigned" ? p.assigned : !p.assigned),
  );
  const permissionColumns: ColDef<Record<string, unknown>>[] = [
    {
      field: "name",
      headerName: "Permiso",
      flex: 2.3,
      minWidth: 265,
      cellRenderer: ({ data }: { data: Permission }) => (
        <div className="cell-two-lines">
          <strong>{data.name}</strong>
          <span className="technical-code">{data.id}</span>
        </div>
      ),
    },
    { field: "module", headerName: "Módulo", flex: 1.2, minWidth: 150 },
    ...(page === "permisos"
      ? []
      : [
          {
            field: "assigned",
            headerName: "Relación",
            minWidth: 120,
            cellRenderer: ({ value }: { value: boolean }) => (
              <Tag color={value ? "blue" : "default"}>
                {value ? "Asignado" : "Sin asignar"}
              </Tag>
            ),
          },
          {
            colId: "actions",
            headerName: "Acción",
            minWidth: 120,
            sortable: false,
            cellClass: "app-table-action-cell",
            cellRenderer: ({
              data,
            }: {
              data: Permission & { assigned: boolean };
            }) => (
              <AppButton
                size="sm"
                variant={data.assigned ? "ghost" : "outlined"}
                disabled={!canChange || (!current.active && !data.assigned)}
                onClick={() =>
                  openOperation({
                    kind: data.assigned ? "revoke" : "grant",
                    profileId: current.id,
                    permissionId: data.id,
                  })
                }
              >
                {data.assigned ? "Revocar" : "Asignar"}
              </AppButton>
            ),
          },
        ]),
  ];
  const memberRows = empty
    ? []
    : current.users.map((id) => ({
        ...person(id)!,
        otherProfiles: profiles.filter(
          (p) => p.id !== current.id && p.active && p.users.includes(id),
        ).length,
      }));
  const memberColumns: ColDef<Record<string, unknown>>[] = [
    {
      field: "name",
      headerName: "Usuario",
      flex: 2,
      minWidth: 220,
      cellRenderer: ({ data }: { data: Person }) => (
        <div className="person-cell">
          <Avatar size={30}>{data.initials}</Avatar>
          <div className="cell-two-lines">
            <strong>{data.name}</strong>
            <span>
              {data.login} · ID {data.id}
            </span>
          </div>
        </div>
      ),
    },
    { field: "area", headerName: "Área", flex: 1.5, minWidth: 165 },
    {
      field: "otherProfiles",
      headerName: "Otros perfiles activos",
      minWidth: 155,
      cellRenderer: ({ value }: { value: number }) => (
        <span>
          {value > 0
            ? `${value} ${value === 1 ? "perfil" : "perfiles"}`
            : "Ninguno"}
        </span>
      ),
    },
    {
      colId: "actions",
      headerName: "Acción",
      minWidth: 125,
      cellClass: "app-table-action-cell",
      cellRenderer: ({ data }: { data: Person }) => (
        <AppButton
          size="sm"
          variant="ghost"
          disabled={!canChange}
          onClick={() =>
            openOperation({
              kind: "removeUser",
              profileId: current.id,
              personId: data.id,
            })
          }
        >
          Revocar perfil
        </AppButton>
      ),
    },
  ];
  const auditRows = empty
    ? []
    : events
        .filter((e) => page === "auditoria" || e.target.includes(current.name))
        .filter((e) =>
          normalize(`${e.action} ${e.target} ${e.actor} ${e.reason}`).includes(
            normalize(page === "auditoria" ? filter : ""),
          ),
        );
  const auditColumns: ColDef<Record<string, unknown>>[] = [
    {
      field: "date",
      headerName: "Fecha y hora",
      minWidth: 175,
      valueFormatter: (p) => formatDate(String(p.value)),
    },
    { field: "action", headerName: "Operación", minWidth: 170 },
    {
      field: "target",
      headerName: "Destino del cambio",
      flex: 2,
      minWidth: 240,
    },
    { field: "actor", headerName: "Responsable", minWidth: 140 },
    {
      colId: "actions",
      headerName: "",
      width: 85,
      cellClass: "app-table-action-cell",
      cellRenderer: ({ data }: { data: AuditEvent }) => (
        <AppButton
          size="sm"
          variant="link"
          onClick={() => setAuditDetail(data)}
        >
          Detalle
        </AppButton>
      ),
    },
  ];

  const table = (
    rows: Record<string, unknown>[],
    columns: ColDef<Record<string, unknown>>[],
  ) => {
    const isAudit = columns.some((column) => column.field === "target");
    const responsiveColumns = columns.map((column) => {
      if (column.field === "assigned" || column.field === "active")
        return {
          ...column,
          valueFormatter: ({ value }: { value: boolean }) =>
            column.field === "assigned"
              ? value
                ? "Asignado"
                : "Sin asignar"
              : value
                ? "Activo"
                : "Inactivo",
        };
      if (column.colId !== "actions") return column;
      return {
        ...column,
        cellRendererParams: {
          appGridColumn: {
            field: "actions",
            headerName: "Acción",
            visible: true,
            sortable: false,
            filterable: false,
            isActionColumn: true,
          },
          actions: [
            {
              actionId: "review",
              label: isAudit ? "Ver detalle" : "Gestionar vínculo",
              placement: "row",
              presentation: "icon_button",
              behavior: "client_event",
              icon: isAudit ? "view" : "edit",
              requiredClaimsAll: isAudit ? [] : ["demo-edit"],
            },
          ],
          userClaims: canChange ? ["demo-edit"] : [],
        },
      };
    });
    return (
      <AppTable
        rows={loading ? [] : rows}
        columns={responsiveColumns}
        rowSelectionCheckboxes={false}
        rowSelectionHeaderCheckbox={false}
        suppressRowClickSelection
        loading={loading}
        loadingMode="skeleton"
        paginationMode="client"
        clientPaginationPageSize={10}
        layoutMode="content"
        responsivePresentation={{ enabled: true, cardsBelow: 680 }}
        getRowId={(row) => String(row.id)}
        onActionTriggered={({ row }) => {
          if (isAudit) {
            setAuditDetail(row as AuditEvent);
            return;
          }
          if (!canChange) return;
          if (typeof row.assigned === "boolean") {
            if (!current.active && !row.assigned) return;
            openOperation({
              kind: row.assigned ? "revoke" : "grant",
              profileId: current.id,
              permissionId: String(row.id),
            });
          } else if (typeof row.otherProfiles === "number") {
            openOperation({
              kind: "removeUser",
              profileId: current.id,
              personId: Number(row.id),
            });
          } else {
            openOperation({
              kind: "removeUser",
              profileId: String(row.id),
              personId: selectedPerson,
            });
          }
        }}
      />
    );
  };
  const moduleOptions = [
    { value: "all", label: "Todos los módulos" },
    ...[...new Set(PERMISSIONS.map((p) => p.module))].map((m) => ({
      value: m,
      label: m,
    })),
  ];
  const permissionControls = (
    <div className="table-tools">
      <AppInputSearch
        aria-label="Buscar permisos"
        placeholder="Buscar por nombre o código"
        value={filter}
        onChange={setFilter}
      />
      <AppInputSelect
        aria-label="Filtrar módulo"
        options={moduleOptions}
        value={moduleFilter}
        searchable={false}
        onChange={(v) => setModuleFilter(String(v))}
      />
      {page !== "permisos" && (
        <AppInputSelect
          aria-label="Filtrar relación"
          value={permissionFilter}
          options={[
            { value: "all", label: "Todas las relaciones" },
            { value: "assigned", label: "Solo asignados" },
            { value: "unassigned", label: "Sin asignar" },
          ]}
          searchable={false}
          onChange={(v) => setPermissionFilter(String(v))}
        />
      )}
    </div>
  );
  const visibleProfiles = empty
    ? []
    : profiles.filter((p) =>
        normalize(`${p.name} ${p.id}`).includes(normalize(profileSearch)),
      );
  const overview = (
    <>
      <div className="context-ribbon">
        <span>
          <SafetyCertificateOutlined /> Administración de seguridad
        </span>
        <span className="context-right">
          Perfiles múltiples · Acceso por permisos
        </span>
      </div>
      <AppToolbar
        title={
          page === "usuarios"
            ? "Usuarios y acceso"
            : page === "auditoria"
              ? "Auditoría de acceso"
              : page === "permisos"
                ? "Catálogo de permisos"
                : "Perfiles y permisos"
        }
        subtitle={
          page === "usuarios"
            ? "Consulta de dónde proviene el acceso de cada persona."
            : page === "auditoria"
              ? "Revisa quién cambió el acceso, cuándo y por qué."
              : page === "permisos"
                ? "Consulta las capacidades administrativas disponibles."
                : "Organiza el acceso de tus equipos desde un solo lugar."
        }
        breadcrumbs={[
          { label: "Administrador" },
          { label: "Seguridad" },
          {
            label:
              page === "perfiles"
                ? "Perfiles y permisos"
                : page === "usuarios"
                  ? "Usuarios"
                  : page === "permisos"
                    ? "Permisos"
                    : "Auditoría",
            current: true,
          },
        ]}
        primaryAction={
          page === "perfiles"
            ? {
                key: "new",
                label: "Crear perfil",
                variant: "primary",
                icon: <PlusOutlined />,
                disabled: !canChange,
                onClick: () =>
                  openOperation({ kind: "new", profileId: current.id }),
              }
            : undefined
        }
      />
    </>
  );

  return (
    <div className="demo-app">
      <header className="demo-banner">
        <span>
          <span className="demo-dot" /> Maqueta interactiva <b>·</b> Datos
          ficticios, cambios locales
        </span>
        <div>
          <label htmlFor="scenario">Escenario</label>
          <select
            id="scenario"
            value={scenario}
            onChange={(e) => {
              setScenario(e.target.value as Scenario);
              setNotice("");
            }}
          >
            <option value="normal">Operación normal</option>
            <option value="readonly">Solo consulta</option>
            <option value="denied">Sin acceso · 403</option>
            <option value="error">Servicio no disponible · 503</option>
            <option value="loading">Cargando</option>
            <option value="empty">Sin resultados</option>
            <option value="conflict">Conflicto al confirmar</option>
          </select>
          <button
            className="reset-demo"
            onClick={() => {
              if (busy.current) return;
              setProfiles(initialProfiles());
              setEvents(initialEvents());
              setSelected("GESTOR_DOCUMENTAL");
              setScenario("normal");
              setNotice("");
              setFilter("");
              setProfileSearch("");
              setPermissionFilter("all");
              setModuleFilter("all");
              setOperation(null);
            }}
            disabled={saving}
          >
            <ReloadOutlined /> Reiniciar
          </button>
        </div>
      </header>
      <div className="workspace">
        <aside
          className="shell-sidebar"
          aria-label="Navegación de administración"
        >
          <Sidebar
            collapsed
            onCollapse={() => undefined}
            menuTree={MENU}
            metricMap={new Map()}
            isLoading={false}
          />
        </aside>
        <div className="shell-main">
          <header className="shell-topbar">
            <div className="shell-brand">
              <SafetyCertificateOutlined />
              <span>
                DocuArchi<span className="brand-core">Core</span>
              </span>
              <span className="topbar-divider" />
              <span className="topbar-product">Gestión documental</span>
            </div>
            <div className="session-meta">
              <span className="session-indicator" />
              Sesión de demostración
              <Avatar size={32} icon={<UserOutlined />} />
            </div>
          </header>
          <main id="main-content" className="main-content">
            {overview}
            {notice && (
              <Alert
                className="notice"
                title={notice}
                type="success"
                showIcon
                closable
                onClose={() => setNotice("")}
              />
            )}
            {readOnly && (
              <Alert
                className="notice"
                title="Modo consulta"
                description="Puedes revisar perfiles, miembros y permisos. Las acciones de modificación requieren una capacidad adicional."
                type="info"
                showIcon
              />
            )}
            {scenario === "denied" ? (
              <section className="surface state-surface">
                <Result
                  status="403"
                  title="No tienes acceso a esta sección"
                  subTitle="Solicita al responsable de seguridad la capacidad de consulta RBAC."
                  extra={
                    <AppButton onClick={() => setScenario("normal")}>
                      Volver a la demostración
                    </AppButton>
                  }
                />
              </section>
            ) : scenario === "error" ? (
              <section className="surface state-surface">
                <Result
                  status="warning"
                  title="No pudimos consultar el acceso"
                  subTitle="El servicio no está disponible en este momento. Intenta consultar de nuevo."
                  extra={
                    <AppButton
                      leftIcon={<ReloadOutlined />}
                      onClick={() => setScenario("normal")}
                    >
                      Reintentar consulta
                    </AppButton>
                  }
                />
                <p className="request-note">
                  Referencia: demo-rbac-servicio · 503
                </p>
              </section>
            ) : page === "perfiles" ? (
              <div className="profile-workspace">
                <section
                  className="surface profile-directory"
                  aria-label="Directorio de perfiles"
                >
                  <div className="directory-heading">
                    <h2>
                      Perfiles{" "}
                      <span className="count-pill">
                        {empty ? 0 : profiles.length}
                      </span>
                    </h2>
                    <span>{empty ? 0 : active.length} activos</span>
                  </div>
                  <AppInputSearch
                    aria-label="Buscar perfiles"
                    placeholder="Buscar perfil"
                    value={profileSearch}
                    onChange={setProfileSearch}
                  />
                  <div className="profile-list">
                    {visibleProfiles.map((p) => (
                      <button
                        key={p.id}
                        className={`profile-option ${p.id === current.id ? "selected" : ""}`}
                        aria-pressed={p.id === current.id}
                        onClick={() => {
                          setSelected(p.id);
                          setFilter("");
                          setTab("permissions");
                        }}
                      >
                        <span className="profile-option-icon">
                          <SafetyCertificateOutlined />
                        </span>
                        <span className="profile-option-copy">
                          <strong>{p.name}</strong>
                          <span>
                            {p.permissions.length} permisos <b>·</b>{" "}
                            {p.users.length} usuarios
                          </span>
                        </span>
                        <span
                          className={`tiny-status ${p.active ? "active" : ""}`}
                          aria-label={p.active ? "Activo" : "Inactivo"}
                        />
                      </button>
                    ))}
                  </div>
                  {!visibleProfiles.length && (
                    <Empty
                      image={Empty.PRESENTED_IMAGE_SIMPLE}
                      description="No hay perfiles que coincidan"
                    />
                  )}
                  <div className="directory-help">
                    <InfoCircleOutlined />
                    <p>
                      Un usuario puede pertenecer a varios perfiles. Sus
                      permisos activos se acumulan.
                    </p>
                  </div>
                </section>
                {empty ? (
                  <section className="surface detail-surface empty-workspace">
                    <Empty description="Crea el primer perfil de tu equipo">
                      <AppButton
                        disabled={!canChange}
                        onClick={() =>
                          openOperation({ kind: "new", profileId: current.id })
                        }
                      >
                        Crear perfil
                      </AppButton>
                    </Empty>
                  </section>
                ) : (
                  <section
                    className="surface detail-surface"
                    aria-label={`Detalle de ${current.name}`}
                  >
                    <div className="profile-header">
                      <div className="profile-title-row">
                        <div className="profile-heading">
                          <div className="large-profile-icon">
                            <SafetyCertificateOutlined />
                          </div>
                          <div>
                            <div className="heading-line">
                              <h2>{current.name}</h2>
                              {statusTag(current.active)}
                            </div>
                            <code>{current.id}</code>
                          </div>
                        </div>
                        <div className="profile-actions">
                          <AppButton
                            variant="ghost"
                            size="sm"
                            leftIcon={<EditOutlined />}
                            disabled={!canChange}
                            onClick={() =>
                              openOperation({
                                kind: "edit",
                                profileId: current.id,
                              })
                            }
                          >
                            Editar
                          </AppButton>
                          <AppButton
                            variant="outlined"
                            size="sm"
                            disabled={!canChange}
                            onClick={() =>
                              openOperation({
                                kind: current.active
                                  ? "deactivate"
                                  : "activate",
                                profileId: current.id,
                              })
                            }
                          >
                            {current.active ? "Desactivar" : "Activar"}
                          </AppButton>
                        </div>
                      </div>
                      <p className="profile-description">
                        {current.description}
                      </p>
                      <div className="profile-stats">
                        <span>
                          <KeyOutlined />
                          <strong>{current.permissions.length}</strong> permisos
                          asignados
                        </span>
                        <span>
                          <TeamOutlined />
                          <strong>{current.users.length}</strong> usuarios
                          vinculados
                        </span>
                        <Tooltip title="El código del perfil es estable y no se puede editar.">
                          <span className="code-lock">
                            <LockOutlined /> Código protegido
                          </span>
                        </Tooltip>
                      </div>
                    </div>
                    {!current.active && (
                      <Alert
                        className="inside-alert"
                        title="Este perfil está inactivo"
                        description="Sus relaciones se conservan, pero no conceden permisos. Antes de activarlo revisa todos los usuarios y permisos vinculados."
                        type="warning"
                        showIcon
                      />
                    )}
                    <div className="detail-tabs">
                      <AppTabs
                        fullWidth
                        activeKey={tab}
                        onChange={(key) => {
                          setTab(key);
                          setFilter("");
                        }}
                        variant="underline"
                        items={[
                          {
                            key: "permissions",
                            label: "Permisos",
                            icon: <KeyOutlined />,
                            badge: current.permissions.length,
                            children: (
                              <>
                                <div className="panel-intro">
                                  <div>
                                    <h3>Permisos del perfil</h3>
                                    <p>
                                      Agrega o retira capacidades sin modificar
                                      otros perfiles.
                                    </p>
                                  </div>
                                </div>
                                {permissionControls}
                                {table(permissionRows, permissionColumns)}
                                <div className="table-footnote">
                                  <InfoCircleOutlined />
                                  <span>
                                    La visibilidad del menú no sustituye la
                                    autorización de cada operación.
                                  </span>
                                </div>
                              </>
                            ),
                          },
                          {
                            key: "users",
                            label: "Usuarios",
                            icon: <TeamOutlined />,
                            badge: current.users.length,
                            children: (
                              <>
                                <div className="panel-intro">
                                  <div>
                                    <h3>Usuarios vinculados</h3>
                                    <p>
                                      Revocar retira solo este perfil; los demás
                                      vínculos se conservan.
                                    </p>
                                  </div>
                                  <AppButton
                                    size="sm"
                                    leftIcon={<UserAddOutlined />}
                                    disabled={
                                      !canChange ||
                                      !current.active ||
                                      PEOPLE.every((p) =>
                                        current.users.includes(p.id),
                                      )
                                    }
                                    onClick={() =>
                                      openOperation({
                                        kind: "addUser",
                                        profileId: current.id,
                                      })
                                    }
                                  >
                                    Asignar usuario
                                  </AppButton>
                                </div>
                                {table(memberRows, memberColumns)}
                              </>
                            ),
                          },
                          {
                            key: "activity",
                            label: "Actividad",
                            icon: <AuditOutlined />,
                            children: (
                              <>
                                <div className="panel-intro">
                                  <div>
                                    <h3>Actividad del perfil</h3>
                                    <p>
                                      Cambios y motivos registrados, conservados
                                      para consulta.
                                    </p>
                                  </div>
                                </div>
                                {table(auditRows, auditColumns)}
                              </>
                            ),
                          },
                        ]}
                      />
                    </div>
                  </section>
                )}
              </div>
            ) : page === "usuarios" ? (
              <section className="surface user-workspace">
                <div className="user-search-head">
                  <div>
                    <h2>Consultar acceso de un usuario</h2>
                    <p>
                      Selecciona una persona para revisar sus perfiles y el
                      origen de cada permiso.
                    </p>
                  </div>
                  <AppInputSelect<number>
                    aria-label="Seleccionar usuario"
                    value={selectedPerson}
                    options={PEOPLE.map((p) => ({
                      value: p.id,
                      label: `${p.name} · ${p.login}`,
                      searchText: `${p.name} ${p.login} ${p.id}`,
                    }))}
                    onChange={(v) => setSelectedPerson(Number(v))}
                  />
                </div>
                <div className="user-summary">
                  <Avatar size={48}>{personDetails.initials}</Avatar>
                  <div>
                    <h3>{personDetails.name}</h3>
                    <span>
                      {personDetails.login} · {personDetails.area}
                    </span>
                  </div>
                  <Tag color="blue">
                    {userProfiles.filter((p) => p.active).length} perfiles
                    activos
                  </Tag>
                </div>
                <AppTabs
                  fullWidth
                  defaultActiveKey="profiles"
                  variant="underline"
                  items={[
                    {
                      key: "profiles",
                      label: "Perfiles asignados",
                      badge: userProfiles.length,
                      children: (
                        <>
                          {table(
                            empty
                              ? []
                              : userProfiles.map((p) => ({
                                  ...p,
                                  permissionsCount: p.permissions.length,
                                })),
                            [
                              {
                                field: "name",
                                headerName: "Perfil",
                                flex: 2,
                                minWidth: 230,
                              },
                              {
                                field: "active",
                                headerName: "Estado del perfil",
                                minWidth: 160,
                                cellRenderer: ({ value }: { value: boolean }) =>
                                  statusTag(value),
                              },
                              {
                                field: "permissionsCount",
                                headerName: "Permisos vinculados",
                                minWidth: 170,
                              },
                              {
                                colId: "actions",
                                headerName: "Acción",
                                minWidth: 140,
                                cellRenderer: ({ data }: { data: Profile }) => (
                                  <AppButton
                                    size="sm"
                                    variant="ghost"
                                    disabled={!canChange}
                                    onClick={() =>
                                      openOperation({
                                        kind: "removeUser",
                                        profileId: data.id,
                                        personId: selectedPerson,
                                      })
                                    }
                                  >
                                    Revocar perfil
                                  </AppButton>
                                ),
                              },
                            ],
                          )}
                          <div className="panel-bottom">
                            <AppButton
                              size="sm"
                              leftIcon={<UserAddOutlined />}
                              disabled={
                                !canChange ||
                                !profiles.some(
                                  (p) =>
                                    p.active &&
                                    !p.users.includes(selectedPerson),
                                )
                              }
                              onClick={() => {
                                const target = profiles.find(
                                  (p) =>
                                    p.active &&
                                    !p.users.includes(selectedPerson),
                                );
                                if (target)
                                  openOperation({
                                    kind: "addUser",
                                    profileId: target.id,
                                    personId: selectedPerson,
                                  });
                              }}
                            >
                              Asignar otro perfil
                            </AppButton>
                          </div>
                        </>
                      ),
                    },
                    {
                      key: "effective",
                      label: "Permisos efectivos",
                      badge: userPermissions.length,
                      children: (
                        <>
                          <Alert
                            className="inside-alert"
                            title="Acceso actual según las relaciones activas"
                            description="Los permisos repetidos se muestran una sola vez. Un cambio no modifica un token ya emitido; se requiere un nuevo inicio de sesión."
                            type="info"
                            showIcon
                          />
                          {table(
                            empty
                              ? []
                              : userPermissions.map((p) => ({
                                  ...p,
                                  origins: originsFor(selectedPerson, p.id)
                                    .map((x) => x.name)
                                    .join(", "),
                                })),
                            [
                              {
                                field: "name",
                                headerName: "Permiso efectivo",
                                minWidth: 270,
                                flex: 1.5,
                              },
                              {
                                field: "origins",
                                headerName: "Concedido por",
                                minWidth: 270,
                                flex: 2,
                              },
                            ],
                          )}
                        </>
                      ),
                    },
                  ]}
                />
              </section>
            ) : page === "permisos" ? (
              <section className="surface catalog-surface">
                <div className="panel-intro">
                  <div>
                    <h2>Capacidades disponibles</h2>
                    <p>
                      El catálogo es de consulta. Las concesiones se gestionan
                      desde cada perfil.
                    </p>
                  </div>
                  <Tag>{PERMISSIONS.length} permisos</Tag>
                </div>
                {permissionControls}
                {table(empty ? [] : catalogRows, permissionColumns)}
              </section>
            ) : (
              <section className="surface audit-surface">
                <div className="panel-intro">
                  <div>
                    <h2>Historial de cambios</h2>
                    <p>
                      Eventos de perfiles, asignaciones de usuarios y permisos.
                    </p>
                  </div>
                  <Tag icon={<LockOutlined />}>Solo lectura</Tag>
                </div>
                <div className="audit-tools">
                  <AppInputSearch
                    aria-label="Buscar eventos de auditoría"
                    placeholder="Buscar operación, perfil, usuario o motivo"
                    value={filter}
                    onChange={setFilter}
                  />
                  <span>{auditRows.length} eventos</span>
                </div>
                {table(auditRows, auditColumns)}
              </section>
            )}
            <footer className="content-footer">
              <span>
                <LockOutlined /> Cambios con motivo y trazabilidad
              </span>
              <span>Administración / Seguridad</span>
            </footer>
          </main>
        </div>
      </div>
      <AppModal
        className="rbac-operation-modal"
        open={Boolean(operation)}
        title={operationTitle}
        onClose={closeOperation}
        closeOnEscape={!saving}
        containTabNavigation
        width={620}
        secondaryAction={{
          label: "Cancelar",
          onClick: closeOperation,
          disabled: saving,
        }}
        primaryAction={{
          label: confirmationLabel,
          onClick: confirmOperation,
          disabled: !canConfirm,
          loading: saving,
          variant: isDanger ? "danger" : "primary",
        }}
      >
        {operation && (
          <div className="operation-content">
            {conflict ? (
              <Alert
                title="El estado cambió mientras revisabas"
                description="No se aplicó ningún cambio. Cierra esta ventana y vuelve a consultar antes de intentar otra operación."
                type="error"
                showIcon
              />
            ) : (
              <>
                {isMetadata ? (
                  <div className="form-stack">
                    <AppInput
                      label="Nombre del perfil"
                      value={draftName}
                      maxLength={120}
                      onChange={(e) => setDraftName(e.target.value)}
                      disabled={saving}
                      autoFocus
                    />
                    <AppInput
                      label="Código"
                      value={draftCode}
                      maxLength={80}
                      disabled={saving || operation.kind === "edit"}
                      onChange={(e) =>
                        setDraftCode(
                          e.target.value
                            .toUpperCase()
                            .replace(/[^A-Z0-9_]/g, ""),
                        )
                      }
                      helperText={
                        duplicateCode
                          ? "Ya existe un perfil con este código."
                          : "Identificador estable. No se podrá cambiar después."
                      }
                      error={Boolean(duplicateCode)}
                    />
                    <AppInput
                      label="Descripción"
                      value={draftDescription}
                      maxLength={250}
                      onChange={(e) => setDraftDescription(e.target.value)}
                      disabled={saving}
                    />
                    {operation.kind === "new" && (
                      <Alert
                        type="info"
                        showIcon
                        title="Se creará vacío e inactivo en esta maqueta"
                        description="Después podrás revisar sus relaciones y activarlo explícitamente."
                      />
                    )}
                  </div>
                ) : (
                  <div className="operation-target">
                    <span className="operation-symbol">
                      {operation.kind.includes("User") ? (
                        <TeamOutlined />
                      ) : operation.permissionId ? (
                        <KeyOutlined />
                      ) : (
                        <SafetyCertificateOutlined />
                      )}
                    </span>
                    <div>
                      <span>Perfil</span>
                      <strong>{operationProfile.name}</strong>
                      <code>{operationProfile.id}</code>
                    </div>
                  </div>
                )}
                {operation.permissionId && (
                  <div className="selected-resource">
                    <span>Permiso</span>
                    <strong>{permission(operation.permissionId)?.name}</strong>
                    <code>{operation.permissionId}</code>
                  </div>
                )}
                {operation.kind === "addUser" && (
                  <>
                    <AppInputSelect
                      label="Perfil que se asignará"
                      aria-label="Perfil que se asignará"
                      value={operation.profileId}
                      disabled={saving}
                      options={profiles
                        .filter(
                          (p) =>
                            p.active &&
                            !(
                              operation.personId &&
                              p.users.includes(operation.personId)
                            ),
                        )
                        .map((p) => ({ value: p.id, label: p.name }))}
                      onChange={(v) => {
                        setOperation({ ...operation, profileId: String(v) });
                        setDraftUser(operation.personId);
                        setAccepted(false);
                      }}
                    />
                    <AppInputSelect<number>
                      label="Usuario destinatario"
                      aria-label="Usuario destinatario"
                      value={draftUser}
                      placeholder="Selecciona un usuario"
                      disabled={saving || Boolean(operation.personId)}
                      options={PEOPLE.filter(
                        (p) => !operationProfile.users.includes(p.id),
                      ).map((p) => ({
                        value: p.id,
                        label: `${p.name} · ${p.login}`,
                        searchText: `${p.name} ${p.login}`,
                      }))}
                      onChange={(v) => {
                        setDraftUser(Number(v));
                        setAccepted(false);
                      }}
                    />
                  </>
                )}
                {operation.kind === "removeUser" && (
                  <div className="selected-resource">
                    <span>Usuario destinatario</span>
                    <strong>{person(operation.personId)?.name}</strong>
                    <span>{person(operation.personId)?.login}</span>
                  </div>
                )}
                {!isMetadata && (
                  <div
                    className={`impact-panel ${isDanger ? "impact-warning" : ""}`}
                  >
                    <h4>
                      <InfoCircleOutlined /> Impacto del cambio
                    </h4>
                    <p>
                      {operation.kind === "deactivate"
                        ? `El perfil dejará de conceder sus ${operationProfile.permissions.length} permisos a ${operationProfile.users.length} usuarios. Se conservarán los vínculos y su historia.`
                        : operation.kind === "activate"
                          ? `Se recuperará el efecto de ${operationProfile.permissions.length} permisos para ${operationProfile.users.length} usuarios vinculados. Revisa todas las concesiones antes de continuar.`
                          : operation.kind === "grant"
                            ? `El permiso quedará vinculado al perfil y podrá concederse a sus ${operationProfile.users.length} usuarios mientras ambos estén activos.`
                            : operation.kind === "revoke"
                              ? "Se retirará este permiso del perfil. Cada usuario podrá conservarlo si otro perfil activo también se lo concede."
                              : operation.kind === "addUser"
                                ? `La persona recibirá los ${operationProfile.permissions.length} permisos activos de este perfil, conservando sus otros perfiles.`
                                : "Se retirará únicamente esta relación usuario–perfil. Los demás perfiles y sus permisos se conservan."}
                    </p>
                    {operation.kind === "removeUser" && (
                      <div className="retained-access">
                        {remainingProfiles.length}{" "}
                        {remainingProfiles.length === 1
                          ? "perfil activo permanecerá vinculado a esta persona."
                          : "perfiles activos permanecerán vinculados a esta persona."}
                      </div>
                    )}
                  </div>
                )}
                <div className="reason-field">
                  <label htmlFor="change-reason">
                    Motivo del cambio <span>*</span>
                  </label>
                  <Input.TextArea
                    id="change-reason"
                    value={reason}
                    onChange={(e) => setReason(e.target.value)}
                    placeholder="Describe la solicitud o justificación del cambio"
                    rows={3}
                    maxLength={250}
                    showCount
                    disabled={saving}
                    aria-required
                  />
                  <span className="field-help">
                    Mínimo 8 caracteres. Quedará en el historial del cambio.
                  </span>
                </div>
                <AppCheckbox
                  checked={accepted}
                  onChange={setAccepted}
                  disabled={saving}
                  label={
                    isMetadata
                      ? "Revisé los datos y confirmo este cambio."
                      : "Revisé el destinatario y el impacto de este cambio."
                  }
                />
                <p className="modal-session-note">
                  <LockOutlined /> Los cambios se simulan en memoria. Un token
                  emitido no cambia automáticamente.
                </p>
              </>
            )}
          </div>
        )}
      </AppModal>
      <AppModal
        className="rbac-operation-modal"
        open={Boolean(auditDetail)}
        title="Detalle del evento"
        onClose={() => setAuditDetail(null)}
        containTabNavigation
        width={620}
        primaryAction={{ label: "Cerrar", onClick: () => setAuditDetail(null) }}
      >
        {auditDetail && (
          <dl className="audit-detail">
            <div>
              <dt>Operación</dt>
              <dd>{auditDetail.action}</dd>
            </div>
            <div>
              <dt>Destino</dt>
              <dd>{auditDetail.target}</dd>
            </div>
            <div>
              <dt>Fecha</dt>
              <dd>{formatDate(auditDetail.date)}</dd>
            </div>
            <div>
              <dt>Responsable</dt>
              <dd>{auditDetail.actor}</dd>
            </div>
            <div>
              <dt>Motivo</dt>
              <dd>{auditDetail.reason}</dd>
            </div>
            <div>
              <dt>Referencia</dt>
              <dd>
                <code>{auditDetail.requestId}</code>
              </dd>
            </div>
          </dl>
        )}
      </AppModal>
    </div>
  );
}

createRoot(document.getElementById("root")!).render(
  <QueryClientProvider
    client={new QueryClient({ defaultOptions: { queries: { retry: false } } })}
  >
    <ConfigProvider
      theme={{
        token: {
          colorPrimary: "#2563eb",
          fontFamily: "Inter, system-ui, -apple-system, Segoe UI, sans-serif",
          borderRadius: 10,
          colorText: "#16324f",
          colorBorder: "#dce3ed",
        },
      }}
    >
      <MemoryRouter
        initialEntries={[
          `${BASE}/${new URLSearchParams(window.location.search).get("view") === "usuarios" ? "usuarios" : new URLSearchParams(window.location.search).get("view") === "auditoria" ? "auditoria" : new URLSearchParams(window.location.search).get("view") === "permisos" ? "permisos" : "perfiles"}`,
        ]}
      >
        <RbacMockup />
      </MemoryRouter>
    </ConfigProvider>
  </QueryClientProvider>,
);
