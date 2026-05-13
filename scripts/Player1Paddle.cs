using Godot;
using System;

public partial class Player1Paddle : Paddle
{
    public override void _Process(double delta)
    {
        Game game = GetParent<Game>();

        // Move in direction of input
        float moveBy = 0;
        if (Input.IsActionPressed("p1_up"))
        {
            moveBy = game.PADDLE_SPEED * (float)delta * -1;
        }
        else if (Input.IsActionPressed("p1_down"))
        {
            moveBy = game.PADDLE_SPEED * (float)delta;
        }

        Position = new Vector2(50, Math.Clamp(Position.Y + moveBy, minPaddleHeight, maxPaddleHeight));
    }
}
