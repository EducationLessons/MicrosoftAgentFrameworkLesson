// Bir kapının kötü bir agent'ı ne sıklıkla geçirdiğini hesaplar. Yalnızca matematik, model yok.

namespace Part3.Publish.Api.Lessons.L3_13_CiCdEvaluationGates;

public static class GateStrength
{
    public static void Map(RouteGroupBuilder lesson)
    {
        lesson.MapGet("/gate-strength", Calculate);
    }

    private static IResult Calculate(double errorRate, int runs, double minimumPassRate)
    {
        if (errorRate is not (>= 0 and <= 1) || minimumPassRate is not (>= 0 and <= 1) || runs is < 1 or > 100)
        {
            return Results.Problem("errorRate ve minimumPassRate 0 ile 1, runs ise 1 ile 100 arasında olmalıdır.", statusCode: StatusCodes.Status400BadRequest);
        }

        // Soru hâlâ geçtiği sürece 0 kötü çalıştırmanın, 1 kötü çalıştırmanın ve sonrakilerin olasılığını toplar.
        double passes = 0;
        double combinations = 1;
        for (int badRuns = 0; badRuns <= runs && (double)(runs - badRuns) / runs >= minimumPassRate; badRuns++)
        {
            passes += combinations * Math.Pow(errorRate, badRuns) * Math.Pow(1 - errorRate, runs - badRuns);
            combinations *= (double)(runs - badRuns) / (badRuns + 1);
        }

        // Biri kırmızı job'ı bir kez daha başlatırsa, iki denemeden birinin geçmesi yeter.
        double passesWithRerun = 1 - Math.Pow(1 - passes, 2);

        return Results.Ok(new StrengthReport(Math.Round(passes, 3), Math.Round(passesWithRerun, 3)));
    }
}

public record StrengthReport(double ChanceToPass, double ChanceToPassWithOneRerun);
