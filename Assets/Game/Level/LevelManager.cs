using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    private int lastSceneIndex = -1;

    private Scene currentScene;
    public Scene CurrentScene => currentScene;

    [SerializeField]
    private LevelData currentLevelData;
    public LevelData CurrentLevelData => currentLevelData;

    [SerializeField]
    private float loadingTime = 0.5f;
    public float LoadingTime => loadingTime;

    public bool LevelLoading { get; private set; } = false;

    public static Action OnLevelLoading;
    public static Action OnLevelLoaded;


    public void LoadLevel(string levelName)
    {
        LevelLoading = true;
        OnLevelLoading?.Invoke();
        RegisterLastScene();
        StartCoroutine(LoadNextSceneAsync(levelName));
    }

    private void RegisterLastScene()
    {
        Scene activeScene = SceneManager.GetActiveScene();
        lastSceneIndex = activeScene.buildIndex;
    }

    private IEnumerator LoadNextSceneAsync(string levelName)
    {
        AsyncOperation asyncSceneLoad = SceneManager.LoadSceneAsync(levelName);
        while (!asyncSceneLoad.isDone)
        {
            yield return null;
        }
        TryLevelData(levelName);
    }

    private IEnumerator LoadLastSceneAsync(int index)
    {
        AsyncOperation asyncSceneLoad = SceneManager.LoadSceneAsync(index);
        while (!asyncSceneLoad.isDone)
        {
            yield return null;
        }
        OnLevelLoaded?.Invoke();
    }

    private void TryLevelData(string levelName)
    {      
        bool levelLoadedSuccessfully = AssureLevelComponents();
        if (levelLoadedSuccessfully)
        {
            currentScene = SceneManager.GetSceneByName(levelName);
            SceneManager.SetActiveScene(currentScene);
        }

        else
        {
            Debug.LogWarning("WARNING: not all level components were found.");
            StartCoroutine(LoadLastSceneAsync(lastSceneIndex));            
        }

        StartCoroutine(WaitSceneLoadingTime());
        
    }

    private LevelData FindLevelDataObject()
    {
        LevelData levelData = FindFirstObjectByType<LevelData>();
        return levelData;
    }

    private bool AssureLevelComponents()
    {
        currentLevelData = FindLevelDataObject();
        if (currentLevelData != null)
        {
            if (currentLevelData.CharacterSpawnPoint != null)
            {
                return true;
            }
        }
        return false;
    }

    private IEnumerator WaitSceneLoadingTime()
    {
        yield return new WaitForSeconds(loadingTime);
        LevelLoading = false;
        OnLevelLoaded?.Invoke();
    }    

    public void ReloadScene()
    {
        LoadLevel(SceneManager.GetActiveScene().name);
    }
}
