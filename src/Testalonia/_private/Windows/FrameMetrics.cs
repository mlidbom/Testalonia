namespace Testalonia._private.Windows;

///<summary>The sizes of the parts of a window's frame on Windows, in pixels. Avalonia's headless platform has no frames: it places the client area of a window where its frame begins.</summary>
static class FrameMetrics
{
   ///<summary>The thickness of the left, right and lower borders. They are invisible, and extend beyond the screen when the window is maximized, so that only its client area and title bar are visible.</summary>
   public const int ResizeBorderThickness = 8;

   ///<summary>The height of the title bar, including the upper border.</summary>
   public const int TitleBarHeight = 31;

   ///<summary>The height of a maximized window's title bar, whose upper border is outside the screen.</summary>
   public const int MaximizedTitleBarHeight = TitleBarHeight - ResizeBorderThickness;
}
