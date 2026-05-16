using System;
using System.Collections.Generic;
using UnityEngine;

public class Snake : MonoBehaviour
{
    public Action onSnakeMoved;
    public Action onSnakeGrew;
    public Action onGameOver;
    public Action<Vector2Int> onSnakeEat;

    private GameManager gameManager;

    public List<Vector2Int> snakePosition { private set; get; }
    InputBuffer inputBuffer;
    public Vector2Int currentDirection { private set; get; }

   
    
    public FruitManager fruitManager { private set; get; }
    

    
    

    [SerializeField]private bool isAteFruit = false;
    

    
    private float timer = 0;
    


    private void Awake()
    {

       
        snakePosition = new List<Vector2Int>();
        inputBuffer = GetComponent<InputBuffer>();
        
        gameManager  = FindFirstObjectByType<GameManager>();
        fruitManager = FindFirstObjectByType<FruitManager>();
    }

    private void Start()
    {
        InitializeSnakePosition();
    }

    private void FixedUpdate()
    {

        timer += Time.fixedDeltaTime;
        if(timer >= gameManager.tickInterval)
        {
            timer -= gameManager.tickInterval;
            DecideInput();
            UpdateSnakePositon();
            
        }

    }

    private void DecideInput()
    {
        if(inputBuffer.inputQueue.Count > 0)
        {
            currentDirection = inputBuffer.inputQueue.Dequeue();
        }
    }

    private void UpdateSnakePositon()
    {
        Vector2Int newHead = snakePosition[0] + currentDirection;
        newHead.x = (newHead.x + gameManager.horizontalGridAmount) % gameManager.horizontalGridAmount;
        newHead.y = (newHead.y + gameManager.verticalGridAmount) % gameManager.verticalGridAmount;
        snakePosition.Insert(0, newHead);// su kodu tekrar incele
        if (IsSelfCollision(newHead))
        {
            onGameOver?.Invoke();
            return;
        }

        if (IsAteFruit(newHead))
        {
            isAteFruit = true;
            onSnakeEat?.Invoke(newHead);
        }

        if(isAteFruit == false)
        {
            
            RemoveLastTail();
            
            return;
        }

        onSnakeGrew?.Invoke();
        onSnakeMoved?.Invoke();

        isAteFruit = false;
    }

    public bool IsAteFruit(Vector2Int fruit)
    {
        return fruitManager.fruits.ContainsKey(fruit);
    }

    private bool IsSelfCollision(Vector2Int head)
    {
        int border = isAteFruit ? snakePosition.Count : snakePosition.Count - 1;

        for (int i = 1; i < border; i ++)
        {
            if(head == snakePosition[i])
            {
                return true;
            }
        }
        return false;
    }

    private void RemoveLastTail()
    {
        snakePosition.RemoveAt(snakePosition.Count - 1);
        onSnakeMoved?.Invoke();
    }

    private void InitializeSnakePosition()
    {
        Vector2Int middle = MiddleOfTheGrid();

        for(int i = 0; i < gameManager.snakeInitialLenght; i++)
        {
            //snakeVisiual.AddBodyPart();
            snakePosition.Add( new Vector2Int(middle.x, middle.y - i));
            onSnakeGrew?.Invoke();
        }
     
        currentDirection = gameManager.startDirection;
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 20;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(10, 10, 400, 30), $"Direction: {currentDirection}", style);
        GUI.Label(new Rect(10, 35, 400, 30), $"Head: {snakePosition[0]}", style);
        GUI.Label(new Rect(10, 60, 400, 30), $"Length: {snakePosition.Count}", style);
    }

    

    public Vector2Int MiddleOfTheGrid()
    {
        int middleOfTheHeight = gameManager.verticalGridAmount / 2;
        int middleOfTheWidht = gameManager.horizontalGridAmount / 2;

        return new Vector2Int (middleOfTheWidht, middleOfTheHeight);
    }
}
// evet input buffersiz guzel hissettirmiyor onu sonra ekleriz
// grid sistemini iyice ogren. sonra uygula suan biraz daha farkli.


// 1 tane queue olustrulan snakeobjelerni tutmak icin
// 1 tane aktif olanlari tutmak icin
// aktif olanlar her tick te pozisyonlari guncellnecek
// goruntu icinde 
//   Option B: Camera/Screen Based (More Flexible)

//You calculate cellSize dynamically based on the camera's visible area, so the grid always fills the screen regardless
//  of resolution.

//  You'd get the camera's visible height/width, then:

//  cellSize = cameraHeight / verticalGridAmount

//  This guarantees your entire grid fits on screen.