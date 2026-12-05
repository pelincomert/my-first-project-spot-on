using System;
using System.Numerics;
using Raylib_cs;

class Program
{
    struct Spot
    {
        public Vector2 positions; // x and y coordinats of the spot
        public float radius; //radius of the spot
        public Color color; // the spot's color
        public bool Active; // this shows us spot is active or nonactive

    }

    static void Main()
    {
        
        const int screenWidth = 800;
        const int screenHeight = 600;

        Raylib.InitWindow(screenWidth,screenHeight,"spotongame");
        Raylib.SetTargetFPS(60);

        int level = 1;
        int lives = 5;
        int score = 0;
        bool gameOver = false;

        Random rand = new Random();
        Spot spot = new Spot()
        {
            positions = new Vector2(rand.Next(100, screenWidth - 100), rand.Next(100,screenHeight - 100)),
            color = Color.Red,
            radius = 30f,
            Active = true

        };

        float timer = 0f;
        float spotDuration = 5.0f;

        while(!Raylib.WindowShouldClose())
        {
            float plustime = Raylib.GetFrameTime();

            if(!gameOver)
            {
                timer +=plustime;
                if(timer >= spotDuration)
                {
                    lives --;
                    if(lives == 0)
                    {
                        gameOver = true;
                    }
                    spot.positions = new Vector2(rand.Next(100, screenWidth - 100), rand.Next(100,screenHeight - 100));
                    timer =0f;
                }

                if(Raylib.IsMouseButtonPressed(MouseButton.Left))
                {
                    Vector2 mousePos = Raylib.GetMousePosition();

                    if(Vector2.Distance(mousePos, spot.positions) <= spot.radius)
                    {
                        score +=10;
                        if(score % 50 == 0)
                            level++;
                        
                        spot.positions = new Vector2(rand.Next(100, screenWidth - 100), rand.Next(100,screenHeight - 100));
                        timer = 0f;
                    }
                }
                
            }
            else
                {
                    if(Raylib.IsKeyPressed(KeyboardKey.Enter))
                    {
                        score = 0;
                        level = 1;
                        lives = 5;
                        gameOver = false;
                        timer = 0f;
                    }
                }   

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.RayWhite);

            if(!gameOver)
            {
                Raylib.DrawCircleV(spot.positions,spot.radius,spot.color);
                Raylib.DrawText($"LEVEL: {level}",20,20,20,Color.DarkGray);
                Raylib.DrawText($"SCORE: {score}",20,50,20,Color.DarkGray);
                
                for(int i=0; i<lives ;i++)
                {
                    Raylib.DrawCircle(30 + (i * 25), screenHeight - 30, 8, Color.Green);
                }
            }
            else
            {
                Raylib.DrawText("press enter",screenWidth/ 2 - 180 , screenHeight / 2 - 40, 20, Color.DarkBlue);
                Raylib.DrawText($"final score {score}",screenWidth/ 2 - 180 , screenHeight / 2 , 20, Color.DarkBrown);
            }

            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}