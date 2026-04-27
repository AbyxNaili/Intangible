using UnityEngine;

public class ColorChannelFilter : MonoBehaviour
{
    [Header("Filter Settings")]
    [SerializeField] private Color maskColor;

    private static readonly int MaskProperty = Shader.PropertyToID("_ChannelMask");

    private void Awake()
    {
        ResetMask();
    }
    private void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player"))
        {

            //var player = other.GetComponent<PlayerController>();
            //if (player != null && player.isPhasing) //my version
            var player = other.GetComponent<Phaser>();
            if(player != null && player.IsPhasing)
            {                
                Shader.SetGlobalColor(MaskProperty, maskColor); //apply mask based on this object's color
            }
            else
            {
                ResetMask();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ResetMask();
    }

    private void ResetMask()
    {
        //no mask
        Shader.SetGlobalColor(MaskProperty, Color.white);
    }

    private void OnDisable() => ResetMask();
}