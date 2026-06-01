using Microsoft.Extensions.Logging;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Observability;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageStageTimerTests
    {
        [Fact]
        public async Task MeasureAsync_ShouldReturnOriginalResult_AndLogDuration()
        {
            var logger = new CaptureLogger();
            var context = new StoragePerfContext
            {
                RequestId = "req-1",
                NombreGabinete = "contabil",
                UsuarioId = 169,
                IdExpediente = 575
            };

            var result = await StorageStageTimer.MeasureAsync(
                logger,
                "usecase.total",
                context,
                () => Task.FromResult("ok"));

            Assert.Equal("ok", result);
            Assert.Contains(logger.Messages, x =>
                x.Level == LogLevel.Information
                && x.Message.Contains("StoragePerf", StringComparison.Ordinal)
                && x.Message.Contains("usecase.total", StringComparison.Ordinal)
                && x.Message.Contains("durationMs", StringComparison.Ordinal));
        }

        [Fact]
        public async Task MeasureAsync_ShouldLogError_AndRethrowOriginalException()
        {
            var logger = new CaptureLogger();
            var expected = new InvalidOperationException("controlled failure");

            var actual = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                StorageStageTimer.MeasureAsync<string>(
                    logger,
                    "transaction.commit",
                    new StoragePerfContext { RequestId = "req-err" },
                    () => throw expected));

            Assert.Same(expected, actual);
            Assert.Contains(logger.Messages, x =>
                x.Level == LogLevel.Error
                && x.Message.Contains("StoragePerfError", StringComparison.Ordinal)
                && x.Message.Contains("transaction.commit", StringComparison.Ordinal));
        }

        private sealed class CaptureLogger : ILogger
        {
            public List<CapturedLog> Messages { get; } = new();

            public IDisposable BeginScope<TState>(TState state) where TState : notnull
            {
                return NullScope.Instance;
            }

            public bool IsEnabled(LogLevel logLevel)
            {
                return true;
            }

            public void Log<TState>(
                LogLevel logLevel,
                EventId eventId,
                TState state,
                Exception? exception,
                Func<TState, Exception?, string> formatter)
            {
                Messages.Add(new CapturedLog(logLevel, formatter(state, exception)));
            }
        }

        private sealed record CapturedLog(LogLevel Level, string Message);

        private sealed class NullScope : IDisposable
        {
            public static readonly NullScope Instance = new();

            public void Dispose()
            {
            }
        }
    }
}
