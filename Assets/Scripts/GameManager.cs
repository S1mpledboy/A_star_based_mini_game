using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;
using System.Linq;
using UnityEngine.SceneManagement;


public class GameManager : MonoBehaviour
{
    public static System.Action OnGameStart;
    public static System.Action OnGameRestart;

    [SerializeField] private TMP_InputField _citiesInput;
    [SerializeField] private TextMeshProUGUI _moneyText;
    [SerializeField] private GameObject _startMenu, _inGameUI, _winMenu, _loseMenu;

    private static GameManager _instance;
    private Dictionary<string[], int> _connectionsAndCosts = new Dictionary<string[], int>(new StringArrayComparer());
    private GameObject[] _cities;
    private int numberOfCity, _arrIndex, _money;

    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>() ?? new GameObject("GameManager").AddComponent<GameManager>();
            }
            return _instance;
        }
    }

    private class StringArrayComparer : IEqualityComparer<string[]>
    {
        public bool Equals(string[] x, string[] y) => x.OrderBy(s => s).SequenceEqual(y.OrderBy(s => s));
        public int GetHashCode(string[] obj) => string.Join(",", obj.OrderBy(s => s)).GetHashCode();
    }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        _inGameUI.SetActive(false);
        _citiesInput.contentType = TMP_InputField.ContentType.DecimalNumber;
        Time.timeScale = 0f;
    }

    public int GetNumberOfCities() => numberOfCity;

    public void SetNumberOfCities()
    {
        if (int.TryParse(_citiesInput.text, out numberOfCity))
        {
            numberOfCity = Mathf.Clamp(numberOfCity, 2, 20);
        }
        else
        {
            numberOfCity = 20;
        }

        _citiesInput.text = numberOfCity.ToString();
        _cities = new GameObject[numberOfCity];

        ResetState();

        Time.timeScale = 1f;
        OnGameStart?.Invoke();
        _startMenu.SetActive(false);
        _inGameUI.SetActive(true);
    }

    public void AddTileToCityList(GameObject city)
    {
        if (_arrIndex < _cities.Length)
        {
            _cities[_arrIndex++] = city;
        }
    }

    public void PopulateConnectionDictionary()
    {
        for (int i = 0; i < _cities.Length; i++)
        {
            if (_cities[i] == null)
            {
                Debug.LogError($"Miasto o indeksie {i} nie zostało dodane do listy. Sprawdź MapGenerator.");
                return;
            }
        }

        _connectionsAndCosts.Clear();
        for (int i = 0; i < _cities.Length; i++)
        {
            var startNode = A.FindPathNode((int)_cities[i].transform.position.x, (int)_cities[i].transform.position.y);
            for (int j = i + 1; j < _cities.Length; j++)
            {
                var endNode = A.FindPathNode((int)_cities[j].transform.position.x, (int)_cities[j].transform.position.y);
                var path = A.FindPath(startNode.x, startNode.y, endNode.x, endNode.y);
                if (path == null) continue; // miasta nieosiągalne od siebie

                int pathCost = A.GetPathCost(path);
                _connectionsAndCosts[new string[] { _cities[i].name, _cities[j].name }] = pathCost;
            }
        }
        ApproxOptimalConnections();
    }

    private void ApproxOptimalConnections()
    {
        int accumulatedCost = 0;
        var visited = new HashSet<string>();
        string currentName = _cities[Random.Range(0, _cities.Length)].name;
        visited.Add(currentName);

        while (visited.Count < _cities.Length)
        {
            int minCost = int.MaxValue;
            string nearestCityName = null;

            foreach (var connection in _connectionsAndCosts)
            {
                string otherCity = connection.Key[0] == currentName ? connection.Key[1] : connection.Key[0];
                if (!visited.Contains(otherCity) && connection.Value < minCost)
                {
                    minCost = connection.Value;
                    nearestCityName = otherCity;
                }
            }

            if (nearestCityName == null)
            {
                Debug.LogWarning("Brak dostępnych połączeń do nieodwiedzonego miasta.");
                break;
            }

            visited.Add(nearestCityName);
            accumulatedCost += minCost;
            currentName = nearestCityName;
        }

        _money = accumulatedCost;
        UpdateMoneyText();
    }


    public void OnRoadBuilt(int cost)
    {
        SpendMoney(cost);

        if (IsAllCitiesConnected())
        {
            EndGame();
        }
    }

    private bool IsAllCitiesConnected()
    {
        if (_cities == null || _cities.Length == 0) return false;
        foreach (var city in _cities)
        {
            if (city == null) return false;
        }

        
        var grid = new Dictionary<Vector2Int, PathNode>();
        foreach (var node in MapGenerator.nodes)
        {
            grid[new Vector2Int(node.x, node.y)] = node;
        }

        
        var roadGroup = new Dictionary<Vector2Int, int>();
        int groupCount = 0;
        foreach (var node in MapGenerator.nodes)
        {
            if (!node.IsRoad) continue;

            var startPos = new Vector2Int(node.x, node.y);
            if (roadGroup.ContainsKey(startPos)) continue;

            var queue = new Queue<Vector2Int>();
            queue.Enqueue(startPos);
            roadGroup[startPos] = groupCount;

            while (queue.Count > 0)
            {
                var pos = queue.Dequeue();
                foreach (var next in Neighbours(pos))
                {
                    if (grid.TryGetValue(next, out PathNode n) && n.IsRoad && !roadGroup.ContainsKey(next))
                    {
                        roadGroup[next] = groupCount;
                        queue.Enqueue(next);
                    }
                }
            }
            groupCount++;
        }

       
        var cityGroups = new List<HashSet<int>>();
        foreach (var city in _cities)
        {
            var pos = new Vector2Int((int)city.transform.position.x, (int)city.transform.position.y);
            var groups = new HashSet<int>();
            foreach (var next in Neighbours(pos))
            {
                if (roadGroup.TryGetValue(next, out int g))
                {
                    groups.Add(g);
                }
            }
            cityGroups.Add(groups);
        }

        
        var visited = new bool[_cities.Length];
        var cityQueue = new Queue<int>();
        visited[0] = true;
        cityQueue.Enqueue(0);
        int visitedCount = 1;

        while (cityQueue.Count > 0)
        {
            int current = cityQueue.Dequeue();
            foreach (int g in cityGroups[current])
            {
                for (int other = 0; other < _cities.Length; other++)
                {
                    if (!visited[other] && cityGroups[other].Contains(g))
                    {
                        visited[other] = true;
                        visitedCount++;
                        cityQueue.Enqueue(other);
                    }
                }
            }
        }

        return visitedCount == _cities.Length;
    }

    private static IEnumerable<Vector2Int> Neighbours(Vector2Int p)
    {
        yield return p + Vector2Int.up;
        yield return p + Vector2Int.down;
        yield return p + Vector2Int.left;
        yield return p + Vector2Int.right;
    }

    private void EndGame()
    {
        if (_money > -1)
        {
            _winMenu.SetActive(true);
        }
        else
        {
            _loseMenu.SetActive(true);
        }
        Time.timeScale = 0f;
    }

    public void SpendMoney(int amount)
    {
        _money -= amount;
        UpdateMoneyText();
    }

    private void UpdateMoneyText()
    {
        _moneyText.text = _money.ToString();
    }

    public void Retry()
    {
        _loseMenu.SetActive(false);
        _winMenu.SetActive(false);
        _inGameUI.SetActive(false);
        _startMenu.SetActive(true);

        MouseHandler.ClearSelection();
        GameManager.OnGameRestart?.Invoke();
    }

    private void ResetState()
    {
        _arrIndex = 0;
        _connectionsAndCosts.Clear();
        _money = 0;
    }
}
