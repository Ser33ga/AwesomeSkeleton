using Cysharp.Threading.Tasks;
public interface IAssetsDownloader
{
    public abstract UniTask InitializeAdressables();
    public UniTask<bool> CheckAndDownloadAssets(string assetlable);
}