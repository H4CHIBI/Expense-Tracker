Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class RoundedPanel
    Inherits Panel

    Private _cornerRadius As Integer = 10 ' Default radius

    ' Property to set the radius from the designer
    Public Property CornerRadius() As Integer
        Get
            Return _cornerRadius
        End Get
        Set(ByVal value As Integer)
            _cornerRadius = value
            Me.Invalidate() ' Force the panel to redraw whenever the radius changes
        End Set
    End Property

    ' Constructor to enable double-buffering for smoother drawing
    Public Sub New()
        Me.DoubleBuffered = True
    End Sub

    Protected Overrides Sub OnPaint(ByVal e As PaintEventArgs)
        ' Enable anti-aliasing for smooth edges
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        ' Create a GraphicsPath object to define the rounded rectangle
        Using path As New GraphicsPath()
            Dim bounds As Rectangle = Me.ClientRectangle
            Dim radius As Integer = Me.CornerRadius * 2 ' Diameter for the arcs

            ' To draw a rounded rectangle, we add 4 corner arcs and 4 connecting lines.

            ' 1. Top-Left Arc
            path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90)

            ' 2. Top-Right Arc
            path.AddArc(bounds.X + bounds.Width - radius, bounds.Y, radius, radius, 270, 90)

            ' 3. Bottom-Right Arc
            path.AddArc(bounds.X + bounds.Width - radius, bounds.Y + bounds.Height - radius, radius, radius, 0, 90)

            ' 4. Bottom-Left Arc
            path.AddArc(bounds.X, bounds.Y + bounds.Height - radius, radius, radius, 90, 90)

            path.CloseFigure()

            ' Fill the path with the Panel's background color
            Using backBrush As New SolidBrush(Me.BackColor)
                e.Graphics.FillPath(backBrush, path)
            End Using

            ' If the panel has a BorderStyle, you can draw a border:
            If Me.BorderStyle <> BorderStyle.None Then
                Using borderPen As New Pen(Me.ForeColor, 1) ' Using ForeColor for a border
                    e.Graphics.DrawPath(borderPen, path)
                End Using
            End If

            ' Restore default background drawing for children (optional, for safety)
            ' Call MyBase.OnPaint(e) ' Don't call this if you fill the entire background
        End Using
    End Sub

    ' IMPORTANT: Override OnResize to ensure the rounded shape is maintained when resizing
    Protected Overrides Sub OnResize(ByVal e As EventArgs)
        MyBase.OnResize(e)
        ' After drawing the shape, you must set the region to clip controls inside.
        ' This ensures child controls are also clipped by the rounded corners.
        Me.Region = New Region(GetRoundedPath(Me.ClientRectangle, Me.CornerRadius * 2))
    End Sub

    ' Helper function to generate the path (useful for setting the Region)
    Private Function GetRoundedPath(ByVal bounds As Rectangle, ByVal diameter As Integer) As GraphicsPath
        Dim path As New GraphicsPath()

        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90)
        path.AddArc(bounds.X + bounds.Width - diameter, bounds.Y, diameter, diameter, 270, 90)
        path.AddArc(bounds.X + bounds.Width - diameter, bounds.Y + bounds.Height - diameter, diameter, diameter, 0, 90)
        path.AddArc(bounds.X, bounds.Y + bounds.Height - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()

        Return path
    End Function

End Class
