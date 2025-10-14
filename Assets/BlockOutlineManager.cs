using UnityEngine;

public class BlockOutlineManager : MonoBehaviour
{
    public Camera cam;                 // メインカメラ
    public GameObject outlinePrefab;   // アウトライン用のプレハブ
    private GameObject currentOutline; // 今表示してるアウトライン

    void Update()
    {
        // カメラの先にRayを飛ばす
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 10f))
        {
            if (hit.collider.CompareTag("Block"))
            {
                // アウトラインがなければ作成
                if (currentOutline == null)
                {
                    currentOutline = Instantiate(outlinePrefab);
                }

                // アウトラインを対象ブロックに重ねる
                currentOutline.transform.position = hit.collider.transform.position;
            }
            else
            {
                // ブロック以外に当たったら非表示
                if (currentOutline != null)
                {
                    Destroy(currentOutline);
                }
            }
        }
        else
        {
            // 何も当たらなかったら非表示
            if (currentOutline != null)
            {
                Destroy(currentOutline);
            }
        }
    }
}
