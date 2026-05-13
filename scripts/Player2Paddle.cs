using Godot;
using System;

public partial class Player2Paddle : Paddle
{
	public override void _Process(double delta)
	{
		Game game = GetParent<Game>();

		// Move in direction of input
		float moveBy = 0;
		if (Input.IsActionPressed("p2_up"))
		{
			moveBy = game.PADDLE_SPEED * (float)delta * -1;
		}
		else if (Input.IsActionPressed("p2_down"))
		{
			moveBy = game.PADDLE_SPEED * (float)delta;
		}

		Position = new Vector2(950, Math.Clamp(Position.Y + moveBy, minPaddleHeight, maxPaddleHeight));
	}
}
