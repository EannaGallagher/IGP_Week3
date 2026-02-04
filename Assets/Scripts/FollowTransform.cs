using UnityEngine;

public class FollowTransform : MonoBehaviour
{
    
    public Transform Target;

    void Update()
    {
        if (Target != null)
        {
            //transform = whatever game object we are attached to
            //target = is going to be another game object in the scene
            transform.position = new Vector3(Target.position.x, Target.position.y, transform.position.z);
            //be careful!
        }
    }
}
