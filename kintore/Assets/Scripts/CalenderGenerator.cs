// // using UnityEngine;
// // using UnityEngine.UI;
// // using System;
// // using TMPro;

// // public class CalendarGenerator : MonoBehaviour
// // {
// //     [Header("カレンダーの設定")]
// //     public GameObject calendarCellPrefab; // Prefab (CalendarCell)
// //     public Transform gridParent; // 配置先 (Grid Layout Group)
// //     public TMP_Text monthTitle; // 「2025年10月」などを表示するText

// //     private DateTime currentMonth;

// //     void Start()
// //     {
// //         // 現在の月を初期表示
// //         currentMonth = DateTime.Now;
// //         GenerateCalendar(currentMonth);
// //     }

// //     /// <summary>
// //     /// 指定した月のカレンダーを生成する
// //     /// </summary>
// //     void GenerateCalendar(DateTime targetMonth)
// //     {
// //         // 既存セル削除
// //         foreach (Transform child in gridParent)
// //         {
// //             Destroy(child.gameObject);
// //         }

// //         // タイトル設定
// //         monthTitle.text = targetMonth.ToString("yyyy年 M月");

// //         // 月初情報
// //         DateTime firstDay = new DateTime(targetMonth.Year, targetMonth.Month, 1);
// //         int daysInMonth = DateTime.DaysInMonth(targetMonth.Year, targetMonth.Month);

// //         // 曜日（0=日曜, 1=月曜, ...）
// //         int startDayOfWeek = (int)firstDay.DayOfWeek;

// //         // 空白セル（前月分）を追加
// //         for (int i = 0; i < startDayOfWeek; i++)
// //         {
// //             Instantiate(calendarCellPrefab, gridParent);
// //         }

// //         // カレンダーセルを日付ごとに生成
// //         for (int day = 1; day <= daysInMonth; day++)
// //         {
// //             DateTime thisDay = new DateTime(targetMonth.Year, targetMonth.Month, day);

// //             GameObject cell = Instantiate(calendarCellPrefab, gridParent);
// //             TMP_Text dayText = cell.GetComponentInChildren<TMP_Text>();
// //             dayText.text = day.ToString();

// //             // 今日の日付を強調表示
// //             if (thisDay.Date == DateTime.Today)
// //             {
// //                 Image bg = cell.GetComponent<Image>();
// //                 if (bg != null)
// //                 {
// //                     bg.color = new Color(1f, 0.9f, 0.6f); // 薄い黄色でハイライト
// //                 }
// //             }

// //             // Buttonのクリックイベント登録（例：日付クリック時に出力）
// //             Button btn = cell.GetComponent<Button>();
// //             if (btn != null)
// //             {
// //                 DateTime clickedDate = thisDay; // キャプチャ用ローカル変数
// //                 btn.onClick.AddListener(() =>
// //                 {
// //                     Debug.Log("Clicked date: " + clickedDate.ToString("yyyy/MM/dd"));
// //                 });
// //             }
// //         }
// //     }

// //     /// <summary>
// //     /// 次の月へ
// //     /// </summary>
// //     public void NextMonth()
// //     {
// //         currentMonth = currentMonth.AddMonths(1);
// //         GenerateCalendar(currentMonth);
// //     }

// //     /// <summary>
// //     /// 前の月へ
// //     /// </summary>
// //     public void PreviousMonth()
// //     {
// //         currentMonth = currentMonth.AddMonths(-1);
// //         GenerateCalendar(currentMonth);
// //     }
// // }

// using UnityEngine;
// using UnityEngine.UI;
// using System;
// using TMPro;

// public class CalendarGenerator : MonoBehaviour
// {
//     [Header("カレンダーの設定")]
//     public GameObject calendarCellPrefab;  // Prefab (CalendarCell)
//     public Transform gridParent;           // 配置先 (Grid Layout Group)
//     public TMP_Text monthTitle;                // 「2025年10月」などを表示するText

//     private DateTime currentMonth;

//     void Start()
//     {
//         // 現在の月を初期表示
//         currentMonth = DateTime.Now;
//         GenerateCalendar(currentMonth);
//     }

//     /// <summary>
//     /// 指定した月のカレンダーを生成する
//     /// </summary>
//     void GenerateCalendar(DateTime targetMonth)
//     {
//         // 既存セル削除
//         foreach (Transform child in gridParent)
//         {
//             Destroy(child.gameObject);
//         }

//         // タイトル設定
//         monthTitle.text = targetMonth.ToString("yyyy年 M月");

//         // 月初情報
//         DateTime firstDay = new DateTime(targetMonth.Year, targetMonth.Month, 1);
//         int daysInMonth = DateTime.DaysInMonth(targetMonth.Year, targetMonth.Month);

//         // 曜日（0=日曜, 1=月曜, ...）
//         int startDayOfWeek = (int)firstDay.DayOfWeek;

//         // 空白セル（前月分）を追加
//         for (int i = 0; i < startDayOfWeek; i++)
//         {
//             Instantiate(calendarCellPrefab, gridParent);
//         }

