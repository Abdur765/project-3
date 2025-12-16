using System;
using System.Collections.Generic;
using System.IO;

public class FileLoader
{
    public static Graph LoadUnweightedGraph(string filePath)
    {
        Graph graph = new Graph();
        string[] lines = File.ReadAllLines(filePath);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
                continue;

            string[] parts = line.Split(',');
            if (parts.Length >= 2)
            {
                string node1 = parts[0].Trim();
                string node2 = parts[1].Trim();
                graph.AddEdge(node1, node2);
            }
        }

        return graph;
    }

    public static WeightedGraph LoadWeightedGraph(string filePath)
    {
        WeightedGraph graph = new WeightedGraph();
        string[] lines = File.ReadAllLines(filePath);

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
                continue;

            string[] parts = line.Split(',');
            if (parts.Length >= 3)
            {
                string node1 = parts[0].Trim();
                string node2 = parts[1].Trim();
                if (int.TryParse(parts[2].Trim(), out int weight))
                {
                    graph.AddEdge(node1, node2, weight);
                }
            }
        }

        return graph;
    }
}

