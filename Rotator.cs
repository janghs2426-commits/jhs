using UnityEngine;

public class Rotator : MonoBehaviour
{
    private void Update()
    {
        GameManager gm = FindFirstObjectByType<GameManager>();

        if (gm != null && !gm.IsGameover)
        {
            int change = (int)(gm.SurviveTime / 5f);
            float currentSpeed = ((int)(gm.SurviveTime / 5f)) * 10f;
            if (change % 2 == 1)
            {
                transform.Rotate(0f, currentSpeed * Time.deltaTime, 0f);
            }
            else
            {
                transform.Rotate(0f, -currentSpeed * Time.deltaTime, 0f);
            }
        }
    }
}