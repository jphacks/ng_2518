using System.Collections;
using UnityEngine;

// AudioSourceコンポーネントがアタッチされていることを保証する
[RequireComponent(typeof(AudioSource))]
public class PlaySoundAfterDelay : MonoBehaviour
{
    // 音を鳴らすまでの待機時間（秒）
    // Inspectorから変更できるようにpublicにしています
    public float delay = 1.0f;

    public AudioClip sound1;
    public AudioClip sound2;

    private AudioSource audioSource;
    void Start()
    {
        // このスクリプトがアタッチされているGameObjectからAudioSourceコンポーネントを取得
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(sound1);

        // コルーチンを開始
        StartCoroutine(PlaySoundCoroutine());
    }

    private IEnumerator PlaySoundCoroutine()
    {
        // 指定した秒数だけ待機する
        yield return new WaitForSeconds(delay);

        // 音を再生する
        // audioSourceがnullでないことを念のため確認
        if (audioSource != null)
        {
            audioSource.PlayOneShot(sound2);
        }
    }
}