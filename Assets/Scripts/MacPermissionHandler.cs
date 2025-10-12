using UnityEngine;
using System.Collections; // コルーチンのために必要

public class MacPermissionHandler : MonoBehaviour
{
    IEnumerator Start()
    {
        // macOS/Windowsでは Application.RequestUserAuthorization を使う
        // WebCamへのアクセス許可をリクエストする
        yield return Application.RequestUserAuthorization(UserAuthorization.WebCam);

        if (Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            Debug.Log("WebCamへのアクセスが許可されました。");
        }
        else
        {
            Debug.LogWarning("WebCamへのアクセスが拒否されました。");
        }
    }
}