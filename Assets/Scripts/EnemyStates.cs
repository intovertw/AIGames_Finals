using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class EnemyStates
{
    public enum States
    {
        Searching,
        Moving,
        Attacking
    }

    public enum Teams
    {
        unassigned,
        team1,
        team2

    }
}
