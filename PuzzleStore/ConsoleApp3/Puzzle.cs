using System;

class Puzzle
{
   string _name;
   string _category;
   string _prod;
   int _price;
   public Puzzle(string name = "", string category = "", string prod = "", int price = 0)
   {
      _name = name;
      _category = category;
      _prod = prod;
      _price = price;
   }
   public string Name { get { return _name; } }
   public int Price { get { return _price; } }
   public void PrintInfo(int x, int y)
   {
      Console.SetCursorPosition(x, y);
      Console.WriteLine(_name);
      Console.SetCursorPosition(x, y + 1);
      Console.WriteLine("{0} головоломка", _category);
      Console.SetCursorPosition(x, y + 2);
      Console.WriteLine("Производитель: {0}", _prod);
      Console.SetCursorPosition(x, y + 3);
      Console.WriteLine("Цена: {0} руб.", _price);
   }
}
