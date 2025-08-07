using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float loadDelay = 0.5f;
void OnTriggerEnter2D(Collider2D other)
{
    if(other.tag=="Player")
    {StartCoroutine(NextLevel());}
}

IEnumerator NextLevel()
{
    yield return new WaitForSecondsRealtime(loadDelay);
    int CurrentScene = SceneManager.GetActiveScene().buildIndex;
    int nextSceneIndex = CurrentScene + 1;
    if(nextSceneIndex == SceneManager.sceneCountInBuildSettings)
    {
        nextSceneIndex = 0;
    }
    FindObjectOfType<ScenePersist>().ResetSceneRepsist();

    SceneManager.LoadScene(nextSceneIndex + 1);
    
}
     
}
