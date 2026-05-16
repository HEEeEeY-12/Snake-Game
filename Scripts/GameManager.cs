using System;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public Action onFruitSpawned;

    private Snake snake;
    private FruitManager fruitManager;
    private Settings settings;
    private InputBuffer inputBuffer;

    [Header("Game General Info's")]
    [field: SerializeField] public float tickInterval {   get; private set; }
    [field: SerializeField] public int verticalGridAmount { get; private set; }
    [field: SerializeField] public int score {  get; private set; } = 0;
    [SerializeField] private TextMeshPro scoreText;

    [field: SerializeField] public int horizontalGridAmount { get; private set; }
    [Header("Snake Initialize Info's")]
    [field: SerializeField]public Vector2Int startDirection { get; private set; }
    [field: SerializeField] public int snakeInitialLenght { get; private set; }
    public float cellSize {  get; private set; }

    public List<Vector2Int> availableCells {  get; private set; }

    private float timer = 0;
    [SerializeField] private float appleSpawnTime;



    


    private void Awake()
    {
        availableCells = new List<Vector2Int>();
        snake = FindFirstObjectByType<Snake>();   
        fruitManager = FindFirstObjectByType<FruitManager>();
        InitializeCellSize();
        InitializeCameraPosition();
        scoreText = GetComponentInChildren<TextMeshPro>();
        Time.timeScale = 1.0f;
        settings = FindAnyObjectByType<Settings>(FindObjectsInactive.Include);
        inputBuffer = FindAnyObjectByType<InputBuffer>();
    }
    private void OnEnable()
    {
        snake.onGameOver += FinishTheGame;
        snake.onSnakeEat += IncrementScore;

        //inputBuffer.input.snake.ESC.performed += EnterSettings;// bu satir hata aldiriyor.
    }

    private void Start()
    {
        onFruitSpawned?.Invoke();
        scoreText.text = ScoreTextUpdate();
        scoreText.rectTransform.position = Camera.main.transform.position + Camera.main.transform.forward * 5;
        
        
    }

    private void OnDisable()
    {
        snake.onGameOver -= FinishTheGame;
        snake.onSnakeEat -= IncrementScore;
    }

    private void FixedUpdate()
    {
        timer += Time.fixedDeltaTime;
        
        if(timer > appleSpawnTime)
        {
            onFruitSpawned?.Invoke();
            timer -= appleSpawnTime;
        }
    }

    public void FinishTheGame()
    {
        Time.timeScale = 0;
    }
    public Vector2Int ChooseAvailableCell()
    {
        FillAvailableCell();
        if (availableCells.Count == 0)
        {
            snake.onGameOver?.Invoke();
            return default;
        }
        int index = UnityEngine.Random.Range(0, availableCells.Count);
        return availableCells[index];
    }
    public void FillAvailableCell()
    {
        availableCells.Clear();
        Vector2Int cellPosition = new Vector2Int();
        for (int i = 0; i < horizontalGridAmount; i++)
        {
            for(int j = 0; j < verticalGridAmount; j++)
            {
                cellPosition.x = i;
                cellPosition.y = j;
                if(snake.snakePosition.Contains(cellPosition) || fruitManager.fruits.ContainsKey(cellPosition))
                {
                    continue;
                }
                availableCells.Add(cellPosition);
            }
        }
    }

    public void SetFruitSpawnTimerToZero()
    {
        timer = 0;
    }

    public string ScoreTextUpdate()
    {
        return $"Score:{score}";
    }

    private void InitializeCameraPosition()
    {
        float height = Camera.main.orthographicSize * 2;
        float widht = height * Camera.main.aspect;

        float xOffset = -(widht - horizontalGridAmount * cellSize) / 2;

        Camera.main.transform.position = new Vector3((widht / 2) - (cellSize /2) + xOffset, (height / 2) - (cellSize /2), -10);
    }

    private void InitializeCellSize()
    {
        cellSize = Camera.main.orthographicSize * 2 / verticalGridAmount;
    }

    public Vector2 GridToWorld(Vector2Int grid)
    {

        return new Vector2(grid.x * cellSize, grid.y * cellSize);
    }

    public void RequestFruitSpawn()
    {
        onFruitSpawned?.Invoke();
    }

    public void IncrementScore(Vector2Int a)
    {
        score++;
        scoreText.text = ScoreTextUpdate(); 
    }

    public void EnterSettings(InputAction.CallbackContext ctx)
    {
        settings.SetupSettingScreen(true);
    }

}
