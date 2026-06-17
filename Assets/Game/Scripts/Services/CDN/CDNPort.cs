using System.Threading.Tasks;
using VContainer;

public class CDNPort
{
    [Inject] IAssetsDownloader assetsDownloader;
    public async Task InitializeAdressables()
    {
        await assetsDownloader.InitializeAdressables();
    }
    public async Task CheckAndDownloadAssets(string assetlable)
    {
        await assetsDownloader.CheckAndDownloadAssets(assetlable);
    }
}