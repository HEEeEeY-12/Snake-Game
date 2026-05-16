
using System;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;


public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }  

    [SerializeField] private AudioClip eatEffect;
    [SerializeField] private AudioSource eatSource;

    [SerializeField] private AudioSource bgSource;
    [SerializeField] private AudioClip bgEffect;

    private Snake snake;
    private GameManager gameManager;

    private void Awake()
    {
        if(Instance != null && Instance!= this)
        {
            Destroy(this);
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded; 
    }

    private void Start()
    {
        
        bgSource.playOnAwake = true;
        bgSource.loop = true;
        bgSource.clip = bgEffect;
        bgSource.volume = .25f;
        bgSource.Play();
    }

    private void OnSceneLoaded(UnityEngine.SceneManagement.Scene scene, LoadSceneMode mode)
    {
        if(scene.name != "MainMenu")
        {
            HookScene();
        }
    }

    private void HookScene()
    {
        if(snake != null)
        {
            snake.onSnakeEat -= PlayEatSound;
        }

        snake = FindAnyObjectByType<Snake>();
        gameManager = FindAnyObjectByType<GameManager>();

        if(snake != null)
        {
            snake.onSnakeEat += PlayEatSound;
        }
    }

    private void PlayEatSound(Vector2Int i)
    {
        eatSource.PlayOneShot(eatEffect);
    }

}

