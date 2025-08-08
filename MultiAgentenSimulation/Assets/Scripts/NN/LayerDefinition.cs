namespace NN
{
    public struct LayerDefinition
    {
        public LayerDefinition(int numberOfNeuronsThisLayer, double minWeight = -5, double maxWeight = 5, IActivationFunction activationFunction = null)
        {
            NumberOfNeurons = numberOfNeuronsThisLayer;
            MinWeight = minWeight;
            MaxWeight = maxWeight;
            ActivationFunction = activationFunction ?? new ReluActivation();
        }
        
        public int NumberOfNeurons { get; private set; }
        public double MinWeight  { get; private set; }
        public double MaxWeight { get; private set; }
        public IActivationFunction ActivationFunction { get; private set; }
    }
}