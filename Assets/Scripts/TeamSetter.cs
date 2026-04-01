using UnityEngine;
using static EnemyStates;

public class TeamSetter : MonoBehaviour
{
    public EnemyStates.Teams team;
    //private LayerMask team1Layer, team2Layer;


    void Start()
    {
        SetTeam(gameObject.transform);

        //team1Layer = LayerMask.GetMask("Team1");
        //team2Layer = LayerMask.GetMask("Team2");
    }

    public Teams SetTeam(Transform GameObject)
    {
        if (GameObject.parent.CompareTag("Team1"))
        {
            //gameObject.layer = team1Layer;
            return team = Teams.team1;
        }
        else if (GameObject.parent.CompareTag("Team2"))
        {
            //gameObject.layer = team2Layer;
            return team = Teams.team2;
        }

        return team = Teams.unassigned;
    }
}
