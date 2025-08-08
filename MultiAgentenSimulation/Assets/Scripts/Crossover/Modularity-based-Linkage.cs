using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
using LouvainCommunityPL;
using NN;
using System;
public class ModularityBasedLinkage
{
    private static readonly double Mutationrate = 0.1; // Mutation rate for weight adjustments
    private static readonly double MutationStd = 0.05; // Standard deviation for weight adjustments
    private static readonly int TestInputs = 5;
    private static List<(double, double)> _inputRange;
    public static INeuralNetwork Crossover(INeuralNetwork parent1, INeuralNetwork parent2, MutationType mutationType = MutationType.Gaussian)
    {
        List<Matrix<double>> network1 = parent1.GetWeightMatrices();
        List<Matrix<double>> network2 = parent2.GetWeightMatrices();
        List<IActivationFunction> activationFunctionsNN2 = parent2.GetActivationFunctions();
        var inputVectors = generateInputVectors(TestInputs);
        var activationN1 = new List<List<Vector<double>>>();
        var activationN2 = new List<List<Vector<double>>>();
        foreach (var inputVector in inputVectors)
        {
            var activation1 = parent1.Feedforward(inputVector, out var layerResults1);
            activationN1.Add(layerResults1.Select(x => x.Item2).ToList());
            var activation2 = parent2.Feedforward(inputVector, out var layerResults2);
            activationN2.Add(layerResults2.Select(x => x.Item2).ToList());
        }
        
        // Rearrange network2 based on neuron similarity with network1
        network2 = NeuronSimilarity.NeuronSimilarityRearrange(network1, network2, activationN1, activationN2);
        parent2 = new NeuralNetwork(network2, activationFunctionsNN2);
        
        // combine weights of both networks
        var weights1 = parent1.GetAllWeights();
        var weights2 = parent2.GetAllWeights();
        double factor = weights1.Sum() / weights2.Sum();
        weights2 = weights2.Select(x => x * factor).ToList();
        var combinedWeights = weights1.Zip(weights2, (a, b) => (a * b) / 2).ToList();
        
        // create adjacency list based on combined weights
        var neuronsPerLayer = new List<int>{network1[0].ColumnCount};
        var weightsPerLayer = new List<int>();
        network1.ForEach(layer =>
        {
            neuronsPerLayer.Add(layer.RowCount);
            weightsPerLayer.Add(layer.RowCount * layer.ColumnCount);
        });
        weightsPerLayer.Add(0);
        var adjancencyList = WeightProximity.WeightProximityAdjancencyList(combinedWeights, neuronsPerLayer, weightsPerLayer);
        
        // calculate communities using Louvain method
        var graph = new Graph();
        foreach (var edge in adjancencyList)
        {
            graph.AddEdge(edge.Item1, edge.Item2, edge.Item3);
        }

        var communities = Community.BestPartition(graph);
        
        // create masks for recombination based on communities
        var masks = communities.GroupBy(kvp => kvp.Value)
            .Select(g => g.Select(kvp => kvp.Key).ToList())
            .ToList();
        // perform recombination using the masks
        var childNetworkLayers = mutationType == MutationType.Gaussian ? 
            RecombinativeOptimalMixing.RomGaussianMutation(network1, network2, masks, Mutationrate, MutationStd) : 
            RecombinativeOptimalMixing.RomModularMutation(network1, network2, masks, Mutationrate, MutationStd);
        // create a new neural network from the child layers
        var childNetwork = new NeuralNetwork(childNetworkLayers, activationFunctionsNN2);
        return childNetwork;
    }
    
    /*
     * First value of the tuple is the minimum value, second value is the maximum value for an Input Parameter of the Neural Network.
     */
    public static void setInputRange(List<(double, double)> inputRange)
    {
        _inputRange = inputRange;
    }
    
    private static List<Vector<double>> generateInputVectors(int numberOfInputs)
    {
        var inputVectors = new List<Vector<double>>();
        var random = new Random();
        for (int i = 0; i < numberOfInputs; i++)
        {
            var vector = Vector<double>.Build.Dense(_inputRange.Count, k =>
            {
                var range = _inputRange[k];
                return range.Item1 + (range.Item2 - range.Item1) * random.NextDouble();
            });
            inputVectors.Add(vector);
        }
        return inputVectors;
    }

    public enum MutationType
    {
        Gaussian,
        ModularityBased
    }
}