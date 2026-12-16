using UnityEngine;

public class CutsceneController : MonoBehaviour
{

    [Header("references")]
    [SerializeField] private PlayerStateManager playerStateManager;

    public bool IsRunning { get; private set; }

    public void StartCutscene()
    {
        if (IsRunning)
            return;

        if(playerStateManager == null)
        {
            Debug.LogError("PlayerStateManager has not been configured!");
            return;
        }

        IsRunning = true;

        playerStateManager.SetState(PlayerState.Cutscene);

        Debug.Log("Cutscene started");
    }

    public void EndCutscene()
    {
        if (!IsRunning)
            return;

        IsRunning = false;

        playerStateManager.ResetToGameplay();

        Debug.Log("Cutscene finished!");
    }

    
}
