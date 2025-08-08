using System;
using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
public class NeuronSimilarity
{
    public static List<Matrix<double>> NeuronSimilarityRearrange(List<Matrix<double>> network1, List<Matrix<double>> network2, List<List<Vector<double>>> activationN1, List<List<Vector<double>>> activationN2)
    {
        var rearrangedNetwork = new List<Matrix<double>>();
        for (int l = 0; l < network1.Count - 1; l++)
        {
            List<int> permutation = new List<int>();
            Matrix<double> hiddenLayerN1 = network1[l];
            Matrix<double> hiddenLayerN2 = network2[l];
            var listOfNeuronIndices = Enumerable.Range(0, hiddenLayerN1.RowCount).ToList();
            for (int j = 0; j < hiddenLayerN2.RowCount; j++)
            {
                double bestSimilarityScores = Double.MaxValue;
                int indexBest = -1;
                foreach (var i in listOfNeuronIndices)
                {
                    double similarityScore = 0.0;
                    for (int k = 0; k < activationN1.Count; k++)
                        similarityScore += Math.Abs(activationN1[k][l][i] - activationN2[k][l][i]);
                    if (similarityScore < bestSimilarityScores)
                    {
                        bestSimilarityScores = similarityScore;
                        indexBest = i;
                    }
                }
                permutation.Add(indexBest);
                listOfNeuronIndices.Remove(indexBest);
            }
            Matrix<double> rearrangedLayer = Matrix<double>.Build.Dense(hiddenLayerN2.RowCount, hiddenLayerN2.ColumnCount);
            for (int i = 0; i < permutation.Count; i++)
            {
                rearrangedLayer.SetRow(i, hiddenLayerN2.Row(permutation[i]));
            }
            rearrangedNetwork.Add(rearrangedLayer);
            //TODO: This is only temporary fix, Networks with more then 2 hidden layers will not work correctly
            var followupLayer = network2[l + 1];
            rearrangedLayer = Matrix<double>.Build.Dense(followupLayer.RowCount, followupLayer.ColumnCount);
            for (int i = 0; i < followupLayer.RowCount; i++)
            {
                for (int j = 0; j < followupLayer.ColumnCount; j++)
                {
                    rearrangedLayer[i, j] = followupLayer[i, permutation[j]];
                }
            }
            rearrangedNetwork.Add(rearrangedLayer);
        }

        return rearrangedNetwork;
    }
}