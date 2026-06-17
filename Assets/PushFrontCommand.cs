using UnityEngine;
using DesignPatterns.Command;
using System.Collections.Generic;

public class PushFrontCommand : ICommand
{
    private List<int> intList;
    private int numberToAdd;

    public PushFrontCommand(List<int> intList, int numberToAdd)
    {
        this.intList = intList;
        this.numberToAdd = numberToAdd;
    }

    public void Execute()
    {
        intList.Insert(0, numberToAdd);
    }

    public void Undo()
    {
        if (intList.Count > 0)
        {
            intList.RemoveAt(0);
        }
    }
 
}
