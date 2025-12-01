using System.Numerics;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;
using Quaternion = UnityEngine.Quaternion;

public class PlayerInventory : MonoBehaviour
{
    private Character character;

    [Header("Resources")]
    [SerializeField] private int _totalWood;
    public int totalWood
    {
        get { return _totalWood; }
        set { _totalWood = value; }
    }
    [SerializeField] private float _currentWater;
    public float currentWater
    {
        get { return _currentWater; }
        set { _currentWater = value; }
    }
    [SerializeField] private int _carrots;
    public int carrots
    {
        get { return _carrots; }
        set { _carrots = value; }
    }
    [SerializeField] private int _fishes;
    public int fishes
    {
        get { return _fishes; }
        set { _fishes = value; }
    }

    [Header("Limits")]
    [SerializeField] private float _waterLimit = 50;
    public float waterLimit
    {
        get { return _waterLimit; }
        set { _waterLimit = value; }
    }
    [SerializeField] private int _woodLimit = 20;
    public int woodLimit
    {
        get { return _woodLimit; }
        set { _woodLimit = value; }
    }
    [SerializeField] private int _carrotLimit = 10;
    public int carrotLimit
    {
        get { return _carrotLimit; }
        set { _carrotLimit = value; }
    }
    [SerializeField] private int _fishlimit = 5;
    public int fishlimit
    {
        get { return _fishlimit; }
        set { _fishlimit = value; }
    }

    [Header("Others")]
    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private int cathcChance;

    void Start()
    {
        character = GetComponent<Character>();
    }

    void Update()
    {

    }

    public void AddWater(float water)
    {
        if (currentWater < _waterLimit)
        {
            currentWater += water;
        }
    }

    public void CatchAFish()
    {
        int randomValue = Random.Range(0, 100);

        if (randomValue <= cathcChance)
        {
            //add um peixe
            Instantiate(fishPrefab, character.transform.position + new Vector3(Random.Range(-3f, -1f), 0f, 0f),Quaternion.identity);
            Debug.Log("Pescou um peixe");
        }
        else
        {
            //mensagem de falha
            Debug.Log("Não pescou nada");
        }
    }
}
