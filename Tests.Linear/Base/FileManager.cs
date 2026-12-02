using Blackbird.Applications.Sdk.Common.Files;
using Blackbird.Applications.SDK.Extensions.FileManagement.Interfaces;

namespace Tests.Linear.Base;

public class FileManager : IFileManagementClient
{
    private readonly string inputFolder;
    private readonly string outputFolder;

    public FileManager()
    {
        var projectDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory)!.Parent!.Parent!.Parent!.FullName;
        var testFilesPath = Path.Combine(projectDirectory, "TestFiles");

        inputFolder = Path.Combine(testFilesPath, "Input");
        outputFolder = Path.Combine(testFilesPath, "Output");

        Directory.CreateDirectory(inputFolder);
        Directory.CreateDirectory(outputFolder);
    }

    public Task<Stream> DownloadAsync(FileReference reference)
    {
        var path = Path.Combine(inputFolder, reference.Name);
        Assert.IsTrue(File.Exists(path), $"File not found at: {path}");

        return Task.FromResult<Stream>(new MemoryStream(File.ReadAllBytes(path)));
    }

    public Task<FileReference> UploadAsync(Stream stream, string contentType, string fileName)
    {
        var path = Path.Combine(outputFolder, fileName);
        new FileInfo(path).Directory!.Create();

        using (var fileStream = File.Create(path))
            stream.CopyTo(fileStream);

        return Task.FromResult(new FileReference { Name = fileName, ContentType = contentType });
    }
}