//         // カレンダーセルを日付ごとに生成
//         for (int day = 1; day <= daysInMonth; day++)
//         {
//             DateTime thisDay = new DateTime(targetMonth.Year, targetMonth.Month, day);

//             GameObject cell = Instantiate(calendarCellPrefab, gridParent);
//             TMP_Text dayText = cell.GetComponentInChildren<TMP_Text>();
//             dayText.text = day.ToString();

//             // 今日の日付を強調表示
//             if (thisDay.Date == DateTime.Today)
//             {
//                 Image bg = cell.GetComponent<Image>();
//                 if (bg != null)
//                 {
//                     bg.color = new Color(1f, 0.9f, 0.6f); // 薄い黄色でハイライト
//                 }
//             }

//             // Buttonのクリックイベント登録（例：日付クリック時に出力）
//             Button btn = cell.GetComponent<Button>();
//             if (btn != null)
//             {
//                 DateTime clickedDate = thisDay; // キャプチャ用ローカル変数
//                 btn.onClick.AddListener(() =>
//                 {
//                     Debug.Log("Clicked date: " + clickedDate.ToString("yyyy/MM/dd"));
//                 });
//             }
//         }
//     }

//     /// <summary>
//     /// 次の月へ
//     /// </summary>
//     public void NextMonth()
//     {
//         currentMonth = currentMonth.AddMonths(1);
//         GenerateCalendar(currentMonth);
//     }

//     /// <summary>
//     /// 前の月へ
//     /// </summary>
//     public void PreviousMonth()
//     {
//         currentMonth = currentMonth.AddMonths(-1);
//         GenerateCalendar(currentMonth);
//     }
// }
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class CalendarGeneratorTMP : MonoBehaviour
{
    [Header("カレンダー設定")]
    public GameObject calendarCellPrefab;  // CalendarCell prefab
    public Transform gridParent;           // Grid Layout Group のある親
    public TMP_Text monthTitle;            // 「2025年10月」などのタイトル

    private DateTime currentMonth;

    void Start()
    {
        currentMonth = DateTime.Now;
        GenerateCalendar(currentMonth);
    }

    void GenerateCalendar(DateTime targetMonth)
    {
        // 既存セル削除
        foreach (Transform child in gridParent)
            Destroy(child.gameObject);

        // タイトル設定
        monthTitle.text = targetMonth.ToString("yyyy年 M月");

        // 対象月の情報
        DateTime firstDay = new DateTime(targetMonth.Year, targetMonth.Month, 1);
        int daysInMonth = DateTime.DaysInMonth(targetMonth.Year, targetMonth.Month);
        int startDayOfWeek = (int)firstDay.DayOfWeek; // 0=日曜, 6=土曜

        // 前月情報
        DateTime prevMonth = targetMonth.AddMonths(-1);
        int prevMonthDays = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);

        // 表示開始日（前月の一部を含む）
        int prevDaysToShow = startDayOfWeek;

        // トータル42セル（7列×6行）
        int totalCells = 42;

        for (int i = 0; i < totalCells; i++)
        {
            GameObject cell = Instantiate(calendarCellPrefab, gridParent);
            TMP_Text dayText = cell.GetComponentInChildren<TMP_Text>();
            Image bg = cell.GetComponent<Image>();
            Button btn = cell.GetComponent<Button>();

            DateTime cellDate;

            // 前月
            if (i < prevDaysToShow)
            {
                int day = prevMonthDays - prevDaysToShow + i + 1;
                cellDate = new DateTime(prevMonth.Year, prevMonth.Month, day);
                dayText.text = day.ToString();
                dayText.color = new Color(0.6f, 0.6f, 0.6f); // グレー表示
            }
            // 当月
            else if (i < prevDaysToShow + daysInMonth)
            {
                int day = i - prevDaysToShow + 1;
                cellDate = new DateTime(targetMonth.Year, targetMonth.Month, day);
                dayText.text = day.ToString();
                dayText.color = Color.black;

                // 今日をハイライト
                if (cellDate.Date == DateTime.Today)
                {
                    bg.color = new Color(1f, 0.9f, 0.6f);
                    dayText.color = Color.red;
                }
            }
            // 翌月
            else
            {
                int day = i - (prevDaysToShow + daysInMonth) + 1;
                DateTime nextMonth = targetMonth.AddMonths(1);
                cellDate = new DateTime(nextMonth.Year, nextMonth.Month, day);
                dayText.text = day.ToString();
                dayText.color = new Color(0.6f, 0.6f, 0.6f); // グレー表示
            }

            // クリックイベント登録
            if (btn != null)
            {
                DateTime clickedDate = cellDate;
                btn.onClick.AddListener(() =>
                {
                    Debug.Log($"Clicked: {clickedDate:yyyy/MM/dd}");
                });
            }
        }
    }

    public void NextMonth()
    {
        currentMonth = currentMonth.AddMonths(1);
        GenerateCalendar(currentMonth);
    }

    public void PreviousMonth()
    {
        currentMonth = currentMonth.AddMonths(-1);
        GenerateCalendar(currentMonth);
    }
}