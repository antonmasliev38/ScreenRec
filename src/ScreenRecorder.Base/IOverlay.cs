using System;
using System.Drawing;

namespace ScreenRecorder.Video
{
    /// <summary>
    /// Draws over a Capured image.
    /// </summary>
    public interface IOverlay : IDisposable
    {
        /// <summary>
        /// Draws the Overlay.
        /// </summary>
        void Draw(IEditableFrame Editor, Func<Point, Point> PointTransform = null);
    }
}

