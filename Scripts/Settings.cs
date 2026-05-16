using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class Settings : MonoBehaviour
{
    [SerializeField]private AudioMixer mainMixer;
    InputBuffer input;
    GameOverUI gameOverUI;
    [SerializeField] private Slider mainSlider;
    [SerializeField] private Slider sfxSlider;
    [SerializeField] private Slider bgSlider;

    public bool isCameFromTheGame = false;

    private void Awake()
    {
        input = FindAnyObjectByType<InputBuffer>();
        gameOverUI = FindAnyObjectByType<GameOverUI>(FindObjectsInactive.Include);
    }

    private void Start()
    {
        mainSlider.onValueChanged.AddListener(v => SetVolume("MasterAudio", v));
        sfxSlider.onValueChanged.AddListener(v => SetVolume("SFXAudio", v));
        bgSlider.onValueChanged.AddListener(v => SetVolume("BGAudio", v));
    }

    private void OnEnable()
    {
        input.input.snake.ESC.performed += c => ExitSettings();

    }

    private void OnDisable()
    {
        
        input.input.snake.ESC.performed -= c => ExitSettings();
    }

    private void ExitSettings()
    {
        if (!isCameFromTheGame)
        {
            gameOverUI.gameObject.SetActive(true);
            
        }

        gameObject.SetActive(false);
    }

    private void SetVolume(string param, float linear)
    {
        float db = linear > 0.0001f ? Mathf.Log10(linear) * 20.0f : -80.0f;
        
        mainMixer.SetFloat(param, db);
        PlayerPrefs.SetFloat(param, linear);



    }

    public void SetupSettingScreen(bool isCameFromeGame)
    {
        if (isCameFromeGame)
        {
            isCameFromTheGame = true;
        }
        else
        {
            isCameFromTheGame = false;
        }
    }
}
