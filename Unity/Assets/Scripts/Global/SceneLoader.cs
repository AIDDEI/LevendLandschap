using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    // Load a scene by name
    public void ChangeScene(string name)
    {
        SceneManager.LoadScene(name);
    }

    // Load a scene by build index
    public void ChangeScene(int index)
    {
        SceneManager.LoadScene(index);
    }

    // Quit the application, or stop play mode when running in the Unity Editor
    public void Quit()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #else
        Application.Quit();
        #endif
    }
}
