using UnityEngine;
using TMPro;

public class GameTimer : MonoBehaviour
{
    [Tooltip("制限時間")]
    [SerializeField] private float timeLimit = 60.0f;

    [Tooltip("テキストメッシュプロ")]
    [SerializeField] private TextMeshProUGUI timerText;

    //現在の残り時間
    private float currentTimer;

    //タイマーが動いてるかどうか
    private bool isTimerRunning = false;

    void Start()
    {
        //制限時間を経過時間にセット
        currentTimer = timeLimit;

        //カウントダウンを開始
        isTimerRunning = true;

        //デバッグの表示
        Debug.Log("カウントダウンを開始します{timeLimit}");

    }

    // Update is called once per frame
    void Update()
    {
        //タイマーが動いていないなら、これ以降の処理をしない
        if (!isTimerRunning) return;

        //時間の経過
        currentTimer -= Time.deltaTime;

        //タイマーテキストがnullじゃないなら
        if (timerText != null)
        {
            //正数としてテキストに反映
            timerText.text = Mathf.Ceil(currentTimer).ToString();
        }

        //タイマーが0になったら
        if (currentTimer <= 0)
        {
            //タイマーを0に設定
            currentTimer = 0;

            //falseに変更
            isTimerRunning = false;

            if (timerText != null) timerText.text = "0";

            Debug.Log("終了!!");
        }
    }
}
