using System;

class Store
{
   List<Puzzle> puzzles = new List<Puzzle>();
   public Puzzle GetPuzzle(int index)
   {
      return puzzles[index];
   }
   public void AddItem(string name, string category, string prod, int price)
   {
      puzzles.Add(new Puzzle(name, category, prod, price));
   }
   public int Count()
   {
      return puzzles.Count;
   }
   public void Print(int index)
   {
      Console.Write(puzzles[index].Name);
   }
}
