using System.Drawing.Drawing2D;
using AirportApp.Entities.Rules;
using AirportApp.WinForms.Theme;

namespace AirportApp.WinForms.Controls;

/// <summary>
/// Kendi çizdiğimiz koltuk haritası kontrolü. Control sınıfından türer (kalıtım);
/// OnPaint ile koltukları çizer, OnMouseClick ile tıklanan koltuğu bulur.
/// Koltuk seçilince SelectedSeatChanged olayı (event) tetiklenir.
/// </summary>
public class SeatMapControl : Control
{
    // Ölçüler (ekran ölçeğine göre büyütülmüş).
    private readonly int _seatSize = AppTheme.S(34);
    private readonly int _gap = AppTheme.S(6);
    private readonly int _aisle = AppTheme.S(26);
    private readonly int _rowLabelWidth = AppTheme.S(36);
    private readonly int _headerHeight = AppTheme.S(30);
    private readonly int _margin = AppTheme.S(12);

    // Renkler.
    private static readonly Color EconomyFree = Color.FromArgb(36, 66, 108);
    private static readonly Color BusinessFree = Color.FromArgb(76, 52, 140);
    private static readonly Color Taken = Color.FromArgb(62, 64, 72);

    private int _rows;
    private HashSet<string> _takenSeats = new();

    /// <summary>Seçili koltuk (örnek "12C"), seçim yoksa null.</summary>
    public string? SelectedSeat { get; private set; }

    /// <summary>Seçili koltuk değişince tetiklenir.</summary>
    public event EventHandler? SelectedSeatChanged;

    public SeatMapControl()
    {
        DoubleBuffered = true;   // titremeden çizim
        BackColor = AppTheme.Navy;
        ForeColor = AppTheme.TextLight;
        Font = new Font("Segoe UI", 8.5f);
        Cursor = Cursors.Hand;
    }

    /// <summary>Bir uçuşun koltuk haritasını gösterir.</summary>
    public void ShowFlight(int capacity, IEnumerable<string> takenSeats)
    {
        _rows = SeatLayout.RowCount(capacity);
        _takenSeats = new HashSet<string>(takenSeats);
        SelectedSeat = null;

        int width = _margin * 2 + _rowLabelWidth + SeatLayout.SeatsPerRow * (_seatSize + _gap) + _aisle;
        int height = _margin * 2 + _headerHeight + _rows * (_seatSize + _gap);
        Size = new Size(width, height);

        Invalidate();   // yeniden çiz
        SelectedSeatChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Haritayı boşaltır.</summary>
    public void Clear() => ShowFlight(0, Array.Empty<string>());

    /// <summary>Bir koltuğun ekrandaki dikdörtgeni. col: 0..5 (A..F)</summary>
    private Rectangle SeatBounds(int row, int col)
    {
        int x = _margin + _rowLabelWidth + col * (_seatSize + _gap) + (col >= 3 ? _aisle : 0);   // C ile D arası koridor
        int y = _margin + _headerHeight + (row - 1) * (_seatSize + _gap);
        return new Rectangle(x, y, _seatSize, _seatSize);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_rows == 0) return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var center = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
        using var textBrush = new SolidBrush(ForeColor);
        using var mutedBrush = new SolidBrush(AppTheme.TextMuted);

        // Üstte sütun harfleri.
        for (int col = 0; col < SeatLayout.SeatsPerRow; col++)
        {
            var seat = SeatBounds(1, col);
            var header = new Rectangle(seat.X, _margin, seat.Width, _headerHeight);
            g.DrawString(SeatLayout.Letters[col].ToString(), Font, mutedBrush, header, center);
        }

        for (int row = 1; row <= _rows; row++)
        {
            // Solda sıra numarası.
            var first = SeatBounds(row, 0);
            g.DrawString(row.ToString(), Font, mutedBrush,
                new Rectangle(_margin, first.Y, _rowLabelWidth, first.Height), center);

            for (int col = 0; col < SeatLayout.SeatsPerRow; col++)
            {
                string seat = $"{row}{SeatLayout.Letters[col]}";
                Color fill =
                    seat == SelectedSeat ? AppTheme.Accent :
                    _takenSeats.Contains(seat) ? Taken :
                    row <= SeatLayout.BusinessRows ? BusinessFree : EconomyFree;

                var bounds = SeatBounds(row, col);
                using var path = RoundedRectangle(bounds, AppTheme.S(6));
                using var brush = new SolidBrush(fill);
                g.FillPath(brush, path);

                // Dolu koltukta "×", boşta harf.
                g.DrawString(_takenSeats.Contains(seat) ? "×" : SeatLayout.Letters[col].ToString(),
                    Font, _takenSeats.Contains(seat) ? mutedBrush : textBrush, bounds, center);
            }

            // Business ile ekonomi arasına ince mor çizgi.
            if (row == SeatLayout.BusinessRows && _rows > SeatLayout.BusinessRows)
            {
                int y = first.Bottom + _gap / 2;
                using var pen = new Pen(AppTheme.AccentLight, 1);
                g.DrawLine(pen, _margin, y, Width - _margin, y);
            }
        }
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        for (int row = 1; row <= _rows; row++)
        for (int col = 0; col < SeatLayout.SeatsPerRow; col++)
        {
            if (!SeatBounds(row, col).Contains(e.Location)) continue;

            string seat = $"{row}{SeatLayout.Letters[col]}";
            if (_takenSeats.Contains(seat)) return;   // dolu koltuk seçilemez

            SelectedSeat = seat;
            Invalidate();
            SelectedSeatChanged?.Invoke(this, EventArgs.Empty);
            return;
        }
    }

    /// <summary>Köşeleri yuvarlatılmış dikdörtgen.</summary>
    private static GraphicsPath RoundedRectangle(Rectangle r, int radius)
    {
        int d = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90);
        path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
        path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
