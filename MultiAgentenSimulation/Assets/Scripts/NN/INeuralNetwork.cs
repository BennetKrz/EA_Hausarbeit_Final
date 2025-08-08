using System;
using System.Collections.Generic;
using MathNet.Numerics.LinearAlgebra;

namespace NN
{
    public interface INeuralNetwork : ICloneable
    { 
        List<Matrix<double>> GetWeightMatrices();
        List<double> GetAllWeights();
        List<double> Feedforward(Vector<double> input, out List<(Layer, Vector<double>)> layerResults);
        List<IActivationFunction> GetActivationFunctions();
    }
}