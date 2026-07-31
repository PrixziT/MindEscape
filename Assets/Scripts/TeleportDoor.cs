using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TeleportDoor : MonoBehaviour
{
    public Transform teleportDestination; 
    public string sceneToLoad = "Office"; 
    public Light glowLight; 
    public float glowDuration = 0.3f; 
    public float glowIntensity = 5f; 

    private bool isTeleporting = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isTeleporting)
        {
            StartCoroutine(TeleportWithGlow(other.gameObject));
        }
    }

    private IEnumerator TeleportWithGlow(GameObject player)
    {
        isTeleporting = true;

        if (glowLight != null)
        {
            glowLight.enabled = true;
            glowLight.intensity = glowIntensity;
        }

        
        if (teleportDestination != null)
        {
            player.transform.position = teleportDestination.position;
        }
        else
        {
            SceneManager.LoadScene(sceneToLoad);
        }

       
        yield return new WaitForSeconds(0.1f);

        if (glowLight != null)
        {
            float elapsedTime = 0f;
            while (elapsedTime < glowDuration)
            {
                glowLight.intensity = Mathf.Lerp(glowIntensity, 0f, elapsedTime / glowDuration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }
            glowLight.enabled = false;
        }

        isTeleporting = false;
    }
}
