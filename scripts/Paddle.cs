using Godot;
using System;

public partial class Paddle : StaticBody2D
{
    protected float winHeight, minPaddleHeight, maxPaddleHeight;

    [Export]
    public float paddleHeight { get; set; }

    public override void _Ready()
    {
        ColorRect colorRect = GetNode<ColorRect>("ColorRect");

        winHeight = GetViewportRect().Size.Y;
        paddleHeight = colorRect.Size.Y;

        minPaddleHeight = paddleHeight / 2;
        maxPaddleHeight = winHeight - paddleHeight / 2;
    }
}
