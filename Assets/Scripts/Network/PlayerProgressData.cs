
using System;

[Serializable]
public class PlayerProgressData
{
    // Scene hiện tại
    public string sceneName;


    public float positionX;
    public float positionY;
    public float positionZ;

    public int currentHP;
    public int currentMana;

    public int level;
    public int currentEXP;


    public int deathCount;


    public int sessionDurationSeconds;
}
