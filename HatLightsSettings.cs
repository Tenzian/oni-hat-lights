using Newtonsoft.Json;
using PeterHan.PLib.Options;

namespace OniHatLights
{
    [JsonObject(MemberSerialization.OptIn)]
    public sealed class HatLightsSettings
    {
        // Game reference points: a floor lamp is 1000 lux with a range of 4, a shine bug is 1800 lux
        // with a range of 5 and the Bionic Duplicant's mouth light is 1800 lux with a range of 3. The
        // game calls anything under 500 lux "very low light". Format is "F0" because PLib's slider
        // labels default to "G3", which shows 5000 as 5E+03.
        [Option("Light brightness (lux)", "How bright the light is in the cell the Duplicant stands in. It fades with distance. A floor lamp gives 1000 lux. Applies the next time a colony is loaded.", Format = "F0")]
        [Limit(1, 5000)]
        [JsonProperty]
        public int Lux { get; set; }

        [Option("Light range (cells)", "How far the light reaches, in cells. Solid tiles block it. A floor lamp reaches 4 cells. Applies the next time a colony is loaded.", Format = "F0")]
        [Limit(1, 12)]
        [JsonProperty]
        public int Range { get; set; }

        public HatLightsSettings()
        {
            Lux = 1000;
            Range = 4;
        }
    }
}
