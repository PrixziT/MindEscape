[System.Serializable]
public class PlayerData
{
    // Character
    public string playerName;
    public Gender gender;

    public string scene;

    // Player position
    public float playerPositionX;
    public float playerPositionY;
    public float playerPositionZ;

    // Player rotation
    public float playerRotationX;
    public float playerRotationY;
    public float playerRotationZ;

    public int caseNumber;

    public enum Gender
    {
        Male,
        Female,
        NonBinary
    }
}
