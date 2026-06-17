using UnityEngine;
using DesignPatterns.Command;
using System.Collections.Generic;
public class PushbackCommand : ICommand
{
    private List<int> intList;
    private int numberToAdd;
    public PushbackCommand(List<int> intList, int numberToAdd)
    {
        this.intList = intList;
        this.numberToAdd = numberToAdd;
    }
    
    public void Execute()
    {
     
        intList.Add(numberToAdd);
         
    }

    public void Undo()
    {
     
        if (intList.Count > 0)
        {
            intList.RemoveAt(intList.Count - 1);
        }
    }
}
