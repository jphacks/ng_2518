using UnityEngine;

// Animatorコンポーネントが必須であることを示す
[RequireComponent(typeof(Animator))]
public class VRMAnimationController : MonoBehaviour
{
    [Header("監視対象")]
    [Tooltip("状態を監視したいSquatDetectorを指定してください")]
    [SerializeField] private SquatDetector squatDetector;

    [Header("Animator設定")]
    [Tooltip("Animatorで設定した、ハンドルを握っている状態を示すbool型パラメータ名")]
    [SerializeField] private string grabbingParameterName = "IsGrabbing"; // デフォルト名を "IsGrabbing" に変更

    private Animator _animator;

    void Start()
    {
        // 自身のAnimatorコンポーネントを取得
        _animator = GetComponent<Animator>();

        // SquatDetectorが設定されていなければエラーを出し、処理を中断する
        if (squatDetector == null)
        {
            Debug.LogError("SquatDetectorが設定されていません！ Inspectorから設定してください。", this.gameObject);
            return;
        }

        // パラメータ名が空欄でないかチェック
        if (string.IsNullOrEmpty(grabbingParameterName))
        {
            Debug.LogError("Grabbing Parameter Nameが設定されていません！ Inspectorから設定してください。", this.gameObject);
            return;
        }

        // SquatDetectorの状態変化イベント（OnStateChanged）を受け取るメソッドを登録する
        squatDetector.OnStateChanged += HandleStateChange;
    }

    // オブジェクトが破棄されるときに呼ばれる
    void OnDestroy()
    {
        // メモリリークを防ぐため、登録したイベントを必ず解除する
        if (squatDetector != null)
        {
            squatDetector.OnStateChanged -= HandleStateChange;
        }
    }

    // SquatDetectorから状態変化が通知されたときに呼び出されるメソッド
    private void HandleStateChange(SquatDetector.SquatState newState)
    {
        // 状態に応じてAnimatorのパラメータを更新する
        switch (newState)
        {
            // ハンドルを受け取った状態（Squat）になったら
            case SquatDetector.SquatState.Squat:
                _animator.SetBool(grabbingParameterName, true);
                break;
            
            // 待機状態（Stand）になったら
            case SquatDetector.SquatState.Stand:
                _animator.SetBool(grabbingParameterName, false);
                break;
        }
    }
}