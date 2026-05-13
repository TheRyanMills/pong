using Godot;
using System;

public partial class ComPaddle : Paddle
{
    public override void _Process(double delta)
    {
        Game game = GetParent<Game>();
        Ball ball = GetNode<Ball>("../Ball");

        float dist = Position.Y - ball.Position.Y;

        // Move in direction of ball
        float moveBy = 0;
        if (Math.Abs(dist) > game.PADDLE_SPEED * (float) delta)
        {
            moveBy = game.PADDLE_SPEED * (float) delta * (dist / Math.Abs(dist));
        }
        else
        {
            moveBy = dist;
        }

        Position = new Vector2(950, Math.Clamp(Position.Y - moveBy, minPaddleHeight, maxPaddleHeight));
    }
}
