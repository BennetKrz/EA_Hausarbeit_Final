using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;

namespace NN
{
    [Serializable]
    public class ReluActivation : IActivationFunction
    {
        public Vector<double> GetOutput(Vector<double> inputs)
        {
            return Vector<double>.Build.DenseOfEnumerable(inputs.Select(Relu));
        }

        private static double Relu(double input)
        {
            return Math.Max(0, input);
        }
    }
}