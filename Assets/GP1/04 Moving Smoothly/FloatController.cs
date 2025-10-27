using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GP1.Lecture04
{
    public class FloatController : MonoBehaviour
    {
        [Range(0, 1)]
        public float Value = 0;
    }
}