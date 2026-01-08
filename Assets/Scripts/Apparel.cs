using System.Collections.Generic;
using UnityEngine;

public class Apparel
{
    private int _maxItems = 12;
    private List<float> _prices = new List<float>() { 9.99f, 14.99f, 19.99f, 39.99f, 69.99f, 99.99f };
    private List<int> _departments = new List<int>(){1, 6, 14, 70, 40, 20, 21, 52};
    public int NumberOfItems { get; set; }
    public int Department { get; set; }
    public float Price { get; set; }

    public Apparel()
    {
        NumberOfItems = UnityEngine.Random.Range(1, _maxItems + 1);
        Department = _departments[UnityEngine.Random.Range(0, _departments.Count)];
        Price = _prices[UnityEngine.Random.Range(0, _prices.Count)];
    }
}
