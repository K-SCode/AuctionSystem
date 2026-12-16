using System.Buffers.Text;
using System.Text;

namespace AuctionSystem.Api.Features.Auctions.List;
internal static class Cursor
{
    public record Value(DateTimeOffset StartsAt, Guid Id);
    public static string Encode(DateTimeOffset startsAt, Guid id)
    {
        var raw = $"{startsAt.UtcTicks}_{id}";
        return Base64Url.EncodeToString(Encoding.UTF8.GetBytes(raw));
    }
    public static bool TryDecode(string cursor, out Value value)
    {
        value = default;
        try
        {
            var raw = Encoding.UTF8.GetString(Base64Url.DecodeFromChars(cursor));
            var parts = raw.Split('_');
            if (parts.Length != 2
                || !long.TryParse(parts[0], out var ticks)
                || !Guid.TryParse(parts[1], out var id)
                || ticks < DateTime.MinValue.Ticks
                || ticks > DateTime.MaxValue.Ticks)
            {
                return false;
            }

            value = new Value(new DateTimeOffset(ticks, TimeSpan.Zero), id);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}
