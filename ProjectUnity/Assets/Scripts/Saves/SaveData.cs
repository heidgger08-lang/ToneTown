using System;
using System.Collections.Generic;

[Serializable]
public class SaveData
{
    // Economia
    public int money;

    // Inventário
    public List<InstrumentSaveData> inventory = new List<InstrumentSaveData>();

    // Objetivos
    public bool cleaningObjectiveCompleted;
    public bool counterObjectiveCompleted;
    public bool firstCustomerObjective;
    public int salesCount;
    public int totalMoneyEarned;
}

[Serializable]
public class InstrumentSaveData
{
    public string instrumentName;
    public int quantity;
}