using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine.SceneManagement;

/// <summary>
/// カレンダー生成＆写真表示クラス
/// </summary>
public class CalendarGeneratorTMP : MonoBehaviour
{
    [Header("カレンダー設定")]
    public GameObject calendarCellPrefab;  // CalendarCell prefab
    public Transform gridParent;           // Grid Layout Group の親
    public TMP_Text monthTitle;            // 「2025年10月」などのタイトル
    public LogSceneManager logManager;
    //public PhotoCapture photoCapturePrefab; // PhotoCapture コンポーネントがあるオブジェクト

    private DateTime currentMonth;

    void Start()
    {
        currentMonth = DateTime.Now;
        GenerateCalendar(currentMonth);
    }

    void GenerateCalendar(DateTime targetMonth)
    {
        foreach (Transform child in gridParent)
            Destroy(child.gameObject);

        monthTitle.text = targetMonth.ToString("yyyy年\nM月");

        DateTime firstDay = new DateTime(targetMonth.Year, targetMonth.Month, 1);
        int daysInMonth = DateTime.DaysInMonth(targetMonth.Year, targetMonth.Month);
        int startDayOfWeek = (int)firstDay.DayOfWeek;

        DateTime prevMonth = targetMonth.AddMonths(-1);
        int prevMonthDays = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);

        int totalCells = 35;

        for (int i = 0; i < totalCells; i++)
        {
            GameObject cell = Instantiate(calendarCellPrefab, gridParent);
            TMP_Text dayText = cell.GetComponentInChildren<TMP_Text>();
            Image bg = cell.GetComponent<Image>();
            Button btn = cell.GetComponent<Button>();

            DateTime cellDate;

            // 前月
            if (i < startDayOfWeek)
            {
                int day = prevMonthDays - startDayOfWeek + i + 1;
                cellDate = new DateTime(prevMonth.Year, prevMonth.Month, day);
                dayText.text = day.ToString();
                dayText.color = new Color(0.6f, 0.6f, 0.6f);
            }
            // 当月
            else if (i < startDayOfWeek + daysInMonth)
            {
                int day = i - startDayOfWeek + 1;
                cellDate = new DateTime(targetMonth.Year, targetMonth.Month, day);
                dayText.text = day.ToString();
                dayText.color = Color.black;

                if (cellDate.Date == DateTime.Today)
                {
                    bg.color = new Color(1f, 0.9f, 0.6f);
                    dayText.color = Color.red;
                }
            }
            // 翌月
            else
            {
                int day = i - (startDayOfWeek + daysInMonth) + 1;
                DateTime nextMonth = targetMonth.AddMonths(1);
                cellDate = new DateTime(nextMonth.Year, nextMonth.Month, day);
                dayText.text = day.ToString();
                dayText.color = new Color(0.6f, 0.6f, 0.6f);
            }

            // 保存済み写真があれば表示
            Texture2D savedPhoto = CalendarPhotoManager.Instance.GetPhoto(cellDate);
            if (savedPhoto != null && bg != null)
            {
                Sprite sprite = Sprite.Create(savedPhoto, new Rect(0, 0, savedPhoto.width, savedPhoto.height),
                                              new Vector2(0.5f, 0.5f));
                bg.sprite = sprite;
                bg.type = Image.Type.Sliced; // 必要に応じて
            }

            // クリックイベント
            if (btn != null)
            {
                DateTime clickedDate = cellDate;
                btn.onClick.AddListener(() => logManager.OnDateCellClicked(clickedDate));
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