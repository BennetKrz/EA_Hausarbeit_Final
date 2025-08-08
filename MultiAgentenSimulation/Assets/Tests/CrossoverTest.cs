using System.Linq;

namespace Tests
{
    using NUnit.Framework;
    using NN;
    using System.Collections.Generic;
    public class CrossoverTest
    {
        [Test]
        public void TestCrossover()
        {
            var testLayerDefinition = new List<LayerDefinition>
            {
                new LayerDefinition(9),
                new LayerDefinition(50),
                new LayerDefinition(5)
            };
            var parent1 = new NeuralNetwork(testLayerDefinition);
            var clone1 = parent1.Clone();
            var parent2 = new NeuralNetwork(testLayerDefinition);
            var clone2 = parent2.Clone();
            var inputRanges = new List<(double, double)>
            {
                (-10, 10), (-10, 10), (-10, 10), (-10, 10), (-10, 10),
                (-10, 10), (-10, 10), (-100, 100), (-100, 100)
            };
            ModularityBasedLinkage.setInputRange(inputRanges);
            
            var child = ModularityBasedLinkage.Crossover(parent1, parent2, ModularityBasedLinkage.MutationType.Gaussian);
            Assert.IsNotNull(child);
            Assert.IsInstanceOf<INeuralNetwork>(child);
            var parent1Weights = parent1.GetAllWeights();
            var parent2Weights = parent2.GetAllWeights();
            Assert.IsFalse(parent1Weights.SequenceEqual(parent2Weights));
            var childWeights = child.GetAllWeights();
            var clone1Weights = ((NeuralNetwork)clone1).GetAllWeights();
            var clone2Weights = ((NeuralNetwork)clone2).GetAllWeights();
            // Check that the child has same amount of weights as parents
            Assert.AreEqual(parent1Weights.Count, childWeights.Count);
            Assert.AreEqual(parent2Weights.Count, childWeights.Count);
            // parent was not changed during crossover
            Assert.IsTrue(clone1Weights.SequenceEqual(parent1Weights));
            Assert.IsTrue(clone2Weights.SequenceEqual(parent2Weights));
            // Check that child is not equal to parent1 or parent2
            Assert.IsFalse(childWeights.SequenceEqual(parent1Weights));
            Assert.IsFalse(childWeights.SequenceEqual(parent2Weights));
            // Check that child has weights of parent1
            int countOfEqualWeights = 0;
            for (int i=0;i<childWeights.Count;i++)
                if (childWeights[i] == parent1Weights[i])
                {
                    countOfEqualWeights++;
                }
            double percentageOfEqualWeights = (double)countOfEqualWeights / childWeights.Count;
            Assert.Greater(percentageOfEqualWeights, 0.4, "Child should have at least 40% of weights from parent1");
            Assert.Less(percentageOfEqualWeights, 0.6, "Child should have at most 60% of weights from parent1");
        }
    }
}