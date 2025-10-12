using UnityEngine;
using UnityEngine.UI;
using System;
using System.IO;

public class LogSceneManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject selectPanel;     // 撮影 or カメラロール選択パネル
    public Button takePhotoButton;
    public Button chooseGalleryButton;

    public GameObject previewPanel;
    public RawImage previewImage;
    public Button saveButton;
    public Button retakeButton;

    private Texture2D capturedTexture;
    private DateTime selectedDate;

    void Start()
    {
        selectPanel.SetActive(false);
        previewPanel.SetActive(false);

        takePhotoButton.onClick.AddListener(OpenCamera);
        chooseGalleryButton.onClick.AddListener(OpenGallery);
        saveButton.onClick.AddListener(SavePhoto);
        retakeButton.onClick.AddListener(() => selectPanel.SetActive(true));
    }

    // カレンダーの日付がクリックされた時
    public void OnDateCellClicked(DateTime date)
    {
        selectedDate = date;
        selectPanel.SetActive(true);
    }

    // カメラを開く
    void OpenCamera()
    {
        selectPanel.SetActive(false);

        NativeCamera.TakePicture((path) =>
        {
            if (!string.IsNullOrEmpty(path))
            {
                Texture2D texture = NativeCamera.LoadImageAtPath(path, 1024);
                if (texture != null)
                    ShowPreview(texture);
            }
        }, maxSize: 1024);
    }

    // ギャラリーから選択
    void OpenGallery()
    {
        selectPanel.SetActive(false);

        NativeGallery.GetImageFromGallery((path) =>
        {
            if (!string.IsNullOrEmpty(path))
            {
                Texture2D texture = NativeGallery.LoadImageAtPath(path, 1024);
                if (texture != null)
                    ShowPreview(texture);
            }
        }, "写真を選択", "image/*");
    }

    // プレビュー表示
    void ShowPreview(Texture2D texture)
    {
        capturedTexture = texture;
        previewImage.texture = texture;
        previewPanel.SetActive(true);
    }

    // 保存
    void SavePhoto()
    {
        if (capturedTexture == null) return;

        string dir = Path.Combine(Application.persistentDataPath, "Photos");
        if (!Directory.Exists(dir))
            Directory.CreateDirectory(dir);

        string filename = selectedDate.ToString("yyyy-MM-dd") + ".png";
        string savePath = Path.Combine(dir, filename);

        File.WriteAllBytes(savePath, capturedTexture.EncodeToPNG());
        previewPanel.SetActive(false);

        Debug.Log($"📸 {selectedDate:yyyy/MM/dd} の写真を保存しました: {savePath}");
    }
}
