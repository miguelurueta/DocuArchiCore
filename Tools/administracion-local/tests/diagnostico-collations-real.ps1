<# .SYNOPSIS Ejecuta solo SET de sesion y SELECT del generador; reproduce collations y verifica datos sin aplicar paquetes. #>
param([Parameter(Mandatory=$true)][string]$Configuracion,[int]$OperadorGestionId=141,[string]$ConexionId='',[Parameter(Mandatory=$true)][string]$Evidencia,[string]$DefinicionesAnteriores='',[string]$ClienteMysql='C:/Program Files (x86)/MySQL/MySQL Server 5.1/bin/mysql.exe',[switch]$PruebasCompletitud,[string]$PerfilCodigo='')
$ErrorActionPreference='Stop'
foreach($modulo in @('Diagnostico','ConsultasRbac','PlanRbac','PlantillasRbac','DesplieguesRbac','PaquetesSql','InformesHtml')){. (Join-Path $PSScriptRoot ('../src/'+$modulo+'.ps1'))}
if($DefinicionesAnteriores){. ([IO.Path]::GetFullPath($DefinicionesAnteriores))}
$config=Leer-ConfiguracionAsistente $Configuracion
[void](Comprobar-ProveedorAsistente $config)
if(-not $ConexionId){$ConexionId=$config.connections[0].id}
$estado=@{config=$config;providerError=$null;plans=@{}}
$plantilla=[IO.File]::ReadAllText((Join-Path $PSScriptRoot '../catalogo/administracion-ocr.json'))
if($PerfilCodigo){
    $plantilla=Normalizar-PlantillaRbac $plantilla
    $plantilla.perfiles=@(@{modo='requerir';codigo=$PerfilCodigo;permisos=@($plantilla.permisos|ForEach-Object {$_.codigo})})
}
$publico=Crear-PlanDespliegueRbac $estado @{id='diagnostico-collations-solo-lectura'} @{connectionId=$ConexionId;plantilla=$plantilla;operadorGestionId=$OperadorGestionId;motivo='Compatibilidad de validaciones de sesion';asignacion=$null}
$plan=$estado.plans[$publico.planId]
$sentencias=@(Crear-ComprobacionesSqlRbac $plan)
$perfil=Obtener-ConexionConfigurada $estado $ConexionId
function Probar-ValidacionesClienteMysql {
    <# .SYNOPSIS Ejecuta solo validaciones de sesion por stdin; credencial en entorno del hijo, nunca en argumentos o reporte. #>
    param([string]$Charset)
    $secreto=[Environment]::GetEnvironmentVariable($perfil.secretEnvironmentVariable)
    if([string]::IsNullOrWhiteSpace($secreto)){$secreto=[Environment]::GetEnvironmentVariable($perfil.secretEnvironmentVariable,'User')}
    $builder=New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder -ArgumentList $secreto
    $secreto=$null
    if($builder.Server -cne $perfil.server -or $builder.Database -cne $perfil.database){throw 'Destino no coincide con configuracion aprobada'}
    if($builder.Server -notmatch '^[A-Za-z0-9_.:-]+$' -or $builder.UserID -notmatch '^[A-Za-z0-9_.@-]+$' -or $builder.Database -notmatch '^[A-Za-z0-9_]+$'){throw 'Destino no admitido por el cliente de diagnostico'}
    foreach($sentencia in $sentencias){if($sentencia -and -not $sentencia.StartsWith('--') -and $sentencia -notmatch '^(SET @asistente_(aplicar|fallos|comprobadas)\s*:?=|SELECT @asistente_)'){throw 'Sentencia fuera del diagnostico sin DML'}}
    $inicio=New-Object Diagnostics.ProcessStartInfo
    $inicio.FileName=[IO.Path]::GetFullPath($ClienteMysql)
    $inicio.Arguments='--batch --raw --skip-column-names --force --default-character-set='+$Charset+' --host='+$builder.Server+' --port='+$builder.Port+' --user='+$builder.UserID+' --database='+$builder.Database
    $inicio.UseShellExecute=$false;$inicio.CreateNoWindow=$true;$inicio.RedirectStandardInput=$true;$inicio.RedirectStandardOutput=$true;$inicio.RedirectStandardError=$true
    $inicio.EnvironmentVariables['MYSQL_PWD']=$builder.Password
    $proceso=New-Object Diagnostics.Process;$proceso.StartInfo=$inicio
    try{
        [void]$proceso.Start()
        $inicio.EnvironmentVariables.Remove('MYSQL_PWD');$builder.Clear()
        $proceso.StandardInput.WriteLine('SET @responsable_id='+$OperadorGestionId+'; SET @usuario_destinatario_id=NULL;')
        $proceso.StandardInput.WriteLine(($sentencias -join "`n"));$proceso.StandardInput.Close()
        $salida=$proceso.StandardOutput.ReadToEnd();$errores=$proceso.StandardError.ReadToEnd();$proceso.WaitForExit()
        $codigos=@([regex]::Matches($errores,'ERROR\s+(\d+)')|ForEach-Object{[int]$_.Groups[1].Value})
        $lineas=@($salida -split '\r?\n'|Where-Object{$_ -match '^[A-Z0-9_,\t]*$' -and $_ -ne ''})
        return @{charset=$Charset;cliente='mysql51-cli';errores=$codigos;resultados=$lineas;exitCode=$proceso.ExitCode;sentencias=$sentencias.Count;modoContinuar=$true}
    }finally{$inicio.EnvironmentVariables.Remove('MYSQL_PWD');$proceso.Dispose()}
}
$matriz=@();$conexion=$null;$etapa='abrir-conexion';$actual=@()
try{
    $conexion=Abrir-ConexionLectura $estado $perfil
    $actual=@(Leer-FilasCatalogo $conexion "SELECT (SELECT COUNT(*) FROM ra_menu_principal WHERE ValueNode IN ('ADM-PDOC-01','ADM-PDOC-OCR-01')) AS menus, (SELECT COUNT(*) FROM adm_permiso WHERE codigo='ADM_OCR_ALMACENAMIENTO_CONSULTA') AS permiso, (SELECT COUNT(*) FROM adm_menu_permiso mp JOIN ra_menu_principal m ON m.IdMenuPrincipal=mp.id_menu_principal JOIN adm_permiso p ON p.id_permiso=mp.id_permiso WHERE m.ValueNode IN ('ADM-PDOC-01','ADM-PDOC-OCR-01') AND p.codigo='ADM_OCR_ALMACENAMIENTO_CONSULTA' AND mp.activo=1) AS relacionesMenu, (SELECT COUNT(*) FROM adm_perfil_permiso pp JOIN adm_perfil f ON f.id_perfil=pp.id_perfil JOIN adm_permiso p ON p.id_permiso=pp.id_permiso WHERE f.codigo='ADMINISTRADOR' AND p.codigo='ADM_OCR_ALMACENAMIENTO_CONSULTA' AND pp.activo=1) AS relacionAdministrador")
    foreach($charset in @('latin1','utf8')){
        $etapa='configurar-'+$charset
        $matriz+=Probar-ValidacionesClienteMysql $charset
    }
    $completitud=@()
    if($PruebasCompletitud){
        $originales=$sentencias
        $primera=@($originales|Where-Object {$_.StartsWith('SET @asistente_comprobadas := @asistente_comprobadas + IF(')})[0]
        foreach($tipo in @('omitida','error-sql')){
            $sentencias=@(foreach($sentencia in $originales){if($sentencia -ceq $primera){if($tipo -eq 'error-sql'){'SET @asistente_comprobadas := @asistente_comprobadas + @@session.qa_variable_inexistente;'}}else{$sentencia}})
            $prueba=Probar-ValidacionesClienteMysql 'utf8'
            $correcta=$prueba.resultados.Count -gt 0 -and $prueba.resultados[0] -ceq '0'
            if($tipo -eq 'error-sql'){$correcta=$correcta -and $prueba.errores -contains 1193}else{$correcta=$correcta -and $prueba.errores.Count -eq 0}
            $completitud+=@{nombre=$tipo;resultado=$(if($correcta){'passed'}else{'failed'});errores=$prueba.errores;resultados=$prueba.resultados;dmlEjecutado=$false}
        }
        $sentencias=$originales
    }
    $reporte=@{resultado=$(if(@($completitud|Where-Object {$_.resultado -ne 'passed'}).Count){'failed'}elseif(@($matriz|Where-Object {$_.errores.Count -gt 0}).Count){'reproduced'}else{'passed'});fechaUtc=[DateTime]::UtcNow.ToString('o');mysql=$plan.snapshot.metadata.version;perfilConsultado=$PerfilCodigo;soloLecturasYVariablesDeSesion=$true;dmlEjecutado=$false;transaccionPaqueteEjecutada=$false;estadoActual=$actual;matriz=$matriz;completitud=$completitud;alcance='SET de sesion y SELECT del generador en conexiones de prueba dedicadas; nunca ejecuta archivos SQL ni DML.'}
    $ruta=[IO.Path]::GetFullPath($Evidencia);[void][IO.Directory]::CreateDirectory((Split-Path -Parent $ruta));[IO.File]::WriteAllText($ruta,(Convertir-AJsonAsistente $reporte),[Text.UTF8Encoding]::new($false))
    Write-Output (Convertir-AJsonAsistente $reporte)
    if($reporte.resultado -eq 'failed'){exit 1}
}catch{
    $causas=@();$excepcion=$_.Exception
    while($null -ne $excepcion){$numero=$null;if($excepcion.PSObject.Properties['Number']){$numero=$excepcion.Number};$causas+=@{tipo=$excepcion.GetType().FullName;numero=$numero};$excepcion=$excepcion.InnerException}
    $ruta=[IO.Path]::GetFullPath($Evidencia);[void][IO.Directory]::CreateDirectory((Split-Path -Parent $ruta))
    $fallo=@{resultado='failed';etapa=$etapa;causas=$causas;estadoActual=$actual;soloLecturasYVariablesDeSesion=$true;dmlEjecutado=$false;matriz=$matriz}
    [IO.File]::WriteAllText($ruta,(Convertir-AJsonAsistente $fallo),[Text.UTF8Encoding]::new($false));Write-Output(Convertir-AJsonAsistente $fallo);exit 1
}finally{if($null -ne $conexion){$conexion.Dispose()}}
