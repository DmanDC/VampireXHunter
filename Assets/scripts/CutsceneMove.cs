using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CutsceneMove
{
    public Transform character;
    public Transform[] path;
    public float speed = 2f;
}
