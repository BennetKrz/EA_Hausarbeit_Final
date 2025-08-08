using System.Collections.Generic;
using MathNet.Numerics.LinearAlgebra;
using System;
public class RecombinativeOptimalMixing
{
    public static List<Matrix<double>> RomGaussianMutation(List<Matrix<double>> network1, List<Matrix<double>> network2,List<List<int>> familiesOfSubsets, double mutationrate, double mutationStd)
    {
        List<Matrix<double>> childNetwork = new List<Matrix<double>>();
        foreach (Matrix<double> layer in network1)
        {
            childNetwork.Add(layer.Clone());
        }
        for (int index = 0; index < familiesOfSubsets.Count; index+= 2)
        {
            List<int> familyOfSubsets = familiesOfSubsets[index];
            //Perform crossover
            CrossWithMask(childNetwork, network2, familyOfSubsets);        
        }

        var generator = new GaussianRandom();
        Random rng = new Random();
        
        foreach (var layer in childNetwork)
        {
            for (int i = 0; i < layer.RowCount; i++)
            {
                for (int j = 0; j < layer.ColumnCount; j++)
                {
                    if (rng.NextDouble() < mutationrate)
                    {
                        layer[i, j] += generator.NextGaussian(0, mutationStd);
                    }
                }
            }
        }
        
        return childNetwork;
    }
    
    public static List<Matrix<double>> RomModularMutation(List<Matrix<double>> network1, List<Matrix<double>> network2,List<List<int>> familiesOfSubsets, double mutationrate, double mutationStd)
    {
        List<Matrix<double>> childNetwork = new List<Matrix<double>>();
        Random rng = new Random();
        foreach (Matrix<double> layer in network1)
        {
            childNetwork.Add(layer.Clone());
        }

        bool inheritFromSecond = true;
        foreach (List<int> familyOfSubsets in familiesOfSubsets)
        {
            // Inherit half from each parent
            if (inheritFromSecond)
            {
                if (rng.NextDouble() < mutationrate)
                {
                    //Perform crossover while slightly mutating all weights of this module
                    CrossWithMaskMutation(childNetwork, network2, familyOfSubsets,mutationStd);        
                }
                else
                {
                    // Perform crossover operation on the specified family of subsets
                    CrossWithMask(childNetwork, network2, familyOfSubsets);
                }
            }
            else
            {
                if (rng.NextDouble() < mutationrate)
                {
                    Mutate(childNetwork,familyOfSubsets,mutationStd);
                }
            }
            inheritFromSecond = !inheritFromSecond;
        }
        
        return childNetwork;
    }

    private static void CrossWithMask(List<Matrix<double>> network1, List<Matrix<double>> network2, List<int> familyOfSubsets)
    {
        
        foreach (int i in familyOfSubsets)
        {
            int index = i;
            // Perform crossover operation on the specified index of the networks
            for (int layerIndex = 0; layerIndex < network1.Count; layerIndex++)
            {
                Matrix<double> layer = network1[layerIndex];
                int neuronCount = layer.RowCount * layer.ColumnCount;
                if (neuronCount > index)
                {
                    layer[index % layer.RowCount, index / layer.RowCount] =
                        network2[layerIndex][index % layer.RowCount, index / layer.RowCount];
                    break;
                }

                index -= neuronCount;
            }
        }
    }
    
    private static void CrossWithMaskMutation(List<Matrix<double>> network1, List<Matrix<double>> network2, List<int> familyOfSubsets,double mutationStd)
    {
        var generator = new GaussianRandom();
        foreach (int i in familyOfSubsets)
        {
            int index = i;
            // Perform crossover operation on the specified index of the networks
            for (int layerIndex = 0; layerIndex < network1.Count; layerIndex++)
            {
                Matrix<double> layer = network1[layerIndex];
                int neuronCount = layer.RowCount * layer.ColumnCount;
                if (neuronCount > index)
                {
                    layer[index % layer.RowCount, index / layer.RowCount] =
                        network2[layerIndex][index % layer.RowCount, index / layer.RowCount] +
                        generator.NextGaussian(0, mutationStd);;
                    break;
                }

                index -= neuronCount;
            }
        }
    }
    
    private static void Mutate(List<Matrix<double>> network1,List<int> familyOfSubsets,double mutationStd)
    {
        var generator = new GaussianRandom();
        foreach (int i in familyOfSubsets)
        {
            int index = i;
            for (int layerIndex = 0; layerIndex < network1.Count; layerIndex++)
            {
                Matrix<double> layer = network1[layerIndex];
                int neuronCount = layer.RowCount * layer.ColumnCount;
                if (neuronCount > index)
                {
                    layer[index % layer.RowCount, index / layer.RowCount] += generator.NextGaussian(0, mutationStd);
                    break;
                }

                index -= neuronCount;
            }
        }
    }
    

    private class GaussianRandom
    {
        private readonly Random _rng = new Random();

        public double NextGaussian(double mean = 0, double stdDev = 1)
        {
            // Box-Muller transform
            double u1 = 1.0 - _rng.NextDouble(); // Avoid zero
            double u2 = 1.0 - _rng.NextDouble();
            double randStdNormal = Math.Sqrt(-2.0 * Math.Log(u1)) *
                                   Math.Sin(2.0 * Math.PI * u2);
            return mean + stdDev * randStdNormal;
        }
    }
}