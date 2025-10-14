using UnityEngine;

public class BlockPlacer : MonoBehaviour
{
    public GameObject TestBlock; // Blockプレハブ(5種類)
    public GameObject Grass;
    public GameObject Dirt;
    public GameObject Stone;
    public GameObject Planks;

    public float maxDistance = 5f;

    private GameObject highlight; // 枠線用
    private uint blocktype = 0;

    void Start()
    {
        blocktype = 1;
        //最初の浮島生成
        for (int y = -4;  y <= 0; y++)
        {
            for (int x = -16; x <= 16; x++)
            {
                for(int z = -16; z <= 16; z++)
                {
                    Vector3 pos = new Vector3 (x, y, z);
                    if (y == 0) 
                    {
                        Instantiate(Grass, pos, Quaternion.identity);
                    }
                    else
                    {
                        Instantiate(Dirt, pos, Quaternion.identity);
                    }
                }
            }
        }
    }

    void Update()
    {
        // Rayを飛ばすというやりかたをAIと相談しました
        // 画面中央からレイを飛ばす
        Ray ray = Camera.main.ScreenPointToRay(
            new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        // ブロックの種類変更
        if (Input.GetMouseButtonDown(2))
        {
            blocktype++;
            if (blocktype > 4)
            {
                blocktype = (blocktype % 5);
            }
        }

        // 範囲内にあたったブロックがあるとき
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
                // ブロック配置についてAIと相談しました
                // 当たった場所の法線方向を計算
                Vector3 placePos = hit.collider.transform.position + hit.normal;

                // グリッド(整数座標)に合わせる
                placePos = new Vector3(
                    Mathf.Round(placePos.x),
                    Mathf.Round(placePos.y),
                    Mathf.Round(placePos.z)
                );
                switch (blocktype)
                {
                    // それぞれ隣の座標に配置する
                    case 0:
                        Instantiate(TestBlock, placePos, Quaternion.identity);
                        break;
                    case 1:
                        Instantiate(Grass, placePos, Quaternion.identity);
                        break;
                    case 2:
                        Instantiate(Dirt, placePos, Quaternion.identity);
                        break;
                    case 3:
                        Instantiate(Stone, placePos, Quaternion.identity);
                        break;
                    case 4:
                        Instantiate(Planks, placePos, Quaternion.identity);
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
