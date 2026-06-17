using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using System.Collections.Generic;
using System;  
using System.Linq;
using System.Collections.Generic;
public class DownloaderAssets:IAssetsDownloader
{
    public async UniTask InitializeAdressables()
    {
        await Addressables.InitializeAsync();
    }
    public async UniTask<bool> CheckAndDownloadAssets(string assetlable)
    {
        var checkHandle = Addressables.CheckForCatalogUpdates(false);
        await checkHandle;
        if (checkHandle.Status != AsyncOperationStatus.Succeeded)
        {
            Addressables.Release(checkHandle);
            return false;
        }
        List<string> catalogsToUpdate = checkHandle.Result;

        if (catalogsToUpdate != null && catalogsToUpdate.Count > 0)
        {
            var updateHandle = Addressables.UpdateCatalogs(catalogsToUpdate, false);
            await updateHandle;
            if (updateHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Addressables.Release(updateHandle);
                return false;
            }
            Addressables.Release(updateHandle);
        }
        Addressables.Release(checkHandle);
        var locationsHandle = Addressables.LoadResourceLocationsAsync(assetlable);
        await locationsHandle;

        var keysToDownload = locationsHandle.Result.Select(l => l.PrimaryKey).ToList();
        var sizeHandle = Addressables.GetDownloadSizeAsync(keysToDownload);
        Addressables.Release(locationsHandle);
        await sizeHandle;
        if (sizeHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Addressables.Release(sizeHandle);
                return false;
            }
        long downloadSize = sizeHandle.Result;
        Addressables.Release(sizeHandle);

        if (downloadSize > 0)
        {
            var downloadHandle = Addressables.DownloadDependenciesAsync(assetlable, false);
            await downloadHandle;
            if (downloadHandle.Status != AsyncOperationStatus.Succeeded)
            {
                Addressables.Release(downloadHandle);
                return false;
            }
            Addressables.Release(downloadHandle);
        }
        return true;
    }
}
