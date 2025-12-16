using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Social Network Influence Calculator");
        Console.WriteLine("===================================\n");

        string basePath = Directory.GetCurrentDirectory();
        string unweightedPath = Path.Combine(basePath, "unweighted_network.csv");
        string weightedPath = Path.Combine(basePath, "weighted_network.csv");
        
        if (!File.Exists(unweightedPath))
        {
            string? projectPath = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
            if (projectPath != null)
            {
                string? projectRoot = Directory.GetParent(projectPath)?.Parent?.Parent?.FullName;
                if (projectRoot != null)
                {
                    unweightedPath = Path.Combine(projectRoot, "unweighted_network.csv");
                    weightedPath = Path.Combine(projectRoot, "weighted_network.csv");
                }
            }
        }

        if (File.Exists(unweightedPath))
        {
            Console.WriteLine("Processing Unweighted Network...");
            Console.WriteLine("--------------------------------");
            Graph unweightedGraph = FileLoader.LoadUnweightedGraph(unweightedPath);
            var unweightedScores = InfluenceCalculator.CalculateAllInfluenceScores(unweightedGraph);

            Console.WriteLine("\nInfluence Scores:");
            foreach (var kvp in unweightedScores.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value:F2}");
            }

            var maxNode = unweightedScores.OrderByDescending(x => x.Value).First();
            var minNode = unweightedScores.OrderBy(x => x.Value).First();
            Console.WriteLine($"\nHighest influence_score: {maxNode.Key} ({maxNode.Value:F2})");
            Console.WriteLine($"Least influence_score: {minNode.Key} ({minNode.Value:F2})");
        }
        else
        {
            Console.WriteLine($"Unweighted network file not found: {unweightedPath}");
        }

        Console.WriteLine("\n");

        if (File.Exists(weightedPath))
        {
            Console.WriteLine("Processing Weighted Network...");
            Console.WriteLine("------------------------------");
            WeightedGraph weightedGraph = FileLoader.LoadWeightedGraph(weightedPath);
            var weightedScores = InfluenceCalculator.CalculateAllInfluenceScores(weightedGraph);

            Console.WriteLine("\nInfluence Scores:");
            foreach (var kvp in weightedScores.OrderByDescending(x => x.Value))
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value:F2}");
            }

            var maxNode = weightedScores.OrderByDescending(x => x.Value).First();
            var minNode = weightedScores.OrderBy(x => x.Value).First();
            Console.WriteLine($"\nHighest influence_score: {maxNode.Key} ({maxNode.Value:F2})");
            Console.WriteLine($"Least influence_score: {minNode.Key} ({minNode.Value:F2})");
        }
        else
        {
            Console.WriteLine($"Weighted network file not found: {weightedPath}");
        }

        Console.WriteLine("\nPress any key to exit...");
        Console.ReadKey();
    }
}

