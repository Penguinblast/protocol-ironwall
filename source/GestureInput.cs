using System;
using System.Runtime.InteropServices;
using UnityEngine;

namespace IronWall
{
    internal enum Key : byte { Space = 32, E = 69, G = 71, J = 74, K = 75, Q = 81 }

    internal static class GestureInput
    {
        public const int Left = 1, Right = 2;
        static readonly ButtonOwners mouse = new ButtonOwners();
        static readonly bool[] keys = new bool[256];

#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
        [DllImport("user32.dll")]
        static extern void mouse_event(uint flags, uint x, uint y, uint data, UIntPtr extra);
        [DllImport("user32.dll")]
        static extern void keybd_event(byte key, byte scan, uint flags, UIntPtr extra);
#endif
        public static void Click(int hand, bool down)
        {
            if (!mouse.Set(hand, down)) return;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            mouse_event(mouse.Held ? 2u : 4u, 0, 0, 0, UIntPtr.Zero);
#endif
        }

        public static void Set(Key key, bool down)
        {
            byte code = (byte)key;
            if (keys[code] == down) return;
            keys[code] = down;
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            keybd_event(code, 0, down ? 0u : 2u, UIntPtr.Zero);
#endif
        }
    }
}
