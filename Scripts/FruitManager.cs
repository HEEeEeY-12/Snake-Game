using System.Collections.Generic;
using UnityEngine;

public class FruitManager : MonoBehaviour
{
    private GameManager gameManager;
    [SerializeField]private GameObject fruit;
    
    private Snake snake;

    

    public Dictionary<Vector2Int,GameObject> fruits {  get; private set; }

    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        fruits = new Dictionary<Vector2Int, GameObject>();
        snake = FindFirstObjectByType<Snake>();
        
    }

    private void OnEnable()
    {
        snake.onSnakeEat += EatFruit;
        gameManager.onFruitSpawned += SpawnFruit;
    }

    private void OnDisable()
    {
        snake.onSnakeEat -= EatFruit;
        gameManager.onFruitSpawned -= SpawnFruit;
    }
    private void Start()
    {
        
    }

    public void SpawnFruit()
    {
        if (fruits.Count > 10)
        {
            return;
        }

        GameObject fruit = Instantiate(this.fruit,this.transform);
        Vector2Int fruitPosition = gameManager.ChooseAvailableCell();
        fruits.Add(fruitPosition,fruit);
        
        fruit.transform.position = gameManager.GridToWorld(fruitPosition);
        
    }

    public void EatFruit(Vector2Int fruit)
    {
        gameManager.SetFruitSpawnTimerToZero();
        gameManager.RequestFruitSpawn();
        Destroy(fruits[fruit]);
        fruits.Remove(fruit);
    }

   
}
