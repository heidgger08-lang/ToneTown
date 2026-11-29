using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Customer", menuName = "Tone Town/Customer")]
public class CustomerData : ScriptableObject
{
    [Header("Informações")]
    public string customerName;

    [TextArea(3, 5)]
    public List<string> dialogues;

    [Header("Preferência")]
    [Tooltip("Instrumento que o cliente realmente deseja.")]
    public InstrumentData desiredInstrument;

    [Header("Instrumentos Aceitos")]
    [Tooltip("Instrumentos que o cliente aceita, mas não são sua preferência.")]
    public List<InstrumentData> acceptedInstruments = new List<InstrumentData>();
}