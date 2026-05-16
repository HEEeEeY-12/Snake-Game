
using System.Collections.Generic;
using NUnit.Framework.Constraints;
using UnityEngine;

public class SnakeScreenDrawer : MonoBehaviour
{
    [SerializeField]private GameObject snakeBodyPart;
    private Queue<GameObject> bodyQueue;
    private Queue<SpriteRenderer> spriteRenderers;
    private List<GameObject> activeBodyParts;
    private List<SpriteRenderer> activeBodySpriteRenderers;
    private int bodyPartCount = 100;
    private Snake snake;
    private GameManager gameManager;

    [SerializeField] private Color[] snakeCollors;

    private void Awake()
    {
        
        snake = GetComponentInParent<Snake>();
        
        activeBodyParts = new List<GameObject>();
        activeBodySpriteRenderers = new List<SpriteRenderer>();
        gameManager = FindFirstObjectByType<GameManager>();

        
        
        

    }
    private void OnEnable()
    {
        bodyPartCount = gameManager.horizontalGridAmount * gameManager.verticalGridAmount;
        snake.onSnakeMoved += ChangeBodyPartTransform;
        snake.onSnakeGrew += AddBodyPart;
        bodyQueue = new Queue<GameObject>(bodyPartCount);
        spriteRenderers = new Queue<SpriteRenderer>(bodyPartCount);

    }
    private void Start()
    {
        InitializeSnakeBodyObjects();
    }

    public void ChangeBodyPartTransform()
    {
        for (int i = 0; i < activeBodyParts.Count; i++)
        {
            activeBodyParts[i].transform.position = gameManager.GridToWorld(snake.snakePosition[i]);
            activeBodyParts[i].GetComponent<SpriteRenderer>().color = snakeCollors[i % snakeCollors.Length];
        }
    }

    public void AddBodyPart()
    {
        GameObject bodyPart = bodyQueue.Dequeue();
        bodyPart.SetActive(true);
        activeBodyParts.Add(bodyPart);
        activeBodySpriteRenderers.Add(spriteRenderers.Dequeue());
    }

    

    private void InitializeSnakeBodyObjects()
    {
        for(int i = 0; i < bodyPartCount; i++)
        {
            GameObject temp = Instantiate(snakeBodyPart,transform);
            temp.SetActive(false);
            temp.transform.localScale = new Vector3(gameManager.cellSize, gameManager.cellSize, 0);
            SpriteRenderer sr = temp.GetComponent<SpriteRenderer>();
            spriteRenderers.Enqueue(sr);
            bodyQueue.Enqueue(temp);
            
        }
    }

    
}
