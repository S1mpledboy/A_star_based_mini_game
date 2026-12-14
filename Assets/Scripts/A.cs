using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public static class A
{
    static List<PathNode> openList;
    static List<PathNode> closedList;
    public static int GetPathCost(List<PathNode> path) 
    {
        int cost = 0;
        foreach (PathNode node in path) 
        {
            cost += node.weigth;
        }
        return cost;
    }
    static List<PathNode> Retrace(PathNode startNode, PathNode endNode) 
    {
        List<PathNode> path = new List<PathNode>();
        PathNode currentNode = endNode;
        while (currentNode != startNode)
        {
            path.Add(currentNode);
            currentNode = currentNode.cameFromNode;
        }
        path.Reverse();
        return path;
    }
    static int CalculateDistanceCost(PathNode a, PathNode b)
    {
        int xDistance = Mathf.Abs(a.x - b.x);
        int yDistance = Mathf.Abs(a.y - b.y);
        if (xDistance > yDistance)
        {
            return  yDistance +  (xDistance - yDistance);
        }
        return  xDistance +  (yDistance - xDistance);
    }
    public static PathNode FindPathNode(int x,int y)
    {
        foreach(PathNode node  in MapGenerator.nodes)
        {
            if (node.x == x && node.y == y)
            {
                return node;
            }
        }
        return null;
    }
    public static List<PathNode> FindPath(int startX, int startY, int endX, int endY)
    {
        PathNode startNode = FindPathNode(startX, startY);
        PathNode endNode = FindPathNode(endX, endY);
        if (startNode == null || endNode == null) return null;

        
        foreach (PathNode node in MapGenerator.nodes)
        {
            node.gCost = 0;
            node.hCost = 0;
            node.fCost = 0;
            node.cameFromNode = null;
        }

        openList = new List<PathNode> { startNode };
        closedList = new List<PathNode>();

        while (openList.Count > 0)
        {
            PathNode currentNode = openList[0];
            for (int i = 1; i < openList.Count; i++)
            {
                if (openList[i].fCost < currentNode.fCost ||
                    (openList[i].fCost == currentNode.fCost && openList[i].hCost < currentNode.hCost))
                {
                    currentNode = openList[i];
                }
            }

            openList.Remove(currentNode);
            closedList.Add(currentNode);

            if (currentNode == endNode)
            {
                return Retrace(startNode, endNode);
            }

            foreach (PathNode neighbour in MapGenerator.GetNeighbours(currentNode))
            {
                
                if (neighbour.IsCity && neighbour != endNode) continue;
                if (closedList.Contains(neighbour)) continue;

                int newMovementCostToNeighbour = currentNode.gCost + CalculateDistanceCost(currentNode, neighbour) + neighbour.weigth;

                if (newMovementCostToNeighbour < neighbour.gCost || !openList.Contains(neighbour))
                {
                    neighbour.gCost = newMovementCostToNeighbour;
                    neighbour.hCost = CalculateDistanceCost(neighbour, endNode);
                    neighbour.CalculateFCost();
                    neighbour.cameFromNode = currentNode;

                    if (!openList.Contains(neighbour))
                    {
                        openList.Add(neighbour);
                    }
                }
            }
        }
        return null;
    }
    public static void ChangeNode(int x, int y, PathNode newNode)
    {
        for(int i = 0; i < MapGenerator.nodes.Count; i++)
        {
            if (MapGenerator.nodes[i].x == x && MapGenerator.nodes[i].y == y)
            {
                MapGenerator.nodes[i] = newNode;
            }
        }
    }

}
