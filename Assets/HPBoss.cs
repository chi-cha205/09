using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HPBoss : MonoBehaviour
{
    //HPバー
    public Slider hpBar;

    public ScoreManager scoreManager;

    //フラグ
    private int flag = 0;

    //当たり判定
    private void OnCollisionEnter(Collision obj)
    {
        //ボールが当たったら
        if (obj.gameObject.name == "ball(Clone)")
        {
            flag = 1;
        }
    }
    void Start()
    {
        float hp_max = 1000f;

        float hp_current = 1000f;

        hpBar.maxValue = hp_max;
        hpBar.value = hp_current;
    }

  
    void Update()
    {
        //ボールが当たったらHPを減らす
        if (flag == 1)
        {
            hpBar.value -= 100f;
            flag = 0;
        }

        //HPが0以下になったら
        if (hpBar.value <= 0)
        {
            //スコアを10点加算
            if (scoreManager != null)
            {
                scoreManager.AddScore(10);
            }

            //Bossを消す
            Destroy(gameObject);
        }
    }
}