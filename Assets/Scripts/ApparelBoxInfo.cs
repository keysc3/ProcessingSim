using System.Collections.Generic;
using UnityEngine;

public class ApparelBoxInfo
{
   public int BoxSize {get; set;}
   public List<Apparel> ApparelItems = new List<Apparel>();
   public bool IsOpen = false;

   public ApparelBoxInfo(int size)
   {
      BoxSize = size * 2;
   }
}
