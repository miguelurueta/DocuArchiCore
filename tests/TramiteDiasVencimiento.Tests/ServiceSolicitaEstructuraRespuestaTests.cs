using MiApp.DTOs.DTOs.Utilidades;
using MiApp.DTOs.DTOs.Workflow.RutaTrabajo;
using MiApp.Models.Models.GestionCorrespondencia.Core;
using MiApp.Repository.Repositorio.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Services.Service.GestionCorrespondencia.GestionRespuesta.Core;
using MiApp.Services.Service.Workflow.RutaTrabajo;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests;

public sealed class ServiceSolicitaEstructuraRespuestaTests
{
    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoAliasEsVacio_RetornaValidacion()
    {
        var repository = new Mock<ISolicitaEstructuraRespuestaIdTareaRepository>();
        var workflow = new Mock<ISolicitaGabineteRadicadoWorkflowService>();
        var logger = new Mock<ILogger<ServiceSolicitaEstructuraRespuesta>>();
        var service = new ServiceSolicitaEstructuraRespuesta(repository.Object, workflow.Object, logger.Object);

        var result = await service.SolicitaEstructuraRespuestaIdTareaAsync(1, " ");

        Assert.False(result.success);
        Assert.Equal("DefaultDbAlias requerido", result.message);
        Assert.NotNull(result.data);
        Assert.Empty(result.data);
        repository.Verify(r => r.SolicitaEstructuraRespuestaIdTareaAsync(It.IsAny<long>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoRepositorioRetornaError_PropagaBadRequest()
    {
        var repository = new Mock<ISolicitaEstructuraRespuestaIdTareaRepository>();
        repository.Setup(r => r.SolicitaEstructuraRespuestaIdTareaAsync(1, "WF"))
            .ReturnsAsync(new AppResponses<List<RaRespuestaRadicado>>
            {
                success = false,
                message = "Error",
                data = [],
                errors = []
            });

        var workflow = new Mock<ISolicitaGabineteRadicadoWorkflowService>();
        var logger = new Mock<ILogger<ServiceSolicitaEstructuraRespuesta>>();
        var service = new ServiceSolicitaEstructuraRespuesta(repository.Object, workflow.Object, logger.Object);
        var result = await service.SolicitaEstructuraRespuestaIdTareaAsync(1, "WF");

        Assert.False(result.success);
        Assert.Equal("Error", result.message);
    }

    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoPrimariaVaciaYFallbackSinRadicado_RetornaSinResultados()
    {
        var repository = new Mock<ISolicitaEstructuraRespuestaIdTareaRepository>();
        repository.Setup(r => r.SolicitaEstructuraRespuestaIdTareaAsync(10, "WF"))
            .ReturnsAsync(new AppResponses<List<RaRespuestaRadicado>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                errors = []
            });

        var workflow = new Mock<ISolicitaGabineteRadicadoWorkflowService>();
        workflow
            .Setup(w => w.SolicitaPorIdTareaWorkflowAsync(10, "WF", "WF"))
            .ReturnsAsync(new AppResponses<RadicadoGabineteWorkflowDto>
            {
                success = true,
                message = "YES",
                data = new RadicadoGabineteWorkflowDto
                {
                    EstadoExistenciaRadicado = "NO"
                },
                errors = []
            });

        var logger = new Mock<ILogger<ServiceSolicitaEstructuraRespuesta>>();
        var service = new ServiceSolicitaEstructuraRespuesta(repository.Object, workflow.Object, logger.Object);

        var result = await service.SolicitaEstructuraRespuestaIdTareaAsync(10, "WF");

        Assert.True(result.success);
        Assert.Equal("Sin resultados", result.message);
        Assert.Empty(result.data);
        repository.Verify(r => r.ActualizaIdTareaWfPorRadicadoAsync(It.IsAny<long>(), It.IsAny<string>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoFallbackSincronizaYReconsulta_RetornaDatos()
    {
        var repository = new Mock<ISolicitaEstructuraRespuestaIdTareaRepository>();
        repository.SetupSequence(r => r.SolicitaEstructuraRespuestaIdTareaAsync(99, "WF"))
            .ReturnsAsync(new AppResponses<List<RaRespuestaRadicado>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                errors = []
            })
            .ReturnsAsync(new AppResponses<List<RaRespuestaRadicado>>
            {
                success = true,
                message = "YES",
                data =
                [
                    new RaRespuestaRadicado
                    {
                        IdRespuestaRadicado = 1,
                        IdTareaWf = 99,
                        TipoRespuesta = "Sin decisión",
                        TipoRadicado = "NO DEFINIDO"
                    }
                ],
                errors = []
            });

        repository
            .Setup(r => r.ActualizaIdTareaWfPorRadicadoAsync(99, "RAD-99", "WF"))
            .ReturnsAsync(new UpdateIdTareaWfResult
            {
                Success = true,
                RowsAffected = 1
            });

        var workflow = new Mock<ISolicitaGabineteRadicadoWorkflowService>();
        workflow
            .Setup(w => w.SolicitaPorIdTareaWorkflowAsync(99, "WF", "WF"))
            .ReturnsAsync(new AppResponses<RadicadoGabineteWorkflowDto>
            {
                success = true,
                message = "YES",
                data = new RadicadoGabineteWorkflowDto
                {
                    EstadoExistenciaRadicado = "YES",
                    Radicado = "RAD-99"
                },
                errors = []
            });

        var logger = new Mock<ILogger<ServiceSolicitaEstructuraRespuesta>>();
        var service = new ServiceSolicitaEstructuraRespuesta(repository.Object, workflow.Object, logger.Object);

        var result = await service.SolicitaEstructuraRespuestaIdTareaAsync(99, "WF");

        Assert.True(result.success);
        Assert.Equal("YES", result.message);
        Assert.Single(result.data);
        Assert.Equal(99, result.data[0].IdTareaWf);
    }

    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoFallbackActualizaCeroFilas_NoReconsulta()
    {
        var repository = new Mock<ISolicitaEstructuraRespuestaIdTareaRepository>();
        repository.Setup(r => r.SolicitaEstructuraRespuestaIdTareaAsync(55, "WF"))
            .ReturnsAsync(new AppResponses<List<RaRespuestaRadicado>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                errors = []
            });

        repository
            .Setup(r => r.ActualizaIdTareaWfPorRadicadoAsync(55, "RAD-55", "WF"))
            .ReturnsAsync(new UpdateIdTareaWfResult
            {
                Success = true,
                RowsAffected = 0
            });

        var workflow = new Mock<ISolicitaGabineteRadicadoWorkflowService>();
        workflow
            .Setup(w => w.SolicitaPorIdTareaWorkflowAsync(55, "WF", "WF"))
            .ReturnsAsync(new AppResponses<RadicadoGabineteWorkflowDto>
            {
                success = true,
                message = "YES",
                data = new RadicadoGabineteWorkflowDto
                {
                    EstadoExistenciaRadicado = "YES",
                    Radicado = "RAD-55"
                },
                errors = []
            });

        var logger = new Mock<ILogger<ServiceSolicitaEstructuraRespuesta>>();
        var service = new ServiceSolicitaEstructuraRespuesta(repository.Object, workflow.Object, logger.Object);

        var result = await service.SolicitaEstructuraRespuestaIdTareaAsync(55, "WF");

        Assert.True(result.success);
        Assert.Equal("Sin resultados", result.message);
        Assert.Empty(result.data);
        repository.Verify(r => r.SolicitaEstructuraRespuestaIdTareaAsync(55, "WF"), Times.Once);
    }

    [Fact]
    public async Task SolicitaEstructuraRespuestaIdTareaAsync_CuandoWorkflowLanzaExcepcion_RetornaErrorControlado()
    {
        var repository = new Mock<ISolicitaEstructuraRespuestaIdTareaRepository>();
        repository.Setup(r => r.SolicitaEstructuraRespuestaIdTareaAsync(77, "WF"))
            .ReturnsAsync(new AppResponses<List<RaRespuestaRadicado>>
            {
                success = true,
                message = "Sin resultados",
                data = [],
                errors = []
            });

        var workflow = new Mock<ISolicitaGabineteRadicadoWorkflowService>();
        workflow
            .Setup(w => w.SolicitaPorIdTareaWorkflowAsync(77, "WF", "WF"))
            .ThrowsAsync(new InvalidOperationException("workflow error"));

        var logger = new Mock<ILogger<ServiceSolicitaEstructuraRespuesta>>();
        var service = new ServiceSolicitaEstructuraRespuesta(repository.Object, workflow.Object, logger.Object);

        var result = await service.SolicitaEstructuraRespuestaIdTareaAsync(77, "WF");

        Assert.False(result.success);
        Assert.Equal("Error al ejecutar SolicitaEstructuraRespuestaIdTarea", result.message);
        Assert.NotEmpty(result.errors);
    }
}
