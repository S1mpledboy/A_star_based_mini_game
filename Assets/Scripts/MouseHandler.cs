using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class MouseHandler : MonoBehaviour
{
    static PathNode startNode, endNode;



    public static void SetStartEndNode(int x, int y)
    {
        PathNode clicked = A.FindPathNode(x, y);
        if (clicked == null) return;

        // Pierwszy klik ustawia start
        if (startNode == null)
        {
            startNode = clicked;
            return;
        }

        // Klikniêcie tego samego kafelka anuluje wybór
        if (clicked == startNode)
        {
            ClearSelection();
            return;
        }

        // Drugi klik ustawia cel i od razu buduje drogê
        endNode = clicked;
        TryBuildRoad();
    }

    static void TryBuildRoad()
    {
        List<PathNode> path = A.FindPath(startNode.x, startNode.y, endNode.x, endNode.y);

        if (path == null)
        {
            Debug.Log("Brak drogi miêdzy tymi kafelkami. Miasta blokuj¹ przejœcie.");
            ClearSelection();
            return;
        }

        // Retrace nie zwraca punktu startowego, wiêc dodajemy go rêcznie
        List<PathNode> allTiles = new List<PathNode> { startNode };
        allTiles.AddRange(path);

        // Budujemy tylko na wolnych kafelkach: bez miast i bez istniej¹cych dróg
        List<PathNode> tilesToBuild = allTiles
            .Where(n => !n.IsCity && !n.IsRoad)
            .ToList();

        if (tilesToBuild.Count == 0)
        {
            Debug.Log("Na tej trasie nie ma nic do postawienia.");
            ClearSelection();
            return;
        }

        int cost = tilesToBuild.Sum(n => n.weigth);

        foreach (PathNode node in tilesToBuild)
        {
            MapGenerator.CreateRoad(node.x, node.y);
        }

        GameManager.Instance.OnRoadBuilt(cost);
        ClearSelection();
    }

    public static void ClearSelection()
    {
        startNode = null;
        endNode = null;
    }
}
