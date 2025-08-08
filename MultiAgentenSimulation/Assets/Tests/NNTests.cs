using Unity.VisualScripting;
using UnityEngine;

namespace Tests
{
    using NUnit.Framework;
    using NN;
    using System.Collections.Generic;
    using MathNet.Numerics.LinearAlgebra;
    public class NNTests
    {
        [Test]
        public void NNTestNegaiveWeightsOnly()
        {
            var testNN = new NeuralNetwork(new List<LayerDefinition>
            {
                new LayerDefinition(1, -1, -0.1,new SigmoidActivation()),
                new LayerDefinition(2, -1, -0.1,new SigmoidActivation()),
                new LayerDefinition(1, -1, -0.1,new SigmoidActivation())
            });
            var input = Vector<double>.Build.Dense(1, 1);
            var output = testNN.Feedforward(input, out List<(Layer, Vector<double>)> layerResults);
            foreach (var layerResult in layerResults)
            {
                Debug.Log($"Layer: {layerResult.Item1}, Output: {layerResult.Item2}");
            }
            Assert.IsNotNull(output);
            Assert.AreEqual(1, output.Count);
            Assert.IsTrue(output[0] < 0.5);
            input = Vector<double>.Build.Dense(1, 10);
            output = testNN.Feedforward(input, out List<(Layer, Vector<double>)> layerResults2);
            Assert.IsNotNull(output);
            Assert.AreEqual(1, output.Count);
            Assert.IsTrue(output[0] < 0.1, "Output should be very small for negative input with negative weights");
        }
    }
}