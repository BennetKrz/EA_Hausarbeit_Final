using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
using UnityEngine;

namespace NN
{
    [Serializable]
    public class NeuralNetwork : INeuralNetwork
    {
        private NeuralNetwork() { }

        public NeuralNetwork(List<LayerDefinition> layerDefinitions)
        {
            Layers = new();
            for (int i = 0; i < layerDefinitions.Count - 1; i++)
            {
                var layerDefinition = layerDefinitions[i];
                var nextLayerDefinition = layerDefinitions[i + 1];
                Layer l = new(layerDefinition.NumberOfNeurons,
                    nextLayerDefinition.NumberOfNeurons,
                    layerDefinition.MinWeight,
                    layerDefinition.MaxWeight,
                    layerDefinition.ActivationFunction);
                Layers.Add(l);
            }

            _outputLayer = layerDefinitions[^1].ActivationFunction;
        }
        
        public NeuralNetwork(List<Matrix<double>> layers, List<IActivationFunction> activationFunctions)
        {
            Layers = new();
            for (var index = 0; index < layers.Count; index++)
            {
                var layer = layers[index];
                var activationFunction = activationFunctions[index];
                Layers.Add(new Layer(layer, activationFunction));
            }

            _outputLayer = new SigmoidActivation();
        }

        private List<Layer> Layers { get; set; }
        private IActivationFunction _outputLayer;
    
        public List<double> Feedforward(Vector<double> input, out List<(Layer, Vector<double>)> layerResults)
        {
            if (Layers.Count == 0)
            {
                throw new Exception("Neural Network Layer Count == 0");
            }
        
            layerResults = new();
            Vector<double> output = Layers[0].Activate(input);
            layerResults.Add((Layers[0], output));
        
            for (int i = 1; i < Layers.Count; i++)
            {
                output = Layers[i].Activate(output);
                layerResults.Add((Layers[i], output));
            }
            
            //output = _outputLayer.GetOutput(output);

            if (output.Any(x => x > 1))
            {
                Debug.Log("Obacht");
            }
            
            return (output ?? throw new InvalidOperationException()).ToList();
        }
    
        public List<Matrix<double>> GetWeightMatrices()
        {
            return Layers.Select(l => l.Weights).ToList();
        }

        public List<double> GetAllWeights() =>
            Layers
                .SelectMany(layer => layer.Weights.EnumerateRows()
                    .SelectMany(row => row))
                .ToList();

        public object Clone()
        {
            List<Layer> layers = new();
            foreach (var layer in Layers)
            {
                layers.Add((Layer)layer.Clone());
            }

            return new NeuralNetwork
            {
                Layers = layers,
                _outputLayer = _outputLayer
            };
        }

        public List<IActivationFunction> GetActivationFunctions()
        {
            return Layers.Select(l => l.ActivationFunction).ToList();
        }

        public void Safe(String filePath)
        {
            using (Stream stream = File.Open(filePath, FileMode.Create))
            {
                var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();
                binaryFormatter.Serialize(stream, this);
                stream.Close();
            }
        }

        public static NeuralNetwork Load(string filePath)
        {
            using (Stream stream = File.Open(filePath, FileMode.Open))
            {
                var binaryFormatter = new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter();

                return (NeuralNetwork)binaryFormatter.Deserialize(stream);
            }
        }
    }
}