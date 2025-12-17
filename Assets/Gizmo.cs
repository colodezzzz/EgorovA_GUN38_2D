using System;
using UnityEngine;

public class Gizmo : MonoBehaviour
{
    public Enemy MainObject;

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(MainObject.Center, MainObject.Raidus);
    }
}