using System;
using MathNet.Numerics.LinearAlgebra;

namespace NN
{
    public interface IActivationFunction
    {
        Vector<double> GetOutput(Vector<double> inputs);
    }
}
