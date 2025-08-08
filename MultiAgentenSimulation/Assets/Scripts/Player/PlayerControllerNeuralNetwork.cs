using System.Collections.Generic;
using NN;
using UnityEngine;
using MathNet.Numerics.LinearAlgebra;

public class PlayerControllerNeuralNetwork
{

   static PlayerControllerNeuralNetwork()
   {
      ModularityBasedLinkage.setInputRange(new List<(double, double)>
      {
         (0,10f),
         (0,4),
         (0,10f),
         (0,4),
         (0,10f),
         (0,4),
         (0,10f),
         (0,4),
         (0,10f),
         (0,4),
         (0,10f),
         (0,4),
         (0,10f),
         (0,4),
         
         (0,100f),
         (0,100f)
      });
   }
   
   public INeuralNetwork neuralNetwork;

   public void InitNetwork()
   {
      neuralNetwork = new NeuralNetwork(new List<LayerDefinition>
      {
         new(16, activationFunction: new SigmoidActivation()),
         new(12, activationFunction: new SigmoidActivation()),
         new(3, activationFunction: new SigmoidActivation())
      });
   }
   
   public Move CalculateNextMove(float health, float hunger, RayHit[] hits )
   {
      
      Vector<double> input = Vector<double>.Build.Dense(hits.Length*2+2);
   
      for (int i = 0; i < hits.Length; i++)
      {
         input[i*2] = hits[i].Distance;
         input[i * 2 + 1] = hits[i].HitType.GetFloat();
      }
      input[^2] = health;
      input[^1] = hunger;

      List<double> output = neuralNetwork.Feedforward(input, out List<(Layer, Vector<double>)> _);

      bool action = output[0] > 0.5;
      float rotationSpeed = ((float)output[1] - 0.5f) * 3f;
      float movementSpeed = (float)output[2] * 10;

      if (movementSpeed > 10)
      {
         int i = 0;
         Debug.Log("Obacht");
      }
      
      return new Move(action, rotationSpeed, movementSpeed);
   }
   
}
