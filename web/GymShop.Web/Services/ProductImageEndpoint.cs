using System.Text;

namespace GymShop.Web.Services;

/// <summary>Port of app/product-image/[slug]/route.ts: a generated SVG placeholder per product, so the repo needs no image assets.</summary>
public static class ProductImageEndpoint
{
    private static readonly (string From, string To)[] Palettes =
    [
        ("#f97316", "#7c2d12"), ("#0ea5e9", "#0c4a6e"), ("#22c55e", "#14532d"), ("#a855f7", "#4c1d95"),
        ("#ef4444", "#7f1d1d"), ("#eab308", "#713f12"), ("#14b8a6", "#134e4a"), ("#64748b", "#0f172a"),
    ];

    public static IEndpointRouteBuilder MapProductImage(this IEndpointRouteBuilder app)
    {
        app.MapGet("/product-image/{slug}", (string slug, HttpContext ctx) =>
        {
            uint hash = 7;
            foreach (var c in slug) hash = unchecked(hash * 31 + c);
            var (from, to) = Palettes[(int)(hash % (uint)Palettes.Length)];

            var words = slug.Split('-', StringSplitOptions.RemoveEmptyEntries)
                .Select(w => char.ToUpperInvariant(w[0]) + w[1..]).ToArray();
            var half = (int)Math.Ceiling(words.Length / 2.0);
            var lines = new[] { string.Join(' ', words.Take(half)), string.Join(' ', words.Skip(half)) }
                .Where(l => l.Length > 0).ToArray();

            var text = new StringBuilder();
            for (var i = 0; i < lines.Length; i++)
                text.Append($"<text x=\"300\" y=\"{300 + i * 44}\" text-anchor=\"middle\" font-family=\"sans-serif\" font-size=\"36\" font-weight=\"700\" fill=\"white\">{Clean(lines[i])}</text>");

            var svg = $"""
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 600 600" role="img" aria-label="{Clean(string.Join(' ', words))}">
                <defs><linearGradient id="g" x1="0" y1="0" x2="1" y2="1"><stop offset="0" stop-color="{from}"/><stop offset="1" stop-color="{to}"/></linearGradient></defs>
                <rect width="600" height="600" fill="url(#g)"/><circle cx="480" cy="120" r="140" fill="white" fill-opacity=".08"/>{text}</svg>
                """;
            ctx.Response.Headers.CacheControl = "public, max-age=86400";
            return Results.Content(svg, "image/svg+xml");
        });
        return app;
    }

    private static string Clean(string s) => s.Replace("<", "").Replace("&", "").Replace(">", "").Replace("\"", "");
}
