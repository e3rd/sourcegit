using System;

using Avalonia.Input;

namespace SourceGit.Models
{
    public static class RepositoryHotkeys
    {
        public static readonly KeyGesture CreateBranch = Create(Key.B);
        public static readonly KeyGesture Fetch = Create(Key.Down);
        public static readonly KeyGesture Pull = Create(Key.Down, KeyModifiers.Shift);
        public static readonly KeyGesture Push = Create(Key.Up, KeyModifiers.Shift);

        private static KeyGesture Create(Key key, KeyModifiers extra = KeyModifiers.None)
        {
            var cmdKey = OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control;
            return new KeyGesture(key, cmdKey | extra);
        }
    }
}
