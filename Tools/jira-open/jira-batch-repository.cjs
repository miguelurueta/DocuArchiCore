'use strict';
const { check } = require('./jira-batch-core.cjs');
const encode = encodeURIComponent;
class JiraRepository {
  constructor({ baseUrl, headers }, fetcher = fetch) {
    const url = new URL(baseUrl);
    check(url.protocol === 'https:' && !url.username && !url.password && url.pathname === '/', 'Jira requiere una URL base HTTPS sin credenciales ni ruta.');
    this.baseUrl = url.origin; this.headers = headers; this.fetcher = fetcher;
  }
  async request(method, route, body) {
    for (let attempt = 0; attempt < 3; attempt++) {
      let response;
      try { response = await this.fetcher(this.baseUrl + route, { method, headers: this.headers, body: body === undefined ? undefined : JSON.stringify(body), signal: AbortSignal.timeout(30000), redirect: 'error' }); }
      catch { if (method === 'GET' && attempt < 2) continue; const e = new Error('Jira no respondió; no se registran cuerpos ni credenciales.'); e.code = 'JIRA_TRANSPORT'; throw e; }
      if (!response.ok) {
        if (method === 'GET' && attempt < 2 && (response.status === 429 || response.status >= 500 || response.status === 408)) { await new Promise(r => setTimeout(r, 500 * 2 ** attempt)); continue; }
        const e = new Error(`Jira HTTP ${response.status}; revise permisos/destino y consulte Jira.`); e.code = `JIRA_HTTP_${response.status}`; throw e;
      }
      if (response.status === 204) return null;
      try { return await response.json(); } catch { throw new Error('Jira devolvió una respuesta no JSON; operación sin confirmar.'); }
    }
  }
  async pages(route, field = 'values') {
    const rows = [];
    for (let startAt = 0, page = 0; page < 100; page++) {
      const data = await this.request('GET', `${route}${route.includes('?') ? '&' : '?'}startAt=${startAt}&maxResults=100`);
      const part = data[field]; check(Array.isArray(part), `Paginación Jira inesperada en ${route.split('?')[0]}: falta la lista ${field}.`); rows.push(...part);
      if (data.isLast === true || (Number.isFinite(data.total) && rows.length >= data.total) || part.length === 0) return rows;
      startAt += part.length;
    }
    throw new Error('Límite de paginación; reduzca el alcance.');
  }
  async find(identity, project) {
    const jql = `project = "${project}" AND labels = "${identity}"`;
    const rows = []; let token;
    for (let page = 0; page < 100; page++) {
      const query = new URLSearchParams({ jql, fields: 'key', maxResults: '100', ...(token ? { nextPageToken: token } : {}) });
      const data = await this.request('GET', `/rest/api/3/search/jql?${query}`);
      check(Array.isArray(data.issues), 'Respuesta de búsqueda Jira inesperada.'); rows.push(...data.issues);
      if (!data.nextPageToken) return rows;
      check(token !== data.nextPageToken, 'Cursor de búsqueda Jira repetido.'); token = data.nextPageToken;
    }
    throw new Error('Demasiados resultados de identidad.');
  }
  issue(key) { check(/^[A-Z][A-Z0-9_]*-\d+$/.test(key), 'Key Jira inválida.'); return this.request('GET', `/rest/api/3/issue/${encode(key)}?fields=*all`); }
  async validateUpdate(key) {
    const metadata = await this.request('GET', `/rest/api/3/issue/${encode(key)}/editmeta`);
    check(metadata.fields?.description?.operations?.includes('set'), `La descripción no es editable: ${key}`);
  }
  async sprints(boardId, name) { return (await this.pages(`/rest/agile/1.0/board/${encode(boardId)}/sprint`)).filter(s => s.name === name); }
  async preflight(settings, updating) {
    const project = settings.project;
    check(/^[A-Z][A-Z0-9_]*$/.test(project || ''), 'Proyecto inválido.');
    await this.request('GET', `/rest/api/3/project/${encode(project)}`);
    const required = updating ? ['BROWSE_PROJECTS', 'EDIT_ISSUES', 'LINK_ISSUES'] : ['BROWSE_PROJECTS', 'CREATE_ISSUES', 'ASSIGN_ISSUES', 'LINK_ISSUES'];
    const permissions = await this.request('GET', `/rest/api/3/mypermissions?projectKey=${project}&permissions=${required.join(',')}`);
    check(required.every(p => permissions.permissions?.[p]?.havePermission), 'Permisos Jira insuficientes.');
    if (updating) return { project };
    check(/^\d+$/.test(String(settings.issueType || '')), 'Falta --issue-type ID.');
    check(typeof settings.assigneeId === 'string' && settings.assigneeId.trim(), 'Falta --assignee-id ACCOUNT_ID.');
    const users = await this.request('GET', `/rest/api/3/user/assignable/search?project=${project}&accountId=${encode(settings.assigneeId)}&maxResults=100`);
    check(Array.isArray(users) && users.some(u => u.accountId === settings.assigneeId && u.active !== false), 'Asignado no disponible en el proyecto.');
    const fields = await this.pages(`/rest/api/3/issue/createmeta/${project}/issuetypes/${encode(settings.issueType)}`, 'fields');
    const supplied = new Set(['project', 'issuetype', 'summary', 'description', 'assignee', 'labels']);
    const sprintFields = fields.filter(f => f.schema?.custom === 'com.pyxis.greenhopper.jira:gh-sprint');
    check(sprintFields.length === 1, 'El tipo de ticket no expone un único campo Sprint en creación.');
    const sprintField = sprintFields[0].fieldId || sprintFields[0].key; supplied.add(sprintField);
    for (const f of fields) {
      const id = f.fieldId || f.key;
      check(!f.required || f.hasDefaultValue || supplied.has(id), `Campo obligatorio no soportado: ${id}. Configure un valor por defecto en Jira o amplíe el adaptador.`);
    }
    for (const id of ['summary', 'description', 'assignee', 'labels']) check(fields.some(f => (f.fieldId || f.key) === id), `Campo no disponible para creación: ${id}`);
    const labels = settings.labels || [];
    check(Array.isArray(labels) && labels.every(l => typeof l === 'string' && /^[\w-]{1,255}$/.test(l)), 'Etiquetas inválidas.');
    let sprintId = settings.sprintId, newSprint = settings.newSprint;
    if (sprintId) {
      check(/^\d+$/.test(String(sprintId)), 'Sprint ID inválido.');
      const sprint = await this.request('GET', `/rest/agile/1.0/sprint/${sprintId}`);
      check(['future', 'active'].includes(sprint.state), 'El sprint está cerrado.');
      await this.validateBoard(sprint.originBoardId, project);
    } else {
      const name = newSprint?.name || settings.sprintName, boardId = newSprint?.boardId || settings.boardId;
      check(typeof name === 'string' && name.trim().length > 0 && name.length < 30, 'Falta --sprint-id o --sprint-name (máximo 29 caracteres).');
      check(/^\d+$/.test(String(boardId || '')), 'Falta --board-id para resolver/crear sprint.');
      await this.validateBoard(boardId, project);
      const matches = await this.sprints(boardId, name);
      check(matches.length <= 1, 'Nombre de sprint ambiguo; utilice ID.');
      if (matches.length) {
        check(['active', 'future'].includes(matches[0].state) && (!newSprint || (matches[0].goal === newSprint.goal && matches[0].state === 'future')), 'Sprint cambió desde el plan o está cerrado; vuelva a planificar.');
        sprintId = matches[0].id;
      } else {
        check(settings.createSprint || newSprint, 'Sprint no existe: se requiere --create-sprint explícito.');
        const sprintPermission = await this.request('GET', `/rest/api/3/mypermissions?projectKey=${project}&permissions=MANAGE_SPRINTS_PERMISSION`);
        check(sprintPermission.permissions?.MANAGE_SPRINTS_PERMISSION?.havePermission, 'Falta permiso MANAGE_SPRINTS_PERMISSION para crear el sprint.');
        newSprint = { boardId: Number(boardId), name, goal: newSprint?.goal || `opsxj-batch:${require('node:crypto').randomUUID()}` };
      }
    }
    await this.linkType();
    return { project, issueType: String(settings.issueType), assigneeId: settings.assigneeId, labels, sprintField, sprintId: sprintId ? Number(sprintId) : null, newSprint: sprintId ? null : newSprint };
  }
  async validateBoard(boardId, project) {
    const board = await this.request('GET', `/rest/agile/1.0/board/${encode(boardId)}`);
    check(['scrum', 'simple'].includes(board.type), 'El tablero no admite esta publicación por sprint.');
    const projects = await this.pages(`/rest/agile/1.0/board/${encode(boardId)}/project`);
    check(projects.some(p => p.key === project), 'El proyecto no pertenece al tablero del sprint.');
  }
  async linkType() {
    if (!this.blocks) {
      const data = await this.request('GET', '/rest/api/3/issueLinkType');
      const types = data.issueLinkTypes.filter(t => t.name === 'Blocks');
      check(types.length === 1, 'No existe un único tipo de vínculo Blocks.'); this.blocks = types[0];
    }
    return this.blocks;
  }
  async graph(edges) {
    if (!edges.length) return [];
    const type = await this.linkType(), pending = [...new Set(edges.flat().filter(k => !k.startsWith('opsxj-')))];
    const seen = new Set(), result = [];
    while (pending.length) {
      const key = pending.pop(); if (seen.has(key)) continue; seen.add(key); check(seen.size <= 500, 'Grafo supera 500 tickets; reduzca alcance.');
      const issue = await this.issue(key);
      for (const link of issue.fields.issuelinks || []) if (String(link.type.id) === String(type.id) && link.outwardIssue) {
        result.push([key, link.outwardIssue.key]); pending.push(link.outwardIssue.key);
      }
    }
    return result;
  }
  async hasLink(from, to) {
    const type = await this.linkType(), a = await this.issue(from), b = await this.issue(to);
    const forward = a.fields.issuelinks?.some(l => String(l.type.id) === String(type.id) && l.outwardIssue?.key === to);
    const back = b.fields.issuelinks?.some(l => String(l.type.id) === String(type.id) && l.inwardIssue?.key === from);
    check(Boolean(forward) === Boolean(back), 'Lecturas de vínculo inconsistentes; espere y verifique.');
    return forward && back ? { from, to } : null;
  }
  createSprint(s) { return this.request('POST', '/rest/agile/1.0/sprint', { name: s.name, originBoardId: s.boardId, goal: s.goal }); }
  create(i, sprintId) {
    return this.request('POST', '/rest/api/3/issue', { fields: { project: { key: i.target.project }, issuetype: { id: i.target.issueType }, summary: i.summary, description: i.description, assignee: { accountId: i.target.assigneeId }, labels: [i.identity, ...i.target.labels], [i.target.sprintField]: sprintId } });
  }
  update(key, description) { return this.request('PUT', `/rest/api/3/issue/${encode(key)}`, { fields: { description } }); }
  async link(from, to) { const type = await this.linkType(); await this.request('POST', '/rest/api/3/issueLink', { type: { id: type.id }, inwardIssue: { key: from }, outwardIssue: { key: to } }); return { from, to }; }
}
module.exports = { JiraRepository };
