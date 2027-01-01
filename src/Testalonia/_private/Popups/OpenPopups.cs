using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Testalonia._private.AvaloniaInternals;

namespace Testalonia._private.Popups;

///<summary>The open popups. As on Windows, each has its own top level.</summary>
sealed class OpenPopups(PlatformWindowMembers platformWindowMembers)
{
   readonly List<OpenPopup> _popups = [];

   ///<summary>In the order in which they were opened.</summary>
   public IReadOnlyList<OpenPopup> All => [.._popups.Where(it => it.Root.IsVisible)];

   ///<summary>The popups that are open over <paramref name="window"/>, directly or over another popup, in the order in which they were opened.</summary>
   public IEnumerable<OpenPopup> GetPopups(TopLevel window) => All.Where(it => FindWindow(it.Root) == window);

   ///<summary>The window over which <paramref name="topLevel"/> is open, or <paramref name="topLevel"/> itself if it is a window. Null for a popup that is not open over a window.</summary>
   public TopLevel? FindWindow(TopLevel topLevel)
   {
      TopLevel? window = topLevel;
      while(window is PopupRoot root && Find(root) is {} popup) window = popup.Parent;
      return window;
   }

   public void OnOpened(Popup popup)
   {
      if(TopLevel.GetTopLevel(popup.Child) is not PopupRoot root) return; // The popup is rendered inside the window, because Popup.ShouldUseOverlayLayer is true.
      _popups.RemoveAll(it => it.Popup == popup);
      var parent = TopLevel.GetTopLevel(popup) ?? (popup.PlacementTarget is {} target ? TopLevel.GetTopLevel(target) : null);
      _popups.Add(new OpenPopup(popup, root, parent));

      // Windows does not activate popups. Avalonia's headless platform later activates them through the callback that is removed here.
      platformWindowMembers.SetActivated(root.PlatformImpl!, null);
   }

   public void OnClosed(Popup popup) => _popups.RemoveAll(it => it.Popup == popup);

   OpenPopup? Find(PopupRoot root) => _popups.SingleOrDefault(it => it.Root == root);
}
