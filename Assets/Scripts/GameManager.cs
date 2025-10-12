using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance = null;
    // スクワットの回数を管理する変数
    public int SquatGoalCount;  // 1ゲームの目標回数
    public int SquatALLCount;   // 累計回数
    public int SquatTempCount;  // 1ゲームでユーザーが達成した一時的な回数
    public int SquatDayCount;   // 日別の回数

    // お金管理変数
    public int MoneyAllCount;   // 累計獲得金額
    public int MoneyTempCount;  // 1ゲームでユーザーが達成した一時的な獲得金額
    public int MoneyDayCount;   // 日別獲得金額
    public int MoneyPerCount = 100; // スクワット1回あたりの獲得金額

    // ミッション管理
    // public int FirstMission;
    // public int DailyMission;

    // 経験値
    public int ExpAllCount;     // 累計獲得経験値
    public int ExpTempCount;    // 1ゲームでユーザーが達成した
    
    [SerializeField] private TextMeshProUGUI MoneyAllCountText; // 累計獲得金額表示用
    public TMP_Text DayText; // 日付表示用
    public DateTime currentDate;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        SquatGoalCount = 0;
        MoneyAllCountText.text = $"{MoneyAllCount}円";
        currentDate = DateTime.Now;
        DayText.text = currentDate.ToString("MM月dd日");
        MoneyAllCount = PlayerPrefs.GetInt("money", 0);
        SquatALLCount = PlayerPrefs.GetInt("squat", 0);
        ExpAllCount = PlayerPrefs.GetInt("exp", 0);
    }

    // Update is called once per frame
    void Update()
    {
        PlayerPrefs.SetInt("money", MoneyAllCount);
        PlayerPrefs.SetInt("squat", SquatALLCount);
        PlayerPrefs.SetInt("exp", ExpAllCount);
        PlayerPrefs.SetInt("squatday", SquatDayCount);
        PlayerPrefs.Save();
    }

}
