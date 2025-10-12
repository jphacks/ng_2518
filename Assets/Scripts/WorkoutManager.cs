using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class WorkoutManager : MonoBehaviour
{
    // ▼▼▼ 変更点①：Positioning（位置合わせ）の状態を削除 ▼▼▼
    private enum WorkoutState { ShowingInstruction, Countdown, Detecting, Finished }
    private WorkoutState _currentState;

    // ▼▼▼ 変更点②：PositionGuideへの参照を削除 ▼▼▼
    [Header("関連コンポーネント")]
    [SerializeField] private SquatDetector squatDetector;
    
    [Header("UI要素")]
    [Tooltip("説明UI要素の親パネル")]
    [SerializeField] private GameObject instructionPanel;
    [Tooltip("カウントダウンを表示するテキスト")]
    [SerializeField] private TextMeshProUGUI countdownText;
    
    [Header("説明フェーズの設定")]
    [Tooltip("交互に表示する説明画像")]
    [SerializeField] private List<RawImage> instructionImages;
    [Tooltip("画像を切り替える間隔（秒）")]
    [SerializeField] private float imageSwitchInterval = 2.0f;
    [Tooltip("説明全体を表示する合計時間（秒）")]
    [SerializeField] private float totalInstructionTime = 8.0f;

    [Header("時間設定")]
    [Tooltip("カウントダウンの秒数")]
    [SerializeField] private int countdownSeconds = 3;
    // positionHoldTimeは不要になったので削除
    
    void Start()
    {
        StartCoroutine(WorkoutFlow());
    }

    private IEnumerator WorkoutFlow()
    {
        // ----- ステップ1: 説明表示 -----
        _currentState = WorkoutState.ShowingInstruction;
        Debug.Log("説明を表示します...");

        instructionPanel.SetActive(true);
        countdownText.gameObject.SetActive(false);
        if (squatDetector != null) squatDetector.IsActive = false;

        if (instructionImages != null && instructionImages.Count > 0)
        {
            float instructionTimer = 0f;
            int currentImageIndex = 0;
            for (int i = 0; i < instructionImages.Count; i++)
            {
                instructionImages[i].gameObject.SetActive(i == currentImageIndex);
            }
            while (instructionTimer < totalInstructionTime)
            {
                yield return new WaitForSeconds(imageSwitchInterval);
                instructionTimer += imageSwitchInterval;
                instructionImages[currentImageIndex].gameObject.SetActive(false);
                currentImageIndex = (currentImageIndex + 1) % instructionImages.Count;
                instructionImages[currentImageIndex].gameObject.SetActive(true);
            }
        }
        else 
        {
            yield return new WaitForSeconds(totalInstructionTime);
        }

        // ▼▼▼ 変更点③：位置合わせのステップを丸ごと削除 ▼▼▼
        // ----- (旧ステップ2: 位置合わせ) はここにありましたが、削除されました -----
        
        // ----- ステップ2 (旧ステップ3): カウントダウン -----
        _currentState = WorkoutState.Countdown;
        Debug.Log("カウントダウンを開始します...");

        instructionPanel.SetActive(false); // 説明パネルを非表示に
        countdownText.gameObject.SetActive(true);

        for (int i = countdownSeconds; i > 0; i--)
        {
            countdownText.text = i.ToString();
            yield return new WaitForSeconds(1);
        }

        countdownText.text = "START!";
        yield return new WaitForSeconds(1);

        // ----- ステップ3 (旧ステップ4): スクワット検出開始 -----
        _currentState = WorkoutState.Detecting;
        Debug.Log("ワークアウト開始！");

        countdownText.gameObject.SetActive(false);
        if (squatDetector != null) squatDetector.IsActive = true;
    }
}