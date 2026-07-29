using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class come : MonoBehaviour
{
    //人アバターの入れ物
    GameObject person;

    // Start is called before the first frame update
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        //人アバターの情報取得
        this.person = GameObject.Find("ThirdPersonController");

        //人アバターの位置情報を取得
        Vector3 person_p = this.person.transform.position;

        //イノシシアバターの位置情報を取得
        Vector3 ino_p = transform.position;

        //2つの位置情報の距離を求める
        float dis = Vector3.Distance(person_p, ino_p);
        if (dis < 10)
        {
            Debug.Log("接近！");

            //イノシシの進行
            Vector3 ino_vec = transform.forward;

            //人アバター方向ベクトル
            Vector3 dis_vec = person_p - ino_p;

            //回転角を求める
            float angle = Vector3.SignedAngle(ino_vec, dis_vec, Vector3.up);

            //回転させる
            transform.Rotate(0.0f, 1.0f * angle / 50, 0.0f);

            //通常は等速で移動
            transform.Translate(0, 0, 0.1f);
        }
    }
}
