using System;
using System.Collections.Generic;
using System.Linq;

public class WeightedGraph
{
    protected Dictionary<string, List<(string node, int weight)>> adjacencyList;
    protected int nodeCount;

    public WeightedGraph()
    {
        adjacencyList = new Dictionary<string, List<(string, int)>>();
        nodeCount = 0;
    }

    public void AddEdge(string node1, string node2, int weight)
    {
        if (!adjacencyList.ContainsKey(node1))
        {
            adjacencyList[node1] = new List<(string, int)>();
            nodeCount++;
        }
        if (!adjacencyList.ContainsKey(node2))
        {
            adjacencyList[node2] = new List<(string, int)>();
            nodeCount++;
        }
        adjacencyList[node1].Add((node2, weight));
        adjacencyList[node2].Add((node1, weight));
    }

    public List<string> GetNodes()
    {
        return adjacencyList.Keys.ToList();
    }

    public int GetNodeCount()
    {
        return nodeCount;
    }

    public Dictionary<string, int> GetShortestDistances(string start)
    {
        Dictionary<string, int> distances = new Dictionary<string, int>();
        Dictionary<string, bool> visited = new Dictionary<string, bool>();
        PriorityQueue<(string node, int dist), int> pq = new PriorityQueue<(string, int), int>();

        foreach (string node in adjacencyList.Keys)
        {
            distances[node] = int.MaxValue;
        }

        distances[start] = 0;
        pq.Enqueue((start, 0), 0);

        while (pq.Count > 0)
        {
            var (current, currentDist) = pq.Dequeue();

            if (visited.ContainsKey(current))
                continue;

            visited[current] = true;

            if (adjacencyList.ContainsKey(current))
            {
                foreach (var (neighbor, weight) in adjacencyList[current])
                {
                    if (!visited.ContainsKey(neighbor))
                    {
                        int newDist = currentDist + weight;
                        if (newDist < distances[neighbor])
                        {
                            distances[neighbor] = newDist;
                            pq.Enqueue((neighbor, newDist), newDist);
                        }
                    }
                }
            }
        }

        return distances;
    }
}

