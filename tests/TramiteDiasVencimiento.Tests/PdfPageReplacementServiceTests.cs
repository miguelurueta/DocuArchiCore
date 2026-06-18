using iText.Kernel.Pdf;
using MiApp.Services.Service.GestorDocumental.Documentos.PdfTools;
using PdfPageSize = iText.Kernel.Geom.PageSize;
using Rectangle = iText.Kernel.Geom.Rectangle;
using Xunit;

namespace TramiteDiasVencimiento.Tests
{
    public sealed class PdfPageReplacementServiceTests : IDisposable
    {
        private readonly string _tempDir = Path.Combine(Path.GetTempPath(), "scrum-249-pdf-tests-" + Guid.NewGuid().ToString("N"));

        public PdfPageReplacementServiceTests()
        {
            Directory.CreateDirectory(_tempDir);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldReplaceOnePageAndKeepTotalPages()
        {
            var source = CreatePdf("source.pdf", 3);
            var annotated = CreatePdf("annotated-page.pdf", 1);
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            var result = await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                Pages =
                [
                    new PdfPageReplacementItem
                    {
                        PageNumber = 2,
                        AnnotatedSinglePagePdfPath = annotated
                    }
                ]
            });

            Assert.Equal(3, result.TotalPages);
            Assert.Equal([2], result.PagesReplaced);
            Assert.True(File.Exists(output));
            Assert.Equal(3, CountPages(output));
            Assert.True(result.OutputSizeBytes > 0);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldRejectMultipageTemporaryPdf()
        {
            var source = CreatePdf("source.pdf", 3);
            var annotated = CreatePdf("annotated-multipage.pdf", 2);
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
                {
                    SourcePdfPath = source,
                    OutputPdfPath = output,
                    Pages =
                    [
                        new PdfPageReplacementItem
                        {
                            PageNumber = 1,
                            AnnotatedSinglePagePdfPath = annotated
                        }
                    ]
                }));

