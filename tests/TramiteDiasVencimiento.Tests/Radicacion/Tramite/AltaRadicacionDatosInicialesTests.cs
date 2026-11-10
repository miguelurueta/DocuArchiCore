using MiApp.DTOs.DTOs.Radicacion.Tramite;
using MiApp.Models.Models.Radicacion.PlantillaRadicado;
using MiApp.Repository.Repositorio.Radicador.Tramite;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class AltaRadicacionDatosInicialesTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void CampoPlacaConfiguradoConservaValorSinDependerDeClasificacionNiModalidad(int internaExterna)
    {
        foreach (var modalidadDocumental in new[] { 1, 2, 3 })
        foreach (var moduloEnvio in new[] { 1, 2, 3 })
        {
            var solicitud = Solicitud();
            solicitud.TipoRadicado.IdTipoRadicado = internaExterna;
            solicitud.TipoRadicado.TipoRadicacion = internaExterna == 1 ? "EXTERNA" : "INTERNA";
            solicitud.TipoPlantillaRadicado.IdTipoPlantillaRdicado = modalidadDocumental;
            solicitud.Campos.Add(new() { NombreCampo = "PLACA", Valor = "ABC123" });
            var parametros = Parametros(1);
            parametros.TipoDocEntrante.ExtraParametros["TipoModuloEnvioCanonico"] = moduloEnvio;
            parametros.TipoDocEntrante.ExtraParametros["TipoModuloEnvioBackend"] = moduloEnvio;
            var campo = new DetallePlantillaRadicado
            {
                Campo_Plantilla = "PLACA", Tipo_Campo = "varchar(20)", Comportamiento_Campo = "DIGITACION",
                Alias_Campo = "placa", Descripcion_Campo = "Placa", TagSesion = "PLACA",
                Campo_rad_interno = 0, Campo_rad_externo = 0
            };

            var registro = new RegistroPlantillaBuilder().ConstruirRegistroPlantilla(
                solicitud, [campo], parametros, 55, "RAD-901", "COD-901");

            Assert.Equal("ABC123", registro.Parameters.Get<string>("PLACA"));
            Assert.Equal(internaExterna, registro.Parameters.Get<int>("IdtipoRadicado"));
            Assert.Equal(modalidadDocumental, registro.Parameters.Get<int>("Tipo_radicado_plantilla"));
        }
    }

    [Fact]
    public void RespuestaSeparaRemitenteResponsableActorEIndicadorConfigurado()
    {
        foreach(var requiere in new[] { 0, 1 })
        {
            var solicitud = Solicitud();
            var parametros = Parametros(requiere);
            var campos = new RegistroSolicitudRespuestaBuilder().ConstruirSolicitudRespuesta(solicitud, parametros, 55, 10, 901, "RAD-901").Campos;
            object? Campo(string nombre) => campos.Single(c => c.Candidatos.Contains(nombre)).Valor;
            Assert.Equal("REMITENTE EXTERNO", Campo("DESTINATARIO"));
            Assert.Equal("RESPONSABLE INTERNO", Campo("USUARIO_RESPONSABLE"));
            Assert.Equal(33L, Campo("ID_REMIT_DEST_INT"));
            Assert.Equal(33L, Campo("id_usuario_gestion_propietario"));
            Assert.Equal(55, Campo("id_usuario_radicador"));
            Assert.Equal(requiere, Campo("TIPO_RESPUESTA_ELAB_USUARIO"));
        }
    }

    [Theory]
    [InlineData(10, 33)]
    [InlineData(33, 33)]
    [InlineData(144, 141)]
    public void ResponsabilidadDeRespuesta_UsaDestinatarioYConservaAutorEnAuditoria(int actorAlta, int responsable)
    {
        var solicitud = Solicitud();
        solicitud.Destinatario.id_Remit_Dest_Int = responsable;
        var campos = new RegistroSolicitudRespuestaBuilder().ConstruirSolicitudRespuesta(
            solicitud, Parametros(1), 55, actorAlta, 901, "RAD-901").Campos;
        var auditoria = new RegistroLogRespuestalBuilder().ConstruirAuditoriaInicialRespuesta(
            721, 55, actorAlta, "127.0.0.1", "RADICACION", "operador");

        Assert.Equal((long)responsable, campos.Single(c => c.Candidatos.Contains("ID_REMIT_DEST_INT")).Valor);
        var propietario = campos.Single(c => c.Candidatos.Contains("id_usuario_gestion_propietario"));
        Assert.Equal((long)responsable, propietario.Valor);
        Assert.Equal("id_usuario_gestion_propietario", propietario.Candidatos[0]);
        Assert.Equal(actorAlta, auditoria.Campos.Single(c => c.Candidatos.Contains("ID_USER")).Valor);
        Assert.Equal(55, auditoria.Campos.Single(c => c.Candidatos.Contains("id_usuario_radicador")).Valor);
    }

    [Fact]
    public void MarcadorInicialDistingueModalidadDeEstadoWorkflow()
    {
        foreach(var modulo in new[] { 1, 2, 3 })
        {
            var parametros = Parametros(1);
            parametros.TipoDocEntrante.FlowTipo = 0;
            parametros.TipoDocEntrante.ExtraParametros["TipoModuloEnvioCanonico"] = modulo;
            parametros.TipoDocEntrante.ExtraParametros["TipoModuloEnvioBackend"] = modulo;
            var registro = new RegistroPlantillaBuilder().ConstruirRegistroPlantilla(Solicitud(), [], parametros, 55, "RAD-901", "COD-901");
            // Modalidad1 reserva el alta con4; el traspaso confirmado la cambia a1, no el builder.
            Assert.Equal(modulo == 1 ? 4 : modulo == 3 ? 7 : 2, registro.Parameters.Get<int>("Flag_Flow"));
            var general = new RegistroGeneralBuilder().ConstruirRegistroGeneral(100, 901, "PLANTILLA", "RAD-901", "COD-901");
            Assert.Equal(0, general.Campos.Single(c => c.Candidatos.Contains("flag_flow")).Valor);
        }
    }

    [Fact]
    public void FechaDocumentalRecibidaNoSeSustituyePorElDiaDeAlta()
    {
        var solicitud = Solicitud();
        solicitud.Campos.Add(new() { NombreCampo = "Fecha_Documento", Valor = "2025-12-29" });
        var parametros = Parametros(1);
        var instante = new DateTime(2026, 11, 1, 23, 59, 59, DateTimeKind.Local);
        parametros.TipoDocEntrante.ExtraParametros["FechaOperativaRadicacion"] = instante;
        var registro = new RegistroPlantillaBuilder().ConstruirRegistroPlantilla(solicitud, [], parametros, 55, "RAD-901", "COD-901");
        Assert.Equal(new DateTime(2025, 12, 29), registro.Parameters.Get<DateTime>("Fecha_Documento"));
        Assert.Equal(instante, registro.Parameters.Get<DateTime>("Fecha_Radicado"));
        Assert.Equal(new DateTime(2026, 11, 3), registro.Parameters.Get<DateTime>("FECHALIMITERESPUESTA"));
    }

    [Fact]
    public void ColumnasLocalesYUtcRepresentanElMismoInstanteCapturado()
    {
        var parametros = Parametros(1);
        var instante = new DateTime(2026, 11, 1, 23, 59, 59, DateTimeKind.Local);
        parametros.TipoDocEntrante.ExtraParametros["FechaOperativaRadicacion"] = instante;
        var respuesta = new RegistroSolicitudRespuestaBuilder().ConstruirSolicitudRespuesta(Solicitud(), parametros, 55, 10, 901, "RAD-901");
        var estado = new RegistroEstadoIniciallBuilder().ConstruirEstadoInicialRadicacion(Solicitud(), parametros, new SystemPlantillaRadicado { Nombre_Plantilla_Radicado="PLANTILLA",Tipo_Plantilla="PRUEBA" }, 55, 901, 901, "RAD-901");
        var auditoria = new RegistroLogRespuestalBuilder().ConstruirAuditoriaInicialRespuesta(1, 55, 10, "127.0.0.1", "RADICACION", "operador", instante, "RAD-901", "PLANTILLA");
        Assert.Equal(instante, respuesta.Campos.Single(c => c.Candidatos.Contains("fecha_registro")).Valor);
        Assert.Equal(instante.ToUniversalTime(), respuesta.Campos.Single(c => c.Candidatos.Contains("fecha_registro_utc")).Valor);
        Assert.Equal(instante, estado.Campos.Single(c => c.Candidatos.Contains("fecha_registro")).Valor);
        Assert.Equal(instante.ToUniversalTime(), estado.Campos.Single(c => c.Candidatos.Contains("fecha_registro_utc")).Valor);
        Assert.Equal(instante, auditoria.Campos.Single(c => c.Candidatos.Contains("DATE_TRANS")).Valor);
        Assert.Equal(instante.ToUniversalTime(), auditoria.Campos.Single(c => c.Candidatos.Contains("fecha_operacion_utc")).Valor);
    }

    [Fact]
    public void AuditoriaDescribeElRadicadoSinConfundirloConElIdentificadorDeRespuesta()
    {
        var instante = new DateTime(2026, 11, 1, 12, 30, 0, DateTimeKind.Local);
        var auditoria = new RegistroLogRespuestalBuilder().ConstruirAuditoriaInicialRespuesta(721, 55, 10, "127.0.0.1", "RADICACION", "operador", instante, "RAD-901", "PLANTILLA");
        Assert.Equal("RADICA SOLICITUD DE RESPUESTA", auditoria.Campos.Single(c => c.Candidatos.Contains("desc_op")).Valor);
        var campos = Assert.IsType<string>(auditoria.Campos.Single(c => c.Candidatos.Contains("CAMPOS")).Valor);
        Assert.Contains("RAD-901", campos);
        Assert.Contains("PLANTILLA", campos);
        Assert.Contains("2026-11-01 12:30:00", campos);
        Assert.Equal(721, auditoria.Campos.Single(c => c.Candidatos.Contains("id_respuesta")).Valor);
    }

    [Theory]
    [InlineData(2026, 11, 1, 23, 59, 59)]
    [InlineData(2026, 11, 2, 0, 0, 0)]
    [InlineData(2027, 1, 1, 0, 0, 1)]
    public void AuditoriaConservaFechaCompletaEnLaColumnaQueElLegadoProyectaComoFecha(
        int anio, int mes, int dia, int hora, int minuto, int segundo)
    {
        var instante = new DateTime(anio, mes, dia, hora, minuto, segundo, DateTimeKind.Local);
        var auditoria = new RegistroLogRespuestalBuilder().ConstruirAuditoriaInicialRespuesta(
            721, 55, 10, "127.0.0.1", "RADICACION", "operador", instante, "RAD-901", "PLANTILLA");

        // El consumidor legacy selecciona HORA_REGISTRO AS FECHA_REGISTRO sin combinar DATE_TRANS.
        var fechaDelListado = Assert.IsType<string>(auditoria.Campos.Single(
            campo => campo.Candidatos.Contains("HORA_REGISTRO")).Valor);
        var fechaInterpretada = DateTime.ParseExact(fechaDelListado, "yyyy-MM-dd HH:mm:ss",
            System.Globalization.CultureInfo.InvariantCulture);

        Assert.Equal(instante, fechaInterpretada);
        Assert.Equal(instante, auditoria.Campos.Single(campo => campo.Candidatos.Contains("DATE_TRANS")).Valor);
    }

    private static RegistrarRadicacionEntranteRequestDto Solicitud() => new()
    {
        IdPlantilla = 100, ASUNTO = "CASO PRUEBA", FECHALIMITERESPUESTA = "2026-11-03", numeroFolios = 2,
        Remitente = new() { Nombre = "REMITENTE EXTERNO", id_Dest_Ext = 7 },
        Destinatario = new() { Destinatario = "RESPONSABLE CLIENTE", id_Remit_Dest_Int = 33 },
        Tipo_tramite = new() { tipo_doc_entrante = 302, Descripcion = "TRAMITE" },
        TipoRadicado = new() { IdTipoRadicado = 1, TipoRadicacion = "EXTERNA" },
        TipoPlantillaRadicado = new() { IdTipoPlantillaRdicado = 1 }
    };

    private static ParametrosRadicadosDto Parametros(int requiere) => new()
    {
        NombreAreaRemitdest = new() { IdArea = 12, NombreArea = "AREA", NombreRemitente = "RESPONSABLE INTERNO", CargoRemite = "CARGO" },
        RemitDestInterno = new() { Login_Usuario = "operador" },
        TipoDocEntrante = new() { IdTipoDocEntrante = 302, RequiereRespuesta = requiere, FlowTipo = 1 }
    };
}
