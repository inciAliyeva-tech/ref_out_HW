using System;
using System.Collections.Generic;
using System.Text;

namespace ref___Array_daxilində_elementləri_dəyiş.Models;

internal class Product
{
    public string Name;
    public decimal Price;


    public void ShowInfo()
    {
        Console.WriteLine($"Name: {Name} | Price: {Price}");
    }

}

