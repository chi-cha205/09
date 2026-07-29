using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallGenerator : MonoBehaviour
{
    public GameObject ball;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //Zキーが押された場合
        if (Input.GetKeyUp(KeyCode.Z))
        {
            //Instantiate関数でオブジェクト(ボール)を生成する関数
            //(生成するオブジェクトは別に指定)
            GameObject ballObj = Instantiate(ball) as GameObject;

            //人アバターの位置を取得
            Vector3 tmp = GameObject.Find("ThirdPersonController").transform.position;

            //人アバターの進行方向を取得
            Vector3 direction = GameObject.Find("ThirdPersonController").transform.forward;

            //ボールを投げる位置（Colliderに当たらないよう少し上へ）
            tmp.x += 0.0f;
            tmp.y += 2.0f;
            tmp.z += 3.0f;

            //生成するオブジェクト（ボール）の位置を設定
            ballObj.transform.position = tmp;

            //BallControllerクラスのShoot関数を呼び出し、ボールを飛ばす
            ballObj.GetComponent<BallController>().Shoot(direction * 500);
        }
    }
}
