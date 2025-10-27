using AlanZucconi;
using UnityEngine;
using System.Linq;

namespace GP1.Lecture04
{
    public class DeviceComponent : MonoBehaviour
    {
        [Header("Position")]
        public Transform Direction; // Uses Direction.up
        // When detached, it goes to this distance from InitialLocalPosition
        [Range(-10f, +10f)] public float DetachedDistance;
        // The current distance
        public SmoothFloat Distance;

        // When Distance (0-1) is within this value, we assume the object to be attached/detached
        public float DistanceThreshold = 0.1f;

        // The initial location when the object is attached and detached
        // All others are linearly interpolated between
        private Vector3 AttachedLocalPosition;
        private Vector3 DetachedLocalPosition;

        [Header("Connections")]
        //public DeviceComponent Parent;
        [Tooltip("To detach, all these components needs to be detached first.")]
        public DeviceComponent[] RequiredToDetach;
        [Tooltip("To re-attach, all these components needs to be attached first.")]
        public DeviceComponent[] RequiredToAttach;

        void Start()
        {
            // Initial position is the attached one
            AttachedLocalPosition = transform.localPosition;

            // If no direction, it uses the direction of the current component
            if (Direction == null)
                Direction = transform;

            // Detach direction in world space
            Vector3 detachedWorldDirection = Direction.up;
            Vector3 detachedWorldPosition = transform.position + detachedWorldDirection * DetachedDistance;

            // Parent transform
            Transform parent = transform.parent ? transform.parent : transform;
            DetachedLocalPosition = parent.InverseTransformPoint(detachedWorldPosition); // World to Local
        }


        // Update is called once per frame
        void Update()
        {
            // Only updates the position when the component can move
            if (
                (ShouldDetach() && CanDetach())
                ||
                (ShouldAttach() && CanAttach())
                )
            {
                Distance.Update();
                transform.localPosition = GetLocalPosition();
            }
        }

        public Vector3 GetLocalPosition()
        {
            return Vector3.Lerp
            (
                AttachedLocalPosition,
                DetachedLocalPosition,
                Distance // t: between 0 and 1
            );
        }

        [Button(Editor =false)]
        public void Detach()
        {
            // Was invoked already!
            if (ShouldDetach())
                return;

            Distance.target = 1f;

            // Detaches all other required components to detach this one
            foreach (DeviceComponent component in RequiredToDetach)
                component.Detach();
        }
        [Button(Editor = false)]
        public void Attach()
        {
            // Was invoked already!
            if (ShouldAttach())
                return;

            Distance.target = 0f;

            // Detaches all other required components to attach this one
            foreach (DeviceComponent component in RequiredToAttach)
                component.Attach();
        }

        
        // If this component is fully detached from its parent
        public bool IsDetached()
        {
            return Distance.value >= 1f - DistanceThreshold;
        }
        // If this component is fully attached to its parent
        public bool IsAttached()
        {
            return Distance.value <= 0f + DistanceThreshold;
        }


        

        public bool ShouldDetach()
        {
            return Distance.target >= 1f;
        }
        public bool ShouldAttach()
        {
            return Distance.target <= 0f;
        }


        
        // In order for this component to be detached,
        // all of its parent components (screws, etc) must be detached already
        public bool CanDetach()
        {
            if (RequiredToDetach.Length == 0)
                return true;

            return RequiredToDetach.All(component => component.IsDetached());
        }
        // In order for this component to be attached,
        // all of its children must be attached already
        public bool CanAttach()
        {
            if (RequiredToAttach.Length == 0)
                return true;

            return RequiredToAttach.All(component => component.IsAttached());
        }
    }
}