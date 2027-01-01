using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.VisualTree;

namespace Testalonia._private.Popups;

///<summary>
/// The layer that Avalonia places over the content of a window or popup while popups are open over that content that close when the user clicks outside them, such as menus and drop-down lists.<br/>
/// The layer receives the mouse input outside these popups. A press on the layer closes them.
///</summary>
///<param name="layer">The layer.</param>
///<param name="topLevel">The window or popup that contains <paramref name="layer"/>.</param>
sealed class LightDismissLayer(Visual layer, TopLevel topLevel)
{
   ///<summary>Whether the control below the layer receives a press on the layer. This is the case when at least one of the popups passes the press on, as a <see cref="ContextMenu"/> does.</summary>
   public bool PassesPressOn => OpenPopups.Any(it => it is { IsLightDismissEnabled: true, OverlayDismissEventPassThrough: true });

   ///<summary>The frontmost visual below the layer that receives mouse input at <paramref name="point"/> in the window or popup that contains the layer. Null when there is none.</summary>
   public Visual? HitTestBelow(Point point) => topLevel.InputHitTest(point, it => it != layer, enabledElementsOnly: false) as Visual;

   ///<summary>The popups that are open directly over the content that the layer covers. A popup that Avalonia renders inside the window has its own layer, but not its own top level.</summary>
   ///<remarks>
   /// Not handled: an application that places its own <see cref="VisualLayerManager"/> inside a window. Popups over the content of that manager have a layer of their own, but are also included for the layer of the window,<br/>
   /// and the reverse. <see cref="PassesPressOn"/> is then wrong if popups are open over both layers, and only those over one of them pass the press on.
   ///</remarks>
   IReadOnlyList<Popup> OpenPopups => layer.FindAncestorOfType<OverlayPopupHost>() is { Parent: Popup popup } ? popup.OpenedPopups : topLevel.OpenedPopups;
}
