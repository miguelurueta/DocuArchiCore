import assert from "node:assert/strict";
import { createRequire } from "node:module";
import { mkdir, writeFile } from "node:fs/promises";
import { dirname, join, resolve } from "node:path";
import { fileURLToPath, pathToFileURL } from "node:url";

const directory = dirname(fileURLToPath(import.meta.url));
const frontend = resolve(
  process.env.RBAC_FRONTEND_ROOT || "D:/imagenesda/React/DocuArchiCore.react",
);
const { chromium, expect } = createRequire(join(frontend, "package.json"))(
  "@playwright/test",
);
const folder = join(directory, "evidencias");
await mkdir(folder, { recursive: true });
const url = pathToFileURL(join(directory, "maqueta-rbac.html")).href;
const browser = await chromium.launch({ headless: true });
const page = await browser.newPage({
  viewport: { width: 1536, height: 1040 },
  reducedMotion: "reduce",
});
page.setDefaultTimeout(10000);
const errors = [],
  consoleErrors = [],
  network = [],
  checks = [];
page.on("pageerror", (e) => errors.push(e.message));
page.on("console", (e) => {
  if (e.type() === "error") consoleErrors.push(e.text());
});
page.on("request", (r) => {
  if (/^https?:/.test(r.url())) network.push(r.url());
});
const dialog = () => page.getByRole("dialog");
const modalButton = (name) =>
  dialog().getByRole("button", { name, exact: true });
