using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    public GameObject Hand;
    public GameObject TestBlock;
    public GameObject Grass;
    public GameObject Dirt;
    public GameObject Stone;
    public GameObject Planks;

    private uint blocktype = 0;

    private GameObject currentBlock;

    void Start()
    {
        // 例として Dirt を持たせる
        ShowBlock(Dirt);
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(2))
        {
            blocktype++;
            if (blocktype > 4)
            {
                blocktype = (blocktype % 5);
            }
            switch (blocktype) 
            {
                case 0:
                    ShowBlock(TestBlock);
                    break;
                case 1:
                    ShowBlock(Grass);
                    break;
                case 2:
                    ShowBlock(Dirt);
                    break;
                case 3:
                    ShowBlock (Stone);
                    break;
                case 4:
                    ShowBlock(Planks);
                    break;
                default:
                    break;
            }
        }
    }

    void ShowBlock(GameObject prefab)
    {
        // すでに表示中のブロックを削除
        if (currentBlock != null)
        {
            Destroy(currentBlock);
        }

        // Hand の子として生成（ローカル座標 = Hand基準）
        currentBlock = Instantiate(prefab, Hand.transform);

        // ローカル座標をゼロにする（Handの位置に合わせる）
        currentBlock.transform.localPosition = Vector3.zero;
        currentBlock.transform.localRotation = Quaternion.identity;

        // 大きさ調整（必要なら）
        //currentBlock.transform.localScale = Vector3.one * 0.4f;
    }
}