using UnityEngine;

public class FoodSpawner: MonoBehaviour
{
    [Header("Properties")]
    public int initialFoodAmount = 100;
    public float spawnIntervalSeconds = 2f;
    public float spawnMiddleWeight = 3f;
    
    
    [Header("Other")]
    public GameObject foodPrefab;
    public Transform spawnDimensions;
    public Transform foodContainer;

    private Vector2 _fieldMin;
    private Vector2 _fieldMax;

    private void Start()
    {
        _fieldMin = new Vector2(spawnDimensions.position.x-spawnDimensions.lossyScale.x/2, spawnDimensions.position.y-spawnDimensions.lossyScale.y/2);
        _fieldMax = new Vector2(spawnDimensions.position.x+spawnDimensions.lossyScale.x/2, spawnDimensions.position.y+spawnDimensions.lossyScale.y/2);

        for (int i = 0; i<initialFoodAmount; i++)
        {
            SpawnFood();
        }
        
        InvokeRepeating(nameof(SpawnFood), spawnIntervalSeconds, spawnIntervalSeconds);
    }

    public void ResetFood()
    {
        for (int i = foodContainer.transform.childCount - 1; i >= 0; i--)
        {
            Transform child = foodContainer.transform.GetChild(i);
            Destroy(child.gameObject);
        }
        for (int i = 0; i<initialFoodAmount; i++)
        {
            SpawnFood();
        }
    }


    private void SpawnFood()
    {
        Instantiate(foodPrefab,GetWeightedRandomPosition(),Quaternion.identity, foodContainer);
    }

    private Vector2 GetWeightedRandomPosition()
    {
        return new Vector2(GetWeightedRandomAxis(_fieldMin.x, _fieldMax.x),
            GetWeightedRandomAxis(_fieldMin.y, _fieldMax.y))+(Vector2)spawnDimensions.localPosition;
    }

    private float GetWeightedRandomAxis(float min, float max)
    {
        //float range = max - min;
        //return WeightedFunction(Random.Range(0, range), range, spawnMiddleWeight);
        return Random.Range(min, max);
    }


    private float WeightedFunction(float x, float t,float c)
    {
        return (2 * (c - 1)) / Mathf.Pow(t, 2) * Mathf.Pow(x, 3) + (-3 * (c - 1)) / t * Mathf.Pow(x, 2) + c * x - t / 2;
    }
    
    
}