async function load(query = "") {
  await page.goto(url + query);
  await page.getByRole("main").waitFor();
  await page.waitForTimeout(700);
}
async function reasonAndAccept() {
  await page
    .getByLabel("Motivo del cambio")
    .fill("Solicitud aprobada para la prueba de interfaz.");
  await dialog().getByRole("checkbox").check();
}
async function confirm(name) {
  await modalButton(name).click();
  await dialog().waitFor({ state: "hidden" });
  await page.waitForTimeout(250);
}
async function choose(label, option) {
  await expect(dialog()).toBeVisible();
  await page.waitForTimeout(400);
  await page.getByRole("combobox", { name: label, exact: true }).click();
  await page
    .locator(".ant-select-dropdown:visible .ant-select-item-option-content")
    .filter({ hasText: option })
    .first()
    .click();
}
try {
  await load();
  assert.equal(errors.length, 0, errors.join("\n"));
  await page
    .getByRole("heading", { name: "Gestor documental", exact: true })
    .waitFor();
  await page.screenshot({
    path: join(folder, "01-escritorio-perfiles.png"),
    fullPage: true,
  });
  assert.equal(
    (await page.locator(".ag-row").count()) > 0,
    true,
    "AppTable real renderiza filas.",
  );
  checks.push("Carga inicial con sidebar, toolbar, pestañas y tabla reales.");

  await page.getByLabel("Buscar perfiles").fill("auditor");
  assert.equal(await page.locator(".profile-option").count(), 1);
  await page.getByLabel("Buscar perfiles").fill("");
  await page.getByLabel("Buscar permisos").fill("operaciones");
  await expect(page.locator(".ag-row")).toHaveCount(1);
  await page.getByLabel("Buscar permisos").fill("");
  checks.push("Filtros de perfiles y permisos funcionales.");

  const grantRow = page
    .locator(".ag-row")
    .filter({ hasText: "Consultar auditoría de configuración" });
  await grantRow.getByRole("button", { name: "Asignar", exact: true }).click();
  assert.equal(await modalButton("Confirmar asignación").isDisabled(), true);
  await page.waitForTimeout(400);
  await page.screenshot({ path: join(folder, "02-confirmacion-permiso.png") });
  await reasonAndAccept();
  await confirm("Confirmar asignación");
  assert.equal(
    await grantRow
      .getByRole("button", { name: "Revocar", exact: true })
      .count(),
    1,
  );
  checks.push(
    "Asignación individual con motivo y revisión de impacto obligatorios.",
  );

  await page.getByRole("tab", { name: /Usuarios/ }).click();
  await page.screenshot({
    path: join(folder, "03-usuarios-del-perfil.png"),
    fullPage: true,
  });
  const anaRow = page.locator(".ag-row").filter({ hasText: "Ana Demo" });
  await anaRow.getByRole("button", { name: "Revocar perfil" }).click();
  await dialog()
    .getByText("1 perfil activo permanecerá vinculado a esta persona.")
    .waitFor();
  await reasonAndAccept();
  await confirm("Confirmar revocación");
  await expect(
    page.locator(".ag-row").filter({ hasText: "Ana Demo" }),
  ).toHaveCount(0);
  checks.push("Revocación usuario–perfil conserva las demás asignaciones.");

  await load("?view=usuarios");
  await page.getByRole("tab", { name: /Permisos efectivos/ }).click();
  const ocrBefore = page
    .locator(".ag-row")
    .filter({ hasText: "Consultar OCR de almacenamiento" });
  await expect(ocrBefore).toContainText(
    "Gestor documental, Consulta documental",
  );
  await page.getByRole("tab", { name: /Perfiles asignados/ }).click();
  await page
    .locator(".ag-row")
    .filter({ hasText: "Gestor documental" })
    .getByRole("button", { name: "Revocar perfil" })
    .click();
  await reasonAndAccept();
  await confirm("Confirmar revocación");
  await page.getByRole("tab", { name: /Permisos efectivos/ }).click();
  const ocrAfter = page
    .locator(".ag-row")
    .filter({ hasText: "Consultar OCR de almacenamiento" });
  await expect(ocrAfter).toContainText("Consulta documental");
  await expect(ocrAfter).not.toContainText("Gestor documental");
  await page.screenshot({
    path: join(folder, "04-permisos-efectivos.png"),
    fullPage: true,
  });
  checks.push(
    "Unión deduplicada y procedencia del permiso; otra vía mantiene el acceso.",
  );

  await load();
  await page.getByRole("button", { name: "Crear perfil", exact: true }).click();
  await page
    .getByLabel("Nombre del perfil", { exact: true })
    .fill("Nuevo equipo");
  await page.getByLabel("Código", { exact: true }).fill("NUEVO_EQUIPO");
  await page
    .getByLabel("Descripción", { exact: true })
    .fill("Equipo de prueba sin permisos ni usuarios.");
  await reasonAndAccept();
  await confirm("Crear perfil vacío");
  await page
    .getByRole("heading", { name: "Nuevo equipo", exact: true })
    .waitFor();
  assert.match(
    await page.locator(".profile-stats").innerText(),
    /0\s+permisos asignados/,
  );
  assert.match(
    await page.locator(".profile-stats").innerText(),
    /0\s+usuarios vinculados/,
  );
  await page.getByText("Este perfil está inactivo", { exact: true }).waitFor();
  await page.getByRole("button", { name: "Activar", exact: true }).click();
  await reasonAndAccept();
  await confirm("Confirmar activación");
  await page.getByRole("button", { name: "Editar", exact: true }).click();
  assert.equal(
    await page.getByLabel("Código", { exact: true }).isDisabled(),
    true,
  );
  await page
    .getByLabel("Nombre del perfil", { exact: true })
    .fill("Equipo documental");
  await reasonAndAccept();
  await confirm("Guardar cambios");
  await page
    .getByRole("heading", { name: "Equipo documental", exact: true })
    .waitFor();
  checks.push(
    "Crear perfil vacío, activarlo y editar metadatos con código inmutable.",
  );

  await page.getByRole("tab", { name: /Usuarios/ }).click();
  await page
    .getByRole("button", { name: "Asignar usuario", exact: true })
    .click();
  await choose("Usuario destinatario", "Luis Demo");
  await reasonAndAccept();
  await confirm("Confirmar asignación");
  await page.locator(".ag-row").filter({ hasText: "Luis Demo" }).waitFor();
  checks.push("Selector reutilizado y asignación individual de usuario.");
  await page.getByRole("tab", { name: /Actividad/ }).click();
  await page
    .locator(".ag-row")
    .filter({ hasText: "Luis Demo" })
    .getByRole("button", { name: "Detalle" })
    .click();
  await dialog()
    .getByText("Solicitud aprobada para la prueba de interfaz.")
    .waitFor();
  await modalButton("Cerrar").click();
  checks.push(
    "Cada cambio agrega un evento consultable con motivo, responsable y referencia.",
  );

  await load("?view=auditoria");
  await page.getByLabel("Buscar eventos de auditoría").fill("Elena");
  await expect(page.locator(".ag-row")).toHaveCount(1);
  await page.getByLabel("Buscar eventos de auditoría").fill("");
  await page.screenshot({
    path: join(folder, "05-auditoria.png"),
    fullPage: true,
  });
  await load("?view=permisos");
  assert.equal(
    await page.getByRole("button", { name: "Asignar", exact: true }).count(),
    0,
  );
  checks.push("Auditoría filtrable y catálogo de permisos solo de consulta.");

  await load("?scenario=readonly");
  assert.equal(
    await page
      .getByRole("button", { name: "Crear perfil", exact: true })
      .isDisabled(),
    true,
  );
  assert.equal(
    await page
      .getByRole("button", { name: "Editar", exact: true })
      .isDisabled(),
    true,
  );
  assert.equal(
    await page
      .getByRole("button", { name: "Revocar", exact: true })
      .first()
      .isDisabled(),
    true,
  );
  await load("?scenario=denied");
  await page
    .getByText("No tienes acceso a esta sección", { exact: true })
    .waitFor();
  assert.equal(await page.locator(".ag-row").count(), 0);
  await load("?scenario=error");
  await page
    .getByRole("button", { name: "Reintentar consulta", exact: true })
    .click();
  await page
    .getByRole("heading", { name: "Gestor documental", exact: true })
    .waitFor();
  await load("?scenario=empty");
  await page
    .getByText("Crea el primer perfil de tu equipo", { exact: true })
    .waitFor();
  await load("?scenario=loading");
  assert.equal(
    (await page.locator('[data-loading-mode="skeleton"]').count()) > 0 ||
      (await page.locator('[class*="skeleton"], [class*="Skeleton"]').count()) >
        0,
    true,
  );
  checks.push(
    "Estados de solo consulta, 403, 503 con reintento, vacío y carga.",
  );

  await load("?scenario=conflict");
  await page.getByRole("button", { name: "Desactivar", exact: true }).click();
  await reasonAndAccept();
  await modalButton("Confirmar desactivación").click();
  await page
    .getByText("El estado cambió mientras revisabas", { exact: true })
    .waitFor();
  assert.equal(await modalButton("Confirmar desactivación").isDisabled(), true);
  await modalButton("Cancelar").click();
  assert.equal(
    await page.getByRole("button", { name: "Desactivar", exact: true }).count(),
    1,
  );
  checks.push("Conflicto conserva el estado, informa y evita reintento ciego.");

  await load();
  await page.getByRole("button", { name: "Editar", exact: true }).click();
  for (let n = 0; n < 12; n++) {
    await page.keyboard.press("Tab");
    assert.equal(
      await page.evaluate(() =>
        Boolean(document.activeElement?.closest('[role="dialog"]')),
      ),
      true,
    );
  }
  await page.keyboard.press("Escape");
  await dialog().waitFor({ state: "hidden" });
  assert.equal(
    await page
      .getByRole("button", { name: "Editar", exact: true })
      .evaluate((e) => e === document.activeElement),
    true,
  );
  checks.push(
    "Modal mantiene foco de teclado, permite Escape y devuelve foco al origen.",
  );

  for (const width of [1440, 1024, 768, 390, 320]) {
    await page.setViewportSize({ width, height: 950 });
    await load();
    const sizes = await page.evaluate(() => ({
      scroll: document.documentElement.scrollWidth,
      width: innerWidth,
    }));
    assert.ok(
      sizes.scroll <= sizes.width + 1,
      `Overflow global a ${width}px: ${JSON.stringify(sizes)}`,
    );
    if (width === 390) {
      await page.screenshot({
        path: join(folder, "06-movil-perfiles.png"),
        fullPage: true,
      });
      await page
        .getByRole("button", { name: "Gestionar vínculo", exact: true })
        .first()
        .click();
      await expect(dialog()).toBeVisible();
      await page.waitForTimeout(400);
      await dialog().getByText("Revocar permiso", { exact: true }).waitFor();
      const bounds = await dialog().boundingBox();
      assert.ok(
        bounds && bounds.x >= 0 && bounds.x + bounds.width <= width,
        "Modal sin recorte horizontal.",
      );
      await modalButton("Cancelar").click();
      await page.getByRole("tab", { name: /Usuarios/ }).click();
      await page
        .getByRole("button", { name: "Asignar usuario", exact: true })
        .click();
      await page.waitForTimeout(400);
      await page.screenshot({
        path: join(folder, "07-movil-asignacion.png"),
        fullPage: false,
      });
      await choose("Usuario destinatario", "Luis Demo");
      await reasonAndAccept();
      await expect(modalButton("Confirmar asignación")).toBeEnabled();
      await modalButton("Cancelar").click();
    }
  }
  checks.push(
    "Responsive 1440/1024/768/390/320 px sin overflow global; tarjetas con acciones, modal sin recorte y selector funcional en móvil.",
  );
  assert.equal(errors.length, 0, errors.join("\n"));
  assert.equal(consoleErrors.length, 0, consoleErrors.join("\n"));
  assert.equal(network.length, 0, network.join("\n"));
  checks.push(
    "Cero errores JavaScript/console.error y cero peticiones HTTP/HTTPS.",
  );
  await writeFile(
    join(folder, "verificacion.json"),
    JSON.stringify(
      {
        atUtc: new Date().toISOString(),
        status: "passed",
        command: "node " + fileURLToPath(import.meta.url),
        scope:
          "Interacciones de la maqueta local; no prueba APIs, claims, accesibilidad completa ni integración productiva.",
        checks,
        pageErrors: errors,
        consoleErrors,
        httpRequests: network,
      },
      null,
      2,
    ) + "\n",
    "utf8",
  );
  console.log(
    `PASS: ${checks.length} grupos de comprobaciones de UI. Cero peticiones HTTP y errores JS.`,
  );
} catch (error) {
  await page
    .screenshot({ path: join(folder, "fallo.png"), fullPage: true })
    .catch(() => {});
  await writeFile(
    join(folder, "verificacion-fallo.json"),
    JSON.stringify(
      {
        atUtc: new Date().toISOString(),
        status: "failed",
        message: String(error),
        checks,
        pageErrors: errors,
        consoleErrors,
        httpRequests: network,
      },
      null,
      2,
    ) + "\n",
    "utf8",
  );
  throw error;
} finally {
  await browser.close();
}
