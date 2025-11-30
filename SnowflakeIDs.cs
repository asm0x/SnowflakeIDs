namespace System;

public static class SnowflakeIDs
{
    private static readonly long t = ((long)Math.Pow(2, 41) - 1) << 22;
    private static readonly long i = (long)Math.Pow(2, 22) - 1;
    private static long v = TS << 22;

    public static ulong Generate(long sid)
    {
        while (true)
        {
            var ts = TS << 22;
            var q = v;
            if ((q & t) < ts)
                Interlocked.CompareExchange(ref v, ts, q);
            q = Interlocked.Increment(ref v);

            if ((q & i) < 4096)
                return (ulong)(q | (sid << 12));

            while ((q & t) == (TS << 22))
                Thread.Sleep(1);
        }
    }

    private static long TS =>
        DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
}
