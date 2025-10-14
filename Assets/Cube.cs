using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Cube : MonoBehaviour
{
    public GameObject Target;

    [Header("リスポーン設定")]
    public Vector3 respawnPoint = new Vector3(0, 100, 0);
    public float fallThreshold = -200f;

    void Update()
    {
        // 落下すると設定した地点にテレポート
        if (transform.position.y < fallThreshold)
        {
            Respawn();
        }
    }

    void Respawn()
    {
        transform.position = respawnPoint;
        Debug.Log("Red Cubeがリスポーンしました");
    }
}