            Assert.Contains("exactamente una pagina", ex.Message);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldRejectPageOutOfRange()
        {
            var source = CreatePdf("source.pdf", 1);
            var annotated = CreatePdf("annotated-page.pdf", 1);
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
                {
                    SourcePdfPath = source,
                    OutputPdfPath = output,
                    Pages =
                    [
                        new PdfPageReplacementItem
                        {
                            PageNumber = 2,
                            AnnotatedSinglePagePdfPath = annotated
                        }
                    ]
                }));

            Assert.Contains("fuera de rango", ex.Message);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldReplaceMultiplePagesAndLeavePageCountUnchanged()
        {
            var source = CreatePdf("source.pdf", 4);
            var annotatedPage1 = CreatePdf("annotated-page-1.pdf", 1);
            var annotatedPage4 = CreatePdf("annotated-page-4.pdf", 1);
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            var result = await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                Pages =
                [
                    new PdfPageReplacementItem
                    {
                        PageNumber = 4,
                        AnnotatedSinglePagePdfPath = annotatedPage4
                    },
                    new PdfPageReplacementItem
                    {
                        PageNumber = 1,
                        AnnotatedSinglePagePdfPath = annotatedPage1
                    }
                ]
            });

            Assert.Equal(4, result.TotalPages);
            Assert.Equal([1, 4], result.PagesReplaced);
            Assert.Equal(4, CountPages(output));
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldRejectDuplicatePages()
        {
            var source = CreatePdf("source.pdf", 2);
            var annotated = CreatePdf("annotated-page.pdf", 1);
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
                {
                    SourcePdfPath = source,
                    OutputPdfPath = output,
                    Pages =
                    [
                        new PdfPageReplacementItem
                        {
                            PageNumber = 1,
                            AnnotatedSinglePagePdfPath = annotated
                        },
                        new PdfPageReplacementItem
                        {
                            PageNumber = 1,
                            AnnotatedSinglePagePdfPath = annotated
                        }
                    ]
                }));

            Assert.Contains("duplicado", ex.Message);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldRejectCorruptTemporaryPdf()
        {
            var source = CreatePdf("source.pdf", 2);
            var corrupt = Path.Combine(_tempDir, "corrupt.pdf");
            File.WriteAllText(corrupt, "not a pdf");
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
                {
                    SourcePdfPath = source,
                    OutputPdfPath = output,
                    Pages =
                    [
                        new PdfPageReplacementItem
                        {
                            PageNumber = 1,
                            AnnotatedSinglePagePdfPath = corrupt
                        }
                    ]
                }));

            Assert.Contains("PDF temporal invalido", ex.Message);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldPreserveOriginalPortraitAndLandscapePageSizes()
        {
            var source = CreatePdf("source.pdf", [PdfPageSize.A4, PdfPageSize.A4.Rotate()]);
            var portrait = CreatePdf("portrait.pdf", [PdfPageSize.A4]);
            var landscape = CreatePdf("landscape.pdf", [PdfPageSize.A4.Rotate()]);
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                Pages =
                [
                    new PdfPageReplacementItem
                    {
                        PageNumber = 1,
                        AnnotatedSinglePagePdfPath = portrait
                    },
                    new PdfPageReplacementItem
                    {
                        PageNumber = 2,
                        AnnotatedSinglePagePdfPath = landscape
                    }
                ]
            });

            using var document = new PdfDocument(new PdfReader(output));
            var page1 = document.GetPage(1).GetPageSize();
            var page2 = document.GetPage(2).GetPageSize();
            Assert.True(page1.GetHeight() > page1.GetWidth());
            Assert.True(page2.GetWidth() > page2.GetHeight());
            AssertSamePageSize(PdfPageSize.A4, page1);
            AssertSamePageSize(PdfPageSize.A4.Rotate(), page2);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldPreserveOriginalRotationAndCropBox()
        {
            var mediaBox = new Rectangle(0, 0, 612, 792);
            var cropBox = new Rectangle(18, 24, 576, 720);
            var source = CreatePdfWithPageGeometry("source-rotated-crop.pdf", mediaBox, cropBox, 90);
            var annotated = CreatePdf("annotated-landscape.pdf", [new PdfPageSize(792, 612)]);
            var output = Path.Combine(_tempDir, "output-rotated-crop.pdf");
            var sut = new PdfPageReplacementService();

            await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                Pages =
                [
                    new PdfPageReplacementItem
                    {
                        PageNumber = 1,
                        AnnotatedSinglePagePdfPath = annotated
                    }
                ]
            });

            using var originalDocument = new PdfDocument(new PdfReader(source));
            using var outputDocument = new PdfDocument(new PdfReader(output));
            var originalPage = originalDocument.GetPage(1);
            var outputPage = outputDocument.GetPage(1);

            Assert.Equal(originalPage.GetRotation(), outputPage.GetRotation());
            AssertSameRectangle(originalPage.GetMediaBox(), outputPage.GetMediaBox());
            AssertSameRectangle(originalPage.GetCropBox(), outputPage.GetCropBox());
            AssertSameRectangle(originalPage.GetPageSizeWithRotation(), outputPage.GetPageSizeWithRotation());
        }

        [Theory]
        [InlineData(90)]
        [InlineData(270)]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldPreserveEffectiveRotatedSize(int rotation)
        {
            var source = CreatePdfWithPageGeometry(
                $"source-rotation-{rotation}.pdf",
                new Rectangle(0, 0, 612, 792),
                cropBox: null,
                rotation);
            var annotated = CreatePdf($"annotated-rotation-{rotation}.pdf", [new PdfPageSize(792, 612)]);
            var output = Path.Combine(_tempDir, $"output-rotation-{rotation}.pdf");
            var sut = new PdfPageReplacementService();

            await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                Pages =
                [
                    new PdfPageReplacementItem
                    {
                        PageNumber = 1,
                        AnnotatedSinglePagePdfPath = annotated
                    }
                ]
            });

            using var document = new PdfDocument(new PdfReader(output));
            var page = document.GetPage(1);

            Assert.Equal(rotation, page.GetRotation());
            Assert.Equal(792, page.GetPageSizeWithRotation().GetWidth(), precision: 2);
            Assert.Equal(612, page.GetPageSizeWithRotation().GetHeight(), precision: 2);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldPreserveEachPageGeometryWhenReplacingMultipleOrientations()
        {
            var source = CreatePdfWithPageGeometries(
                "source-multiple-orientations.pdf",
                [
                    new PageGeometry(new Rectangle(0, 0, 612, 792), null, 90),
                    new PageGeometry(new Rectangle(0, 0, 792, 612), new Rectangle(12, 18, 720, 540), 0),
                    new PageGeometry(new Rectangle(0, 0, 612, 792), null, 270)
                ]);
            var annotated1 = CreatePdf("annotated-page-1-visual-landscape.pdf", [new PdfPageSize(792, 612)]);
            var annotated2 = CreatePdf("annotated-page-2-landscape.pdf", [new PdfPageSize(792, 612)]);
            var annotated3 = CreatePdf("annotated-page-3-visual-landscape.pdf", [new PdfPageSize(792, 612)]);
            var output = Path.Combine(_tempDir, "output-multiple-orientations.pdf");
            var sut = new PdfPageReplacementService();

            await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                Pages =
                [
                    new PdfPageReplacementItem { PageNumber = 1, AnnotatedSinglePagePdfPath = annotated1 },
                    new PdfPageReplacementItem { PageNumber = 2, AnnotatedSinglePagePdfPath = annotated2 },
                    new PdfPageReplacementItem { PageNumber = 3, AnnotatedSinglePagePdfPath = annotated3 }
                ]
            });

            using var originalDocument = new PdfDocument(new PdfReader(source));
            using var outputDocument = new PdfDocument(new PdfReader(output));

            Assert.Equal(originalDocument.GetNumberOfPages(), outputDocument.GetNumberOfPages());
            for (var pageNumber = 1; pageNumber <= originalDocument.GetNumberOfPages(); pageNumber++)
            {
                var originalPage = originalDocument.GetPage(pageNumber);
                var outputPage = outputDocument.GetPage(pageNumber);
                Assert.Equal(originalPage.GetRotation(), outputPage.GetRotation());
                AssertSameRectangle(originalPage.GetMediaBox(), outputPage.GetMediaBox());
                AssertSameRectangle(originalPage.GetCropBox(), outputPage.GetCropBox());
                AssertSameRectangle(originalPage.GetPageSizeWithRotation(), outputPage.GetPageSizeWithRotation());
            }
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldPreserveUnchangedPagesAndOriginalSizeForReplacement()
        {
            var source = CreatePdf("source.pdf", [PdfPageSize.A4, PdfPageSize.A5, PdfPageSize.A4.Rotate()]);
            var annotated = CreatePdf("annotated-page.pdf", [PdfPageSize.A4.Rotate()]);
            var output = Path.Combine(_tempDir, "output.pdf");
            var sut = new PdfPageReplacementService();

            await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                Pages =
                [
                    new PdfPageReplacementItem
                    {
                        PageNumber = 2,
                        AnnotatedSinglePagePdfPath = annotated
                    }
                ]
            });

            using var document = new PdfDocument(new PdfReader(output));
            var unchangedPage1 = document.GetPage(1).GetPageSize();
            var changedPage2 = document.GetPage(2).GetPageSize();
            var unchangedPage3 = document.GetPage(3).GetPageSize();

            Assert.True(unchangedPage1.GetHeight() > unchangedPage1.GetWidth());
            Assert.True(changedPage2.GetHeight() > changedPage2.GetWidth());
            Assert.True(unchangedPage3.GetWidth() > unchangedPage3.GetHeight());
            AssertSamePageSize(PdfPageSize.A4, unchangedPage1);
            AssertSamePageSize(PdfPageSize.A5, changedPage2);
            AssertSamePageSize(PdfPageSize.A4.Rotate(), unchangedPage3);
        }

        [Fact]
        public async Task ReplacePagesWithPdfPagesAsync_ShouldUsePasswordForEncryptedOriginalPdf()
        {
            var source = CreateEncryptedPdf("source-encrypted.pdf", 1, "1234");
            var annotated = CreatePdf("annotated-page.pdf", 1);
            var output = Path.Combine(_tempDir, "output-encrypted-source.pdf");
            var sut = new PdfPageReplacementService();

            var invalid = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
                {
                    SourcePdfPath = source,
                    OutputPdfPath = output,
                    Pages =
                    [
                        new PdfPageReplacementItem
                        {
                            PageNumber = 1,
                            AnnotatedSinglePagePdfPath = annotated
                        }
                    ]
                }));
            Assert.Contains("Bad user password", invalid.Message);

            var result = await sut.ReplacePagesWithPdfPagesAsync(new PdfPageReplacementCommand
            {
                SourcePdfPath = source,
                OutputPdfPath = output,
                OriginalPdfPassword = "1234",
                Pages =
                [
                    new PdfPageReplacementItem
                    {
                        PageNumber = 1,
                        AnnotatedSinglePagePdfPath = annotated
                    }
                ]
            });

            Assert.Equal(1, result.TotalPages);
            Assert.Equal([1], result.PagesReplaced);
            Assert.ThrowsAny<Exception>(() => CountPages(output));
            Assert.Equal(1, CountPages(output, "1234"));
        }

        private string CreatePdf(string fileName, int pageCount)
        {
            var path = Path.Combine(_tempDir, fileName);
            using var document = new PdfDocument(new PdfWriter(path));
            for (var i = 0; i < pageCount; i++)
            {
                document.AddNewPage();
            }

            return path;
        }

        private string CreatePdf(string fileName, IReadOnlyList<PdfPageSize> pageSizes)
        {
            var path = Path.Combine(_tempDir, fileName);
            using var document = new PdfDocument(new PdfWriter(path));
            foreach (var pageSize in pageSizes)
            {
                document.AddNewPage(pageSize);
            }

            return path;
        }

        private string CreatePdfWithPageGeometry(string fileName, Rectangle mediaBox, Rectangle? cropBox, int rotation)
        {
            return CreatePdfWithPageGeometries(fileName, [new PageGeometry(mediaBox, cropBox, rotation)]);
        }

        private string CreatePdfWithPageGeometries(string fileName, IReadOnlyList<PageGeometry> pageGeometries)
        {
            var path = Path.Combine(_tempDir, fileName);
            using var document = new PdfDocument(new PdfWriter(path));
            foreach (var geometry in pageGeometries)
            {
                var page = document.AddNewPage(new PdfPageSize(geometry.MediaBox));
                page.SetRotation(geometry.Rotation);
                if (geometry.CropBox != null)
                {
                    page.SetCropBox(geometry.CropBox);
                }
            }

            return path;
        }

        private string CreateEncryptedPdf(string fileName, int pageCount, string password)
        {
            var path = Path.Combine(_tempDir, fileName);
            var passwordBytes = System.Text.Encoding.UTF8.GetBytes(password);
            var writerProperties = new WriterProperties()
                .SetStandardEncryption(
                    passwordBytes,
                    passwordBytes,
                    EncryptionConstants.ALLOW_PRINTING,
                    EncryptionConstants.ENCRYPTION_AES_128);

            using var document = new PdfDocument(new PdfWriter(path, writerProperties));
            for (var i = 0; i < pageCount; i++)
            {
                document.AddNewPage();
            }

            return path;
        }

        private static int CountPages(string path, string? password = null)
        {
            using var document = new PdfDocument(new PdfReader(path, BuildReaderProperties(password)));
            return document.GetNumberOfPages();
        }

        private static ReaderProperties BuildReaderProperties(string? password)
        {
            var properties = new ReaderProperties();
            if (!string.IsNullOrWhiteSpace(password))
            {
                properties.SetPassword(System.Text.Encoding.UTF8.GetBytes(password));
            }

            return properties;
        }

        private static void AssertSamePageSize(PdfPageSize expected, iText.Kernel.Geom.Rectangle actual)
        {
            Assert.Equal(expected.GetWidth(), actual.GetWidth(), precision: 2);
            Assert.Equal(expected.GetHeight(), actual.GetHeight(), precision: 2);
        }

        private static void AssertSameRectangle(Rectangle expected, Rectangle actual)
        {
            Assert.Equal(expected.GetLeft(), actual.GetLeft(), precision: 2);
            Assert.Equal(expected.GetBottom(), actual.GetBottom(), precision: 2);
            Assert.Equal(expected.GetWidth(), actual.GetWidth(), precision: 2);
            Assert.Equal(expected.GetHeight(), actual.GetHeight(), precision: 2);
        }

        private sealed record PageGeometry(Rectangle MediaBox, Rectangle? CropBox, int Rotation);

        public void Dispose()
        {
            try
            {
                Directory.Delete(_tempDir, recursive: true);
            }
            catch
            {
            }
        }
    }
}
