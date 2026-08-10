using MiApp.DTOs.DTOs.Radicacion.PlantillaValidacion;
using MiApp.Repository.ErrorController;
using MiApp.Repository.Repositorio.Radicador.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion;
using MiApp.Services.Service.Radicacion.PlantillaValidacion.Errors;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Text.Json;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class TercerosPlantillaValidacionServiceTests
{
    [Fact]
    public async Task ObtenerFormularioAsync_IdScriptInvalido_RetornaErrorValidacion()
    {
        var service = CrearService();

        var result = await service.ObtenerFormularioAsync(
            new TerceroFormularioRequestDto { IdScript = 0, Modo = "crear" },
            "DA",
            "req-332-1");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.Validation, result.meta?.Status);
    }

    [Fact]
    public async Task ObtenerFormularioAsync_CrearConMetadata_RetornaCamposYPermisos()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Message = "YES",
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    NombreCampo = "REMITENTE_COR",
                    IdPlantillaValidacion = 2,
                    NombrePlantillaValidacion = "destinatario_externo",
                    EstadoScript = 1,
                    EstadoPlantilla = 1
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Message = "YES",
                Data = CamposBase()
            });

        var service = CrearService(repository, camposR);

        var result = await service.ObtenerFormularioAsync(
            new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" },
            "DA",
            "req-332-2",
            null,
            new TerceroPermisosDto
            {
                PuedeAdicionar = true,
                PuedeEditar = false,
                PuedeEliminar = false
            });

        Assert.True(result.success);
        Assert.Equal("destinatario_externo", result.data.NombrePlantillaValidacion);
        Assert.Equal("id_Dest_Ext", result.data.CampoPrimaryKey);
        Assert.True(result.data.Permisos.PuedeAdicionar);
        Assert.False(result.data.Permisos.PuedeEditar);
        Assert.DoesNotContain(result.data.Campos, x => x.NombreCampo == "id_Dest_Ext");
        Assert.All(result.data.Campos, x => Assert.True(x.Visible));
        Assert.Contains(result.data.Campos, x => x.NombreCampo == "IDENTIFICACION" && x.EsCampoIdentificacion);
    }

    [Fact]
    public async Task ObtenerFormularioAsync_CamposVisiblesSinPrimaryKey_ResuelvePrimaryKeyPorPlantilla()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var camposVisibles = CamposBase()
            .Where(x => x.Visible_Campo == 1)
            .ToList();

        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Message = "YES",
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    NombreCampo = "REMITENTE_COR",
                    IdPlantillaValidacion = 2,
                    NombrePlantillaValidacion = "destinatario_externo",
                    EstadoScript = 1,
                    EstadoPlantilla = 1
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Message = "YES",
                Data = camposVisibles
            });

        camposR.Setup(x => x.RetornaCampoPrimarykeyPlantillaValidacion(2, "DA"))
            .ReturnsAsync(new AppResponse<string>
            {
                Success = true,
                Message = "YES",
                Data = "id_Dest_Ext"
            });

        var service = CrearService(repository, camposR);

        var result = await service.ObtenerFormularioAsync(
            new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" },
            "DA",
            "req-332-visible-pk");

        Assert.True(result.success);
        Assert.Equal("id_Dest_Ext", result.data.CampoPrimaryKey);
        Assert.DoesNotContain(result.data.Campos, x => x.NombreCampo == "id_Dest_Ext");
        Assert.All(result.data.Campos, x => Assert.True(x.Visible));
        camposR.Verify(x => x.RetornaCampoPrimarykeyPlantillaValidacion(2, "DA"), Times.Once);
    }

    [Fact]
    public async Task ObtenerFormularioAsync_MetadataReglas_RetornaMaxLengthYValidaCapitalText()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var metadata = CamposBase();
        metadata.Single(x => x.Nombre_Campo == "IDENTIFICACION").Tipo_Campo = "VARCHAR(40)";
        metadata.Single(x => x.Nombre_Campo == "NOMBRE").valida_capital_text = 1;
        metadata.Single(x => x.Nombre_Campo == "CORREO").Tipo_Campo = "varchar(135)";
        metadata.Add(new CAMPOS_PLANTILLA_VALIDACION_PQR
        {
            Nombre_Campo = "CODIGO",
            Aleas_Campo_pqr = "Codigo",
            Tipo_Campo = "CHAR(40)",
            Orden_Campos = 6,
            Visible_Campo = 1
        });
        metadata.Add(new CAMPOS_PLANTILLA_VALIDACION_PQR
        {
            Nombre_Campo = "ALIAS",
            Aleas_Campo_pqr = "Alias",
            Tipo_Campo = "NVARCHAR(80)",
            Orden_Campos = 7,
            Visible_Campo = 1
        });
        metadata.Add(new CAMPOS_PLANTILLA_VALIDACION_PQR
        {
            Nombre_Campo = "OBSERVACION",
            Aleas_Campo_pqr = "Observacion",
            Tipo_Campo = "TEXT",
            Orden_Campos = 8,
            Visible_Campo = 1
        });
        metadata.Add(new CAMPOS_PLANTILLA_VALIDACION_PQR
        {
            Nombre_Campo = "FECHA",
            Aleas_Campo_pqr = "Fecha",
            Tipo_Campo = "DATE",
            Orden_Campos = 9,
            Visible_Campo = 1
        });
        metadata.Add(new CAMPOS_PLANTILLA_VALIDACION_PQR
        {
            Nombre_Campo = "VALOR",
            Aleas_Campo_pqr = "Valor",
            Tipo_Campo = "DECIMAL(10,2)",
            Orden_Campos = 10,
            Visible_Campo = 1
        });

        SetupCrearMetadata(repository, camposR, metadata);
        var service = CrearService(repository, camposR);

        var result = await service.ObtenerFormularioAsync(
            new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" },
            "DA",
            "req-356-metadata");

        Assert.True(result.success);
        Assert.Equal(40, result.data.Campos.Single(x => x.NombreCampo == "IDENTIFICACION").MaxLength);
        Assert.Equal(100, result.data.Campos.Single(x => x.NombreCampo == "NOMBRE").MaxLength);
        Assert.True(result.data.Campos.Single(x => x.NombreCampo == "NOMBRE").ValidaCapitalText);
        Assert.Equal(135, result.data.Campos.Single(x => x.NombreCampo == "CORREO").MaxLength);
        Assert.Equal(40, result.data.Campos.Single(x => x.NombreCampo == "CODIGO").MaxLength);
        Assert.Equal(80, result.data.Campos.Single(x => x.NombreCampo == "ALIAS").MaxLength);
        Assert.Null(result.data.Campos.Single(x => x.NombreCampo == "OBSERVACION").MaxLength);
        Assert.Null(result.data.Campos.Single(x => x.NombreCampo == "EDAD").MaxLength);
        Assert.Null(result.data.Campos.Single(x => x.NombreCampo == "FECHA").MaxLength);
        Assert.Null(result.data.Campos.Single(x => x.NombreCampo == "VALOR").MaxLength);
        Assert.All(result.data.Campos.Where(x => x.NombreCampo != "NOMBRE"), x => Assert.False(x.ValidaCapitalText));
    }

    [Fact]
    public async Task ObtenerFormularioAsync_MetadataReglas_NoRetornaCamposInvisiblesAunqueTenganMaxLength()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var metadata = CamposBaseConObligatorioInvisible();
        metadata.Single(x => x.Nombre_Campo == "CODIGO_INTERNO").valida_capital_text = 1;

        SetupCrearMetadata(repository, camposR, metadata);
        var service = CrearService(repository, camposR);

        var result = await service.ObtenerFormularioAsync(
            new TerceroFormularioRequestDto { IdScript = 794, Modo = "crear" },
            "DA",
            "req-356-invisible");

        Assert.True(result.success);
        Assert.DoesNotContain(result.data.Campos, x => x.NombreCampo == "CODIGO_INTERNO");
    }

    [Fact]
    public async Task ObtenerFormularioAsync_EditarConRegistro_RetornaValores()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Message = "YES",
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    NombreCampo = "REMITENTE_COR",
                    IdPlantillaValidacion = 2,
                    NombrePlantillaValidacion = "destinatario_externo",
                    EstadoScript = 1,
                    EstadoPlantilla = 1
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Message = "YES",
                Data = CamposBase()
            });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                2,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Message = "YES",
                Data = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        { "id_Dest_Ext", 2 },
                        { "IDENTIFICACION", "123" },
                        { "NOMBRE", "ACME" }
                    }
                }
            });

        var service = CrearService(repository, camposR);

        var result = await service.ObtenerFormularioAsync(
            new TerceroFormularioRequestDto { IdScript = 794, Modo = "editar", IdRegistro = 2 },
            "DA",
            "req-332-3",
            null,
            new TerceroPermisosDto
            {
                PuedeAdicionar = false,
                PuedeEditar = true,
                PuedeEliminar = false
            });

        Assert.True(result.success);
        Assert.True(result.data.Permisos.PuedeEditar);
        Assert.Equal("123", result.data.Campos.Single(x => x.NombreCampo == "IDENTIFICACION").Valor);
    }

    [Fact]
    public async Task ObtenerFormularioAsync_EditarRegistroDuplicado_RetornaDuplicatedPk()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    IdPlantillaValidacion = 2,
                    NombrePlantillaValidacion = "destinatario_externo"
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Data = CamposBase()
            });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                It.IsAny<string>(),
                It.IsAny<string>(),
                It.IsAny<int>(),
                It.IsAny<IReadOnlyCollection<string>>(),
                It.IsAny<string>()))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object> { new Dictionary<string, object>(), new Dictionary<string, object>() }
            });

        var service = CrearService(repository, camposR);

        var result = await service.ObtenerFormularioAsync(
            new TerceroFormularioRequestDto { IdScript = 794, Modo = "editar", IdRegistro = 2 },
            "DA",
            "req-332-4");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.DuplicatedPk, result.meta?.Status);
    }

    [Fact]
    public void ErrorFactory_SanitizaSqlYRutas()
    {
        var result = TercerosPlantillaValidacionErrorResponseFactory.Build<TerceroFormularioResponseDto>(
            TercerosPlantillaValidacionErrorCatalog.RepositoryError,
            "req-332-5",
            "repo",
            "SELECT * FROM tabla WHERE pwd=123 at C:\\temp\\file.cs");

        Assert.Contains("[sql]", result.message);
        Assert.DoesNotContain("C:\\temp", result.message);
    }

    [Fact]
    public async Task AutocompleteCampoAsync_CampoNoPertenecePlantilla_RetornaFieldNotAllowed()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.AutocompleteCampoAsync(
            new TerceroCampoAutocompleteRequestDto
            {
                IdScript = 794,
                NombreCampo = "NO_EXISTE",
                TextoBuscado = "AC"
            },
            "DA",
            "req-336-field");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.AutocompleteFieldNotAllowed, result.meta?.Status);
        repository.Verify(x => x.SolicitaOpcionesAutocompleteCampoAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task AutocompleteCampoAsync_CampoSinFuente_RetornaNotApplicable()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.AutocompleteCampoAsync(
            new TerceroCampoAutocompleteRequestDto
            {
                IdScript = 794,
                NombreCampo = "NOMBRE",
                TextoBuscado = "AC"
            },
            "DA",
            "req-336-not-applicable");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.AutocompleteNotApplicable, result.meta?.Status);
    }

    [Fact]
    public async Task AutocompleteCampoAsync_CampoAutocomplete_RetornaOpciones()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var metadata = CamposBase();
        metadata.Single(x => x.Nombre_Campo == "NOMBRE").tipo_iteractua_campo = 1;

        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    NombrePlantillaValidacion = "destinatario_externo"
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Data = metadata
            });

        repository.Setup(x => x.SolicitaOpcionesAutocompleteCampoAsync(
                "destinatario_externo",
                "NOMBRE",
                "AC",
                10,
                "DA"))
            .ReturnsAsync(new AppResponse<List<TerceroCampoAutocompleteOptionDto>>
            {
                Success = true,
                Data =
                [
                    new TerceroCampoAutocompleteOptionDto { IdValue = "ACME", TexValue = "ACME" }
                ]
            });

        var service = CrearService(repository, camposR);

        var result = await service.AutocompleteCampoAsync(
            new TerceroCampoAutocompleteRequestDto
            {
                IdScript = 794,
                NombreCampo = "NOMBRE",
                TextoBuscado = "AC"
            },
            "DA",
            "req-336-ok",
            7);

        Assert.True(result.success);
        Assert.Single(result.data);
        Assert.Equal("ACME", result.data[0].TexValue);
    }

    [Fact]
    public async Task CrearAsync_IdScriptInvalido_RetornaErrorValidacion()
    {
        var service = CrearService();

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto { IdScript = 0 },
            "DA",
            "req-333-1");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.CrearValidation, result.meta?.Status);
    }

    [Fact]
    public async Task CrearAsync_CampoNoPermitido_RetornaFieldNotAllowed()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    NombrePlantillaValidacion = "destinatario_externo"
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Data = CamposBase()
            });

        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["NO_EXISTE"] = "x" }
            },
            "DA",
            "req-333-2");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.CrearFieldNotAllowed, result.meta?.Status);
    }

    [Fact]
    public async Task CrearAsync_CuandoVarcharSuperaLongitud_RetornaFieldTypeInvalid()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "123",
                    ["NOMBRE"] = new string('A', 101)
                }
            },
            "DA",
            "req-333-varchar");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.CrearFieldTypeInvalid, result.meta?.Status);
        Assert.Contains("NOMBRE", result.message);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoIntNoEsNumerico_RetornaFieldTypeInvalid()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "abc",
                    ["NOMBRE"] = "ACME",
                    ["EDAD"] = "veinte"
                }
            },
            "DA",
            "req-333-int");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.CrearFieldTypeInvalid, result.meta?.Status);
        Assert.Contains("EDAD", result.message);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoCampoCorreoMarcadoNoTieneFormatoCorreo_RetornaFieldTypeInvalid()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "123",
                    ["NOMBRE"] = "ACME",
                    ["CORREO"] = "correo-invalido"
                }
            },
            "DA",
            "req-333-email");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.CrearFieldTypeInvalid, result.meta?.Status);
        Assert.Contains("CORREO", result.message);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoRepositoryOk_RetornaRowTom()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    NombrePlantillaValidacion = "destinatario_externo"
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Data = CamposBase()
            });

        repository.Setup(x => x.CrearRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .ReturnsAsync(new AppResponse<int> { Success = true, Message = "YES", Data = 10 });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME"
                    }
                }
            });

        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123", ["NOMBRE"] = "ACME" }
            },
            "DA",
            "req-333-3",
            7);

        Assert.True(result.success);
        Assert.Equal(10, result.data.IdRegistro);
        Assert.Equal(10, result.data.RowTom.IdValue);
        Assert.Equal("123 | ACME", result.data.RowTom.TexValue);
    }

    [Fact]
    public async Task CrearAsync_CuandoHomonimiaSinConfirmacion_RetornaRevisionYNoPersiste()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var duplicidadService = new Mock<ITercerosDuplicidadValidacionService>();

        SetupCrearMetadata(repository, camposR);
        duplicidadService.Setup(x => x.EvaluarAsync(
                1,
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                null,
                null,

                "req-359-homonimia"))
            .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Duplicated(
                TercerosPlantillaValidacionErrorCatalog.HomonimiaRequiereRevision,
                BuildHomonimiaDuplicidad()));

        var service = CrearService(repository, camposR, duplicidadService);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "999",
                    ["NOMBRE"] = "EMSA S.A."
                }
            },
            "DA",
            "req-359-homonimia",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.HomonimiaRequiereRevision, result.meta?.Status);
        Assert.NotNull(result.data.Homonimia);
        Assert.Equal("HOMONIMIA_NOMBRE_EMPRESARIAL", result.data.Homonimia?.CodigoRegla);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoHomonimiaConfirmada_PermitePersistir()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var duplicidadService = new Mock<ITercerosDuplicidadValidacionService>();

        SetupCrearMetadata(repository, camposR);
        duplicidadService.Setup(x => x.EvaluarAsync(
                1,
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                null,
                null,

                "req-359-confirmada"))
            .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Duplicated(
                TercerosPlantillaValidacionErrorCatalog.HomonimiaRequiereRevision,
                BuildHomonimiaDuplicidad()));

        repository.Setup(x => x.CrearRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .ReturnsAsync(new AppResponse<int> { Success = true, Message = "YES", Data = 11 });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                11,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data =
                [
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 11,
                        ["IDENTIFICACION"] = "999",
                        ["NOMBRE"] = "EMSA S.A."
                    }
                ]
            });

        var service = CrearService(repository, camposR, duplicidadService);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                ConfirmarHomonimia = true,
                CodigoConfirmacionHomonimia = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                Homonimia = new TerceroHomonimiaConfirmacionDto
                {
                    Confirmada = true,
                    CodigoRegla = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                    CandidatosRevisados = [7]
                },
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "999",
                    ["NOMBRE"] = "EMSA S.A."
                }
            },
            "DA",
            "req-359-confirmada",
            7);

        Assert.True(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.HomonimiaConfirmada, result.meta?.Status);
        Assert.Equal(11, result.data.IdRegistro);
    }

    [Fact]
    public async Task CrearAsync_CuandoHomonimiaConfirmadaSinCandidatos_RetornaConfirmacionInvalidaYNoPersiste()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var duplicidadService = new Mock<ITercerosDuplicidadValidacionService>();

        SetupCrearMetadata(repository, camposR);
        duplicidadService.Setup(x => x.EvaluarAsync(
                1,
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                null,
                null,

                "req-359-confirmada-sin-candidatos"))
            .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Duplicated(
                TercerosPlantillaValidacionErrorCatalog.HomonimiaRequiereRevision,
                BuildHomonimiaDuplicidad()));

        var service = CrearService(repository, camposR, duplicidadService);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                ConfirmarHomonimia = true,
                CodigoConfirmacionHomonimia = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                Homonimia = new TerceroHomonimiaConfirmacionDto
                {
                    Confirmada = true,
                    CodigoRegla = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                    CandidatosRevisados = []
                },
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "999",
                    ["NOMBRE"] = "EMSA S.A."
                }
            },
            "DA",
            "req-359-confirmada-sin-candidatos",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.HomonimiaConfirmacionInvalida, result.meta?.Status);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoHomonimiaConfirmadaConCandidatoNoDetectado_RetornaConfirmacionInvalidaYNoPersiste()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var duplicidadService = new Mock<ITercerosDuplicidadValidacionService>();

        SetupCrearMetadata(repository, camposR);
        duplicidadService.Setup(x => x.EvaluarAsync(
                1,
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                null,
                null,

                "req-359-confirmada-candidato-invalido"))
            .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Duplicated(
                TercerosPlantillaValidacionErrorCatalog.HomonimiaRequiereRevision,
                BuildHomonimiaDuplicidad()));

        var service = CrearService(repository, camposR, duplicidadService);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                ConfirmarHomonimia = true,
                CodigoConfirmacionHomonimia = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                Homonimia = new TerceroHomonimiaConfirmacionDto
                {
                    Confirmada = true,
                    CodigoRegla = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                    CandidatosRevisados = [999]
                },
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "999",
                    ["NOMBRE"] = "EMSA S.A."
                }
            },
            "DA",
            "req-359-confirmada-candidato-invalido",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.HomonimiaConfirmacionInvalida, result.meta?.Status);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoServicioDuplicidadNoEstaDisponible_RetornaErrorYNoPersiste()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);

        var service = CrearService(repository, camposR, includeDuplicidadService: false);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "999",
                    ["NOMBRE"] = "EMSA S.A."
                }
            },
            "DA",
            "req-359-duplicidad-service-missing",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.DuplicidadEvaluacionError, result.meta?.Status);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoDuplicidadFuerteConConfirmacionHomonimia_NoPermitePersistir()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var duplicidadService = new Mock<ITercerosDuplicidadValidacionService>();

        SetupCrearMetadata(repository, camposR);
        duplicidadService.Setup(x => x.EvaluarAsync(
                1,
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                null,
                null,

                "req-359-fuerte"))
            .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Duplicated(
                TercerosPlantillaValidacionErrorCatalog.DuplicidadDetectada,
                BuildDuplicidadFuerte()));

        var service = CrearService(repository, camposR, duplicidadService);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                ConfirmarHomonimia = true,
                CodigoConfirmacionHomonimia = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                Homonimia = new TerceroHomonimiaConfirmacionDto
                {
                    Confirmada = true,
                    CodigoRegla = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                    CandidatosRevisados = [7]
                },
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "123",
                    ["NOMBRE"] = "EMSA S.A."
                }
            },
            "DA",
            "req-359-fuerte",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.DuplicidadDetectada, result.meta?.Status);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoCampoNoVisibleEsObligatorioYNoViene_NoRetornaRequiredField()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR, CamposBaseConObligatorioInvisible());
        repository.Setup(x => x.CrearRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                It.Is<IReadOnlyDictionary<string, object?>>(campos => !campos.ContainsKey("CODIGO_INTERNO")),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .ReturnsAsync(new AppResponse<int> { Success = true, Message = "YES", Data = 10 });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data =
                [
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME"
                    }
                ]
            });

        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "123",
                    ["NOMBRE"] = "ACME"
                }
            },
            "DA",
            "req-349-crear-invisible",
            7);

        Assert.True(result.success);
        Assert.NotEqual(TercerosPlantillaValidacionErrorCatalog.CrearRequiredField, result.meta?.Status);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Once);
    }

    [Fact]
    public async Task CrearAsync_CuandoCampoVisibleEsObligatorioYNoViene_RetornaRequiredField()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(
            new TerceroGuardarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["NOMBRE"] = "ACME" }
            },
            "DA",
            "req-349-crear-visible",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.CrearRequiredField, result.meta?.Status);
        Assert.Equal("req-349-crear-visible", result.meta?.RequestId);
        repository.Verify(x => x.CrearRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CrearAsync_CuandoCamposVienenComoJsonElement_NormalizaAntesDeRepositorio()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);

        IReadOnlyDictionary<string, object?>? camposRecibidos = null;
        repository.Setup(x => x.CrearRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .Callback<string, string, IReadOnlyDictionary<string, object?>, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>, string, string>(
                (_, _, campos, _, _, _) => camposRecibidos = campos)
            .ReturnsAsync(new AppResponse<int> { Success = true, Message = "YES", Data = 10 });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME"
                    }
                }
            });

        using var json = JsonDocument.Parse("""{"IDENTIFICACION":"123","NOMBRE":"ACME"}""");
        var request = new TerceroGuardarRequestDto
        {
            IdScript = 794,
            Campos = json.RootElement.EnumerateObject()
                .ToDictionary(x => x.Name, x => (object?)x.Value.Clone(), StringComparer.OrdinalIgnoreCase)
        };

        var service = CrearService(repository, camposR);

        var result = await service.CrearAsync(request, "DA", "req-333-json", 7);

        Assert.True(result.success);
        Assert.NotNull(camposRecibidos);
        Assert.Equal("123", camposRecibidos!["IDENTIFICACION"]);
        Assert.Equal("ACME", camposRecibidos["NOMBRE"]);
        Assert.IsType<string>(camposRecibidos["IDENTIFICACION"]);
        Assert.IsType<string>(camposRecibidos["NOMBRE"]);
    }

    [Fact]
    public async Task ActualizarAsync_IdRegistroInvalido_RetornaErrorValidacion()
    {
        var service = CrearService();

        var result = await service.ActualizarAsync(
            0,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123" }
            },
            "DA",
            "req-334-id");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EditarValidation, result.meta?.Status);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoRequestIncluyePrimaryKey_RetornaPrimaryKeyChangeForbidden()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["id_Dest_Ext"] = 11, ["IDENTIFICACION"] = "123", ["NOMBRE"] = "ACME" }
            },
            "DA",
            "req-334-pk");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EditarPrimaryKeyChangeForbidden, result.meta?.Status);
        repository.Verify(x => x.ActualizarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoCampoNoPertenecePlantilla_RetornaFieldNotAllowedYNoPersiste()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["CAMPO_NO_EXISTE"] = "x" }
            },
            "DA",
            "req-360-field-not-allowed",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EditarFieldNotAllowed, result.meta?.Status);
        repository.Verify(x => x.ActualizarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoEmailInvalido_UsaValidacionCompartidaYRetornaFieldTypeInvalid()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "123",
                    ["NOMBRE"] = "ACME",
                    ["CORREO"] = "correo-invalido"
                }
            },
            "DA",
            "req-334-email");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EditarFieldTypeInvalid, result.meta?.Status);
        Assert.Contains("CORREO", result.message);
        repository.Verify(x => x.ActualizarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoRegistroNoExiste_RetornaNotFound()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>> { Success = true, Data = new List<object>() });

        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123", ["NOMBRE"] = "ACME" }
            },
            "DA",
            "req-334-not-found");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EditarNotFound, result.meta?.Status);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoPrimaryKeyDuplicada_RetornaDuplicatedPk()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object> { new Dictionary<string, object>(), new Dictionary<string, object>() }
            });

        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123", ["NOMBRE"] = "ACME" }
            },
            "DA",
            "req-334-duplicated-pk");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EditarDuplicatedPk, result.meta?.Status);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoCamposVienenComoJsonElement_NormalizaAntesDeRepositorio()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);

        IReadOnlyDictionary<string, object?>? camposRecibidos = null;
        repository.Setup(x => x.ActualizarRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .Callback<string, string, int, IReadOnlyDictionary<string, object?>, IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>, string, string>(
                (_, _, _, campos, _, _, _) => camposRecibidos = campos)
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME EDITADO"
                    }
                }
            });

        using var json = JsonDocument.Parse("""{"IDENTIFICACION":"123","NOMBRE":"ACME JSON"}""");
        var request = new TerceroActualizarRequestDto
        {
            IdScript = 794,
            Campos = json.RootElement.EnumerateObject()
                .ToDictionary(x => x.Name, x => (object?)x.Value.Clone(), StringComparer.OrdinalIgnoreCase)
        };

        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(10, request, "DA", "req-334-json", 7);

        Assert.True(result.success);
        Assert.NotNull(camposRecibidos);
        Assert.False(camposRecibidos!.ContainsKey("IDENTIFICACION"));
        Assert.Equal("ACME JSON", camposRecibidos["NOMBRE"]);
        Assert.IsType<string>(camposRecibidos["NOMBRE"]);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoRepositoryOk_RetornaRowTomActualizado()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        repository.Setup(x => x.ActualizarRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME EDITADO"
                    }
                }
            });

        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["IDENTIFICACION"] = "123", ["NOMBRE"] = "ACME EDITADO" }
            },
            "DA",
            "req-334-ok",
            7);

        Assert.True(result.success);
        Assert.Equal(10, result.data.IdRegistro);
        Assert.Equal(10, result.data.RowTom.IdValue);
        Assert.Equal("123 | ACME EDITADO", result.data.RowTom.TexValue);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoSoloCorreoCambia_UsaValoresEfectivosYNoMarcaIdentificacion()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var duplicidadService = new Mock<ITercerosDuplicidadValidacionService>();

        SetupEditarMetadataConRegistro(repository, camposR);
        repository.Setup(x => x.ActualizarRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.Is<IReadOnlyDictionary<string, object?>>(campos =>
                    campos.Count == 1 &&
                    campos.ContainsKey("CORREO") &&
                    campos["CORREO"] != null &&
                    string.Equals(campos["CORREO"].ToString(), "nuevo@example.com", StringComparison.OrdinalIgnoreCase)),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data =
                [
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME",
                        ["CORREO"] = "actual@example.com"
                    }
                ]
            });

        duplicidadService.Setup(x => x.EvaluarAsync(
                1,
                "destinatario_externo",
                "id_Dest_Ext",
                It.Is<IReadOnlyDictionary<string, object?>>(campos =>
                    campos.ContainsKey("IDENTIFICACION") &&
                    campos.ContainsKey("CORREO") &&
                    campos["IDENTIFICACION"] != null &&
                    campos["CORREO"] != null &&
                    string.Equals(campos["IDENTIFICACION"].ToString(), "123", StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(campos["CORREO"].ToString(), "nuevo@example.com", StringComparison.OrdinalIgnoreCase)),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                10,
                It.Is<IReadOnlyCollection<string>>(campos =>
                    campos.Count == 1 &&
                    campos.Contains("CORREO", StringComparer.OrdinalIgnoreCase)),
                "req-360-correo-only"))
            .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Ok());

        var service = CrearService(repository, camposR, duplicidadService);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["CORREO"] = "nuevo@example.com" }
            },
            "DA",
            "req-360-correo-only",
            7);

        Assert.True(result.success);
        duplicidadService.VerifyAll();
    }

    [Fact]
    public async Task ActualizarAsync_CuandoHomonimiaConfirmadaSinCandidatos_RetornaConfirmacionInvalidaYNoPersiste()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();
        var duplicidadService = new Mock<ITercerosDuplicidadValidacionService>();

        SetupEditarMetadataConRegistro(repository, camposR);
        duplicidadService.Setup(x => x.EvaluarAsync(
                1,
                "destinatario_externo",
                "id_Dest_Ext",
                It.IsAny<IReadOnlyDictionary<string, object?>>(),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                10,
                It.Is<IReadOnlyCollection<string>>(campos =>
                    campos.Count == 1 &&
                    campos.Contains("NOMBRE", StringComparer.OrdinalIgnoreCase)),
                "req-360-editar-homonimia-sin-candidatos"))
            .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Duplicated(
                TercerosPlantillaValidacionErrorCatalog.HomonimiaRequiereRevision,
                BuildHomonimiaDuplicidad()));

        var service = CrearService(repository, camposR, duplicidadService);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                ConfirmarHomonimia = true,
                CodigoConfirmacionHomonimia = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                Homonimia = new TerceroHomonimiaConfirmacionDto
                {
                    Confirmada = true,
                    CodigoRegla = "HOMONIMIA_NOMBRE_EMPRESARIAL",
                    CandidatosRevisados = []
                },
                Campos = new Dictionary<string, object?> { ["NOMBRE"] = "EMSA S.A." }
            },
            "DA",
            "req-360-editar-homonimia-sin-candidatos",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.HomonimiaConfirmacionInvalida, result.meta?.Status);
        repository.Verify(x => x.ActualizarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoCampoNoVisibleEsObligatorioYNoViene_NoRetornaRequiredField()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR, CamposBaseConObligatorioInvisible());
        repository.Setup(x => x.ActualizarRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.Is<IReadOnlyDictionary<string, object?>>(campos => !campos.ContainsKey("CODIGO_INTERNO")),
                It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                "DA",
                "7"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data =
                [
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME EDITADO"
                    }
                ]
            });

        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?>
                {
                    ["IDENTIFICACION"] = "123",
                    ["NOMBRE"] = "ACME EDITADO"
                }
            },
            "DA",
            "req-349-editar-invisible",
            7);

        Assert.True(result.success);
        Assert.NotEqual(TercerosPlantillaValidacionErrorCatalog.EditarRequiredField, result.meta?.Status);
        repository.Verify(x => x.ActualizarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task ActualizarAsync_CuandoCampoVisibleEsObligatorioYNoViene_RetornaRequiredField()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data =
                [
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "",
                        ["NOMBRE"] = "ACME"
                    }
                ]
            });
        var service = CrearService(repository, camposR);

        var result = await service.ActualizarAsync(
            10,
            new TerceroActualizarRequestDto
            {
                IdScript = 794,
                Campos = new Dictionary<string, object?> { ["NOMBRE"] = "ACME EDITADO" }
            },
            "DA",
            "req-349-editar-visible",
            7);

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EditarRequiredField, result.meta?.Status);
        Assert.Equal("req-349-editar-visible", result.meta?.RequestId);
        repository.Verify(x => x.ActualizarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<IReadOnlyDictionary<string, object?>>(),
            It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
            It.IsAny<string>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EliminarAsync_IdScriptInvalido_RetornaErrorValidacion()
    {
        var service = CrearService();

        var result = await service.EliminarAsync(
            10,
            new TerceroEliminarRequestDto { IdScript = 0 },
            "DA",
            "req-335-invalid");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EliminarValidation, result.meta?.Status);
    }

    [Fact]
    public async Task EliminarAsync_CuandoRegistroNoExiste_RetornaNotFound()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>> { Success = true, Data = new List<object>() });

        var service = CrearService(repository, camposR);

        var result = await service.EliminarAsync(
            10,
            new TerceroEliminarRequestDto { IdScript = 794 },
            "DA",
            "req-335-not-found");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EliminarNotFound, result.meta?.Status);
        repository.Verify(x => x.EliminarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EliminarAsync_CuandoRegistroDuplicado_RetornaDuplicatedPk()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupCrearMetadata(repository, camposR);
        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object> { new Dictionary<string, object>(), new Dictionary<string, object>() }
            });

        var service = CrearService(repository, camposR);

        var result = await service.EliminarAsync(
            10,
            new TerceroEliminarRequestDto { IdScript = 794 },
            "DA",
            "req-335-duplicated");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EliminarDuplicatedPk, result.meta?.Status);
        repository.Verify(x => x.EliminarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EliminarAsync_CuandoRepositoryOk_RetornaRowTomPrevioAlDelete()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        SetupSinRestriccionesLegacy(repository);
        repository.Setup(x => x.EliminarRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Message = "YES", Data = true });

        var service = CrearService(repository, camposR);

        var result = await service.EliminarAsync(
            10,
            new TerceroEliminarRequestDto { IdScript = 794 },
            "DA",
            "req-335-ok",
            7);

        Assert.True(result.success);
        Assert.Equal(10, result.data.IdRegistro);
        Assert.Equal(10, result.data.RowTom.IdValue);
        Assert.Equal("123 | ACME", result.data.RowTom.TexValue);
        repository.Verify(x => x.EliminarRegistroAsync(
            "destinatario_externo",
            "id_Dest_Ext",
            10,
            "DA"), Times.Once);
    }

    [Fact]
    public async Task EliminarAsync_CuandoTieneGuiasEnvio_BloqueaDelete()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        repository.Setup(x => x.TieneGuiasEnvioAsync(10, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Data = true });

        var service = CrearService(repository, camposR);

        var result = await service.EliminarAsync(
            10,
            new TerceroEliminarRequestDto { IdScript = 794 },
            "DA",
            "req-335-guias");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EliminarHasGuiasEnvio, result.meta?.Status);
        repository.Verify(x => x.EliminarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EliminarAsync_CuandoPlantillaRadicacionReferenciaTercero_BloqueaDelete()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        repository.Setup(x => x.TieneGuiasEnvioAsync(10, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Data = false });
        repository.Setup(x => x.SolicitaPlantillasRadicacionConReferenciaAsync(794, 10, "DA"))
            .ReturnsAsync(new AppResponse<List<string>> { Success = true, Data = new List<string> { "ra_plantilla_radicacion" } });

        var service = CrearService(repository, camposR);

        var result = await service.EliminarAsync(
            10,
            new TerceroEliminarRequestDto { IdScript = 794 },
            "DA",
            "req-335-plantilla-ref");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EliminarHasPlantillaReferences, result.meta?.Status);
        Assert.NotNull(result.meta?.Metadata);
        Assert.True(result.meta!.Metadata!.ContainsKey("plantillasRelacionadas"));
        repository.Verify(x => x.EliminarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task EliminarAsync_CuandoExisteRelacionValidacionRadicacion_BloqueaDelete()
    {
        var repository = new Mock<ITercerosPlantillaValidacionRepository>();
        var camposR = new Mock<ICamposPlantillaValidacionR>();

        SetupEditarMetadataConRegistro(repository, camposR);
        repository.Setup(x => x.TieneGuiasEnvioAsync(10, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Data = false });
        repository.Setup(x => x.SolicitaPlantillasRadicacionConReferenciaAsync(794, 10, "DA"))
            .ReturnsAsync(new AppResponse<List<string>> { Success = true, Data = new List<string>() });
        repository.Setup(x => x.ExisteRelacionValidacionRadicacionAsync(1, 10, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Data = true });

        var service = CrearService(repository, camposR);

        var result = await service.EliminarAsync(
            10,
            new TerceroEliminarRequestDto { IdScript = 794 },
            "DA",
            "req-335-radicacion-ref");

        Assert.False(result.success);
        Assert.Equal(TercerosPlantillaValidacionErrorCatalog.EliminarHasRadicacionRelation, result.meta?.Status);
        repository.Verify(x => x.EliminarRegistroAsync(
            It.IsAny<string>(),
            It.IsAny<string>(),
            It.IsAny<int>(),
            It.IsAny<string>()), Times.Never);
    }

    private static TercerosPlantillaValidacionService CrearService(
        Mock<ITercerosPlantillaValidacionRepository>? repository = null,
        Mock<ICamposPlantillaValidacionR>? camposR = null,
        Mock<ITercerosDuplicidadValidacionService>? duplicidadService = null,
        bool includeDuplicidadService = true)
    {
        var effectiveDuplicidadService = duplicidadService;
        if (includeDuplicidadService && effectiveDuplicidadService == null)
        {
            effectiveDuplicidadService = new Mock<ITercerosDuplicidadValidacionService>();
            effectiveDuplicidadService
                .Setup(x => x.EvaluarAsync(
                    It.IsAny<long>(),
                    It.IsAny<string>(),
                    It.IsAny<string>(),
                    It.IsAny<IReadOnlyDictionary<string, object?>>(),
                    It.IsAny<IReadOnlyCollection<CAMPOS_PLANTILLA_VALIDACION_PQR>>(),
                    It.IsAny<string>(),
                    It.IsAny<int?>(),
                    It.IsAny<IReadOnlyCollection<string>?>(),
                    It.IsAny<string>()))
                .ReturnsAsync(TercerosDuplicidadEvaluacionResult.Ok());
        }

        return new TercerosPlantillaValidacionService(
            (repository ?? new Mock<ITercerosPlantillaValidacionRepository>()).Object,
            (camposR ?? new Mock<ICamposPlantillaValidacionR>()).Object,
            NullLogger<TercerosPlantillaValidacionService>.Instance,
            duplicidadValidacionService: includeDuplicidadService ? effectiveDuplicidadService?.Object : null);
    }

    private static void SetupCrearMetadata(
        Mock<ITercerosPlantillaValidacionRepository> repository,
        Mock<ICamposPlantillaValidacionR> camposR,
        List<CAMPOS_PLANTILLA_VALIDACION_PQR>? campos = null)
    {
        repository.Setup(x => x.SolicitaScriptFormularioAsync(794, "DA"))
            .ReturnsAsync(new AppResponse<TerceroScriptFormularioDataDto>
            {
                Success = true,
                Data = new TerceroScriptFormularioDataDto
                {
                    IdScript = 794,
                    IdPlantillaValidacion = 1,
                    NombrePlantillaValidacion = "destinatario_externo"
                }
            });

        camposR.Setup(x => x.SolicitaCamposPlantillaValidacionPqr(794, "DA"))
            .ReturnsAsync(new AppResponse<List<CAMPOS_PLANTILLA_VALIDACION_PQR>>
            {
                Success = true,
                Data = campos ?? CamposBase()
            });
    }

    private static void SetupEditarMetadataConRegistro(
        Mock<ITercerosPlantillaValidacionRepository> repository,
        Mock<ICamposPlantillaValidacionR> camposR,
        List<CAMPOS_PLANTILLA_VALIDACION_PQR>? campos = null)
    {
        SetupCrearMetadata(repository, camposR, campos);

        repository.Setup(x => x.SolicitaValoresRegistroAsync(
                "destinatario_externo",
                "id_Dest_Ext",
                10,
                It.IsAny<IReadOnlyCollection<string>>(),
                "DA"))
            .ReturnsAsync(new AppResponse<List<object>>
            {
                Success = true,
                Data = new List<object>
                {
                    new Dictionary<string, object>
                    {
                        ["id_Dest_Ext"] = 10,
                        ["IDENTIFICACION"] = "123",
                        ["NOMBRE"] = "ACME"
                    }
                }
            });
    }

    private static void SetupSinRestriccionesLegacy(Mock<ITercerosPlantillaValidacionRepository> repository)
    {
        repository.Setup(x => x.TieneGuiasEnvioAsync(10, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Data = false });
        repository.Setup(x => x.SolicitaPlantillasRadicacionConReferenciaAsync(794, 10, "DA"))
            .ReturnsAsync(new AppResponse<List<string>> { Success = true, Data = new List<string>() });
        repository.Setup(x => x.ExisteRelacionValidacionRadicacionAsync(1, 10, "DA"))
            .ReturnsAsync(new AppResponse<bool> { Success = true, Data = false });
    }

    private static TerceroDuplicidadResultadoDto BuildHomonimiaDuplicidad()
    {
        return new TerceroDuplicidadResultadoDto
        {
            CodigoRegla = "HOMONIMIA_NOMBRE_EMPRESARIAL",
            NombreRegla = "Homonimia empresarial por nombre sin sufijo juridico",
            Accion = "PERMITIR_CON_CONFIRMACION",
            Comparador = "EXACTO_NORMALIZADO",
            Campos =
            [
                new TerceroDuplicidadCampoDto
                {
                    NombreCampo = "NOMBRE",
                    Normalizador = "NOMBRE_SIN_SUFIJO_JURIDICO",
                    ValorNormalizado = "EMSA",
                    RequiereUnicoCampo = true
                }
            ],
            Candidatos =
            [
                new TerceroDuplicidadCandidatoDto
                {
                    IdRegistro = 7,
                    Texto = "EMSA",
                    Valores = new Dictionary<string, object?>
                    {
                        ["NOMBRE"] = "EMSA",
                        ["IDENTIFICACION"] = "123"
                    }
                }
            ]
        };
    }

    private static TerceroDuplicidadResultadoDto BuildDuplicidadFuerte()
    {
        return new TerceroDuplicidadResultadoDto
        {
            CodigoRegla = "UNQ_DOCUMENTO",
            NombreRegla = "Documento unico normalizado",
            Accion = "BLOQUEAR",
            Comparador = "EXACTO_NORMALIZADO",
            Campos =
            [
                new TerceroDuplicidadCampoDto
                {
                    NombreCampo = "IDENTIFICACION",
                    Normalizador = "DOCUMENTO_COLOMBIA",
                    ValorNormalizado = "123",
                    RequiereUnicoCampo = true
                }
            ],
            Candidatos =
            [
                new TerceroDuplicidadCandidatoDto
                {
                    IdRegistro = 7,
                    Texto = "EMSA | 123",
                    Valores = new Dictionary<string, object?>
                    {
                        ["NOMBRE"] = "EMSA",
                        ["IDENTIFICACION"] = "123"
                    }
                }
            ]
        };
    }

    private static List<CAMPOS_PLANTILLA_VALIDACION_PQR> CamposBase()
    {
        return new List<CAMPOS_PLANTILLA_VALIDACION_PQR>
        {
            new()
            {
                Nombre_Campo = "id_Dest_Ext",
                Aleas_Campo_pqr = "Id",
                Tipo_Campo = "int",
                Orden_Campos = 1,
                Visible_Campo = 0,
                IDENTI_CAMPO = 1
            },
            new()
            {
                Nombre_Campo = "IDENTIFICACION",
                Aleas_Campo_pqr = "Identificacion",
                Tipo_Campo = "VARCHAR(100)",
                Orden_Campos = 2,
                Visible_Campo = 1,
                Obligatorio_Campo = 1,
                Campo_Iidenti_pqr = 1
            },
            new()
            {
                Nombre_Campo = "NOMBRE",
                Aleas_Campo_pqr = "Nombre",
                Tipo_Campo = "VARCHAR(100)",
                Orden_Campos = 3,
                Visible_Campo = 1,
                Campo_nombre_pqr = 1
            },
            new()
            {
                Nombre_Campo = "EDAD",
                Aleas_Campo_pqr = "Edad",
                Tipo_Campo = "INT",
                Orden_Campos = 4,
                Visible_Campo = 1
            },
            new()
            {
                Nombre_Campo = "CORREO",
                Aleas_Campo_pqr = "Correo",
                Tipo_Campo = "VARCHAR(250)",
                Orden_Campos = 5,
                Visible_Campo = 1,
                Campo_correo_electrnico_pqr = 1
            }
        };
    }

    private static List<CAMPOS_PLANTILLA_VALIDACION_PQR> CamposBaseConObligatorioInvisible()
    {
        var campos = CamposBase();
        campos.Add(new CAMPOS_PLANTILLA_VALIDACION_PQR
        {
            Nombre_Campo = "CODIGO_INTERNO",
            Aleas_Campo_pqr = "Codigo interno",
            Tipo_Campo = "VARCHAR(50)",
            Orden_Campos = 6,
            Visible_Campo = 0,
            Obligatorio_Campo = 1,
            IDENTI_CAMPO = 0
        });

        return campos;
    }
}

