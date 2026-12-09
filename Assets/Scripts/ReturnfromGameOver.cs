using UnityEngine;
using UnityEngine.SceneManagement;

public class ReturnFromGameOver : MonoBehaviour
{
    public void LoadSettings()
    {
        SceneManager.LoadScene("Title Screen");
    }
}
