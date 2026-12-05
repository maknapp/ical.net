//
// Copyright ical.net project maintainers and contributors.
// Licensed under the MIT license.
//

using System;
using NodaTime;

namespace Ical.Net.Evaluation;

internal class OccurrenceDurationCalculator
{
    private readonly Period _nominalPart;

    private readonly Duration _timePart;

    public static OccurrenceDurationCalculator Zero { get; } = new();

    internal OccurrenceDurationCalculator()
    {
        _nominalPart = Period.Zero;
    }

    public OccurrenceDurationCalculator(Period nominalPart)
    {
        _nominalPart = nominalPart;
    }

    public OccurrenceDurationCalculator(Duration timePart)
    {
        _nominalPart = Period.Zero;
        _timePart = timePart;
    }

    public OccurrenceDurationCalculator(Period nominalPart, Duration timePart)
    {
        _nominalPart = nominalPart;
        _timePart = timePart;
    }

    public ZonedDateTime CalculateEnd(ZonedDateTime start)
    {
        // Skip nominal part if it is zero to skip
        // time zone conversion.
        if (_nominalPart == Period.Zero)
        {
            return start.Plus(_timePart);
        }

        var end = start
            .PlusNominal(_nominalPart)
            .Plus(_timePart);

        if (end.ToInstant() < start.ToInstant())
        {
            throw new InvalidOperationException("Calculated end is before start.");
        }

        return end;
    }
}
