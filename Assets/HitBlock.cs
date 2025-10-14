using UnityEngine;

public class HitBlock : MonoBehaviour
{
    public GameObject blockPrefab; // 赤いBlockプレハブをInspectorで設定
    public float maxDistance = 5f;

    void Update()
    {
        // 画面中央からレイを飛ばす
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, maxDistance))
        {
            // 左クリックで削除
            if (Input.GetMouseButtonDown(0))
            {
                Destroy(hit.collider.gameObject);
            }

            // 右クリックで設置
            if (Input.GetMouseButtonDown(1))
            {
                // 当たった場所の法線方向を計算
                Vector3 placePos = hit.collider.transform.position + hit.normal;

                // グリッド(整数座標)に合わせる
                placePos = new Vector3(
                    Mathf.Round(placePos.x),
                    Mathf.Round(placePos.y),
                    Mathf.Round(placePos.z)
                );

                Instantiate(blockPrefab, placePos, Quaternion.identity);
            }
        }
    }
}