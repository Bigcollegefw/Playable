using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using CustomJson;
using UnityEngine;
using UnityEngine.Networking;

public partial class CacheManager 
{
    // Key = "Audio_Bridcage.mp3",Value = "audios\\audio"
    public Dictionary<string, string> assetBundlePaths { get; private set; }
    //通过AB包模块加载出来的
    private Dictionary<string, (AssetBundle, Dictionary<string, object>)> assetBundles;
    //没有通过ab包模块加载出来的
    private Dictionary<string, Dictionary<string, object>> assetBundleResources;

    void initAssetBundle()
    {
        this.assetBundles = new Dictionary<string, (AssetBundle, Dictionary<string, object>)>();
        this.assetBundleResources = new Dictionary<string, Dictionary<string, object>>();
        this.assetBundlePaths = new Dictionary<string, string>();
    }

    void clearAssetBundle()
    {
        // 卸载 AssetBundle 但保留资源对象
        foreach (var kvp in this.assetBundles)
        {
            if (kvp.Value.Item1 != null) 
            {
                kvp.Value.Item1.Unload(false);
            }
        }

        this.assetBundles.Clear();
        this.assetBundleResources.Clear();
    }

    // 先从 StreamingAssets 里的指定位置读取一个记录了 AssetBundle 路径映射关系的 JSON 配置文件
    public void loadAssetBundleModAsync(Action callBack)
    {
        var path = Path.Combine(Application.streamingAssetsPath, "mods", "native", "packpath.json");
        FileUtils.Instance.readFileStringAsync(path, (str) =>
        {
            var dic = MiniJson.JsonDecode(str);
            foreach (var kvp in dic.toDictionary())
            {
                this.assetBundlePaths[kvp.Key] = kvp.Value.toString();
            }
            callBack?.Invoke();
        });
    }

    // 更具路径，加载出 AssetBundle 文件，通过递归的回调全加载出来，存入assetBundles中
    public void loadModuleByAssetBundleAysnc(string module, Action<AssetBundle> callBack)
    {
        if (this.assetBundles.containsKey(module))
        {
            callBack?.Invoke(this.assetBundles[module].Item1);
            return;
        }
        CoroutineUtils.Instance.StartCoroutine(load(module, callBack));

        IEnumerator load(string module, Action<AssetBundle> callBack)
        {
            var path = Path.Combine(Application.streamingAssetsPath, "mods",  "native", "assetsBundles", module); 
            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                // WebGL requires forward slashes for URLs
                path = path.Replace("\\", "/");
            }
            
            AssetBundle myLoadedAssetBundle = null;

            if (Application.platform == RuntimePlatform.WebGLPlayer)
            {
                using (UnityWebRequest uwr = UnityWebRequestAssetBundle.GetAssetBundle(path))
                {
                    yield return uwr.SendWebRequest();

                    if (uwr.result != UnityWebRequest.Result.Success)
                    {
                        Debug.LogError($"Failed to load AssetBundle {module}: {uwr.error}");
                        callBack?.Invoke(null);
                        yield break;
                    }
                    myLoadedAssetBundle = DownloadHandlerAssetBundle.GetContent(uwr);
                }
            }
            else
            {
                var bundleLoadRequest = AssetBundle.LoadFromFileAsync(path); 
                yield return bundleLoadRequest; 
                myLoadedAssetBundle = bundleLoadRequest.assetBundle;
            }

            if (myLoadedAssetBundle == null)
            {
                Debug.Log("Failed to load AssetBundle!");
                callBack?.Invoke(null);
                yield break;
            }
            this.assetBundles[module] = (myLoadedAssetBundle, new Dictionary<string, object>());
            callBack?.Invoke(myLoadedAssetBundle);
        }
    }

    public string getAssetBundleMod(string fileName)
    {
        return this.assetBundlePaths.objectValue(fileName);
    }

    public AudioClip loadAudioClipByAssetBundle(string fileName)
    {
        AudioClip clip = this.loadResourceByAssetBundle<AudioClip>(fileName + ".mp3");
        if (clip != null)
        {
            return clip;
        }

        // 如果小写不存在，再尝试大写 .MP3 扩展名的资源
        clip = this.loadResourceByAssetBundle<AudioClip>(fileName + ".MP3");
        if (clip != null)
        {
            return clip;
        }
        clip = this.loadResourceByAssetBundle<AudioClip>(fileName + ".wav");
        if (clip == null)
            Debug.LogError($"三种扩展名均未找到资源：{fileName}");
        return clip;
    }

    // 代码中使用：先从AssetBundle找有没有
    public T loadResourceByAssetBundle<T>(string fileName) where T : UnityEngine.Object
    {
        var module = this.getAssetBundleMod(fileName);
        if (module.IsNullOrEmpty())
        {
            return null;
        }
#if UNITY_EDITOR
        var path = Path.Combine("Assets", "AssetBundleResource", module, fileName);
        return path.loadResource<T>();
#endif
        if (this.assetBundles.containsKey(module))
        {
            var item = this.assetBundles[module];
            var o = item.Item2.objectValue(fileName);
            if (o != null)
            {
                return o as T;
            }

            var t = item.Item1.LoadAsset<T>(fileName);
            item.Item2[fileName] = t;
            return t;
        }
        Debug.LogWarning($"资源对应的ab包mod没有提前加载,这里做同步加载的处理 mod:{module}, fileName:{fileName}");
        var dic = this.assetBundleResources.objectValue(module);
        if (dic == null)
        {
            dic = new Dictionary<string, object>();
            this.assetBundleResources[module] = dic;
        }
        var obj = dic.objectValue(fileName);
        if (obj == null)
        {
            var o = AssetBundle.LoadFromFile(Path.Combine(Application.streamingAssetsPath, "mods",  "native", "assetsBundles", module));
            if (o == null)
            {
                Debug.LogError(string.Format("资源加载失败 module : {0}  fileName : {1}", module, fileName));
                return null;
            }

            obj = o.LoadAsset<T>(fileName);
            o.Unload(false);

            dic[fileName] = obj;
        }

        return obj as T;
    }
}
