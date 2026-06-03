using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Exceptions;
using MiApp.Models.Models.GestorDocumental.Common.Audit;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.Common.Audit;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class LogDocuarchiRepositoryTests
    {
        [Theory]
        [InlineData("Workflow", "WORKFLOW")]
        [InlineData("DA_CONSULTA_LIBRE", "DOCUARCHI")]
        [InlineData("GD_PRODUCCION", "PRODUCCION")]
        [InlineData("RADICACIÓN", "RADICACION")]
        [InlineData(null, "DOCUARCHI")]
        public async Task InsertAsync_ShouldPersistOfficialModuloRegistro(string? moduloRegistro, string expected)
        {
            var engine = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;

            engine.Setup(x => x.InsertDynamicWithValidationAsync(
                    It.IsAny<QueryOptions>(),
                    It.IsAny<string>(),
                    false,
                    It.IsAny<string>()))
                .Callback<QueryOptions, string, bool, string>((q, _, _, _) => captured = q)
                .ReturnsAsync(new QueryResult<int>
                {
                    Success = true,
                    TotalRecords = 1,
                    Data = [1]
                });

            var repo = new LogDocuarchiRepository(engine.Object);
            var rows = await repo.InsertAsync(BuildEntry(moduloRegistro), "DA");

            Assert.Equal(1, rows);
            Assert.NotNull(captured);
            Assert.Equal(expected, captured!.ReglasValidacionCampo["MODULO_REGISTRO"]);
        }

        [Fact]
        public async Task InsertAsync_ShouldRejectExplicitInvalidModuloRegistro()
        {
            var repo = new LogDocuarchiRepository(Mock.Of<IDapperCrudEngine>());

            var ex = await Assert.ThrowsAsync<StorageTransactionException>(() =>
                repo.InsertAsync(BuildEntry("INVALIDO"), "DA"));

            Assert.Contains("ModuloRegistro invalido", ex.Message);
        }

        private static LogDocuarchiEntryModel BuildEntry(string? moduloRegistro)
        {
            return new LogDocuarchiEntryModel
            {
                IdTran = 10,
                DescOp = "Eliminar",
                UserOper = "LUZ.AGUILERA",
                DateTrans = DateTime.UtcNow.Date,
                RutDocu = "1/1/10",
                ModuloRegistro = moduloRegistro ?? string.Empty,
                Gabinete = "CONTABIL",
                Campos = "ID=10",
                IpTrans = "127.0.0.1",
                HoraRegistro = "10:00:00"
            };
        }
    }
}
