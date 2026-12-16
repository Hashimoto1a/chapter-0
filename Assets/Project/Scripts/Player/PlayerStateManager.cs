using UnityEngine;
using System;
using Unity.Multiplayer.PlayMode;


public enum PlayerState
{
    Gameplay,
    Cutscene,
    QTE,
    Dead
}



public class PlayerStateManager : MonoBehaviour
{
    public PlayerState CurrentState { get; private set; }

    public event Action<PlayerState, PlayerState> OnStateChanged;

    public bool canMove =>
        CurrentState == PlayerState.Gameplay;

    public bool canReceiveQTEInput =>
        CurrentState == PlayerState.QTE;

    public bool IsDead =>
        CurrentState == PlayerState.Dead;

    private void Awake()
    {
        CurrentState = PlayerState.Gameplay;        
    }

    public void SetState(PlayerState newState)
    {
        if (CurrentState == newState) 
            return;

        PlayerState previousState = CurrentState;

        CurrentState = newState;

        OnStateChanged?.Invoke(previousState, newState);

        Debug.Log($"Player State: {previousState} -> {newState}");
    }

    public void ResetToGameplay()
    {
        SetState(PlayerState.Gameplay);
    }

}
