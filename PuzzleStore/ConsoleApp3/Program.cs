using System;

class Program
{
   static void PrintStartScreen(int x, int y)
   {
      Console.BackgroundColor = ConsoleColor.Red;
      Console.ForegroundColor = ConsoleColor.Black;
      Console.SetCursorPosition(x, y);
      Console.Write(" Магазин головоломок Puzzle system ");
      Console.BackgroundColor = ConsoleColor.Black;
      Console.ForegroundColor = ConsoleColor.Red;
      Console.SetCursorPosition(x + 8, y + 1);
      Console.Write(" Добро пожаловать! ");
      Console.ForegroundColor = ConsoleColor.Gray;
      Console.SetCursorPosition(x + 2, y + 2);
      Console.Write("[Для продолжения нажмите Enter]");
      Console.ForegroundColor = ConsoleColor.White;
      Console.ReadLine();
      Console.Clear();
   }
   static void PrintHelp(int x, int y)
   {
      Console.ForegroundColor = ConsoleColor.Gray;
      Console.SetCursorPosition(x, y);
      Console.Write("-> — открыть корзину, <- - закрыть корзину");
   }

   static void PrintBox(int x, int y, string name, int height, int width = 0, ConsoleColor color = ConsoleColor.Cyan, int separator_pos = 0, char sep_symb = '-')
   {
      int width_without_name = width;
      if (width < name.Length + 2)
      {
         width_without_name = 10;
         width = width_without_name + name.Length + 2;
      }
      else
      {
         width_without_name -= name.Length + 2;
      }
      
      Console.SetCursorPosition(x - 1, y - 1);
      Console.BackgroundColor = ConsoleColor.Black;
      Console.ForegroundColor = color;
      Console.Write("╔");
      for (int i = 0; i < width_without_name / 2; i++)
      {
         Console.Write("═");
      }
      Console.BackgroundColor = color;
      Console.ForegroundColor = ConsoleColor.Black;
      Console.Write(" {0} ", name);
      Console.BackgroundColor = ConsoleColor.Black;
      Console.ForegroundColor = color;
      for (int i = 0; i < width_without_name / 2 + width_without_name % 2; i++)
      {
         Console.Write('═');
      }
      Console.Write('╗');
      for(int i = 0; i < height; i++)
      {
         Console.SetCursorPosition(x - 1, y + i);
         Console.Write('║');
         Console.SetCursorPosition(x + name.Length + width_without_name + 2, y + i);
         Console.Write('║');
      }
      Console.SetCursorPosition(x - 1, y + height);
      Console.Write('╚');
      for (int i = 0; i < name.Length + width_without_name + 2; i++)
      {
         Console.Write('═');
      }
      Console.Write('╝');
      if(separator_pos != 0)
      {
         Console.SetCursorPosition(x - 1, y + separator_pos);
         Console.ForegroundColor = color;
         Console.Write('╟');
         for (int i = 0; i < width; i++)
         {
           Console.Write(sep_symb);
         }
         Console.Write('╢');
      }
      Console.ForegroundColor = ConsoleColor.White;
   }

   static void PrintMenu(int x, int y, Store store, int active)
   {
      PrintBox(x, y, "Каталог товаров", store.Count());
      PrintHelp(1, 1);
      Console.BackgroundColor = ConsoleColor.Black;
      Console.ForegroundColor = ConsoleColor.White;
      for (int i = 0; i < store.Count(); i++)
      {
         Console.SetCursorPosition(x, y + i);
         store.Print(i);
      }
      Console.BackgroundColor = ConsoleColor.Yellow;
      Console.ForegroundColor = ConsoleColor.Black;
      Console.SetCursorPosition(x, y + active);
      store.Print(active);
   }

   static void YesNo(string question, int x, int y, bool selectYes)
   {
      Console.SetCursorPosition(x - 1, y);
      Console.ForegroundColor = ConsoleColor.Cyan;
      Console.Write("╟────{0}────╢", question);
      for (int i = 0; i < 2; i++)
      {
         Console.SetCursorPosition(x - 1, y + i + 1);
         Console.Write('║');
         Console.SetCursorPosition(x + question.Length + 6 + 2, y + i + 1);
         Console.Write('║');
      }
      Console.SetCursorPosition(x - 1, y + 3);
      Console.Write('╚');
      for (int i = 0; i < question.Length + 6 + 2; i++)
      {
         Console.Write('═');
      }
      Console.Write('╝');
      Console.SetCursorPosition(x, y + 1);
      Console.ForegroundColor = ConsoleColor.White;
      Console.Write("Да");
      Console.SetCursorPosition(x, y + 2);
      Console.Write("Нет");
      Console.BackgroundColor = ConsoleColor.Yellow;
      Console.ForegroundColor = ConsoleColor.Black;
      if (selectYes)
      {
         Console.SetCursorPosition(x, y + 1);
         Console.Write("Да");
      }
      else
      {
         Console.SetCursorPosition(x, y + 2);
         Console.Write("Нет");
      }
      Console.BackgroundColor = ConsoleColor.Black;
      Console.ForegroundColor = ConsoleColor.White;
   }

   static bool SelectYesOrNo(string question, int x, int y)
   {
      bool isWorking = true;
      bool selectYes = true;
      while (isWorking)
      {
         YesNo(question, x, y, selectYes);
         ConsoleKeyInfo info = Console.ReadKey();
         switch (info.Key)
         {
            case ConsoleKey.Enter:
               isWorking = false;
               break;
            case ConsoleKey.UpArrow:
               selectYes = !selectYes;
               break;
            case ConsoleKey.DownArrow:
               selectYes = !selectYes;
               break;
         }
      }
      return selectYes;
   }

