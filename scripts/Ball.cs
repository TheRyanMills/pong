using Godot;
using Godot.Collections;
using GodotPlugins.Game;
using System;

public partial class Ball : CharacterBody2D
{
	const int START_SPEED = 500;
	const int ACCEL = 50;
	const float MAX_Y_BOUNCE = 0.6f;

	int speed;
	Vector2 dir, windowSize;

	static Random random;

	public override void _Ready()
	{
		windowSize = GetViewportRect().Size;
		random = new Random();
	}

	public override void _PhysicsProcess(double delta)
	{
		KinematicCollision2D collision = MoveAndCollide(dir * speed * (float) delta);

		// Handle collision: accelerate and bounce
		GodotObject collider;
		if (collision != null)
		{
			collider = collision.GetCollider();
			if (collider is Paddle)
			{
				speed += ACCEL;
				dir = PaddleBounceDirection(collider as Paddle);
			}
			else
			{
				dir = dir.Bounce(collision.GetNormal());
			}
		}
	}

	public void NewBall()
	{
		float xPos = windowSize.X / 2;
		float yPos = random.Next(200, (int) windowSize.Y - 200);

		Position = new Vector2(xPos, yPos);
		speed = 0;
	}

	public void StartBall()
	{
		speed = START_SPEED;
		dir = RandomDirection();
	}

	Vector2 PaddleBounceDirection(Paddle paddle)
	{        
		float distFromCenter = (Position.Y - paddle.Position.Y) / (paddle.paddleHeight / 2);

		return new Vector2(-dir.X, distFromCenter * MAX_Y_BOUNCE).Normalized();
	}

	Vector2 RandomDirection()
	{
		Array<float> xDirList = [-1.0f, 1.0f];
		float xDir = xDirList[random.Next(xDirList.Count)];

		float yDir = (float) random.NextDouble() * 2.0f - 1.0f;
		
		return new Vector2(xDir, yDir).Normalized();
	}
}
