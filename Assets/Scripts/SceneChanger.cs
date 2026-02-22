using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    public void LoadWithDelay(string name)
    { 
        StartCoroutine(LoadSceneAfterDelay(name));
    }

    private IEnumerator LoadSceneAfterDelay(string name)
    {
        yield return new WaitForSeconds(0.5f);
        SceneManager.LoadScene(name, LoadSceneMode.Single);
    }

    public void OnApplicationQuit()
    {
        Debug.Log("Application is quitting...");
        Application.Quit();
    }
}
