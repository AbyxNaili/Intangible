using UnityEngine;

public class PhaseProjectile : MonoBehaviour
{
    public WallCycleConfig config;
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            GameObject wall = collision.gameObject;
            int currentLayer = wall.layer;
            if (config.HitPhasableOrMaterialWall(currentLayer))
            {
                int nextIndex = 0;
                for (int i = 0; i < config.states.Length; i++)
                {
                    if (currentLayer == config.states[i].layer)
                    {
                        nextIndex = config.GetNextIndex(i);
                        break;
                    }
                }


                var newState = config.states[nextIndex];
                wall.layer = newState.layer;
                if (wall.transform.parent != null)
                {
                    wall.transform.parent.gameObject.layer = newState.layer;
                }
                UpdateWallLogic(collision, wall.layer);
            }
        }
        Destroy(gameObject);
    }
    public void UpdateWallLogic(Collision collision, int newLayer)
    {
        Debug.Log("Collided with the " + collision.gameObject.name);
        GameObject child = collision.gameObject; //projectile collides with child        
        GameObject parent = child.transform.parent != null ? child.transform.parent.gameObject : child;
        Debug.Log("2. Target Parent identified as: " + parent.name);
        var dirScript = parent.GetComponent<DirectionalWallScript>();

        if (dirScript != null)
        {
            Debug.Log("3. Found DirectionalWallScript. Processing Layer: " + newLayer);

            switch (newLayer)
            {
                case 7:
                    dirScript.allowedSide = DirectionalWallScript.PhaseDirection.Both;
                    dirScript.wallLayer = 7;
                    Debug.Log("SUCCESS: Set to 7");
                    break;
                case 10: //blue
                    dirScript.allowedSide = DirectionalWallScript.PhaseDirection.Below;
                    dirScript.wallLayer = 10;
                    Debug.Log("SUCCESS: Set to 10");
                    break;
                case 11: //red
                    dirScript.allowedSide = DirectionalWallScript.PhaseDirection.Above;
                    dirScript.wallLayer = 11;
                    Debug.Log("SUCCESS: Set to 11");
                    break;
                case 12:
                    dirScript.allowedSide = DirectionalWallScript.PhaseDirection.Both;
                    dirScript.wallLayer = 12;
                    Debug.Log("SUCCESS: Set to 12");
                    break;
                default:
                    Debug.LogWarning("WARNING: newLayer was " + newLayer + " which isn't in the switch cases!");
                    break;
            }
        }
        else
        {
            Debug.LogError("4. FAILED: No DirectionalWallScript on " + parent.name);
        }

        if (child.TryGetComponent<PurpleWallScript>(out var purpleScript))
        {
            bool isPurple = (newLayer == 12);
            purpleScript.enabled = isPurple;

            foreach (var col in child.GetComponents<Collider>())
            {
                if (col.isTrigger)
                {
                    col.enabled = isPurple;
                }
            }
        }
    }
}