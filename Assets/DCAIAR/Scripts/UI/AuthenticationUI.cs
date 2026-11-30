
using UnityEngine;

public class AuthenticationUI : MonoBehaviour
{
    public GameObject loginScreen;
    public GameObject signUpScreen;

    public void ShowLogin()
    {
        loginScreen.SetActive(true);
        signUpScreen.SetActive(false);
    }

    public void ShowSignUp()
    {
        loginScreen.SetActive(false);
        signUpScreen.SetActive(true);
    }
}