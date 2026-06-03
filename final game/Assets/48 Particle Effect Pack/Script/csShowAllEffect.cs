using UnityEngine;
using UnityEngine.UI; // Import the UI namespace

public class csShowAllEffect : MonoBehaviour
{
    public string[] EffectNames;
    public string[] Effect2Names;
    public Transform[] Effect;
    public Text Text1; // Change GUIText to Text
    int i = 0;
    int a = 0;

    void Start()
    {
        Instantiate(Effect[i], new Vector3(0, 5, 0), Quaternion.identity);
    }

    void Update()
    {
        Text1.text = (i + 1) + ":" + EffectNames[i]; // Fixing text formatting

        if (Input.GetKeyDown(KeyCode.Z))
        {
            if (i <= 0)
                i = 99;
            else
                i--;

            // Instantiate effect based on conditions
            InstantiateEffect();
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            if (i < 99)
                i++;
            else
                i = 0;

            // Instantiate effect based on conditions
            InstantiateEffect();
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            // Instantiate effect based on conditions
            InstantiateEffect();
        }
    }

    void InstantiateEffect()
    {
        for (a = 0; a < Effect2Names.Length; a++)
        {
            if (EffectNames[i] == Effect2Names[a])
            {
                Instantiate(Effect[i], new Vector3(0, 0.01f, 0), Quaternion.identity);
                return; // Exit the function after instantiation
            }
        }

        // If the loop completes without finding a matching name, instantiate with different position
        Instantiate(Effect[i], new Vector3(0, 5, 0), Quaternion.identity);
    }
}
