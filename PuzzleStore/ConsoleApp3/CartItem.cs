using System;

class CartItem
{
   Puzzle _puzzle;
   int _count;
   int _id;
   public CartItem(Puzzle puzzle, int count, int id)
   {
      _puzzle = puzzle;
      _count = count;
      _id = id;
   }
   public int Id { get { return _id; } }
   public int Price()
   {
      return _puzzle.Price * _count;
   }

   public int Count { get { return _count; } }
   public void Increase()
   {
      _count++;
   }
   public void Decrease()
   {
      _count--;
   }
   public void PrintItem(int x, int y)
   {
      Console.SetCursorPosition(x, y);
      Console.WriteLine(_puzzle.Name);
      Console.SetCursorPosition(x, y + 1);
      Console.WriteLine("  {0} * {1} = {2}", _puzzle.Price, _count, Price());
   }
}
