using System;
using MathNet.Numerics.Distributions;
using MathNet.Numerics.LinearAlgebra;

namespace NN
{
    [Serializable]
    public class Layer : ICloneable
    {
        private Layer() {}
        
        public Layer(int numberOfNeuronsThisLayer,
            int numberOfNeuronsNextLayer,
            double minWeight,
            double maxWeight,
            IActivationFunction activationFunction)
        {
            Weights = Matrix<double>.Build.Random(numberOfNeuronsNextLayer, numberOfNeuronsThisLayer, new ContinuousUniform(minWeight, maxWeight));
            ActivationFunction = activationFunction;
        }

        public Layer(Matrix<double> weights, IActivationFunction activationFunction)
        {
            Weights = weights;
            ActivationFunction = activationFunction;
        }

        public Matrix<double> Weights { get; set; }
        public IActivationFunction ActivationFunction;

        public Vector<double> Activate(Vector<double> inputs)
        {
            return ActivationFunction.GetOutput(Weights * inputs);
        }

        public object Clone()
        {
            var layer = new Layer();
            layer.Weights = Matrix<double>.Build.Random(Weights.RowCount, Weights.ColumnCount);
            Weights.CopyTo(layer.Weights);
            layer.ActivationFunction = ActivationFunction;
            return layer;
        }
    }
}