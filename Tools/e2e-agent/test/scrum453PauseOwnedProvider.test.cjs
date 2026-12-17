'use strict';
const test=require('node:test');
const assert=require('node:assert/strict');
const path=require('node:path');
const os=require('node:os');
const {spawnSync}=require('node:child_process');
const root=path.resolve(__dirname,'../../..');
const helper=path.join(root,'Tools/e2e-agent/src/scrum453PauseOwnedProvider.ps1');
const binary=path.resolve(root,'../DocuArchi.Api/bin/Debug/net10.0/DocuArchi.Api.dll');
const storage=path.join(os.tmpdir(),'s453-deadbeef');
for(const scenario of [
  {name:'rechaza seleccionar archivos compartidos como runtime del caso existente',args:['-Scenario','scrum509-existing'],code:'SCRUM509_OWNED_RUNTIME_REQUIRED'},
  {name:'rechaza la selección de binario sin prueba de hash y padre',args:['-ExpectedApiBinaryPath',binary],code:'SCRUM453_EXPLICIT_API_PROOF_REQUIRED'},
  {name:'rechaza un binario fuera de los directorios admitidos',args:['-ExpectedApiBinaryPath',path.join(os.tmpdir(),'DocuArchi.Api.dll'),'-ExpectedApiBinarySha256','0'.repeat(64),'-RunnerProcessId',String(process.pid)],code:'SCRUM453_EXPLICIT_API_PATH_REJECTED'},
  {name:'rechaza un binario con hash diferente antes de inspeccionar procesos',args:['-ExpectedApiBinaryPath',binary,'-ExpectedApiBinarySha256','0'.repeat(64),'-RunnerProcessId',String(process.pid)],code:'SCRUM453_EXPLICIT_API_HASH_MISMATCH'}
])test('SCRUM-509: inyector '+scenario.name,{
  skip:process.platform==='win32'?false:'Requiere Windows PowerShell y las garantías de propiedad de procesos Windows.'
},()=>{
  const result=spawnSync('powershell.exe',['-NoProfile','-ExecutionPolicy','Bypass','-File',helper,'-ApiProcessId','1','-OwnedStorageRoot',storage,...scenario.args],{encoding:'utf8',windowsHide:true,timeout:15000});
  assert.equal(result.error,undefined);
  assert.equal(result.status,1);
  assert.ok(result.stderr.includes(scenario.code),result.stderr);
  assert.ok(!result.stdout.includes('SCRUM453_OWNED_PROVIDER_SUSPENDED'));
});
