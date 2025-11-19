using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class ResourceLoad
{
#if UNITY_EDITOR
    /// <summary>
    /// AssetDatabase只能在 Unity Editor 中使用,不加限制会在一开始的时候编译报错
    /// </summary>
    /// <param name="path"></param>
    /// <typeparam name="T"></typeparam>
    /// <returns></returns>
    public static T loadResource<T>(this string path) where T : UnityEngine.Object
    {
        T o = AssetDatabase.LoadAssetAtPath<T>(path);
        return o;
    }
#endif
    
    
    public static T loadResourceByAssetBundle<T>(this string name) where T : UnityEngine.Object
    {
        T o = CacheManager.Instance.loadResourceByAssetBundle<T>(name);
        return o;
    }
}
