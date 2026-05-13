using Godot;
using Godot.Collections;

public partial class Game: Node2D
{
	PackedScene MENU_SCENE = (PackedScene)ResourceLoader.Load("res://scenes/menu.tscn");

	Array<int> scores = [0, 0];

	[Export]
	public int PADDLE_SPEED { get; set; } = 500;

	public override void _Ready()
	{
		PackedScene paddleScene;
		if (Global.Instance.isSinglePlayer)
		{
			paddleScene = GD.Load<PackedScene>("res://scenes/com_paddle.tscn");
		}
		else
		{
			paddleScene = GD.Load<PackedScene>("res://scenes/p2_paddle.tscn");
		}

		StaticBody2D paddle = paddleScene.Instantiate<StaticBody2D>();
		paddle.Position = new Vector2(950, 375);
		AddChild(paddle);
	}

	public override void _Input(InputEvent @event)
	{
		if (@event.IsActionPressed("menu"))
		{
			GetTree().ChangeSceneToPacked(MENU_SCENE);
		}
	}

	void OnGraceTimerTimeout()
	{
		Label readyLabel = GetNode<Label>("HUD/Ready!");
		Timer readyTimer = GetNode<Timer>("ReadyTimer");

		readyLabel.Visible = true;
		readyTimer.Start();
		
	}

	void OnReadyTimerTimeout()
	{
		Label readyLabel = GetNode<Label>("HUD/Ready!");
		Ball ball = GetNode<Ball>("Ball");
		Timer startTimer = GetNode<Timer>("StartTimer");

		readyLabel.Visible = false;
		ball.NewBall();
		startTimer.Start();
	}

	void OnStartTimerTimeout()
	{
		Ball ball = GetNode<Ball>("Ball");

		ball.StartBall();
	}

	void OnScoreLeftBodyEntered(Node2D body)
	{
		Label p2ScoreLabel = GetNode<Label>("HUD/Player2Score");
		Timer graceTimer = GetNode<Timer>("GraceTimer");

		scores[1] += 1;
		p2ScoreLabel.Text = scores[1].ToString();
		graceTimer.Start();
	}

	void OnScoreRightBodyEntered(Node2D body)
	{
		Label p1ScoreLabel = GetNode<Label>("HUD/Player1Score");
		Timer graceTimer = GetNode<Timer>("GraceTimer");

		scores[0] += 1;
		p1ScoreLabel.Text = scores[0].ToString();
		graceTimer.Start();
	}
}
