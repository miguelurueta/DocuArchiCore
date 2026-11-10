using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Physical;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Metadata;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Inventario;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Expediente;
using System.Linq;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Input;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.AnexosRespuesta;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Compensation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Core;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.DiskQuota;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Gabinete;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Identity;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.IndiceElectronico;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Naming;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Options;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Preindex;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Validation;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Workflow;
using MiApp.Models.Models.GestorDocumental.AlmacenamientoDocumental.Xml;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Errors;
using MiApp.Services.Service.GestorDocumental.AlmacenamientoDocumental.Validation;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageAnexoRespuestaValidatorTests
    {
        private readonly StorageAnexoRespuestaValidator _validator = new(new StorageAnexoRespuestaErrorFactory());

        [Fact]
        public void ValidatePayload_ShouldReturnNoErrors_WhenAnexoIsNull()
        {
            var errors = _validator.ValidatePayload(null, 11, "Contabil", "doc.pdf");

            Assert.Empty(errors);
        }

        [Fact]
        public void ValidatePayload_ShouldRejectInvalidRequiredFields()
        {
            var errors = _validator.ValidatePayload(
                new StorageAnexoRespuestaInputModel { IdRespuestaRadicado = 0, NombreArchivo = "doc.pdf" },
                idAlmacen: 0,
                nombreGabinete: "",
                nombreArchivo: "");

            Assert.Equal(4, errors.Count);
            Assert.All(errors, x => Assert.Equal(StorageAnexoRespuestaErrorCatalog.Invalid, x.Code));
        }

        [Fact]
        public void ValidatePayload_ShouldRejectGabineteLongerThanSourceOfTruth()
        {
            var errors = _validator.ValidatePayload(
                new StorageAnexoRespuestaInputModel { IdRespuestaRadicado = 1, NombreArchivo = "doc.pdf" },
                idAlmacen: 11,
                nombreGabinete: "GABINETE_123",
                nombreArchivo: "doc.pdf");

            var error = Assert.Single(errors);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Invalid, error.Code);
            Assert.Contains("nombreGabinete", error.Message);
        }

        [Fact]
        public void ValidatePayload_ShouldRejectPathCharactersInFrontendFilename()
        {
            var errors = _validator.ValidatePayload(
                new StorageAnexoRespuestaInputModel { IdRespuestaRadicado = 1, NombreArchivo = @"folder\doc.pdf" },
                idAlmacen: 11,
                nombreGabinete: "Contabil",
                nombreArchivo: @"folder\doc.pdf");

            var error = Assert.Single(errors);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Invalid, error.Code);
            Assert.Contains("nombreArchivo", error.Message);
        }

        [Fact]
        public void ValidatePayload_ShouldNotRejectFilenameOnlyBecauseItExceeds120Characters()
        {
            var longName = new string('a', 121) + ".pdf";

            var errors = _validator.ValidatePayload(
                new StorageAnexoRespuestaInputModel { IdRespuestaRadicado = 1, NombreArchivo = longName },
                idAlmacen: 11,
                nombreGabinete: "Contabil",
                nombreArchivo: longName);

            Assert.Empty(errors);
        }

        [Fact]
        public void ValidateParent_ShouldReturnNotFound_WhenParentIsNull()
        {
            var error = _validator.ValidateParent(null);

            Assert.NotNull(error);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.NotFound, error!.Code);
        }

        [Theory]
        [InlineData(0, null)]
        [InlineData(0, 0)]
        [InlineData(0, 7)]
        [InlineData(null, null)]
        [InlineData(null, 0)]
        [InlineData(null, 7)]
        [InlineData(1, null)]
        [InlineData(1, 0)]
        [InlineData(1, 7)]
        public void ValidarPadre_DebeAdmitirPreparacionYConservarEstadosCompatibles(
            int? estadoRespuesta, int? estadoAprobacion)
        {
            var parent = new StorageAnexoRespuestaParentValidationRow
            {
                IdRespuestaRadicado = 55,
                EstadoRespuesta = estadoRespuesta,
                EstadoAprobacion = estadoAprobacion
            };

            Assert.Null(_validator.ValidateParent(parent));
            Assert.Equal(estadoRespuesta, parent.EstadoRespuesta);
            Assert.Equal(estadoAprobacion, parent.EstadoAprobacion);
        }

        [Theory]
        [InlineData(-1, null)]
        [InlineData(-1, 0)]
        [InlineData(-1, 7)]
        [InlineData(null, -1)]
        [InlineData(0, -1)]
        [InlineData(1, -1)]
        public void ValidarPadre_DebeConservarRechazosPorRestriccionesIndependientes(
            int? estadoRespuesta, int? estadoAprobacion)
        {
            var error = _validator.ValidateParent(new StorageAnexoRespuestaParentValidationRow
            {
                IdRespuestaRadicado = 55,
                EstadoRespuesta = estadoRespuesta,
                EstadoAprobacion = estadoAprobacion
            });

            Assert.NotNull(error);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Inactive, error.Code);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(1)]
        public void ValidarPadre_DebeDescribirLaAprobacionRestrictivaSinAtribuirInactividad(int? estadoRespuesta)
        {
            var error = _validator.ValidateParent(new StorageAnexoRespuestaParentValidationRow
            {
                IdRespuestaRadicado = 55,
                EstadoRespuesta = estadoRespuesta,
                EstadoAprobacion = -1,
                Radicado = "DATO-DOCUMENTAL-SINTETICO"
            });

            Assert.NotNull(error);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Inactive, error.Code);
            Assert.Contains("estado de aprobacion que no permite anexos", error.Message);
            Assert.DoesNotContain("inactiva", error.Message);
            Assert.DoesNotContain("anulada", error.Message);
            Assert.DoesNotContain("DATO-DOCUMENTAL-SINTETICO", error.Message);
        }

        [Theory]
        [InlineData(null)]
        [InlineData(0)]
        [InlineData(7)]
        public void ValidarPadre_DebeDescribirEstadoNegativoSinInferirAnulacion(int? estadoAprobacion)
        {
            var error = _validator.ValidateParent(new StorageAnexoRespuestaParentValidationRow
            {
                IdRespuestaRadicado = 55,
                EstadoRespuesta = -1,
                EstadoAprobacion = estadoAprobacion
            });

            Assert.NotNull(error);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Inactive, error.Code);
            Assert.Contains("El estado de la respuesta asociada no permite adjuntar documentos.", error.Message);
            Assert.DoesNotContain("anulada", error.Message);
        }

        [Theory]
        [InlineData(0, 1, 1)]
        [InlineData(-1, 1, 1)]
        [InlineData(1, -1, 1)]
        [InlineData(1, 1, -1)]
        public void ValidateParent_ShouldReturnInactive_WhenParentStateIsNotEligible(
            long idRespuestaRadicado,
            int estadoRespuesta,
            int estadoAprobacion)
        {
            var error = _validator.ValidateParent(new StorageAnexoRespuestaParentValidationRow
            {
                IdRespuestaRadicado = idRespuestaRadicado,
                EstadoRespuesta = estadoRespuesta,
                EstadoAprobacion = estadoAprobacion
            });

            Assert.NotNull(error);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Inactive, error!.Code);
        }

        [Fact]
        public void ValidateParent_ShouldAcceptEligibleParent()
        {
            var error = _validator.ValidateParent(new StorageAnexoRespuestaParentValidationRow
            {
                IdRespuestaRadicado = 55,
                EstadoRespuesta = 1,
                EstadoAprobacion = 0
            });

            Assert.Null(error);
        }

        [Fact]
        public void ValidateSourceOfTruth_ShouldAcceptExpectedTableShape()
        {
            var errors = _validator.ValidateSourceOfTruth(ExpectedColumns());

            Assert.Empty(errors);
        }

        [Fact]
        public void ValidateSourceOfTruth_ShouldRejectMismatchedNombreArchivoLength()
        {
            var columns = ExpectedColumns().ToList();
            columns[^1] = new StorageAnexoRespuestaSchemaColumnRow
            {
                ColumnName = "nombre_archivo",
                DataType = "varchar",
                IsNullable = "NO",
                CharacterMaximumLength = 255
            };

            var errors = _validator.ValidateSourceOfTruth(columns);

            var error = Assert.Single(errors);
            Assert.Equal(StorageAnexoRespuestaErrorCatalog.Invalid, error.Code);
            Assert.Contains("nombre_archivo", error.Message);
        }

        private static StorageAnexoRespuestaSchemaColumnRow[] ExpectedColumns()
        {
            return
            [
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "id_anexo_respuesta", DataType = "int", IsNullable = "NO", ColumnKey = "PRI" },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "ra_respuesta_radicado_ID_RESPUESTA_RADICADO", DataType = "int", IsNullable = "NO" },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "id_imagen_gabinete", DataType = "int", IsNullable = "NO" },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "nombre_gabinete", DataType = "varchar", IsNullable = "NO", CharacterMaximumLength = 10 },
                new StorageAnexoRespuestaSchemaColumnRow { ColumnName = "nombre_archivo", DataType = "varchar", IsNullable = "NO", CharacterMaximumLength = 120 }
            ];
        }
    }
}
