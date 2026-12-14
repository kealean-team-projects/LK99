using System;

namespace Akjange {
    public interface IMagnet {
        bool CanActivate { get; set; }
        bool IsActive { get; }
        event Action<bool> OnActiveChanged;
        void ToggleMagnet();
    }
}
