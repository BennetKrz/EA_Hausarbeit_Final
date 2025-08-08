using System;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;

namespace NN
{
    [Serializable]
    public class SigmoidActivation : IActivationFunction
    {
        public Vector<double> GetOutput(Vector<double> inputs)
        {
            return Vector<double>.Build.DenseOfEnumerable(inputs.Select(Sigmoid));
        }
    
        private static double Sigmoid(double value) {
            
            return 1f / (1.0f + Math.Exp(-value));
        }
    }
}