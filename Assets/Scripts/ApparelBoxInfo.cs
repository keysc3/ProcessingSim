using System.Collections.Generic;
using UnityEngine;

public class ApparelBoxInfo
{
   public int BoxSize {get; set;}
   public Stack<Apparel> ApparelItems = new Stack<Apparel>();
   public bool IsOpen = false;

   public ApparelBoxInfo(int size)
   {
      BoxSize = size * 2;
      for (int i = 0; i < BoxSize; i++)
      {
         ApparelItems.Push(new Apparel());
      }
   }
}
