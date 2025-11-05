using UnityEngine;

public class RestartButton : MonoBehaviour
{
    public void RestartGame()
    {
        Respawn.PlayerDied();
    }
}
