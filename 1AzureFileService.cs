using System.Collections.Generic;
using System.Threading.Tasks;
using Azure.Storage.Files.Shares;
using System.Linq;

public class AzureFileService
{
    private readonly ShareClient _shareClient;

    public AzureFileService(ShareClient shareClient)
    {
        _shareClient = shareClient;
    }

    public async Task UploadFileAsync(string fileName, Stream fileStream, string contentType)
    {
        // Existing implementation
    }

    // Add this method to fix CS1061
    public async Task<List<string>> ListFilesAsync()
    {
        var fileNames = new List<string>();
        var rootDirectory = _shareClient.GetRootDirectoryClient();
        await foreach (var item in rootDirectory.GetFilesAndDirectoriesAsync())
        {
            if (!item.IsDirectory)
            {
                fileNames.Add(item.Name);
            }
        }
        return fileNames;
    }
}
