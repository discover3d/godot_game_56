using Godot;

public struct InputPayload
{
    public int clientTick;
    public Vector2 movementInputVector2;
    public Vector2 lookInputVector2;
    public bool jumpQueued;
    public bool shootQueued;
}