using System.Collections.Generic;
using UnityEngine;

public class Walking_Sfx_Trigger : MonoBehaviour
{
    public AudioSource audioSource;
    public List<AudioClip> sandClips;

    //public List<AudioClip> woodClips;
    public List<AudioClip> concreteClips;

    [SerializeField]
    private float groundRayDistance = 2f;

    public void playSFX()
    {
        playWalkingSounds();
    }

    private void playWalkingSounds()
    {
        if (!TryGetGroundTag(out string groundTag))
        {
            return;
        }

        List<AudioClip> clips = null;
        if (groundTag == "Sand")
        {
            clips = sandClips;
        }
        else if (groundTag == "Wood")
        {
            clips = concreteClips;
        }
        else if (groundTag == "Concrete")
        {
            clips = concreteClips;
        }

        if (audioSource == null || clips == null || clips.Count == 0)
        {
            return;
        }

        int r = Random.Range(0, clips.Count);
        AudioClip clipToPlay = clips[r];
        audioSource.PlayOneShot(clipToPlay);
    }

    private bool TryGetGroundTag(out string groundTag)
    {
        Vector3 origin = transform.position;
        bool hitGround = Physics.Raycast(
            origin,
            Vector3.down,
            out RaycastHit hit,
            groundRayDistance
        );
        Debug.DrawRay(
            origin,
            Vector3.down * groundRayDistance,
            hitGround ? Color.green : Color.red,
            0.1f
        );

        groundTag = hitGround ? hit.collider.tag : null;
        return groundTag == "Sand" || groundTag == "Wood" || groundTag == "Concrete";
    }
}
