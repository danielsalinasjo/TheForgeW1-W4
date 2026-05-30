using Raylib_cs;
using System.Numerics;

Raylib.InitWindow(1024, 720, "Forge S4 — S11");
Raylib.SetTargetFPS(60);

Vector2 pos = new Vector2(400, 690);
Vector2 speed = new Vector2(0, 0);
float radius = 30f;
float gravity = 800f;
const float restitution = 0.7f; 
const float friction = 0.99f;
const float stopThreshold = 0.5f;
int W = 1024;
int H = 720;
float floor = H - radius;
float ceiling = radius;
float leftWall = radius;
float rightWall = W - radius;

while (!Raylib.WindowShouldClose())
{
    float dt = Raylib.GetFrameTime();

    if (Raylib.IsKeyDown(KeyboardKey.A)) speed.X = -700;
    if (Raylib.IsKeyDown(KeyboardKey.D)) speed.X = 700;
    if (Raylib.IsKeyDown(KeyboardKey.Space)) speed.Y = -700;

    speed.Y += gravity * dt;
    pos.Y += speed.Y * dt;
    pos.X += speed.X * dt;

    if (pos.Y >= floor)
    {
        pos.Y = floor;
        speed.Y = -speed.Y * restitution;
        speed.X = speed.X * friction;

        if (Math.Abs(speed.X) < stopThreshold)
            speed.X = 0;
        if (Math.Abs(speed.Y) < stopThreshold)
            speed.Y = 0;
    }
    if (pos.Y <= ceiling)
    {
        pos.Y = ceiling;
        speed.Y = -speed.Y * restitution;
    }
    if (pos.X >= rightWall)
    {
        pos.X = rightWall;
        speed.X = -speed.X * restitution;

        if (Math.Abs(speed.X) < stopThreshold)
            speed.X = 0;
    }
    if (pos.X <= leftWall)
    {
        pos.X = leftWall;
        speed.X = -speed.X * restitution;

        if (Math.Abs(speed.X) < stopThreshold)
            speed.X = 0;
    }

    pos.X = Math.Clamp(pos.X, radius, W - radius);

    Raylib.BeginDrawing();
    Raylib.ClearBackground(Color.RayWhite);
    Raylib.DrawCircleV(pos, 30, Color.Green);
    Raylib.DrawFPS(10, 10);
    Raylib.EndDrawing();
}

Raylib.CloseWindow();