using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class MapGenerator : MonoBehaviour
{
    Dictionary<int, GameObject> _tileset;
    [SerializeField] GameObject _parent, _forest,_city,_groundMountain, _ground, _road, _see, _hill;
    [SerializeField] int _width, _hiegth,_cityChanceBaseValue,_cityCount;
    public static int Width, Heigth;
    public static GameObject Road, Parent;
    [SerializeField] int xOffset, yOffset;
    List<List<GameObject>> _tileGrid = new List<List<GameObject>>();
    public static List<PathNode> nodes = new List<PathNode>();
    [SerializeField] float magnifcation = 7f;
    int _cityChance;
    [SerializeField] int _minCityDistance = 4; 
    HashSet<Vector2Int> _cityPositions = new HashSet<Vector2Int>();

    // Start is called before the first frame update
    void Start()
    {
        Width = _width;
        Heigth = _hiegth;
        Road = _road;
        Parent = _parent;
        _cityChance = _cityChanceBaseValue;
        CreateTleset();
        GameManager.OnGameRestart += DestroyMap;
        GameManager.OnGameStart += SetNumberOfCities;
        GameManager.OnGameStart += GenerateMap;
      
    }
    private void OnDisable()
    {
        GameManager.OnGameStart -= GenerateMap;
        GameManager.OnGameStart -= SetNumberOfCities;
        GameManager.OnGameRestart -= DestroyMap;
    }
    private void OnDestroy()
    {
        GameManager.OnGameStart -= GenerateMap;
        GameManager.OnGameStart -= SetNumberOfCities;
        GameManager.OnGameRestart -= DestroyMap;
    }
    void SetNumberOfCities()
    {
        _cityCount = GameManager.Instance.GetNumberOfCities();
    }
    void CreateTleset()
    {
        _tileset = new Dictionary<int, GameObject>();
        _tileset.Add(0, _ground);
        _tileset.Add(1, _forest);
        _tileset.Add(2, _hill);
        _tileset.Add(3, _groundMountain);

    }

    public static List<PathNode> GetNeighbours(PathNode startNode)
    {
        List<PathNode> neighbours = new List<PathNode>();
        PathNode currentNode = A.FindPathNode(startNode.x, startNode.y - 1);
        if (currentNode != null)
        {
            neighbours.Add(currentNode);
        }
        currentNode = A.FindPathNode(startNode.x - 1, startNode.y);
        if (currentNode != null)
        {
            neighbours.Add(currentNode);
        }
        currentNode = A.FindPathNode(startNode.x + 1, startNode.y);
        if (currentNode != null)
        {
            neighbours.Add(currentNode);
        }
        currentNode = A.FindPathNode(startNode.x, startNode.y + 1);
        if(currentNode!= null)
        {
            neighbours.Add(currentNode);
        }
        
        return neighbours;
    }
    void GenerateMap()
    {
        _tileGrid.Clear();
        nodes.Clear();

        PickCityPositions();

        for (int x = 0; x < _width; x++)
        {
            _tileGrid.Add(new List<GameObject>());
            for (int y = 0; y < _hiegth; y++)
            {
                int tileID = GetIDbyPerlin(x, y);
                bool isCity = CreateTile(tileID, x, y);
                nodes.Add(new PathNode(x, y, (tileID + 1) * (tileID + 1)) { IsCity = isCity });
            }
        }
        GameManager.Instance.PopulateConnectionDictionary();
    }
    void PickCityPositions()
    {
        _cityPositions.Clear();
        int target = Mathf.Min(_cityCount, _width * _hiegth);
        int attempts = 0;
        int maxAttempts = target * 100;

        while (_cityPositions.Count < target && attempts < maxAttempts)
        {
            attempts++;
            var candidate = new Vector2Int(Random.Range(0, _width), Random.Range(0, _hiegth));

            if (IsFarEnoughFromCities(candidate))
            {
                _cityPositions.Add(candidate);
            }
        }

        if (_cityPositions.Count < target)
        {
            Debug.LogWarning($"Uda³o siê umieœciæ tylko {_cityPositions.Count} z {target} miast. Zmniejsz _minCityDistance.");
        }
    }

    bool IsFarEnoughFromCities(Vector2Int candidate)
    {
        foreach (var city in _cityPositions)
        {
            
            int dist = Mathf.Abs(city.x - candidate.x) + Mathf.Abs(city.y - candidate.y);
            if (dist < _minCityDistance) return false;
        }
        return true;
    }

    public void DestroyMap() 
    {
        if(_parent.transform.childCount == 0) return;
        foreach(Transform tile in _parent.GetComponentsInChildren<Transform>())
        {
            if (tile != _parent.transform)
            {
                Destroy(tile.gameObject);
            }
        }
    }
    public static void CreateRoad(int x, int y)
    {
        GameObject tile = Instantiate(Road, Parent.transform);
        tile.transform.localPosition = new Vector3(x, y, 0);
        A.ChangeNode(x, y, new PathNode(x, y, 0) { IsRoad = true });
    }
    public void GenerateRandomOffset()
    {
        xOffset = Random.Range(0, 99999);
        yOffset = Random.Range(0, 99999);
    }
    // Zwraca true, jeœli na kafelku powsta³o miasto
    bool CreateTile(int tileId, int x, int y)
    {
        GameObject tile;
        bool isCity = _cityPositions.Contains(new Vector2Int(x, y));

        if (isCity)
        {
            tile = CreateCity();
            _cityChance = _cityChanceBaseValue;
        }
        else
        {
            GameObject tilePrefab = _tileset[tileId];
            tile = Instantiate(tilePrefab, _parent.transform);
        }

        tile.transform.localPosition = new Vector3(x, y, 0);
        _tileGrid[x].Add(tile);
        return isCity;
    }
    GameObject CreateCity()
    {
        GameObject tile = Instantiate(_city, _parent.transform);
        tile.name = "City" + _cityCount;
        GameManager.Instance.AddTileToCityList(tile);
        _cityCount--;
        return tile;
    }
    int GetIDbyPerlin(int x, int y)
    {
        float noiseValue = Mathf.PerlinNoise(
                            (x - xOffset) / magnifcation, 
                            (y - yOffset) / magnifcation
                            );
        float clampedPerlin = Mathf.Clamp01(noiseValue);
        float scalePerlin = clampedPerlin * _tileset.Count;
        if(scalePerlin >= 4)
        {
            scalePerlin = 3;
        }
        return Mathf.FloorToInt(scalePerlin);
    }
    
}
