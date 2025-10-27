using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace GP1.Lecture04
{
    public class PlayerTrigger : MonoBehaviour
    {
        public UnityEvent<CharacterController> EnterEvent;
        public UnityEvent<CharacterController> StayEvent;
        public UnityEvent<CharacterController> ExitEvent;

        // The player enters the trigger
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
                EnterEvent.Invoke(other.GetComponent<CharacterController>());
        }

        // The player stays in the trigger
        void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Player"))
                StayEvent.Invoke(other.GetComponent<CharacterController>());
        }

        // The Player exits the trigger
        void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
                ExitEvent.Invoke(other.GetComponent<CharacterController>());
        }
    }
}