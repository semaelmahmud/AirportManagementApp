namespace AirportApp.Entities.Rules;

/// <summary>Bilet numarası ve bagaj etiketi üretir.</summary>
public static class CodeGenerator
{
    /// <summary>
    /// 13 haneli bilet numarası: havayolunun 3 haneli ön eki + 10 rastgele rakam.
    /// Örnek: THY (235) → 2351234567890. Gerçek biletlerdeki formatla aynıdır.
    /// </summary>
    public static string TicketNumber(string ticketPrefix, Random random)
    {
        long body = random.NextInt64(1_000_000_000L, 10_000_000_000L);   // tam 10 hane
        return ticketPrefix + body.ToString();
    }

    /// <summary>Bagaj etiketi: havayolu kodu + 6 rakam. Örnek: TK482913.</summary>
    public static string BaggageTag(string airlineCode, Random random) =>
        airlineCode + random.Next(100_000, 1_000_000).ToString();
}
