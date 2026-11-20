using System.Security.Cryptography;

// One explicitly user-selected document, snapshotted read-only into the private test workspace.
// Never registered as a business document source by the API.
internal static class SelectedPdfTrial
{
    internal const string FileName = "DECRETO 1080 DEL 26 DE MAYO DE 2015.pdf";
    internal const string SourceId = "SCRUM246_DECRETO1080_USER_APPROVED";
    internal const string Sha256 = "e5afb0a374de6a7f88446ef69ceac17bed441c96c27a439c037da601a1522356";
    internal static byte[] Read()
    {
        var path = Path.GetFullPath(Path.Combine(".local/email-tests/attachment-fixture/decreto", FileName));
        if (!File.Exists(path) || new FileInfo(path).Length != 5192571
            || (File.GetAttributes(path) & FileAttributes.ReparsePoint) != 0)
            throw new InvalidOperationException("EMAIL_SELECTED_PDF_SNAPSHOT_INVALID");
        var bytes = File.ReadAllBytes(path);
        if (Convert.ToHexStringLower(SHA256.HashData(bytes)) != Sha256)
            throw new InvalidOperationException("EMAIL_SELECTED_PDF_SNAPSHOT_CHANGED");
        return bytes;
    }
}
