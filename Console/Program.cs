namespace Console;
using System;
using System.Collections.Generic;
using System.Collections;

class Program
{
    
    static void RemoveFromArray(ref MyLine[] arr, int removeIndex)
    {
        MyLine[] newArr = new MyLine[arr.Length - 1];

        if (removeIndex < arr.Length && removeIndex >= 0)
        {
            for (int i = 0, j = 0; i < arr.Length; i++)
            {
                if (i == removeIndex) continue;
                newArr[j] = arr[i];
                j++;
            }
                
            arr = newArr;
        }

        else
        {
            Console.WriteLine("Index out of range");
        }

    }
    
    static void AddToArray(ref MyLine[] arr, MyLine line)
    {
        int indexTemp = arr.Length;
        MyLine[] newArr = new MyLine[arr.Length + 1];
        arr.CopyTo(newArr, 0);
        newArr[indexTemp] = line;
        arr = newArr;
    }
    
    
    static int ArraySearch(MyLine[] arr, MyLine line)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if (arr[i] == line)
            {
                return i;
            }
        }

        return -1;
    }
    
    
    static void Main()
    {
        
        //Generic
        List<MyLine> linesG = new List<MyLine>()
        {
            new MyLine("Banana"),
            new MyLine("Hello"),
            new MyLine("Dog")
        };
        
        //Add element
        MyLine cat = new MyLine("Cat!");
        MyLine pig = new MyLine("Pig!");
        linesG.Add(cat);
        
        //Remove element
        linesG.Remove(cat);

        //Update
        linesG[0] = pig;
        
        //Search
        int indexSearch = linesG.IndexOf(pig);
        
        //data traversal
        Console.WriteLine("------------------------------");
        Console.WriteLine("Reversed Generic:");
        foreach (var item in linesG)
        {
            item.Reverse();
            Console.WriteLine(item);
        }
        
        //Non generic
        ArrayList ArrList = new ArrayList()
        {
            new MyLine("Beer"),
            new MyLine("Computer"),
            new MyLine("CPU")
        };
        
        //Add element
        MyLine gpu = new MyLine("GPU");
        MyLine motherBoard = new MyLine("Motherboard"); 
        ArrList.Add(gpu);

        //Remove element
        ArrList.Remove(gpu);
        
        //Update
        ArrList[0] = motherBoard;
        
        //Search
        int indexArr = ArrList.IndexOf(motherBoard);
        
        //data traversal
        Console.WriteLine("------------------------------");
        Console.WriteLine("Reversed Non generic:");
        foreach (var item in ArrList)
        {
            if (item is MyLine line)
            {
                line.Reverse();
                Console.WriteLine(line);
            }
        }
        
        //Array
        MyLine[] array = new MyLine[]
        {
            new MyLine("Book"),
            new MyLine("Command"),
            new MyLine("Return")
        };

        MyLine vasya = new MyLine("Vasya");
        MyLine rgb = new MyLine("RGB");

        //Add element
        AddToArray(ref array, vasya);
        
        //Remove element
        RemoveFromArray(ref array, 0);
        
        //Update
        array[0] = rgb;
        
        //Search
        ArraySearch(array, rgb);
        
        //data traversal
        Console.WriteLine("------------------------------");
        Console.WriteLine("Reversed Array: ");
        for (int i = 0; i < array.Length; i++)
        {
            array[i].Reverse();
            Console.WriteLine(array[i]);
        }
        
        
        //Binary Tree
        MyLine[] array2 = new MyLine[]
        {
            new MyLine("Hello"),
            new MyLine("World!"),
            new MyLine("Banana"),
            new MyLine("Hi")
        };

        BinaryTree<MyLine> LineTree = new BinaryTree<MyLine>();

        foreach (var item in array2)
        {
            LineTree.Add(item);
        }

        List<MyLine> SortResult = new List<MyLine>();
        
        LineTree.InOrderTraversal(LineTree.Root, SortResult);

        Console.WriteLine("------------------------------");
        Console.WriteLine("Sorted Result:");
        for (int i = 0; i < SortResult.Count; i++)
        {
            Console.WriteLine($"{i+1}) {SortResult[i]}");
        }
        
        Console.WriteLine("------------------------------");
        Console.WriteLine("MyLine iteration: ");
        foreach (var item in LineTree)
        {
            Console.WriteLine(item);
        }
    }
}