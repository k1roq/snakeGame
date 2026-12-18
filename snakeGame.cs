// Online C# compiler (editor) for free
// Write and run C# online using this editor.
using System;
using System.Collections.Generic;
public class HelloWorld {
    public static void Main(string[] args) {
        List<Point> snake = new List<Point>();
        int score = 0;
        snake.Add(new Point(10,7));
        snake.Add(new Point(9, 7));
        snake.Add(new Point(8, 7));
        int height = 15;
        int width = 30;
        Direction direction = Direction.Right;
        Point food = SpawnFood(height, width, snake);
        void DrawField(int height, int width, Point food, List<Point> snake){
        for(int row = 0; row < height; row++){
            for(int col = 0; col < width; col++){
                bool isBody = false;
                for(int i = 1; i < snake.Count; i++){
                    if(snake[i].X == col && snake[i].Y == row){
                        isBody = true;
                        break;
                    }
                }
                if(row == 0 || row == height - 1 || col == 0 || col == width - 1){
                    Console.Write('#');
                }
                else if(snake[0].X == col && snake[0].Y == row){
                    Console.Write('O');
                }
                else if(isBody){
                    Console.Write('o');
                }
                else if(food.X == col && food.Y == row){
                    Console.Write('A');
                }
                else{
                    Console.Write(' ');
                    }
                }
                Console.WriteLine();
            }
        }
        Point SpawnFood(int height, int width, List<Point> snake){
            Random random = new Random();
            bool isOnSnake = true;
            while(isOnSnake){
                isOnSnake = false;
                int x = random.Next(1, width - 1);
                int y = random.Next(1, height -1);
                for(int i = 0; i < snake.Count; i++){
                    if(snake[i].X == x && snake[i].Y == y){
                        isOnSnake = true;
                        break;
                    }
                }
                if(!isOnSnake){
                    return new Point(x, y);
                }
            }
            return new Point();
            }
        bool MoveSnake(List<Point> snake, Direction direction, Point food){
            int newHeadY = snake[0].Y;
            int newHeadX = snake[0].X;
            switch (direction)
            {
            case Direction.Down:
                newHeadY += 1;
                break;
            case Direction.Up:
                newHeadY -= 1;
                break;
            case Direction.Right:
                newHeadX += 1;
                break;
            case Direction.Left:
                newHeadX -= 1;
                break;
            }
            bool atefood = false;
            snake.Insert(0, new Point(newHeadX, newHeadY));
            if(newHeadX == food.X && newHeadY == food.Y){
                atefood = true;
            }
            if(!atefood){
            snake.RemoveAt(snake.Count - 1);
            }
            return atefood;
        }
        Direction ReadInput(Direction currentDirection){
            if (Console.KeyAvailable)
                {
                    ConsoleKey key = Console.ReadKey(true).Key;
                    switch(key)
                    {
                        case ConsoleKey.UpArrow:
                            if(currentDirection != Direction.Down)
                            {
                            currentDirection = Direction.Up;
                            }
                            break;
                        case ConsoleKey.DownArrow:
                            if(currentDirection != Direction.Up){
                                currentDirection = Direction.Down;
                            }
                            break;
                        case ConsoleKey.LeftArrow:
                            if(currentDirection != Direction.Right){
                                currentDirection = Direction.Left;
                            }
                            break;
                        case ConsoleKey.RightArrow:
                            if(currentDirection != Direction.Left){
                                currentDirection = Direction.Right;
                            }
                            break;
                    }
                }
                return currentDirection;
        }
        bool gameover = false;
        while(!gameover){
            Console.Clear();
            DrawField(height, width, food, snake);
            direction = ReadInput(direction);  
            if (MoveSnake(snake, direction, food))
                {
                    food = SpawnFood(height, width, snake);
                    score += 1;
                }
            if(snake[0].X == 0 || snake[0].X == width - 1 || snake[0].Y == 0 || snake[0].Y == height - 1){
                gameover = true;
            }
            for(int i = 1; i <= snake.Count - 1; i++){
                if(snake[0].X == snake[i].X && snake[0].Y == snake[i].Y){
                    gameover = true;
                    break;
                }
            }
            if(direction == Direction.Up || direction == Direction.Down){
                System.Threading.Thread.Sleep(150);
            }
            else
            {
                System.Threading.Thread.Sleep(100);
            }
        }
        Console.WriteLine($"You Lost. Score: {score}");
    }
}
enum Direction { Up, Down, Left, Right }
struct Point
    {
        public int X;
        public int Y;
    
        public Point(int x, int y)
        {
            X = x;
            Y = y;
        }
    }