using UnityEngine;

public class PlayerEvolutionary : Player
{
    protected override GameObject Reproduce(Player otherPlayer)
    {
        var childNetwork = ModularityBasedLinkage.Crossover(neuralNetwork, otherPlayer.neuralNetwork, ModularityBasedLinkage.MutationType.Gaussian);
        var go = EvolutionController.Instance.SpawnAgent(true, childNetwork);
        go.transform.position = (otherPlayer.transform.position + transform.position) / 2;
        return go;
    }
}
