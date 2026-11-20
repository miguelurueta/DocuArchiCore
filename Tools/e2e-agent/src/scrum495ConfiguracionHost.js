'use strict';

const fs = require('node:fs');
const path = require('node:path');
const { configString } = require('../run-scrum485-real.cjs');

/** Lee configuración heredada, perfil privado explícito y variables del proceso, en ese orden. */
function leerConfiguracionHost({ apiRoot, env = process.env, readFile = fs.readFileSync, exists = fs.existsSync }) {
  const connections = {}, jwt = {};
  try {
    for (const name of ['appsettings.json', 'appsettings.Development.json']) {
      const file = path.join(apiRoot, name);
      if (!exists(file)) continue;
      const content = readFile(file, 'utf8');
      for (const match of content.matchAll(/"(MySqlConnection_([A-Za-z0-9_]+))"\s*:/g)) {
        const value = configString(content, match[1]) || connections[match[2].toUpperCase()];
        if (value !== undefined) connections[match[2].toUpperCase()] = value;
      }
      const section = content.match(/"Jwt"\s*:\s*\{([^}]+)\}/);
      if (section) for (const key of ['Key', 'Issuer', 'Audience']) jwt[key] = configString(section[1], key) || jwt[key];
    }
    const variable = name => Object.entries(env).find(([key]) => key.toLowerCase() === name.toLowerCase())?.[1];
    const privatePath = variable('SCRUM495_HOST_CONFIG_FILE') || variable('DOCUARCHI_EMAIL_CONFIG_FILE');
    if (privatePath) {
      const profile = JSON.parse(readFile(path.resolve(privatePath), 'utf8').replace(/^\uFEFF/, ''));
      for (const [key, value] of Object.entries(profile.ConnectionStrings || {})) {
        const match = key.match(/^MySqlConnection_([A-Za-z0-9_]+)$/i);
        if (match && typeof value === 'string') connections[match[1].toUpperCase()] = value;
      }
      for (const key of ['Key', 'Issuer', 'Audience']) {
        const value = Object.entries(profile.Jwt || {}).find(([name]) => name.toLowerCase() === key.toLowerCase())?.[1];
        if (typeof value === 'string') jwt[key] = value;
      }
    }
    for (const [key, value] of Object.entries(env)) {
      const alias = key.match(/^ConnectionStrings__MySqlConnection_([A-Za-z0-9_]+)$/i);
      if (alias && typeof value === 'string') connections[alias[1].toUpperCase()] = value;
      const jwtKey = key.match(/^Jwt__(Key|Issuer|Audience)$/i);
      if (jwtKey && typeof value === 'string') jwt[['Key', 'Issuer', 'Audience'].find(name => name.toLowerCase() === jwtKey[1].toLowerCase())] = value;
    }
    return { connections, jwt };
  } catch {
    // Nunca incluir fragmentos del perfil, rutas privadas ni mensajes del parser.
    throw new Error('SCRUM495_HOST_CONFIGURATION_INVALID');
  }
}

/** Solo admite una definición explícita de servidor loopback, sin alias remotos o ambiguos. */
function esConexionLocal(connection) {
  if (typeof connection !== 'string') return false;
  const hosts = [...connection.matchAll(/(?:^|;)\s*(?:server|host|data source)\s*=\s*([^;]*)/gi)];
  return hosts.length === 1 && /^(localhost|127\.0\.0\.1)$/i.test(hosts[0][1].trim());
}

module.exports = { leerConfiguracionHost, esConexionLocal };
