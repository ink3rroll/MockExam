using System;
namespace RobotCleaner
{
  public class Map
  {
    private enum CellType { Empty, Dirt, Obstacle, Cleaned };
    private CellType[,] _grid;
    public int Width {get; private set;}
    public int Height {get; private set;}

    public Map(int width, int height)
    {
      this.Width = width;
      this.Height = height;
      _grid = new CellType[width, height];
      for (int x = 0; x < width; x++)
      {
        for (int y = 0; y < height; y++)
        {
          _grid[x, y] = CellType.Dirt;
        }
      }
    }

    public bool allClean()
        {
      for (int x = 0; x < this.Width; x++)
      {
        for (int y = 0; y < this.Height; y++)
        {
          if (CellType.Dirt == this._grid[x, y])
          {
            return false;
          }
        }
      }
      return true;
        }

    public bool IsInBounds(int x, int y)
    {
      return x >= 0 && x < this.Width && y >= 0 && y < this.Height;
    }

    public bool IsDirt(int x, int y){
      return IsInBounds(x,y) && _grid[x,y] == CellType.Dirt;
    }

    public bool IsObstacle(int x, int y){
      return IsInBounds(x,y) && _grid[x,y] == CellType.Obstacle;
    }

    public void AddObstacle(int x, int y)
    {
      _grid[x, y] = CellType.Obstacle;
    }
    public void AddDirt(int x, int y)
    {
      _grid[x, y] = CellType.Dirt;
    }

    public void Clean(int x, int y)
    {
      if( IsInBounds(x,y))
      {
        _grid[x, y] = CellType.Cleaned;
      }
    }
    public void Display(int robotX, int robotY)
    {
      // display the 2d grid, it accepts the location of the robot in x and y
      Console.Clear();
      Console.WriteLine("Vacuum cleaner robot simulation");
      Console.WriteLine("--------------------------------");
      Console.WriteLine("Legends: #=Obstacles, D=Dirt, .=Empty, R=Robot, C=Cleaned");

            //display the grid using loop
            for (int y = 0; y < this.Height; y++)
            {
                for (int x = 0; x < this.Width; x++)
                {
                    if (x == robotX && y == robotY)
                    {
                        Console.Write("R ");
                    }
                    else
                    {
                        switch (_grid[x, y])
                        {
                            case CellType.Empty: Console.Write(". "); break;
                            case CellType.Dirt: Console.Write("D "); break;
                            case CellType.Obstacle: Console.Write("# "); break;
                            case CellType.Cleaned: Console.Write("C "); break;
                        }
                    }
                }
                Console.WriteLine();
      } //outer for loop
      // add delay
      Thread.Sleep(70);
    } // display method
  }//class map
  public interface IStrategy
  {
    void Clean(Robot robot);
  }

  public class Robot
  {
    private readonly Map _map;
    private readonly IStrategy _strategy;

    public int X {get; set;}
    public int Y {get; set;}

    public Map Map { get { return _map;}}

    public Robot(Map map, IStrategy strategy)
    {
      _map = map;
      _strategy = strategy;
      X = 0;
      Y = 0;
    }

    public bool Move(int newX, int newY)
    {
      if( _map.IsInBounds(newX, newY) && !_map.IsObstacle(newX, newY) )
      {
        // set the new location
        X = newX;
        Y = newY;
        // display the map with the robot in its location in the grid
        _map.Display(X, Y);
          return true;
      }
      // it cannot move
      return false;
    }// Move method

    public void CleanCurrentSpot()
    {
      if(_map.IsDirt(X, Y))
      {
        _map.Clean(X, Y);
        _map.Display(X, Y);
      }
    }

    public void StartCleaning()
    {
      _strategy.Clean(this);
    }
  }

 public class SomeStrategy : IStrategy
  {
    public void Clean(Robot robot)
    {
        int direction = 1; // 1 = right, -1 = left
        for (int y = 0; y < robot.Map.Height; y++)
        {
            int startX = (direction == 1) ? 0 : robot.Map.Width - 1;
            int endX = (direction == 1) ? robot.Map.Width : -1;
            
            for (int x = startX; x != endX; x += direction)
            {
                robot.Move(x, y);
                robot.CleanCurrentSpot();
            }
            direction *= -1; // Reverse direction for the next row
        }
    }
  }

    public class PerimeterHuggerStrategy : IStrategy
    {
        public void Clean(Robot robot)
        {
            int x = 0, y = 0;
            for (; x < robot.Map.Width; x++)
            {
                robot.Move(x, y);
                robot.CleanCurrentSpot();
            }
            x = robot.Map.Width - 1;
            for (; y < robot.Map.Height; y++)
            {
                robot.Move(x, y);
                robot.CleanCurrentSpot();
            }
            y = robot.Map.Height - 1;
            for (; x > 0; x--)
            {
                robot.Move(x, y);
                robot.CleanCurrentSpot();
            }
            x = 0;
            for (; y >= 0; y--)
            {
                robot.Move(x, y);
                robot.CleanCurrentSpot();
            }
        }
    }

  public class SpiralStrategy : IStrategy
    {
        public void Clean(Robot robot)
        {
      int middleX = ((int)robot.Map.Width / 2);
      int middleY = ((int)robot.Map.Height / 2);
      robot.Move(middleX, middleY);
      robot.CleanCurrentSpot();

      int xyDir = 1;
      int lrDir = 1;
      int segmentLength = 1;
      int stepsTaken = 0;

      while (!robot.Map.allClean())
            {
        while (stepsTaken < segmentLength * 2)
        {
          if (xyDir == 1)
          {
            for (int x = 0; x < segmentLength; x++)
                        {
                            robot.Move(robot.X + lrDir, robot.Y);
              robot.CleanCurrentSpot();
                            stepsTaken++;
                        }
          }
          else
          {
            for (int y = 0; y < segmentLength; y++)
                        {
                            robot.Move(robot.X, robot.Y + lrDir);
              robot.CleanCurrentSpot();
                            stepsTaken++;
                        } 
          }
          
          xyDir *= -1;
        }
        stepsTaken = 0;
        segmentLength++;
        lrDir *= -1;
            }
        }
    }

  public class Program
    {

        public static void Main(string[] args)
        {
            Console.WriteLine("Initialize robot");
            IStrategy some_strategy = new PerimeterHuggerStrategy();

            Map map = new Map(5, 5);
            // map.Display( 10,10);

            // map.AddDirt(5, 3);
            // map.AddDirt(10, 8);
            // map.AddObstacle(2, 5);
            // map.AddObstacle(12, 1);
            // map.Display(11, 8);

            Robot robot = new Robot(map, some_strategy);

            robot.StartCleaning();

            Console.WriteLine("Done.");
        }
    }
}

