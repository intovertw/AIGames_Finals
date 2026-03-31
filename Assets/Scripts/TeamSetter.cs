using UnityEngine;
using static EnemyStates;

public class TeamSetter : MonoBehaviour
{
    public EnemyStates.Teams team;

    void Start()
    {
        SetTeam(gameObject.transform);
    }

    public Teams SetTeam(Transform GameObject)
    {
        if (GameObject.parent.CompareTag("Team1"))
        {
            return team = Teams.team1;
        }
        else if (GameObject.parent.CompareTag("Team2"))
        {
            return team = Teams.team2;
        }

        return team = Teams.unassigned;
    }
}
