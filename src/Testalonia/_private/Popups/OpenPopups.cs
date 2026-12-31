using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Testalonia._private.AvaloniaInternals;

namespace Testalonia._private.Popups;

///<summary>The popups that are open, each in a window of its own, as on Windows.</summary>
sealed class OpenPopups(PlatformWindowMembers platformWindowMembers)
{
   readonly List<OpenPopup> _popups = [];

   ///<summary>From the one that was opened first.</summary>
   public IReadOnlyList<OpenPopup> All => [.._popups.Where(it => it.Root.IsVisible)];

   public OpenPopup? Find(TopLevel root) => _popups.SingleOrDefault(it => it.Root == root);

   ///<summary>Those that are shown over <paramref name="window"/>, and those over them, from the one that was opened first.</summary>
   public IEnumerable<OpenPopup> Over(TopLevel window) => All.Where(it => WindowOf(it) == window);

   public TopLevel? WindowOf(OpenPopup popup)
   {
      var parent = popup.Parent;
      while(parent is PopupRoot root && Find(root) is {} outer) parent = outer.Parent;
      return parent;
   }

   public void OnOpened(Popup popup)
   {
      if(TopLevel.GetTopLevel(popup.Child) is not PopupRoot root) return; // The application has it drawn inside the window: Popup.ShouldUseOverlayLayer.
      _popups.RemoveAll(it => it.Popup == popup);
      var parent = TopLevel.GetTopLevel(popup) ?? (popup.PlacementTarget is {} target ? TopLevel.GetTopLevel(target) : null);
      _popups.Add(new OpenPopup(popup, root, parent));

      // Windows doesn't activate a popup. Avalonia's headless platform does, soon after this, by calling what is replaced here.
      platformWindowMembers.SetActivated(root.PlatformImpl!, null);
   }

   public void OnClosed(Popup popup) => _popups.RemoveAll(it => it.Popup == popup);
}
