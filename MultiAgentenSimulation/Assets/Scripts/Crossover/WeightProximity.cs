using System;
using System.Collections.Generic;
public class WeightProximity
{
    public static List<(int,int,double)> WeightProximityAdjancencyList(List<double> weights, List<int> neuronsPerLayer, List<int> weightsPerLayer)
    {
        var adjacencyList = new List<(int, int, double)>();
        for (int l = 0; l < neuronsPerLayer.Count - 2; l++)
        {
            int neuronCountOfLayer = neuronsPerLayer[l];
            int neuronCountOfNextLayer = neuronsPerLayer[l+1];
            int neuronCountOfNextNextLayer = neuronsPerLayer[l+2];
            for (int i=0; i < neuronCountOfLayer; i++)
            {
                for (int j=0; j < neuronCountOfNextLayer; j++)
                {
                    for (int k=0; k < neuronCountOfNextNextLayer; k++)
                    {
                        // Calculate the weight proximity
                        int index1 = SkipLayers(l, weightsPerLayer) + i * neuronCountOfNextLayer + j;
                        int index2 = SkipLayers(l + 1, weightsPerLayer) + j * neuronCountOfNextNextLayer + k;
                        double proximity = Math.Abs(weights[index1] * weights[index2]);
                        adjacencyList.Add((index1, index2, proximity));
                    }
                }
            }
            
        }
        return adjacencyList;
    }
    /*
     * Calculate the number of weights to be skipped in a flattened list of weights if l layers are skipped.
     */
    private static int SkipLayers(int layers, List<int> weightsPerLayer)
    {
        int skip = 0;
        for (int i=0; i < layers; i++)
        {
            skip += weightsPerLayer[i];
        }
        return skip;
    }
}