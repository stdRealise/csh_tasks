using System;

class Cart
{
    
   List<CartItem> items = new List<CartItem>();

   public void AddItem(int id, Store store)
   {
      int i = 0;
      while (i < items.Count() && items[i].Id != id) 
      {
         i++;
      }
      if (i < items.Count())
      {
         items[i].Increase();
      }
      else
      {
         items.Add(new CartItem(store.GetPuzzle(id), 1, id));
      }
   }
   public void DelItem(int index)
   {

      if (items[index].Count > 1)
      {
         items[index].Decrease();
      }
      else
      {
         items.RemoveAt(index);
      }
   }

   public void PrintItem(int x, int y, int index)
   {
      items[index].PrintItem(x, y);
   }
   public void PrintItemList(int x, int y)
   {
      for (int i = 0; i < items.Count; i++)
      {
         items[i].PrintItem(x, y + i * 2);
      }
   }
   public int Price()
   {
      int price = 0;
      for(int i = 0; i < items.Count(); i++) {
         price += items[i].Price();
      }
      return price;
   }
   public int Count()
   {
      return items.Count();
   }

}
