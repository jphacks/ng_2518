using System.Collections.Generic;
using UnityEngine;
using Mediapipe.Tasks.Components.Containers;
using TMPro;

public class PositionGuide : MonoBehaviour
{
    [Header("UI")]
    [Tooltip("ユーザーへの指示を表示するテキスト")]
    [SerializeField] private TextMeshProUGUI instructionText;

    [Header("判定パラメータ")]
    [Tooltip("画面の左右中央とみなす範囲 (0-1)")]
    [SerializeField, Range(0, 1)] private float centerXThreshold = 0.1f; // (中心から±10%)
    [Tooltip("適正な距離とみなす、肩幅の最小値 (0-1)")]
    [SerializeField, Range(0, 1)] private float minShoulderWidth = 0.2f;
    [Tooltip("適正な距離とみなす、肩幅の最大値 (0-1)")]
    [SerializeField, Range(0, 1)] private float maxShoulderWidth = 0.5f;

    // 外部から現在の状態を参照するためのプロパティ
    public bool IsInPosition { get; private set; } = false;

    public void CheckPosition(IReadOnlyList<NormalizedLandmark> landmarks)
    {
        if (landmarks == null || landmarks.Count == 0)
        {
            IsInPosition = false;
            UpdateInstruction("カメラの前に立ってください");
            return;
        }
        
        var rightShoulder = landmarks[12];
        var leftShoulder = landmarks[11];
        var nose = landmarks[0];

        // 重要なキーポイントが見えているかチェック
        if (rightShoulder.visibility < 0.7f || leftShoulder.visibility < 0.7f || nose.visibility < 0.7f)
        {
            IsInPosition = false;
            UpdateInstruction("体全体が映るようにしてください");
            return;
        }

        // 1. 左右の位置が中央に近いか
        bool isCentered = Mathf.Abs(nose.x - 0.5f) < centerXThreshold;
        if (!isCentered)
        {
            IsInPosition = false;
            UpdateInstruction(nose.x < 0.5f ? "もう少し右に動いてください" : "もう少し左に動いてください");
            return;
        }
        
        // 2. カメラとの距離が適切か（肩幅で判断）
        float shoulderWidth = Mathf.Abs(rightShoulder.x - leftShoulder.x);
        bool isDistanceOk = shoulderWidth > minShoulderWidth && shoulderWidth < maxShoulderWidth;
        if (!isDistanceOk)
        {
            IsInPosition = false;
            UpdateInstruction(shoulderWidth < minShoulderWidth ? "もう少しカメラに近づいてください" : "もう少しカメラから離れてください");
            return;
        }

        // 全ての条件をクリア
        IsInPosition = true;
        UpdateInstruction("OK! その場で待機してください...");
    }

    private void UpdateInstruction(string message)
    {
        if (instructionText != null && instructionText.text != message)
        {
            instructionText.text = message;
        }
    }

    // WorkoutManagerから呼ばれる
    public void SetActive(bool isActive)
    {
        instructionText.gameObject.SetActive(isActive);
    }
}