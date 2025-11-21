using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUpEffect : MonoBehaviour
{
    public GameObject successEffect;
    public GameObject failEffect;

    private Coroutine destroyCoroutine;

    private Action onBeforeDestroy;
    
    public void PlaySuccessEffect(Action onBeforeDestroy = null)
    {
        this.onBeforeDestroy = onBeforeDestroy;
        if (successEffect != null)
        {
            successEffect.setActiveByCheck(true);
            StartDestroyCoroutine(successEffect);
        }
        if (failEffect != null)
        {
            failEffect.setActiveByCheck(false);
        }
    }

    public void PlayFailEffect(Action onBeforeDestroy = null)
    {
        this.onBeforeDestroy = onBeforeDestroy;
        if (successEffect != null)
        {
            successEffect.setActiveByCheck(false);
        }
        if (failEffect != null)
        {
            failEffect.setActiveByCheck(true);
            StartDestroyCoroutine(failEffect);
        }
    }

    private void StartDestroyCoroutine(GameObject effectObj)
    {
        // 如果已有协程在运行，先停止
        if (destroyCoroutine != null)
        {
            StopCoroutine(destroyCoroutine);
        }
        destroyCoroutine = StartCoroutine(DestroyAfterEffect(effectObj));
    }

    private IEnumerator DestroyAfterEffect(GameObject effectObj)
    {
        if (effectObj == null)
        {
            // 在销毁前安全执行回调 ，这个回调传的是结束回调
            SafeInvokeCallback();
            Destroy(gameObject);
            yield break;
        }

        // 等待0.5秒后销毁
        yield return new WaitForSeconds(0.5f);

        // 在销毁前安全执行回调
        SafeInvokeCallback();

        // 销毁整个 PickUpEffect 节点
        if (gameObject != null)
        {
            Destroy(gameObject);
        }
    }

    private void SafeInvokeCallback()
    {
        if (onBeforeDestroy != null)
        {
            try
            {
                onBeforeDestroy.Invoke();
            }
            catch (Exception e)
            {
                Debug.LogError($"PickUpEffect callback error: {e}");
            }
            finally
            {
                onBeforeDestroy = null;
            }
        }
    }

    private void OnDestroy()
    {
        // 清理协程引用
        if (destroyCoroutine != null)
        {
            StopCoroutine(destroyCoroutine);
            destroyCoroutine = null;
        }
        // 清理回调引用
        onBeforeDestroy = null;
    }

}
