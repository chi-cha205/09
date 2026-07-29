using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    //経過時間の定義
    private float chargeTime = 2.0f;
    //カウント用
    private float timeCount;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //経過時間のインクリメント
        timeCount += Time.deltaTime;

        //フレームごとにz方向に0.01移動
        transform.Translate(0, 0, 0.01f);

        //経過時間の判定
        if (timeCount > chargeTime)
        {
            //回転角をランダムに決定
            float angle_value = Random.Range(0, 360);
            //y軸を中心に10度回転
            transform.Rotate(0.0f, 10.0f, 0.0f);

            //現在位置を表示
            Vector3 ino_posi = transform.position;
            //確認
            Debug.Log(ino_posi);

            //カウントの初期化
            timeCount = 0;
        }
        
    }
}
