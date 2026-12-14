using UnityEngine;

public class DetectPlayerZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        var textObj = CloseTextLabel(other);
        if(textObj != null) textObj.SetActive(true);
    }

    void OnTriggerExit(Collider other)
    {
        var textObj = CloseTextLabel(other);
        if(textObj != null) textObj.SetActive(false);
    }

    GameObject CloseTextLabel(Collider other)
    {
        var character = other.GetComponent<Character>();
        if (character == null)
        {
            return null;
        }

        var closeText = character.CloseLabel;
        if (closeText == null) return null;

        return closeText.gameObject;
    }
}
