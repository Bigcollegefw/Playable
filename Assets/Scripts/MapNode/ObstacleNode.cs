using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ObstacleNode : MonoBehaviour
{
    [SerializeField] private GameObject bgSprite;

    private ObstacleType obstacleType = 0;

    public void InitObstacleNode(ObstacleType type)
    {
        this.obstacleType = type;
        this.bgSprite.setActiveByCheck(true);
        int idx = UnityEngine.Random.Range(1, 4);
        var sp = CacheManager.Instance.loadResourceByAssetBundle<Sprite>($"Art_SceneObstacle{idx}_Happy.png");
        this.bgSprite.GetComponent<Image>().sprite = sp;
    }
}
