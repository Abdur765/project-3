using System;
using System.Collections.Generic;
using System.Linq;

public class InfluenceCalculator
{
    public static double CalculateInfluenceScore(Graph graph, string node)
    {
        var distances = graph.GetShortestDistances(node);
        int n = graph.GetNodeCount();
        int sumDistances = 0;

        foreach (var kvp in distances)
        {
            if (kvp.Key != node)
            {
                if (kvp.Value == 0 && kvp.Key != node)
                {
                    return 0;
                }
                sumDistances += kvp.Value;
            }
        }

        if (sumDistances == 0)
            return 0;

        return (double)(n - 1) / sumDistances;
    }

    public static double CalculateInfluenceScore(WeightedGraph graph, string node)
    {
        var distances = graph.GetShortestDistances(node);
        int n = graph.GetNodeCount();
        int sumDistances = 0;

        foreach (var kvp in distances)
        {
            if (kvp.Key != node)
            {
                if (kvp.Value == int.MaxValue)
                {
                    return 0;
                }
                sumDistances += kvp.Value;
            }
        }

        if (sumDistances == 0)
            return 0;

        return (double)(n - 1) / sumDistances;
    }

    public static Dictionary<string, double> CalculateAllInfluenceScores(Graph graph)
    {
        Dictionary<string, double> scores = new Dictionary<string, double>();
        var nodes = graph.GetNodes();

        foreach (string node in nodes)
        {
            scores[node] = CalculateInfluenceScore(graph, node);
        }

        return scores;
    }

    public static Dictionary<string, double> CalculateAllInfluenceScores(WeightedGraph graph)
    {
        Dictionary<string, double> scores = new Dictionary<string, double>();
        var nodes = graph.GetNodes();

        foreach (string node in nodes)
        {
            scores[node] = CalculateInfluenceScore(graph, node);
        }

        return scores;
    }
}

