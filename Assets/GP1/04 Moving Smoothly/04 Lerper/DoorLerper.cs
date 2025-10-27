using AlanZucconi;
using UnityEngine;

namespace GP1.Lecture04
{

    public class DoorLerper : MonoBehaviour
    {
        public Lerper Lerper;

        [Button(Editor = false)]
        public void Open ()
        {
            Lerper.To1();
        }

        [Button(Editor=false)]
        public void Close()
        {
            Lerper.To0();
        }
    }
}