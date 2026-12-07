using UnityEngine;

public class WinPedestal : MonoBehaviour
{
    [SerializeField] private GameObject winScreen; 

    private bool won;

    private void OnCollisionEnter(Collision collision) => TryWin(collision.collider);
    private void OnTriggerEnter(Collider other) => TryWin(other);

    private void TryWin(Collider other)
    {
        if (won) return;

        var player = other.GetComponentInParent<Player>();
        if (player == null) return;

        won = true;

        GameObject screen = winScreen != null ? winScreen : player.winScreen;
        if (screen != null)
            screen.SetActive(true);

        Spells.inPauseMenu = true;
        Time.timeScale = 0f;
    }
}
