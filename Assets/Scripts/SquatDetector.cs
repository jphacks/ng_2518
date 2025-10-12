using System.Collections; // Coroutineを使うために必要
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Mediapipe.Tasks.Components.Containers;
using System;
using UnityEngine.SceneManagement;

public class SquatDetector : MonoBehaviour
{
    public event Action<SquatState> OnStateChanged;

    public enum SquatState
    {
        Stand,
        Squat,
        None
    }
    public SquatState currentState = SquatState.None;

    [Header("判定のしきい値")]
    [SerializeField, Range(0, 180)] private float squatKneeAngleThreshold = 140.0f;
    [SerializeField, Range(0, 180)] private float standKneeAngleThreshold = 170.0f;

    [Header("フォームチェック")]
    [SerializeField, Range(0, 90)] private float maxTorsoLeanAngle = 20.0f;

    [Header("カウンター")]
    [SerializeField] private TextMeshProUGUI squatCountText;
    [SerializeField] private TextMeshProUGUI squatGoalCountText;
    [SerializeField] private TextMeshProUGUI ClearText;
    // private int squatCount = 0; // GameManagerの変数を使うのでコメントアウト
    // private bool isSquatting = false;
    private volatile bool uiNeedsUpdate = false;

    // ▼▼▼ 変更点①：残り回数表示用の変数を追加 ▼▼▼
    [Header("残り回数表示")]
    [Tooltip("残り回数を中央に表示するためのUIテキスト")]
    [SerializeField] private TextMeshProUGUI remainingCountText;
    [Tooltip("残り回数を表示する秒数")]
    [SerializeField] private float remainingCountDisplayTime = 1.5f;
    private Coroutine _showRemainingCoroutine; // コルーチンを管理するための変数

    public bool IsActive = false;

    void Start()
    {
        UpdateCountText();
        squatGoalCountText.text = $"{GameManager.Instance.SquatGoalCount}";
        // ▼▼▼ 変更点②：残り回数テキストを非表示で開始する ▼▼▼
        if (remainingCountText != null)
        {
            remainingCountText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (uiNeedsUpdate)
        {
            UpdateCountText();
            uiNeedsUpdate = false;
        }

        // ゲームクリア条件を毎フレームチェック
        // IsActiveがtrueの時だけクリア判定を行うようにすると、より安全です
        if (IsActive && GameManager.Instance.SquatGoalCount != 9999 && GameManager.Instance.SquatTempCount >= GameManager.Instance.SquatGoalCount)
        {
            Debug.Log("ゲームクリア！お疲れ様でした！");
            if (ClearText != null)
            {
                ClearText.gameObject.SetActive(true);
            }
            this.enabled = false; // これ以上カウントしないようにスクリプト自体を無効化
            GameManager.Instance.SquatGoalCount = 0;
            SceneManager.LoadScene("ResultScene");
        }
    }

    public void Detect(IReadOnlyList<NormalizedLandmark> landmarks)
    {
        if (!IsActive) { return; }
        if (landmarks == null || landmarks.Count == 0) { return; }

        var rightShoulder = landmarks[12];
        var rightHip = landmarks[24];
        var rightKnee = landmarks[26];
        var rightAnkle = landmarks[28];

        if (rightShoulder.visibility < 0.3f || rightHip.visibility < 0.3f || rightKnee.visibility < 0.3f || rightAnkle.visibility < 0.3f) { return; }

        float kneeAngle = CalculateAngle(rightHip, rightKnee, rightAnkle);
        float torsoAngle = CalculateTorsoAngle(rightShoulder, rightHip);

        Debug.Log($"状態変化: {currentState}, 膝角度: {kneeAngle:F1}, 体幹角度: {torsoAngle:F1}");

        var previousState = currentState;

        if (kneeAngle < squatKneeAngleThreshold)
        {
            currentState = SquatState.Squat;
        }
        else if (kneeAngle > standKneeAngleThreshold)
        {
            currentState = SquatState.Stand;
        }

        if (previousState == SquatState.Squat && currentState == SquatState.Stand)
        {
            // GameManagerの回数を使うように変更
            GameManager.Instance.SquatTempCount++;
            if (GameManager.Instance.currentDate == DateTime.Now){}
            {
                GameManager.Instance.SquatDayCount++;
            }
            uiNeedsUpdate = true;
            Debug.Log($"スクワット成功！ 現在の回数: {GameManager.Instance.SquatTempCount}");

            // ▼▼▼ 変更点③：残り回数をチェックして、コルーチンを開始する処理 ▼▼▼
            int goalCount = GameManager.Instance.SquatGoalCount;
            int currentCount = GameManager.Instance.SquatTempCount;
            int remainingCount = goalCount - currentCount;

            // 目標回数が設定されており、残り5回から1回までの間に表示
            if (goalCount != 9999 && remainingCount <= 5 && remainingCount > 0)
            {
                // 既に表示中のコルーチンがあれば停止（連続で成功した場合の表示をリセットするため）
                if (_showRemainingCoroutine != null)
                {
                    StopCoroutine(_showRemainingCoroutine);
                }
                _showRemainingCoroutine = StartCoroutine(ShowRemainingCount(remainingCount));
            }
        }

        // ... (以降のコードは変更なし) ...
        if (torsoAngle > maxTorsoLeanAngle)
        {
            Debug.LogWarning($"フォーム警告: 体が前に倒れすぎています！ (現在: {torsoAngle:F1}度, 基準: {maxTorsoLeanAngle}度)");
        }
        if (currentState != previousState)
        {
            OnStateChanged?.Invoke(currentState);
            Debug.Log($"状態変化: {currentState}, 膝角度: {kneeAngle:F1}, 体幹角度: {torsoAngle:F1}");
        }
    }

    private void UpdateCountText()
    {
        if (squatCountText != null)
        {
            // GameManagerの回数を表示するように変更
            squatCountText.text = $" {GameManager.Instance.SquatTempCount}";
        }
    }

    // ▼▼▼ 変更点④：残り回数を一時的に表示するためのコルーチンを追加 ▼▼▼
    private IEnumerator ShowRemainingCount(int count)
    {
        if (remainingCountText != null)
        {
            remainingCountText.text = $"{count} ";
            remainingCountText.gameObject.SetActive(true);

            yield return new WaitForSeconds(remainingCountDisplayTime);

            remainingCountText.gameObject.SetActive(false);
        }
    }

    private float CalculateAngle(NormalizedLandmark p1, NormalizedLandmark p2, NormalizedLandmark p3)
    {
        Vector2 v1 = new Vector2(p1.x - p2.x, -(p1.y - p2.y));
        Vector2 v2 = new Vector2(p3.x - p2.x, -(p3.y - p2.y));
        return Vector2.Angle(v1, v2);
    }

    private float CalculateTorsoAngle(NormalizedLandmark shoulder, NormalizedLandmark hip)
    {
        Vector2 torsoVector = new Vector2(hip.x - shoulder.x, -(hip.y - shoulder.y));
        Vector2 verticalVector = Vector2.down;
        return Vector2.Angle(torsoVector, verticalVector);
    }

    // ▼▼▼ 抜け落ちていた中止ボタンの処理を正しく追加しました ▼▼▼
    public void stopButton()
    {
        // このスクリプトを無効化して、Detectメソッドが動かないようにする
        this.enabled = false;
        // GameManagerの目標回数をリセット（任意）
        GameManager.Instance.SquatGoalCount = 0;
        // リザルトシーンに遷移する
        SceneManager.LoadScene("ResultScene");
    }
}