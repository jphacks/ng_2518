using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;

/// <summary>
/// 日付ごとの写真管理クラス（Singleton）
/// </summary>
public class CalendarPhotoManager : MonoBehaviour
{
    public static CalendarPhotoManager Instance;

    private Dictionary<string, string> datePhotoPaths = new Dictionary<string, string>();

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);
    }

    public void SetPhoto(DateTime date, Texture2D texture)
    {
        string key = date.ToString("yyyyMMdd");
        string path = Application.persistentDataPath + "/" + key + ".png";

        File.WriteAllBytes(path, texture.EncodeToPNG());

        if (!datePhotoPaths.ContainsKey(key))
            datePhotoPaths.Add(key, path);
        else
            datePhotoPaths[key] = path;
    }

    public Texture2D GetPhoto(DateTime date)
    {
        string key = date.ToString("yyyyMMdd");
        if (datePhotoPaths.ContainsKey(key) && File.Exists(datePhotoPaths[key]))
        {
            byte[] data = File.ReadAllBytes(datePhotoPaths[key]);
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(data);
            return tex;
        }
        return null;
    }
}