using System.Linq;
using UnityEngine;
using UnityEngine.UI; // UIコンポーネントを扱うために必要

public class FrontCameraController : MonoBehaviour
{
    // Unityエディタから設定する
    public RawImage rawImage;

    private WebCamTexture webCamTexture;

    void Start()
    {
        // 利用可能なカメラデバイスの中から、前面カメラを探す
        WebCamDevice frontCamera = WebCamTexture.devices.FirstOrDefault(device => device.isFrontFacing);

        // 前面カメラが見つからない場合は、デフォルトのカメラを使用
        if (frontCamera.name == null)
        {
            Debug.LogError("前面カメラが見つかりません。");
            // デバイスが一つでもあればそれを使う
            if (WebCamTexture.devices.Length > 0)
            {
                 Debug.Log("デフォルトのカメラを使用します。");
                 frontCamera = WebCamTexture.devices[0];
            }
            else
            {
                Debug.LogError("利用可能なカメラがありません。");
                return;
            }
        }
        
        // WebCamTextureを初期化
        // 第2, 第3引数で解像度を指定できますが、省略するとデバイスのデフォルト解像度が使われます
        webCamTexture = new WebCamTexture(frontCamera.name);

        // RawImageのテクスチャにWebCamTextureを割り当てる
        rawImage.texture = webCamTexture;
        
        // 映像の向きを正しく補正する
        rawImage.transform.localEulerAngles = new Vector3(0, 0, -webCamTexture.videoRotationAngle);

        // カメラのキャプチャを開始
        webCamTexture.Play();

        Debug.Log("カメラのキャプチャを開始しました: " + webCamTexture.deviceName);
    }

    void OnDestroy()
    {
        // アプリケーション終了時やオブジェクト破棄時にカメラリソースを解放
        if (webCamTexture != null && webCamTexture.isPlaying)
        {
            webCamTexture.Stop();
        }
    }
}