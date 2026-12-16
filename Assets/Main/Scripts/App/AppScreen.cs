using System;
using UnityEngine;

namespace Main.App
{
    public abstract class AppScreen : MonoBehaviour
    {
        public event Action CloseRequested;

        public abstract void Back();

        protected void RequestClose() => CloseRequested?.Invoke();
    }
}
