using UnityEngine;
using DesignPatterns.Command;
using System.Collections.Generic;

public class PopbackCommand : ICommand
{
    private List<int> intList;
    private int removedNumber;
    public PopbackCommand(List<int> popList)
    {
        intList = popList;
    }
      
    public void Execute()
    {
        if(intList.Count > 0)
        {
            removedNumber = intList[intList.Count - 1];
            intList.RemoveAt(intList.Count - 1);
        }
    }

    public void Undo()
    {
        intList.Add(removedNumber);
    }
}