   static void PrintDescription(int x, int y, int id, Store store, Cart cart)
   {
      PrintBox(x, y, "Описание товара", 7);
      store.GetPuzzle(id).PrintInfo(x, y);
      if (SelectYesOrNo("Добавить в корзину?", x, y + 4) == true)
      {
         cart.AddItem(id, store);
      }
      Console.Clear();
   }
   
   static void PrintCart(int x, int y, int active, Cart cart)
   {
      PrintBox(x, y, "Корзина", cart.Count() * 2 + 4, 0, ConsoleColor.Cyan, cart.Count() * 2 + 2);
      Console.ForegroundColor = ConsoleColor.White;
      Console.SetCursorPosition(x, y + cart.Count() * 2 + 3);
      Console.Write("Итог: {0} руб.", cart.Price());
      Console.SetCursorPosition(x, y);
      if (cart.Count() == 0)
      {
         Console.WriteLine("Нет товаров");
      }
      else
      {
         Console.Write("ОФОРМИТЬ ЗАКАЗ");
         cart.PrintItemList(x, y + 2);
         Console.BackgroundColor = ConsoleColor.Yellow;
         Console.ForegroundColor = ConsoleColor.Black;
         if (active == 0)
         {
            Console.SetCursorPosition(x, y);
            Console.Write("ОФОРМИТЬ ЗАКАЗ");
         }
         else
         {
            cart.PrintItem(x, y + active * 2, active - 1);
         }
         Console.BackgroundColor = ConsoleColor.Black;
         Console.ForegroundColor = ConsoleColor.White;
      }
   }


   static bool SelectCart(int x, int y, Cart cart, Store store, int activeMenu)
   {
      bool isWorking = true;
      int active = 0;
      while (isWorking)
      {
         PrintMenu(50, y, store, activeMenu);
         PrintCart(x, y, active, cart);
         ConsoleKeyInfo info = Console.ReadKey();
         switch (info.Key)
         {
            case ConsoleKey.LeftArrow:
               isWorking = false;
               break;
            case ConsoleKey.Enter:
               if(cart.Count() != 0) 
               {
                  if (active == 0)
                  {
                     if (SelectYesOrNo(" Оформить? ", x, y + cart.Count() * 2 + 4))
                     {
                        return true;
                     }
                  }
                  else
                  {
                     if (SelectYesOrNo("  Удалить? ", x, y + cart.Count() * 2 + 4))
                     {
                        cart.DelItem(active - 1);
                        if(active > cart.Count())
                        {
                           active--;
                        }
                     }
                  }
               }
               break;
            case ConsoleKey.UpArrow:
               if (active > 0)
               {
                  active--;
               }
               else
               {
                  active = cart.Count();
               }
               break; ;
            case ConsoleKey.DownArrow:
               if (active < cart.Count())
               {
                  active++;
               }
               else
               {
                  active = 0;
               }
               break;
         }
         Console.Clear();
      }
      return false;

   }

   static void PrintOrder(int x, int y, Cart cart)
   {
      Console.Clear();
      PrintBox(x, y, "Заказ", cart.Count() * 2 + 2, 0, ConsoleColor.Red, cart.Count() * 2);
      cart.PrintItemList(50, 5);
      Console.ForegroundColor = ConsoleColor.White;
      Console.SetCursorPosition(x, y + cart.Count() * 2 + 1);
      Console.Write("Итог: {0} руб.", cart.Price());
   }

   static void SelectMenuItem(int x, int y, Store store, Cart cart)
   {
      bool isWorking = true;
      bool cartOpen = false; 
      int active = 0;
      while (isWorking)
      {
         PrintMenu(x, y, store, active);
         ConsoleKeyInfo info = Console.ReadKey();
         switch (info.Key)
         {
            case ConsoleKey.Enter:
               PrintDescription(20, 5, active, store, cart);
               break;
            case ConsoleKey.UpArrow:
               if (active > 0)
               {
                  active--;
               }
               else
               {
                  active = store.Count() - 1;
               }
               break;
            case ConsoleKey.DownArrow:
               if (active < store.Count() - 1)
               {
                  active++;
               }
               else
               {
                  active = 0;
               }
               break;
            case ConsoleKey.RightArrow:
               if (!cartOpen)
               {
                  if(SelectCart(80, 5, cart, store, active))
                  {
                     isWorking = false;
                  }
               }
               break;
         }
      }
   }

   static void PrintAll(int x, int y, Store store, Cart cart)
   {
      PrintStartScreen(x, y);
      SelectMenuItem(x, y + 3, store, cart);
      PrintOrder(x, y + 3, cart);
      Console.ReadLine();
   }

   static void Main(string[] args)
   {
      Store store = new Store();
      Cart cart = new Cart();
      store.AddItem("Кубик рубика 3x3", "Пластиковая", "MoYu", 220);
      store.AddItem("Кубик рубика 5x5", "Пластиковая", "MoYu", 410);
      store.AddItem("Мегаминкс", "Пластиковая", "MoYu", 400);
      store.AddItem("Скьюб", "Пластиковая", "MoFangGe", 390);
      store.AddItem("Скваер", "Пластиковая", "MoFangGe", 400);
      store.AddItem("Шар", "Деревянная", "Puzzle", 350);
      store.AddItem("Кубик", "Деревянная", "Puzzle", 430);
      store.AddItem("Бочка", "Деревянная", "Eureka", 460);
      store.AddItem("Квест-куб", "Деревянная", "Puzzle", 3000);
      Console.CursorVisible = false;
      PrintAll(50, 2, store, cart);
      
      Console.CursorVisible = true;
   }
}
