using Microsoft.Extensions.Logging;
using MiApp.Models.Models.GestorDocumental.EliminarDocumento;
using MiApp.Services.Service.GestorDocumental.EliminarDocumento.Restriction;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public class StorageDeleteRestrictionPipelineTests
    {
        [Fact]
        public async Task ShouldReturnRuntimeInvalid_WhenContextIsNull()
        {
            var pipeline = BuildPipeline([]);
            var result = await pipeline.EvaluateAsync(null!);

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_RUNTIME_INVALID");
        }

        [Fact]
        public async Task ShouldEvaluateRulesInOrder_AndAggregateErrors()
        {
            var order = new List<int>();
            var pipeline = BuildPipeline(
            [
                new SpyRule(30, "R30", order),
                new SpyRule(10, "R10", order, blockCode: "DELETE_WORKFLOW_BLOCKED"),
                new SpyRule(20, "R20", order, blockCode: "DELETE_EXPEDIENTE_BLOCKED")
            ]);

            var result = await pipeline.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                UsuarioId = 20,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.False(result.CanDelete);
            Assert.Equal([10, 20, 30], order);
            Assert.Equal(2, result.Errors.Count);
        }

        [Fact]
        public async Task ShouldMapRuleExceptionToControlledError()
        {
            var pipeline = BuildPipeline(
            [
                new ThrowingRule()
            ]);

            var result = await pipeline.EvaluateAsync(new StorageDeleteRestrictionContext
            {
                IdAlmacen = 10,
                NombreGabinete = "GAB1",
                SourceModule = "GD_PRODUCCION",
                UsuarioId = 20,
                DefaultDbAlias = "DA",
                RequestId = "req-1"
            });

            Assert.False(result.CanDelete);
            Assert.Contains(result.Errors, e => e.Code == "DELETE_RULE_EXECUTION_FAILED");
        }

        private static StorageDeleteRestrictionPipeline BuildPipeline(IEnumerable<IStorageDeleteRestriction> rules)
        {
            return new StorageDeleteRestrictionPipeline(
                rules,
                LoggerFactory.Create(_ => { }).CreateLogger<StorageDeleteRestrictionPipeline>());
        }

        private sealed class SpyRule : IStorageDeleteRestriction
        {
            private readonly List<int> _order;
            private readonly string? _blockCode;

            public SpyRule(int order, string code, List<int> callOrder, string? blockCode = null)
            {
                Order = order;
                Code = code;
                _order = callOrder;
                _blockCode = blockCode;
            }

            public int Order { get; }
            public string Code { get; }

            public Task<StorageDeleteRestrictionResult> EvaluateAsync(
                StorageDeleteRestrictionContext context,
                CancellationToken cancellationToken = default)
            {
                _order.Add(Order);
                if (_blockCode != null)
                {
                    return Task.FromResult(StorageDeleteRestrictionResult.Block(
                    [
                        new StorageDeleteRestrictionError
                        {
                            Code = _blockCode,
                            Message = "blocked"
                        }
                    ]));
                }

                return Task.FromResult(StorageDeleteRestrictionResult.Allow());
            }
        }

        private sealed class ThrowingRule : IStorageDeleteRestriction
        {
            public int Order => 10;
            public string Code => "THROW_RULE";

            public Task<StorageDeleteRestrictionResult> EvaluateAsync(
                StorageDeleteRestrictionContext context,
                CancellationToken cancellationToken = default)
            {
                throw new InvalidOperationException("boom");
            }
        }
    }
}
