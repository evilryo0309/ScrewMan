using System.Collections.Generic;
using UnityEngine;

namespace Kit
{
    /// <summary>One finger or one button of the mouse, whichever the player uses.</summary>
    public readonly struct Pointer
    {
        private const int Mouse = -1, RightOfMouse = -2;

        /// <summary>Stays the same from the moment a finger lands until it lifts.</summary>
        public readonly int Id;
        public readonly bool Began, Held;
        /// <summary>In screen pixels, counted from the bottom left.</summary>
        public readonly Vector2 At;

        public bool Touch => Id >= 0;
        /// <summary>The right button of the mouse.</summary>
        public bool Right => Id == RightOfMouse;

        private Pointer(int id, bool began, bool held, Vector2 at)
        {
            Id = id;
            Began = began;
            Held = held;
            At = at;
        }

        /// <summary>Every finger on the screen, or the two buttons of the mouse when there is none.</summary>
        public static IEnumerable<Pointer> ReadAll()
        {
            // Unity otherwise reports a finger a second time, as a mouse.
            Input.simulateMouseWithTouches = false;
            if (Input.touchCount == 0)
            {
                yield return new Pointer(Mouse, Input.GetMouseButtonDown(0), Input.GetMouseButton(0), Input.mousePosition);
                yield return new Pointer(RightOfMouse, Input.GetMouseButtonDown(1), Input.GetMouseButton(1), Input.mousePosition);
            }
            for (var i = 0; i < Input.touchCount; i++)
            {
                var finger = Input.GetTouch(i);
                var lifted = finger.phase == TouchPhase.Ended || finger.phase == TouchPhase.Canceled;
                yield return new Pointer(finger.fingerId, finger.phase == TouchPhase.Began, !lifted, finger.position);
            }
        }
    }
}
