using UnityEngine;

public class PlayerKeys : MonoBehaviour
{
    public int KeyAmount = 0;
    public void AddKey()
    {
        KeyAmount++;
    }

    public void UseKeys(int amount)
    {
        KeyAmount -= amount;
    }

    public int GetKeyCount()
    {
        return KeyAmount;
    }
}
