using System.Collections;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private GameObject _playerPrefab;
    [SerializeField] private Vector2 _playerPosition;
    [SerializeField] private bool _loadWithPlayer = false;

    [Header("Для затухания перед загрузкой")]

    [SerializeField] private ImageFader _imageFader;
    
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void OnPlayButton()
    {
        SceneLoad("SampleScene", 2f);
    }
    public void OnExitButton()
    {
        Application.Quit();
    }

    public void SceneLoad(string sceneName)
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.LoadSceneAsync(sceneName);
    }

    public void SceneLoad(string sceneName, float coldown)
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartCoroutine(SceneColdown(sceneName, coldown));
    }

    private IEnumerator SceneColdown(string sceneName, float coldown)
    {
        StartCoroutine(_imageFader.FadeToBlack());

        yield return new WaitForSeconds(coldown);

        SceneManager.LoadSceneAsync(sceneName);
    }

    public void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;

        if (!_loadWithPlayer) return;

        GameObject player = Instantiate(_playerPrefab);
        player.transform.position = _playerPosition;
    }

    public void Teleport(Transform teleportObject, Transform targetPosition)
    {
        teleportObject.position = targetPosition.position;
    }

    public void Teleport(Transform teleportObject, Vector2 position)
    {
        teleportObject.position = position;
    }
}
