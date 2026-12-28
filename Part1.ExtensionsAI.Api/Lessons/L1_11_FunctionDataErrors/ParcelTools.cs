using System.ComponentModel;
using System.Text.RegularExpressions;
using Microsoft.Extensions.AI;

namespace Part1.ExtensionsAI.Api.Lessons.L1_11_FunctionDataErrors;

public static partial class ParcelTools
{
    public static readonly AITool[] All =
    [
        AIFunctionFactory.Create(TrackParcel),
        AIFunctionFactory.Create(CountParcels)
    ];

    // The description does not mention the format, so the model has to guess it.
    [Description("Returns where a parcel is.")]
    private static string TrackParcel(string trackingNumber)
    {
        if (!TrackingNumberFormat().IsMatch(trackingNumber))
        {
            throw new ParcelInputException("A tracking number is PX- and five digits. Parcel 7 has the number PX-00007.");
        }

        return trackingNumber == "PX-00042" ? "Out for delivery" : "Unknown parcel";
    }

    // The folder does not exist, so this tool always fails.
    [Description("Returns how many parcels were sent in a year.")]
    private static int CountParcels(int year)
    {
        return File.ReadAllLines($"/srv/parcel-archive/{year}.csv").Length;
    }

    [GeneratedRegex(@"^PX-\d{5}$")]
    private static partial Regex TrackingNumberFormat();
}

// Its message is written for the model: it says how to correct the input.
public class ParcelInputException(string message) : Exception(message);
