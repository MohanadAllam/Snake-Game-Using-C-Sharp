//using System;
//using System.Threading;
using SnakeGameCSharp;

Coord gridDimensions = new Coord(50, 20);  // new object
Coord snakePos = new Coord(10, 0);
Random rand = new Random();  // new object from random class
Coord applePos = new Coord(rand.Next(1, gridDimensions.X - 1), rand.Next(1, gridDimensions.Y - 1));  // applePos ==> local var
int frameDelayMilli = 100;
Direction movementDirection = Direction.Down;
int score = 0;

List<Coord> snakePosHistroy = new List<Coord>();
int tailLength = 1;

while (true)
{
    Console.Clear();
    Console.WriteLine("Score: " + score);
    snakePos.ApplyMovementDirection(movementDirection);
    for (int y = 0; y < gridDimensions.Y; y++)   // 0 ==> 19     Height: 20
    {
        for (int x = 0; x < gridDimensions.X; x++)  // 0 ==> 49     X axis
        {
            Coord currentCoord = new Coord(x, y);

            if (snakePos.Equals(currentCoord) || snakePosHistroy.Contains(currentCoord))
                Console.Write("@");
            else if (applePos.Equals(currentCoord))
                Console.Write("a");
            else if (x == 0 || y == 0 || x == gridDimensions.X - 1 || y == gridDimensions.Y - 1)
                Console.Write('#');
            else
                Console.Write(" ");
        }
        Console.WriteLine();
    }
    //Thread.Sleep(frameDelayMilli);

    if (snakePos.Equals(applePos))
    {
        tailLength++;
        score++;
        applePos = new Coord(rand.Next(1, gridDimensions.X - 1), rand.Next(1, gridDimensions.Y - 1));
    }
    else if (snakePos.X == 0 || snakePos.Y == 0 || 
        snakePos.X == gridDimensions.X -1 || snakePos.Y == gridDimensions.Y -1 ||
        snakePosHistroy.Contains(snakePos))
    {
        score = 0;
        tailLength = 1;
        snakePos = new Coord(10, 1);
        snakePosHistroy.Clear();
        movementDirection = Direction.Down;
        continue;
    }

        snakePosHistroy.Add(new Coord(snakePos.X, snakePos.Y));

    if (snakePosHistroy.Count > tailLength)
    {
        snakePosHistroy.RemoveAt(0);
    }


    DateTime time = DateTime.Now;

    while ((DateTime.Now - time).Milliseconds < frameDelayMilli)
    {
        if (Console.KeyAvailable)
        {
            ConsoleKey key = Console.ReadKey().Key;

            switch (key)
            {
                case ConsoleKey.LeftArrow:
                    movementDirection = Direction.Left; 
                    break;

                case ConsoleKey.RightArrow:
                    movementDirection = Direction.Right;
                    break;
                case ConsoleKey.UpArrow:
                    movementDirection = Direction.Up;
                    break;
                case ConsoleKey.DownArrow:
                    movementDirection = Direction.Down;
                    break;
            }
        }
    }
}
