
using UnityEngine;
using UnityEngine.SceneManagement;

public class ARSceneLoader : MonoBehaviour
{
    public void OpenARCamera()
    {
        SceneManager.LoadScene("ARCamera");
    }

    public void ReturnToMain()
    {
        SceneManager.LoadScene("DCAIAR_Main");
    }
}
