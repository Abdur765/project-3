using System;
using System.Collections.Generic;
using System.Linq;

public class Graph
{
    protected Dictionary<string, List<string>> adjacencyList;
    protected int nodeCount;

    public Graph()
    {
        adjacencyList = new Dictionary<string, List<string>>();
        nodeCount = 0;
    }

    public void AddEdge(string node1, string node2)
    {
        if (!adjacencyList.ContainsKey(node1))
        {
            adjacencyList[node1] = new List<string>();
            nodeCount++;
        }
        if (!adjacencyList.ContainsKey(node2))
        {
            adjacencyList[node2] = new List<string>();
            nodeCount++;
        }
        if (!adjacencyList[node1].Contains(node2))
        {
            adjacencyList[node1].Add(node2);
        }
        if (!adjacencyList[node2].Contains(node1))
        {
            adjacencyList[node2].Add(node1);
        }
    }

    public List<string> GetNodes()
    {
        return adjacencyList.Keys.ToList();
    }

    public int GetNodeCount()
    {
        return nodeCount;
    }

    public Dictionary<int, List<string>> BFS(string start)
    {
        Dictionary<int, List<string>> distances = new Dictionary<int, List<string>>();
        Queue<string> queue = new Queue<string>();
        Dictionary<string, int> visited = new Dictionary<string, int>();

        queue.Enqueue(start);
        visited[start] = 0;
        distances[0] = new List<string> { start };

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            int currentDist = visited[current];

            if (adjacencyList.ContainsKey(current))
            {
                foreach (string neighbor in adjacencyList[current])
                {
                    if (!visited.ContainsKey(neighbor))
                    {
                        visited[neighbor] = currentDist + 1;
                        queue.Enqueue(neighbor);
                        if (!distances.ContainsKey(currentDist + 1))
                        {
                            distances[currentDist + 1] = new List<string>();
                        }
                        distances[currentDist + 1].Add(neighbor);
                    }
                }
            }
        }

        return distances;
    }

    public Dictionary<string, int> GetShortestDistances(string start)
    {
        Dictionary<string, int> distances = new Dictionary<string, int>();
        Queue<string> queue = new Queue<string>();
        Dictionary<string, bool> visited = new Dictionary<string, bool>();

        queue.Enqueue(start);
        visited[start] = true;
        distances[start] = 0;

        while (queue.Count > 0)
        {
            string current = queue.Dequeue();
            int currentDist = distances[current];

            if (adjacencyList.ContainsKey(current))
            {
                foreach (string neighbor in adjacencyList[current])
                {
                    if (!visited.ContainsKey(neighbor))
                    {
                        visited[neighbor] = true;
                        distances[neighbor] = currentDist + 1;
                        queue.Enqueue(neighbor);
                    }
                }
            }
        }

        return distances;
    }
}

