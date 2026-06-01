const axios = require('axios');
const https = require('node:https');

function createHttpClient(config) {
  const instance = axios.create({
    timeout: config.probe?.timeoutMs || 15000,
    proxy: false,
    httpsAgent: new https.Agent({ rejectUnauthorized: false }),
    validateStatus: () => true
  });

  async function request(options) {
    const started = Date.now();
    try {
      const response = await instance.request(options);
      return {
        ok: true,
        durationMs: Date.now() - started,
        statusCode: response.status,
        headers: response.headers,
        data: response.data
      };
    } catch (error) {
      return {
        ok: false,
        durationMs: Date.now() - started,
        statusCode: 0,
        headers: {},
        data: null,
        error: error.message
      };
    }
  }

  return { request };
}

module.exports = {
  createHttpClient
};
