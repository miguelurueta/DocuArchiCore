const assert = require('node:assert/strict');
const test = require('node:test');
const fs = require('node:fs');
const path = require('node:path');

const workspaceRoot = path.resolve(__dirname, '..', '..', '..');
const repoRoot = path.resolve(workspaceRoot, '..');

function read(relativePath) {
  return fs.readFileSync(path.join(repoRoot, relativePath), 'utf8');
}

test('SCRUM-294 API tool-calling mantiene contrato y delegacion segura', () => {
  const controller = read('DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/AgentContext/RespuestaHistoricalContextController.cs');
  const service = read('MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/Consulta/RespuestaHistoricalContextService.cs');
  const responseDto = read('MiApp.DTOs/DTOs/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/RespuestaHistoricalContextResponseDto.cs');

  assert.match(controller, /\[ApiController\]/);
  assert.match(controller, /\[Authorize\]/);
  assert.match(controller, /api\/GestionCorrespondencia\/respuestas\/contexto-historico/);
  assert.match(controller, /IRespuestaHistoricalContextService/);
  assert.doesNotMatch(controller, /\bSELECT\b|\bINSERT\b|\bUPDATE\b|\bDELETE\b/i);
  assert.doesNotMatch(controller, /IRespuestaHistoricalContextReadRepository/);

  assert.match(responseDto, /List<RespuestaHistoricalSourceDto> Fuentes/);
  assert.match(responseDto, /RespuestaHistoricalSourceCoverageDto/);
  assert.match(responseDto, /FragmentosOmitidos/);
  assert.match(responseDto, /ResumenOmitido/);
  assert.match(responseDto, /AfirmacionesSinSoporte/);

  assert.match(service, /IncluirFragmentos/);
  assert.match(service, /IncluirResumen/);
  assert.match(service, /IncluirUrlsTemporales/);
  assert.match(service, /El contexto historico es referencia institucional\/precedente operativo/);
  assert.match(service, /ResolveContextStatus/);
  assert.doesNotMatch(service, /Backfill|Reindex|Reconcile|OCR online|File\.Read|ReadAllBytes/i);
});

test('SCRUM-294 repository usa QueryOptions y no concatena IN de ids', () => {
  const repository = read('MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/IRespuestaHistoricalContextReadRepository.cs');

  assert.match(repository, /IDapperCrudEngine/);
  assert.match(repository, /QueryOptions/);
  assert.match(repository, /ra_context_history_context_index/);
  assert.match(repository, /ra_context_history_document_index/);
  assert.match(repository, /MultiValueFilters/);
  assert.doesNotMatch(repository, /id_respuesta_radicado IN \(\{.*\}\)/);
  assert.doesNotMatch(repository, /string\.Join\(",", ids\)/);
  assert.doesNotMatch(repository, /bytes|path_fisico|url_temporal/i);
});
