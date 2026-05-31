using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Repository.DataAccess;
using MiApp.Repository.Repositorio.GestorDocumental.AlmacenamientoDocumental.StorageRoute;
using Moq;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageRouteRepositoryTests
    {
        [Fact]
        public async Task GetRouteAsync_ShouldQuerySystem1Rut_WithLegacyFilters()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;

            dapper.Setup(x => x.GetAllAsync<StorageRouteModel>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured = o)
                .ReturnsAsync(new QueryResult<StorageRouteModel>
                {
                    Success = true,
                    Data = new[]
                    {
                        new StorageRouteModel
                        {
                            NombreGabinete = "gab",
                            RutaAlmacenamiento = @"D:\root"
                        }
                    },
                    ErrorMessage = "YES"
                });

            var repo = new StorageRouteRepository(dapper.Object);
            var route = await repo.GetRouteAsync("gab", "da");

            Assert.NotNull(route);
            Assert.NotNull(captured);
            Assert.Equal("system1rut", captured!.TableName);
            Assert.Equal("da", captured.DefaultAlias);
            Assert.Equal("gab", captured.Filters["gabinete"]);
            Assert.Equal(1, captured.Filters["tipo_rut"]);
            Assert.Equal(1, captured.Filters["est_rut"]);
            Assert.Equal(1, captured.Limit);
            Assert.Equal("orden_rut", captured.OrderByFields[0].Column);
            Assert.Equal("ASC", captured.OrderByFields[0].Direction);
            Assert.Equal("IDRUT", captured.OrderByFields[1].Column);
            Assert.Equal("ASC", captured.OrderByFields[1].Direction);
        }

        [Fact]
        public async Task GetRoutesAsync_ShouldQuerySystem1Rut_WithOrderedActiveRoutes()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            QueryOptions? captured = null;

            dapper.Setup(x => x.GetAllAsync<StorageRouteModel>(It.IsAny<QueryOptions>()))
                .Callback<QueryOptions>(o => captured = o)
                .ReturnsAsync(new QueryResult<StorageRouteModel>
                {
                    Success = true,
                    Data = new[]
                    {
                        new StorageRouteModel
                        {
                            NombreGabinete = "gab",
                            RutaAlmacenamiento = @"D:\root1",
                            OrdenRuta = 1,
                            IdRuta = 10
                        },
                        new StorageRouteModel
                        {
                            NombreGabinete = "gab",
                            RutaAlmacenamiento = @"D:\root2",
                            OrdenRuta = 2,
                            IdRuta = 11
                        }
                    },
                    ErrorMessage = "YES"
                });

            var repo = new StorageRouteRepository(dapper.Object);
            var routes = await repo.GetRoutesAsync("gab", "da");

            Assert.Equal(2, routes.Count);
            Assert.NotNull(captured);
            Assert.Equal("system1rut", captured!.TableName);
            Assert.Equal("da", captured.DefaultAlias);
            Assert.Equal("gab", captured.Filters["gabinete"]);
            Assert.Equal(1, captured.Filters["tipo_rut"]);
            Assert.Equal(1, captured.Filters["est_rut"]);
            Assert.Null(captured.Limit);
            Assert.Contains("orden_rut AS OrdenRuta", captured.Columns);
            Assert.Contains("IDRUT AS IdRuta", captured.Columns);
            Assert.Equal("orden_rut", captured.OrderByFields[0].Column);
            Assert.Equal("ASC", captured.OrderByFields[0].Direction);
            Assert.Equal("IDRUT", captured.OrderByFields[1].Column);
            Assert.Equal("ASC", captured.OrderByFields[1].Direction);
        }

        [Fact]
        public async Task GetRouteAsync_ShouldReturnNull_WhenNoRows()
        {
            var dapper = new Mock<IDapperCrudEngine>();
            dapper.Setup(x => x.GetAllAsync<StorageRouteModel>(It.IsAny<QueryOptions>()))
                .ReturnsAsync(new QueryResult<StorageRouteModel>
                {
                    Success = true,
                    Data = Array.Empty<StorageRouteModel>(),
                    ErrorMessage = "YES"
                });

            var repo = new StorageRouteRepository(dapper.Object);
            var route = await repo.GetRouteAsync("gab", "da");

            Assert.Null(route);
        }
    }
}
