using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // TextMeshProを使用するために必要
using UnityEngine.UI; // ButtonやInputFieldなどUI要素を使用するために必要

public class SquatGoalCount : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI squatGoalCountText; // Inspectorで設定するテキスト
    [SerializeField] private TMP_InputField inputField;          // Inspectorで設定するInputField

    void Start()
    {
        // GameManagerの初期値が0でない場合、それを表示するためStartでもテキストを更新
        UpdateGoalCount(GameManager.Instance.SquatGoalCount);

        // InputFieldの入力が完了した時に関数を呼び出すようにリスナーを登録
        if (inputField != null)
        {
            inputField.onEndEdit.AddListener(OnInputEndEdit);
        }
    }

    // Updateは毎フレーム呼ばれるため、値が変更された時だけテキストを更新する方が効率的。
    // ですが、GameManagerの値を他のスクリプトからも変更する可能性があるため、
    // Updateで常に同期する現在の実装でも問題ありません。
    void Update()
    {
        // InputFieldが選択されている間は、ボタン操作によるテキストの更新を避ける
        if (inputField != null && inputField.isFocused)
        {
            return;
        }

        // GameManagerの値とテキスト表示を同期
        if (squatGoalCountText != null)
        {
            squatGoalCountText.text = $"{GameManager.Instance.SquatGoalCount}回";
        }
        
        // GameManagerの値とInputFieldの表示を同期
        // (ただし、文字列に変換して比較しないと無限ループのようになるので注意)
        if (inputField != null && inputField.text != GameManager.Instance.SquatGoalCount.ToString())
        {
            inputField.text = GameManager.Instance.SquatGoalCount.ToString();
        }
    }
    
    // --- ボタン用の関数 ---

    public void ShokyuuButton()
    {
        UpdateGoalCount(10);
    }

    public void ChukyuButton()
    {
        UpdateGoalCount(15);
    }

    public void JokyuButton()
    {
        UpdateGoalCount(20);
    }

    public void EndlessButton()
    {
        UpdateGoalCount(9999);
    }

    // --- InputField用の関数 ---

    // InputFieldの編集が終わった時に呼ばれる関数
    private void OnInputEndEdit(string text)
    {
        // 入力された文字列が数値に変換できるか試す
        if (int.TryParse(text, out int value))
        {
            // 変換できたら値を更新
            UpdateGoalCount(value);
        }
        else
        {
            // 変換できなかった場合（空文字や文字列が入力されたなど）は、現在の値に戻す
            inputField.text = GameManager.Instance.SquatGoalCount.ToString();
            Debug.LogWarning("無効な値が入力されました。数値を入力してください。");
        }
    }
    
    // --- 値を更新し、UIに反映させる共通の関数 ---
    private void UpdateGoalCount(int newCount)
    {
        GameManager.Instance.SquatGoalCount = newCount;
        
        // テキストの表示を更新
        if (squatGoalCountText != null)
        {
            squatGoalCountText.text = $"{newCount}回";
        }

        // InputFieldの表示も更新
        if (inputField != null)
        {
            inputField.text = newCount.ToString();
        }
    }

    // このオブジェクトが破棄される時にリスナーを解除（メモリリーク防止）
    private void OnDestroy()
    {
        if (inputField != null)
        {
            inputField.onEndEdit.RemoveListener(OnInputEndEdit);
        }
    }
}