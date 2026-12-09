
using System;
using System.Collections;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

public class DCAIARGoogleAuthBridge : MonoBehaviour
{
    [Header("Backend Configuration")]
    [SerializeField]
    private string backendBaseUrl = "http://YOUR-PC-IP:3000/api/v1";

    [Header("Authentication Screens")]
    [SerializeField] private GameObject loginScreen;
    [SerializeField] private GameObject createUsernameScreen;
    [SerializeField] private GameObject homeScreen;

    [Header("Create Username")]
    [SerializeField] private TMP_InputField usernameInput;

    private const string RefreshTokenKey = "DCAIAR_REFRESH_TOKEN";

    private string accessToken;

    [Serializable]
    private class GoogleRequest
    {
        public string idToken;
    }

    [Serializable]
    private class RefreshRequest
    {
        public string refreshToken;
    }

    [Serializable]
    private class UsernameRequest
    {
        public string username;
    }

    [Serializable]
    private class ApiResponse
    {
        public ApiData data;
        public ApiError error;
    }

    [Serializable]
    private class ApiData
    {
        public ApiUser user;
        public ApiTokens tokens;
        public bool needsUsername;
    }

    [Serializable]
    private class ApiUser
    {
        public string id;
        public string username;
        public string email;
    }

    [Serializable]
    private class ApiTokens
    {
        public string accessToken;
        public string refreshToken;
        public string tokenType;
        public int expiresIn;
    }

    [Serializable]
    private class ApiError
    {
        public string code;
        public string message;
    }

    private void OnEnable()
    {
        GoogleSignInManager.OnSignInSuccess += HandleGoogleSignIn;
    }

    private void OnDisable()
    {
        GoogleSignInManager.OnSignInSuccess -= HandleGoogleSignIn;
    }

    private void Start()
    {
        RestoreSession();
    }

    private void HandleGoogleSignIn(string idToken)
    {
        if (string.IsNullOrEmpty(idToken))
        {
            Debug.LogError("[DCAIAR Auth] Google ID token is empty.");
            return;
        }

        StartCoroutine(SendGoogleToken(idToken));
    }

    private IEnumerator SendGoogleToken(string idToken)
    {
        string url = backendBaseUrl.TrimEnd('/') + "/auth/google";

        GoogleRequest body = new GoogleRequest
        {
            idToken = idToken
        };

        string json = JsonUtility.ToJson(body);

        using (UnityWebRequest request = CreateJsonRequest("POST", url, json))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(
                    "[DCAIAR Auth] Google authentication failed: " +
                    request.downloadHandler.text
                );
                yield break;
            }

            ApiResponse response =
                JsonUtility.FromJson<ApiResponse>(
                    request.downloadHandler.text
                );

            if (response == null || response.data == null ||
                response.data.tokens == null)
            {
                Debug.LogError("[DCAIAR Auth] Invalid Google authentication response.");
                yield break;
            }

            SaveTokens(response.data.tokens);

            if (response.data.needsUsername ||
                response.data.user == null ||
                string.IsNullOrEmpty(response.data.user.username))
            {
                ShowScreen(createUsernameScreen);
            }
            else
            {
                ShowScreen(homeScreen);
            }
        }
    }

    public void SubmitUsername()
    {
        if (usernameInput == null)
        {
            Debug.LogError("[DCAIAR Auth] Username Input Field is not assigned.");
            return;
        }

        string username = usernameInput.text.Trim();

        if (string.IsNullOrEmpty(username))
        {
            Debug.LogWarning("[DCAIAR Auth] Please enter a username.");
            return;
        }

        if (string.IsNullOrEmpty(accessToken))
        {
            Debug.LogError("[DCAIAR Auth] Access token is missing. Please sign in again.");
            return;
        }

        StartCoroutine(SendUsername(username));
    }

    private IEnumerator SendUsername(string username)
    {
        string url = backendBaseUrl.TrimEnd('/') + "/me/username";

        UsernameRequest body = new UsernameRequest
        {
            username = username
        };

        string json = JsonUtility.ToJson(body);

        using (UnityWebRequest request = CreateJsonRequest("PATCH", url, json))
        {
            request.SetRequestHeader(
                "Authorization",
                "Bearer " + accessToken
            );

            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(
                    "[DCAIAR Auth] Username submission failed: " +
                    request.downloadHandler.text
                );
                yield break;
            }

            ApiResponse response =
                JsonUtility.FromJson<ApiResponse>(
                    request.downloadHandler.text
                );

            if (response == null || response.data == null ||
                response.data.user == null)
            {
                Debug.LogError("[DCAIAR Auth] Invalid username response.");
                yield break;
            }

            Debug.Log("[DCAIAR Auth] Username successfully created.");
            ShowScreen(homeScreen);
        }
    }

    private void RestoreSession()
    {
        string savedToken =
            PlayerPrefs.GetString(RefreshTokenKey, "");

        if (string.IsNullOrEmpty(savedToken))
            return;

        StartCoroutine(RefreshSession(savedToken));
    }

    private IEnumerator RefreshSession(string refreshToken)
    {
        string url = backendBaseUrl.TrimEnd('/') + "/auth/refresh";

        RefreshRequest body = new RefreshRequest
        {
            refreshToken = refreshToken
        };

        string json = JsonUtility.ToJson(body);

        using (UnityWebRequest request = CreateJsonRequest("POST", url, json))
        {
            yield return request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning(
                    "[DCAIAR Auth] Session refresh failed. Login required."
                );

                PlayerPrefs.DeleteKey(RefreshTokenKey);
                PlayerPrefs.Save();

                ShowScreen(loginScreen);
                yield break;
            }

            ApiResponse response =
                JsonUtility.FromJson<ApiResponse>(
                    request.downloadHandler.text
                );

            if (response == null || response.data == null ||
                response.data.tokens == null)
            {
                Debug.LogError("[DCAIAR Auth] Invalid refresh response.");

                PlayerPrefs.DeleteKey(RefreshTokenKey);
                PlayerPrefs.Save();

                ShowScreen(loginScreen);
                yield break;
            }

            SaveTokens(response.data.tokens);

            if (response.data.user == null ||
                string.IsNullOrEmpty(response.data.user.username))
            {
                ShowScreen(createUsernameScreen);
            }
            else
            {
                ShowScreen(homeScreen);
            }
        }
    }

    private void SaveTokens(ApiTokens tokens)
    {
        accessToken = tokens.accessToken;

        PlayerPrefs.SetString(
            RefreshTokenKey,
            tokens.refreshToken
        );

        PlayerPrefs.Save();

        Debug.Log("[DCAIAR Auth] Session tokens saved.");
    }

    private UnityWebRequest CreateJsonRequest(
        string method,
        string url,
        string json
    )
    {
        UnityWebRequest request = new UnityWebRequest(url, method);

        byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

        request.uploadHandler = new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = new DownloadHandlerBuffer();

        request.SetRequestHeader(
            "Content-Type",
            "application/json"
        );

        return request;
    }

    private void ShowScreen(GameObject targetScreen)
    {
        if (targetScreen == null)
        {
            Debug.LogError(
                "[DCAIAR Auth] Screen reference is not assigned."
            );
            return;
        }

        if (loginScreen != null)
            loginScreen.SetActive(false);

        if (createUsernameScreen != null)
            createUsernameScreen.SetActive(false);

        if (homeScreen != null)
            homeScreen.SetActive(false);

        targetScreen.SetActive(true);
    }

    public string GetAccessToken()
    {
        return accessToken;
    }
}
