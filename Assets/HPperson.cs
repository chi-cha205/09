using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//UI
using UnityEngine.UI;

public class HPperson : MonoBehaviour
{
    //バーの情報を格納する入れ物
    public Slider hpBar;

    //フラグ
    private int flag = 0;
    //当たり判定
    private void OnCollisionEnter(Collision obj)
    {
        //イノシシに衝突した場合
        if (obj.gameObject.name == "inoshishi")
        {
            //フラグを立てる
            flag = 1;
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        //初期値の設定
        //最大値
        float hp_max = 1000f;
        //バーの初期位置
        float hp_current = 1000f;
        //設定
        hpBar.maxValue = hp_max;
        hpBar.value = hp_current;
        
    }

    // Update is called once per frame
    void Update()
    {
        if (flag == 1)
        {
            hpBar.value -= 100f;
            //カウントの初期化
            flag = 0;
        }
        
    }
}
