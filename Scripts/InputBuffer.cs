
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class InputBuffer : MonoBehaviour
{
    

    public SnakeController input {  get; private set; }

    

    public Queue<Vector2Int> inputQueue { get; private set; }

    private Snake snake;

    [SerializeField] private int inputBufferSize = 2;

    private void Awake()
    {
       
        input = new SnakeController();
        input.Enable();
        inputQueue = new Queue<Vector2Int>(2);
        snake = FindFirstObjectByType<Snake>();
    }

    private void OnEnable()
    {
        

        input.snake.UpButton.performed += ctx => ReturnUp();
        input.snake.DownButton.performed += ctx => ReturnDown();
        input.snake.LeftButton.performed += ctx => ReturnLeft();
        input.snake.RightButton.performed += ctx => ReturnRight();
             
    }

    private void OnDisable()
    {
        input.Disable();
    }

    

    public void ReturnUp()
    {
        
        HandleQueue(Vector2Int.up);

    }public void ReturnDown()
    {
        HandleQueue(Vector2Int.down);

    }
    public void ReturnRight()
    {
        HandleQueue(Vector2Int.right);

    }
    public void ReturnLeft()
    {
        HandleQueue(Vector2Int.left);

    }

    public void HandleQueue(Vector2Int direction)
    {
        if (inputQueue.Count < inputBufferSize && !IsInputInTheSameDirection(direction))
        {
            
            inputQueue.Enqueue(direction);
        }
    }
    public bool IsInputInTheSameDirection(Vector2Int direction)
    {
        if(inputQueue.Count == 0)
        {
            return snake.currentDirection == direction || snake.currentDirection + direction == Vector2.zero;
        }

        return inputQueue.Last() == direction || inputQueue.Last() + direction == Vector2Int.zero;
    }

    

}
