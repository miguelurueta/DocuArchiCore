using System.Collections.Generic;
using MiApp.DTOs.DTOs.GestorDocumental.AlmacenamientoDocumental;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class StorageAnexoRespuestaContractTests
    {
        [Fact]
        public void AlmacenarDocumentoRequest_ShouldAllowNullAnexoRespuesta()
        {
            var request = BuildRequest(anexoRespuesta: null);

            Assert.Null(request.AnexoRespuesta);
            Assert.Equal("Contabil", request.NombreGabinete);
            Assert.Single(request.Documentos);
        }

        [Fact]
        public void AlmacenarDocumentoRequest_ShouldCarryFullAnexoRespuestaMetadata()
        {
            var anexo = new AnexoRespuestaStorageDto
            {
                IdRespuestaRadicado = 123,
                NombreArchivo = "respuesta-usuario.pdf",
                TipoAdjunto = "respuesta",
                Observacion = "metadata funcional no persistente"
            };

            var request = BuildRequest(anexo);

            Assert.NotNull(request.AnexoRespuesta);
            Assert.Equal(123, request.AnexoRespuesta!.IdRespuestaRadicado);
            Assert.Equal("respuesta-usuario.pdf", request.AnexoRespuesta.NombreArchivo);
            Assert.Equal("respuesta", request.AnexoRespuesta.TipoAdjunto);
            Assert.Equal("metadata funcional no persistente", request.AnexoRespuesta.Observacion);
        }

        [Fact]
        public void AlmacenarDocumentoRequest_ShouldCarryPartialAnexoRespuesta_ForRuntimeValidation()
        {
            var request = BuildRequest(new AnexoRespuestaStorageDto
            {
                IdRespuestaRadicado = 0,
                NombreArchivo = null
            });

            Assert.NotNull(request.AnexoRespuesta);
            Assert.Equal(0, request.AnexoRespuesta!.IdRespuestaRadicado);
            Assert.Null(request.AnexoRespuesta.NombreArchivo);
        }

        private static AlmacenarDocumentoRequest BuildRequest(AnexoRespuestaStorageDto? anexoRespuesta)
        {
            return new AlmacenarDocumentoRequest
            {
                RequestId = "SCRUM-250-contract",
                NombreGabinete = "Contabil",
                RutaTemporalId = "usr_141_tmp",
                NombreDocumento = "doc.pdf",
                Documentos = new List<DocumentoEntradaDto>
                {
                    new DocumentoEntradaDto
                    {
                        IdDocumento = "1",
                        ArchivoTemporalId = "af_contract.pdf",
                        NombreOriginal = "doc.pdf",
                        Extension = ".pdf",
                        NumeroPaginas = 1
                    }
                },
                AnexoRespuesta = anexoRespuesta
            };
        }
    }
}
