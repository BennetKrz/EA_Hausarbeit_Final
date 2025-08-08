using UnityEngine;

public class PlayerStatic : Player
{
    protected override GameObject Reproduce(Player otherPlayer)
    {
        var go = EvolutionController.Instance.SpawnAgent(false, EvolutionController.Instance.GetRandomFromBackup());
        go.transform.position =  (otherPlayer.transform.position + transform.position) / 2;
        return go;
    }
}