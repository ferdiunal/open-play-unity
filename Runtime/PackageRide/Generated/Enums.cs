// Otomatik üretilmiştir — scripts/generate_unity_sdk.py (SPEC-0198 S2.6); elle düzenlenmez.
using System;
using OpCore = global::OpenPlay;
using OpJson = global::OpenPlay.Json;
using OpPlugins = global::OpenPlay.Plugins;

namespace OpenPlay.PackageRide
{
    /// <summary>`BillboardCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (BillboardCityIdWire) geçer.</summary>
    public enum BillboardCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`BillboardCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class BillboardCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(BillboardCityId value)
        {
            switch (value)
            {
                case BillboardCityId.Istanbul: return "istanbul";
                case BillboardCityId.Toronto: return "toronto";
                case BillboardCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out BillboardCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = BillboardCityId.Istanbul; return true;
                case "toronto": value = BillboardCityId.Toronto; return true;
                case "newyork": value = BillboardCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`BillboardCreativeKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (BillboardCreativeKindWire) geçer.</summary>
    public enum BillboardCreativeKind
    {
        /// <summary>Tel değeri <c>image</c>.</summary>
        Image,
        /// <summary>Tel değeri <c>slides</c>.</summary>
        Slides,
        /// <summary>Tel değeri <c>video</c>.</summary>
        Video,
        /// <summary>Tel değeri <c>text</c>.</summary>
        Text,
        /// <summary>Tel değeri <c>led</c>.</summary>
        Led,
    }

    /// <summary>`BillboardCreativeKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class BillboardCreativeKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(BillboardCreativeKind value)
        {
            switch (value)
            {
                case BillboardCreativeKind.Image: return "image";
                case BillboardCreativeKind.Slides: return "slides";
                case BillboardCreativeKind.Video: return "video";
                case BillboardCreativeKind.Text: return "text";
                case BillboardCreativeKind.Led: return "led";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out BillboardCreativeKind value)
        {
            switch (wire)
            {
                case "image": value = BillboardCreativeKind.Image; return true;
                case "slides": value = BillboardCreativeKind.Slides; return true;
                case "video": value = BillboardCreativeKind.Video; return true;
                case "text": value = BillboardCreativeKind.Text; return true;
                case "led": value = BillboardCreativeKind.Led; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`BillboardFit` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (BillboardFitWire) geçer.</summary>
    public enum BillboardFit
    {
        /// <summary>Tel değeri <c>cover</c>.</summary>
        Cover,
        /// <summary>Tel değeri <c>contain</c>.</summary>
        Contain,
    }

    /// <summary>`BillboardFit` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class BillboardFitWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(BillboardFit value)
        {
            switch (value)
            {
                case BillboardFit.Cover: return "cover";
                case BillboardFit.Contain: return "contain";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out BillboardFit value)
        {
            switch (wire)
            {
                case "cover": value = BillboardFit.Cover; return true;
                case "contain": value = BillboardFit.Contain; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`BillboardTextAlign` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (BillboardTextAlignWire) geçer.</summary>
    public enum BillboardTextAlign
    {
        /// <summary>Tel değeri <c>center</c>.</summary>
        Center,
        /// <summary>Tel değeri <c>left</c>.</summary>
        Left,
        /// <summary>Tel değeri <c>band</c>.</summary>
        Band,
    }

    /// <summary>`BillboardTextAlign` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class BillboardTextAlignWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(BillboardTextAlign value)
        {
            switch (value)
            {
                case BillboardTextAlign.Center: return "center";
                case BillboardTextAlign.Left: return "left";
                case BillboardTextAlign.Band: return "band";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out BillboardTextAlign value)
        {
            switch (wire)
            {
                case "center": value = BillboardTextAlign.Center; return true;
                case "left": value = BillboardTextAlign.Left; return true;
                case "band": value = BillboardTextAlign.Band; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`BreakableKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (BreakableKindWire) geçer.</summary>
    public enum BreakableKind
    {
        /// <summary>Tel değeri <c>lamp</c>.</summary>
        Lamp,
        /// <summary>Tel değeri <c>sign</c>.</summary>
        Sign,
        /// <summary>Tel değeri <c>signal</c>.</summary>
        Signal,
    }

    /// <summary>`BreakableKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class BreakableKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(BreakableKind value)
        {
            switch (value)
            {
                case BreakableKind.Lamp: return "lamp";
                case BreakableKind.Sign: return "sign";
                case BreakableKind.Signal: return "signal";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out BreakableKind value)
        {
            switch (wire)
            {
                case "lamp": value = BreakableKind.Lamp; return true;
                case "sign": value = BreakableKind.Sign; return true;
                case "signal": value = BreakableKind.Signal; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`CityCensusEntryCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (CityCensusEntryCityIdWire) geçer.</summary>
    public enum CityCensusEntryCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`CityCensusEntryCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class CityCensusEntryCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(CityCensusEntryCityId value)
        {
            switch (value)
            {
                case CityCensusEntryCityId.Istanbul: return "istanbul";
                case CityCensusEntryCityId.Toronto: return "toronto";
                case CityCensusEntryCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out CityCensusEntryCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = CityCensusEntryCityId.Istanbul; return true;
                case "toronto": value = CityCensusEntryCityId.Toronto; return true;
                case "newyork": value = CityCensusEntryCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`CityRosterCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (CityRosterCityIdWire) geçer.</summary>
    public enum CityRosterCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`CityRosterCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class CityRosterCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(CityRosterCityId value)
        {
            switch (value)
            {
                case CityRosterCityId.Istanbul: return "istanbul";
                case CityRosterCityId.Toronto: return "toronto";
                case CityRosterCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out CityRosterCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = CityRosterCityId.Istanbul; return true;
                case "toronto": value = CityRosterCityId.Toronto; return true;
                case "newyork": value = CityRosterCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`CityRosterQueryInputCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (CityRosterQueryInputCityIdWire) geçer.</summary>
    public enum CityRosterQueryInputCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`CityRosterQueryInputCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class CityRosterQueryInputCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(CityRosterQueryInputCityId value)
        {
            switch (value)
            {
                case CityRosterQueryInputCityId.Istanbul: return "istanbul";
                case CityRosterQueryInputCityId.Toronto: return "toronto";
                case CityRosterQueryInputCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out CityRosterQueryInputCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = CityRosterQueryInputCityId.Istanbul; return true;
                case "toronto": value = CityRosterQueryInputCityId.Toronto; return true;
                case "newyork": value = CityRosterQueryInputCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`CityStandingsCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (CityStandingsCityIdWire) geçer.</summary>
    public enum CityStandingsCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`CityStandingsCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class CityStandingsCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(CityStandingsCityId value)
        {
            switch (value)
            {
                case CityStandingsCityId.Istanbul: return "istanbul";
                case CityStandingsCityId.Toronto: return "toronto";
                case CityStandingsCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out CityStandingsCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = CityStandingsCityId.Istanbul; return true;
                case "toronto": value = CityStandingsCityId.Toronto; return true;
                case "newyork": value = CityStandingsCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`CityStandingsQueryInputCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (CityStandingsQueryInputCityIdWire) geçer.</summary>
    public enum CityStandingsQueryInputCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`CityStandingsQueryInputCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class CityStandingsQueryInputCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(CityStandingsQueryInputCityId value)
        {
            switch (value)
            {
                case CityStandingsQueryInputCityId.Istanbul: return "istanbul";
                case CityStandingsQueryInputCityId.Toronto: return "toronto";
                case CityStandingsQueryInputCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out CityStandingsQueryInputCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = CityStandingsQueryInputCityId.Istanbul; return true;
                case "toronto": value = CityStandingsQueryInputCityId.Toronto; return true;
                case "newyork": value = CityStandingsQueryInputCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`CityWorldCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (CityWorldCityIdWire) geçer.</summary>
    public enum CityWorldCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`CityWorldCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class CityWorldCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(CityWorldCityId value)
        {
            switch (value)
            {
                case CityWorldCityId.Istanbul: return "istanbul";
                case CityWorldCityId.Toronto: return "toronto";
                case CityWorldCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out CityWorldCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = CityWorldCityId.Istanbul; return true;
                case "toronto": value = CityWorldCityId.Toronto; return true;
                case "newyork": value = CityWorldCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`CityWorldQueryInputCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (CityWorldQueryInputCityIdWire) geçer.</summary>
    public enum CityWorldQueryInputCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`CityWorldQueryInputCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class CityWorldQueryInputCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(CityWorldQueryInputCityId value)
        {
            switch (value)
            {
                case CityWorldQueryInputCityId.Istanbul: return "istanbul";
                case CityWorldQueryInputCityId.Toronto: return "toronto";
                case CityWorldQueryInputCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out CityWorldQueryInputCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = CityWorldQueryInputCityId.Istanbul; return true;
                case "toronto": value = CityWorldQueryInputCityId.Toronto; return true;
                case "newyork": value = CityWorldQueryInputCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`DeliveryKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (DeliveryKindWire) geçer.</summary>
    public enum DeliveryKind
    {
        /// <summary>Tel değeri <c>food</c>.</summary>
        Food,
        /// <summary>Tel değeri <c>ride</c>.</summary>
        Ride,
        /// <summary>Tel değeri <c>courier</c>.</summary>
        Courier,
    }

    /// <summary>`DeliveryKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class DeliveryKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(DeliveryKind value)
        {
            switch (value)
            {
                case DeliveryKind.Food: return "food";
                case DeliveryKind.Ride: return "ride";
                case DeliveryKind.Courier: return "courier";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out DeliveryKind value)
        {
            switch (wire)
            {
                case "food": value = DeliveryKind.Food; return true;
                case "ride": value = DeliveryKind.Ride; return true;
                case "courier": value = DeliveryKind.Courier; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`DeliveryPenaltyReason` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (DeliveryPenaltyReasonWire) geçer.</summary>
    public enum DeliveryPenaltyReason
    {
        /// <summary>Tel değeri <c>abandoned</c>.</summary>
        Abandoned,
        /// <summary>Tel değeri <c>late</c>.</summary>
        Late,
        /// <summary>Tel değeri <c>invalid_arrival</c>.</summary>
        InvalidArrival,
        /// <summary>Tel değeri <c>police_captured</c>.</summary>
        PoliceCaptured,
        /// <summary>Tel değeri <c>pedestrian_impact</c>.</summary>
        PedestrianImpact,
    }

    /// <summary>`DeliveryPenaltyReason` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class DeliveryPenaltyReasonWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(DeliveryPenaltyReason value)
        {
            switch (value)
            {
                case DeliveryPenaltyReason.Abandoned: return "abandoned";
                case DeliveryPenaltyReason.Late: return "late";
                case DeliveryPenaltyReason.InvalidArrival: return "invalid_arrival";
                case DeliveryPenaltyReason.PoliceCaptured: return "police_captured";
                case DeliveryPenaltyReason.PedestrianImpact: return "pedestrian_impact";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out DeliveryPenaltyReason value)
        {
            switch (wire)
            {
                case "abandoned": value = DeliveryPenaltyReason.Abandoned; return true;
                case "late": value = DeliveryPenaltyReason.Late; return true;
                case "invalid_arrival": value = DeliveryPenaltyReason.InvalidArrival; return true;
                case "police_captured": value = DeliveryPenaltyReason.PoliceCaptured; return true;
                case "pedestrian_impact": value = DeliveryPenaltyReason.PedestrianImpact; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`DeliveryTimeEvent` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (DeliveryTimeEventWire) geçer.</summary>
    public enum DeliveryTimeEvent
    {
        /// <summary>Tel değeri <c>standard</c>.</summary>
        Standard,
        /// <summary>Tel değeri <c>rush</c>.</summary>
        Rush,
        /// <summary>Tel değeri <c>night</c>.</summary>
        Night,
    }

    /// <summary>`DeliveryTimeEvent` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class DeliveryTimeEventWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(DeliveryTimeEvent value)
        {
            switch (value)
            {
                case DeliveryTimeEvent.Standard: return "standard";
                case DeliveryTimeEvent.Rush: return "rush";
                case DeliveryTimeEvent.Night: return "night";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out DeliveryTimeEvent value)
        {
            switch (wire)
            {
                case "standard": value = DeliveryTimeEvent.Standard; return true;
                case "rush": value = DeliveryTimeEvent.Rush; return true;
                case "night": value = DeliveryTimeEvent.Night; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`DeliveryTripStatus` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (DeliveryTripStatusWire) geçer.</summary>
    public enum DeliveryTripStatus
    {
        /// <summary>Tel değeri <c>offered</c>.</summary>
        Offered,
        /// <summary>Tel değeri <c>accepted</c>.</summary>
        Accepted,
        /// <summary>Tel değeri <c>active</c>.</summary>
        Active,
        /// <summary>Tel değeri <c>completed</c>.</summary>
        Completed,
        /// <summary>Tel değeri <c>cancelled</c>.</summary>
        Cancelled,
        /// <summary>Tel değeri <c>penalized</c>.</summary>
        Penalized,
    }

    /// <summary>`DeliveryTripStatus` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class DeliveryTripStatusWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(DeliveryTripStatus value)
        {
            switch (value)
            {
                case DeliveryTripStatus.Offered: return "offered";
                case DeliveryTripStatus.Accepted: return "accepted";
                case DeliveryTripStatus.Active: return "active";
                case DeliveryTripStatus.Completed: return "completed";
                case DeliveryTripStatus.Cancelled: return "cancelled";
                case DeliveryTripStatus.Penalized: return "penalized";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out DeliveryTripStatus value)
        {
            switch (wire)
            {
                case "offered": value = DeliveryTripStatus.Offered; return true;
                case "accepted": value = DeliveryTripStatus.Accepted; return true;
                case "active": value = DeliveryTripStatus.Active; return true;
                case "completed": value = DeliveryTripStatus.Completed; return true;
                case "cancelled": value = DeliveryTripStatus.Cancelled; return true;
                case "penalized": value = DeliveryTripStatus.Penalized; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`Emote` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (EmoteWire) geçer.</summary>
    public enum Emote
    {
        /// <summary>Tel değeri <c>hi</c>.</summary>
        Hi,
        /// <summary>Tel değeri <c>lol</c>.</summary>
        Lol,
        /// <summary>Tel değeri <c>wow</c>.</summary>
        Wow,
        /// <summary>Tel değeri <c>love</c>.</summary>
        Love,
        /// <summary>Tel değeri <c>cool</c>.</summary>
        Cool,
        /// <summary>Tel değeri <c>thumbs</c>.</summary>
        Thumbs,
    }

    /// <summary>`Emote` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class EmoteWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(Emote value)
        {
            switch (value)
            {
                case Emote.Hi: return "hi";
                case Emote.Lol: return "lol";
                case Emote.Wow: return "wow";
                case Emote.Love: return "love";
                case Emote.Cool: return "cool";
                case Emote.Thumbs: return "thumbs";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out Emote value)
        {
            switch (wire)
            {
                case "hi": value = Emote.Hi; return true;
                case "lol": value = Emote.Lol; return true;
                case "wow": value = Emote.Wow; return true;
                case "love": value = Emote.Love; return true;
                case "cool": value = Emote.Cool; return true;
                case "thumbs": value = Emote.Thumbs; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`FleetGarageAction` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (FleetGarageActionWire) geçer.</summary>
    public enum FleetGarageAction
    {
        /// <summary>Tel değeri <c>unlockVehicle</c>.</summary>
        UnlockVehicle,
        /// <summary>Tel değeri <c>buyAsset</c>.</summary>
        BuyAsset,
        /// <summary>Tel değeri <c>dispatchAsset</c>.</summary>
        DispatchAsset,
        /// <summary>Tel değeri <c>collectAsset</c>.</summary>
        CollectAsset,
        /// <summary>Tel değeri <c>upgradeAsset</c>.</summary>
        UpgradeAsset,
        /// <summary>Tel değeri <c>sellAsset</c>.</summary>
        SellAsset,
        /// <summary>Tel değeri <c>renameAsset</c>.</summary>
        RenameAsset,
        /// <summary>Tel değeri <c>serviceGarage</c>.</summary>
        ServiceGarage,
        /// <summary>Tel değeri <c>setCosmetics</c>.</summary>
        SetCosmetics,
    }

    /// <summary>`FleetGarageAction` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class FleetGarageActionWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(FleetGarageAction value)
        {
            switch (value)
            {
                case FleetGarageAction.UnlockVehicle: return "unlockVehicle";
                case FleetGarageAction.BuyAsset: return "buyAsset";
                case FleetGarageAction.DispatchAsset: return "dispatchAsset";
                case FleetGarageAction.CollectAsset: return "collectAsset";
                case FleetGarageAction.UpgradeAsset: return "upgradeAsset";
                case FleetGarageAction.SellAsset: return "sellAsset";
                case FleetGarageAction.RenameAsset: return "renameAsset";
                case FleetGarageAction.ServiceGarage: return "serviceGarage";
                case FleetGarageAction.SetCosmetics: return "setCosmetics";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out FleetGarageAction value)
        {
            switch (wire)
            {
                case "unlockVehicle": value = FleetGarageAction.UnlockVehicle; return true;
                case "buyAsset": value = FleetGarageAction.BuyAsset; return true;
                case "dispatchAsset": value = FleetGarageAction.DispatchAsset; return true;
                case "collectAsset": value = FleetGarageAction.CollectAsset; return true;
                case "upgradeAsset": value = FleetGarageAction.UpgradeAsset; return true;
                case "sellAsset": value = FleetGarageAction.SellAsset; return true;
                case "renameAsset": value = FleetGarageAction.RenameAsset; return true;
                case "serviceGarage": value = FleetGarageAction.ServiceGarage; return true;
                case "setCosmetics": value = FleetGarageAction.SetCosmetics; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`FleetGarageAssetStatus` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (FleetGarageAssetStatusWire) geçer.</summary>
    public enum FleetGarageAssetStatus
    {
        /// <summary>Tel değeri <c>idle</c>.</summary>
        Idle,
        /// <summary>Tel değeri <c>dispatched</c>.</summary>
        Dispatched,
        /// <summary>Tel değeri <c>ready</c>.</summary>
        Ready,
    }

    /// <summary>`FleetGarageAssetStatus` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class FleetGarageAssetStatusWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(FleetGarageAssetStatus value)
        {
            switch (value)
            {
                case FleetGarageAssetStatus.Idle: return "idle";
                case FleetGarageAssetStatus.Dispatched: return "dispatched";
                case FleetGarageAssetStatus.Ready: return "ready";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out FleetGarageAssetStatus value)
        {
            switch (wire)
            {
                case "idle": value = FleetGarageAssetStatus.Idle; return true;
                case "dispatched": value = FleetGarageAssetStatus.Dispatched; return true;
                case "ready": value = FleetGarageAssetStatus.Ready; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`FleetGarageHorn` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (FleetGarageHornWire) geçer.</summary>
    public enum FleetGarageHorn
    {
        /// <summary>Tel değeri <c>stock</c>.</summary>
        Stock,
        /// <summary>Tel değeri <c>truck</c>.</summary>
        Truck,
        /// <summary>Tel değeri <c>disco</c>.</summary>
        Disco,
        /// <summary>Tel değeri <c>cop</c>.</summary>
        Cop,
    }

    /// <summary>`FleetGarageHorn` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class FleetGarageHornWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(FleetGarageHorn value)
        {
            switch (value)
            {
                case FleetGarageHorn.Stock: return "stock";
                case FleetGarageHorn.Truck: return "truck";
                case FleetGarageHorn.Disco: return "disco";
                case FleetGarageHorn.Cop: return "cop";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out FleetGarageHorn value)
        {
            switch (wire)
            {
                case "stock": value = FleetGarageHorn.Stock; return true;
                case "truck": value = FleetGarageHorn.Truck; return true;
                case "disco": value = FleetGarageHorn.Disco; return true;
                case "cop": value = FleetGarageHorn.Cop; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`FleetGaragePaint` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (FleetGaragePaintWire) geçer.</summary>
    public enum FleetGaragePaint
    {
        /// <summary>Tel değeri <c>pearl</c>.</summary>
        Pearl,
        /// <summary>Tel değeri <c>mint</c>.</summary>
        Mint,
        /// <summary>Tel değeri <c>azure</c>.</summary>
        Azure,
        /// <summary>Tel değeri <c>amber</c>.</summary>
        Amber,
        /// <summary>Tel değeri <c>coral</c>.</summary>
        Coral,
        /// <summary>Tel değeri <c>violet</c>.</summary>
        Violet,
        /// <summary>Tel değeri <c>cyan</c>.</summary>
        Cyan,
        /// <summary>Tel değeri <c>pink</c>.</summary>
        Pink,
        /// <summary>Tel değeri <c>graphite</c>.</summary>
        Graphite,
        /// <summary>Tel değeri <c>bronze</c>.</summary>
        Bronze,
    }

    /// <summary>`FleetGaragePaint` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class FleetGaragePaintWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(FleetGaragePaint value)
        {
            switch (value)
            {
                case FleetGaragePaint.Pearl: return "pearl";
                case FleetGaragePaint.Mint: return "mint";
                case FleetGaragePaint.Azure: return "azure";
                case FleetGaragePaint.Amber: return "amber";
                case FleetGaragePaint.Coral: return "coral";
                case FleetGaragePaint.Violet: return "violet";
                case FleetGaragePaint.Cyan: return "cyan";
                case FleetGaragePaint.Pink: return "pink";
                case FleetGaragePaint.Graphite: return "graphite";
                case FleetGaragePaint.Bronze: return "bronze";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out FleetGaragePaint value)
        {
            switch (wire)
            {
                case "pearl": value = FleetGaragePaint.Pearl; return true;
                case "mint": value = FleetGaragePaint.Mint; return true;
                case "azure": value = FleetGaragePaint.Azure; return true;
                case "amber": value = FleetGaragePaint.Amber; return true;
                case "coral": value = FleetGaragePaint.Coral; return true;
                case "violet": value = FleetGaragePaint.Violet; return true;
                case "cyan": value = FleetGaragePaint.Cyan; return true;
                case "pink": value = FleetGaragePaint.Pink; return true;
                case "graphite": value = FleetGaragePaint.Graphite; return true;
                case "bronze": value = FleetGaragePaint.Bronze; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`GarageService` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (GarageServiceWire) geçer.</summary>
    public enum GarageService
    {
        /// <summary>Tel değeri <c>fuel</c>.</summary>
        Fuel,
        /// <summary>Tel değeri <c>repair</c>.</summary>
        Repair,
        /// <summary>Tel değeri <c>upgrade</c>.</summary>
        Upgrade,
    }

    /// <summary>`GarageService` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class GarageServiceWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(GarageService value)
        {
            switch (value)
            {
                case GarageService.Fuel: return "fuel";
                case GarageService.Repair: return "repair";
                case GarageService.Upgrade: return "upgrade";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out GarageService value)
        {
            switch (wire)
            {
                case "fuel": value = GarageService.Fuel; return true;
                case "repair": value = GarageService.Repair; return true;
                case "upgrade": value = GarageService.Upgrade; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`GarageUpgrade` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (GarageUpgradeWire) geçer.</summary>
    public enum GarageUpgrade
    {
        /// <summary>Tel değeri <c>engine</c>.</summary>
        Engine,
        /// <summary>Tel değeri <c>tires</c>.</summary>
        Tires,
        /// <summary>Tel değeri <c>brakes</c>.</summary>
        Brakes,
    }

    /// <summary>`GarageUpgrade` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class GarageUpgradeWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(GarageUpgrade value)
        {
            switch (value)
            {
                case GarageUpgrade.Engine: return "engine";
                case GarageUpgrade.Tires: return "tires";
                case GarageUpgrade.Brakes: return "brakes";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out GarageUpgrade value)
        {
            switch (wire)
            {
                case "engine": value = GarageUpgrade.Engine; return true;
                case "tires": value = GarageUpgrade.Tires; return true;
                case "brakes": value = GarageUpgrade.Brakes; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`HeadlightMode` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (HeadlightModeWire) geçer.</summary>
    public enum HeadlightMode
    {
        /// <summary>Tel değeri <c>on</c>.</summary>
        On,
        /// <summary>Tel değeri <c>off</c>.</summary>
        Off,
    }

    /// <summary>`HeadlightMode` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class HeadlightModeWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(HeadlightMode value)
        {
            switch (value)
            {
                case HeadlightMode.On: return "on";
                case HeadlightMode.Off: return "off";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out HeadlightMode value)
        {
            switch (wire)
            {
                case "on": value = HeadlightMode.On; return true;
                case "off": value = HeadlightMode.Off; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`ImpactKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (ImpactKindWire) geçer.</summary>
    public enum ImpactKind
    {
        /// <summary>Tel değeri <c>vehicle</c>.</summary>
        Vehicle,
        /// <summary>Tel değeri <c>static</c>.</summary>
        Static,
        /// <summary>Tel değeri <c>player</c>.</summary>
        Player,
    }

    /// <summary>`ImpactKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class ImpactKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(ImpactKind value)
        {
            switch (value)
            {
                case ImpactKind.Vehicle: return "vehicle";
                case ImpactKind.Static: return "static";
                case ImpactKind.Player: return "player";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out ImpactKind value)
        {
            switch (wire)
            {
                case "vehicle": value = ImpactKind.Vehicle; return true;
                case "static": value = ImpactKind.Static; return true;
                case "player": value = ImpactKind.Player; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`LastPoliceFineKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (LastPoliceFineKindWire) geçer.</summary>
    public enum LastPoliceFineKind
    {
        /// <summary>Tel değeri <c>capture</c>.</summary>
        Capture,
        /// <summary>Tel değeri <c>pull_over</c>.</summary>
        PullOver,
    }

    /// <summary>`LastPoliceFineKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class LastPoliceFineKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(LastPoliceFineKind value)
        {
            switch (value)
            {
                case LastPoliceFineKind.Capture: return "capture";
                case LastPoliceFineKind.PullOver: return "pull_over";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out LastPoliceFineKind value)
        {
            switch (wire)
            {
                case "capture": value = LastPoliceFineKind.Capture; return true;
                case "pull_over": value = LastPoliceFineKind.PullOver; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`MissionId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (MissionIdWire) geçer.</summary>
    public enum MissionId
    {
        /// <summary>Tel değeri <c>first_delivery</c>.</summary>
        FirstDelivery,
        /// <summary>Tel değeri <c>five_deliveries</c>.</summary>
        FiveDeliveries,
        /// <summary>Tel değeri <c>ten_deliveries</c>.</summary>
        TenDeliveries,
        /// <summary>Tel değeri <c>earn_250</c>.</summary>
        Earn250,
        /// <summary>Tel değeri <c>streak_3</c>.</summary>
        Streak3,
        /// <summary>Tel değeri <c>daily_2_trips</c>.</summary>
        Daily2Trips,
        /// <summary>Tel değeri <c>daily_earn_60</c>.</summary>
        DailyEarn60,
        /// <summary>Tel değeri <c>daily_streak_2</c>.</summary>
        DailyStreak2,
        /// <summary>Tel değeri <c>weekly_trips</c>.</summary>
        WeeklyTrips,
        /// <summary>Tel değeri <c>weekly_earnings</c>.</summary>
        WeeklyEarnings,
        /// <summary>Tel değeri <c>weekly_on_time</c>.</summary>
        WeeklyOnTime,
        /// <summary>Tel değeri <c>weekly_streak</c>.</summary>
        WeeklyStreak,
    }

    /// <summary>`MissionId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class MissionIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(MissionId value)
        {
            switch (value)
            {
                case MissionId.FirstDelivery: return "first_delivery";
                case MissionId.FiveDeliveries: return "five_deliveries";
                case MissionId.TenDeliveries: return "ten_deliveries";
                case MissionId.Earn250: return "earn_250";
                case MissionId.Streak3: return "streak_3";
                case MissionId.Daily2Trips: return "daily_2_trips";
                case MissionId.DailyEarn60: return "daily_earn_60";
                case MissionId.DailyStreak2: return "daily_streak_2";
                case MissionId.WeeklyTrips: return "weekly_trips";
                case MissionId.WeeklyEarnings: return "weekly_earnings";
                case MissionId.WeeklyOnTime: return "weekly_on_time";
                case MissionId.WeeklyStreak: return "weekly_streak";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out MissionId value)
        {
            switch (wire)
            {
                case "first_delivery": value = MissionId.FirstDelivery; return true;
                case "five_deliveries": value = MissionId.FiveDeliveries; return true;
                case "ten_deliveries": value = MissionId.TenDeliveries; return true;
                case "earn_250": value = MissionId.Earn250; return true;
                case "streak_3": value = MissionId.Streak3; return true;
                case "daily_2_trips": value = MissionId.Daily2Trips; return true;
                case "daily_earn_60": value = MissionId.DailyEarn60; return true;
                case "daily_streak_2": value = MissionId.DailyStreak2; return true;
                case "weekly_trips": value = MissionId.WeeklyTrips; return true;
                case "weekly_earnings": value = MissionId.WeeklyEarnings; return true;
                case "weekly_on_time": value = MissionId.WeeklyOnTime; return true;
                case "weekly_streak": value = MissionId.WeeklyStreak; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`MissionPeriod` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (MissionPeriodWire) geçer.</summary>
    public enum MissionPeriod
    {
        /// <summary>Tel değeri <c>lifetime</c>.</summary>
        Lifetime,
        /// <summary>Tel değeri <c>daily</c>.</summary>
        Daily,
        /// <summary>Tel değeri <c>weekly</c>.</summary>
        Weekly,
    }

    /// <summary>`MissionPeriod` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class MissionPeriodWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(MissionPeriod value)
        {
            switch (value)
            {
                case MissionPeriod.Lifetime: return "lifetime";
                case MissionPeriod.Daily: return "daily";
                case MissionPeriod.Weekly: return "weekly";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out MissionPeriod value)
        {
            switch (wire)
            {
                case "lifetime": value = MissionPeriod.Lifetime; return true;
                case "daily": value = MissionPeriod.Daily; return true;
                case "weekly": value = MissionPeriod.Weekly; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`ModuleInputDelivery` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (ModuleInputDeliveryWire) geçer.</summary>
    public enum ModuleInputDelivery
    {
        /// <summary>Tel değeri <c>strict_input</c>.</summary>
        StrictInput,
    }

    /// <summary>`ModuleInputDelivery` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class ModuleInputDeliveryWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(ModuleInputDelivery value)
        {
            switch (value)
            {
                case ModuleInputDelivery.StrictInput: return "strict_input";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out ModuleInputDelivery value)
        {
            switch (wire)
            {
                case "strict_input": value = ModuleInputDelivery.StrictInput; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`ModuleSequencePolicy` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (ModuleSequencePolicyWire) geçer.</summary>
    public enum ModuleSequencePolicy
    {
        /// <summary>Tel değeri <c>latest</c>.</summary>
        Latest,
        /// <summary>Tel değeri <c>strict</c>.</summary>
        Strict,
    }

    /// <summary>`ModuleSequencePolicy` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class ModuleSequencePolicyWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(ModuleSequencePolicy value)
        {
            switch (value)
            {
                case ModuleSequencePolicy.Latest: return "latest";
                case ModuleSequencePolicy.Strict: return "strict";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out ModuleSequencePolicy value)
        {
            switch (wire)
            {
                case "latest": value = ModuleSequencePolicy.Latest; return true;
                case "strict": value = ModuleSequencePolicy.Strict; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`ModuleStateDelivery` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (ModuleStateDeliveryWire) geçer.</summary>
    public enum ModuleStateDelivery
    {
        /// <summary>Tel değeri <c>latest_state</c>.</summary>
        LatestState,
    }

    /// <summary>`ModuleStateDelivery` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class ModuleStateDeliveryWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(ModuleStateDelivery value)
        {
            switch (value)
            {
                case ModuleStateDelivery.LatestState: return "latest_state";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out ModuleStateDelivery value)
        {
            switch (wire)
            {
                case "latest_state": value = ModuleStateDelivery.LatestState; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PackageRideRejectionCode` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PackageRideRejectionCodeWire) geçer.</summary>
    public enum PackageRideRejectionCode
    {
        /// <summary>Tel değeri <c>insufficient_balance</c>.</summary>
        InsufficientBalance,
        /// <summary>Tel değeri <c>unknown_vehicle</c>.</summary>
        UnknownVehicle,
        /// <summary>Tel değeri <c>vehicle_not_owned</c>.</summary>
        VehicleNotOwned,
        /// <summary>Tel değeri <c>vehicle_already_owned</c>.</summary>
        VehicleAlreadyOwned,
        /// <summary>Tel değeri <c>vehicle_already_active</c>.</summary>
        VehicleAlreadyActive,
        /// <summary>Tel değeri <c>vehicle_unavailable</c>.</summary>
        VehicleUnavailable,
        /// <summary>Tel değeri <c>delivery_in_progress</c>.</summary>
        DeliveryInProgress,
        /// <summary>Tel değeri <c>starter_vehicle_not_revocable</c>.</summary>
        StarterVehicleNotRevocable,
        /// <summary>Tel değeri <c>active_vehicle_not_revocable</c>.</summary>
        ActiveVehicleNotRevocable,
        /// <summary>Tel değeri <c>vehicle_service_not_needed</c>.</summary>
        VehicleServiceNotNeeded,
        /// <summary>Tel değeri <c>vehicle_wear_nothing_to_checkpoint</c>.</summary>
        VehicleWearNothingToCheckpoint,
        /// <summary>Tel değeri <c>vehicle_status_snapshot_stale</c>.</summary>
        VehicleStatusSnapshotStale,
        /// <summary>Tel değeri <c>fleet_garage_snapshot_stale</c>.</summary>
        FleetGarageSnapshotStale,
        /// <summary>Tel değeri <c>fleet_capacity_reached</c>.</summary>
        FleetCapacityReached,
        /// <summary>Tel değeri <c>fleet_asset_not_idle</c>.</summary>
        FleetAssetNotIdle,
        /// <summary>Tel değeri <c>fleet_asset_no_fuel</c>.</summary>
        FleetAssetNoFuel,
        /// <summary>Tel değeri <c>fleet_asset_vehicle_not_in_catalog</c>.</summary>
        FleetAssetVehicleNotInCatalog,
        /// <summary>Tel değeri <c>contract_not_supported_by_vehicle</c>.</summary>
        ContractNotSupportedByVehicle,
        /// <summary>Tel değeri <c>fleet_asset_not_ready</c>.</summary>
        FleetAssetNotReady,
        /// <summary>Tel değeri <c>fleet_asset_at_max_level</c>.</summary>
        FleetAssetAtMaxLevel,
        /// <summary>Tel değeri <c>fleet_asset_not_collected</c>.</summary>
        FleetAssetNotCollected,
        /// <summary>Tel değeri <c>fleet_nickname_invalid</c>.</summary>
        FleetNicknameInvalid,
        /// <summary>Tel değeri <c>garage_tuning_at_max_level</c>.</summary>
        GarageTuningAtMaxLevel,
        /// <summary>Tel değeri <c>unknown_city</c>.</summary>
        UnknownCity,
        /// <summary>Tel değeri <c>delivery_snapshot_stale</c>.</summary>
        DeliverySnapshotStale,
        /// <summary>Tel değeri <c>delivery_trip_already_active</c>.</summary>
        DeliveryTripAlreadyActive,
        /// <summary>Tel değeri <c>delivery_offer_not_acceptable</c>.</summary>
        DeliveryOfferNotAcceptable,
        /// <summary>Tel değeri <c>delivery_offer_expired</c>.</summary>
        DeliveryOfferExpired,
        /// <summary>Tel değeri <c>delivery_trip_not_accepted</c>.</summary>
        DeliveryTripNotAccepted,
        /// <summary>Tel değeri <c>delivery_trip_not_active</c>.</summary>
        DeliveryTripNotActive,
        /// <summary>Tel değeri <c>delivery_trip_not_ready</c>.</summary>
        DeliveryTripNotReady,
        /// <summary>Tel değeri <c>delivery_trip_not_cancellable</c>.</summary>
        DeliveryTripNotCancellable,
        /// <summary>Tel değeri <c>delivery_trip_not_penalizable</c>.</summary>
        DeliveryTripNotPenalizable,
        /// <summary>Tel değeri <c>delivery_trip_not_settleable</c>.</summary>
        DeliveryTripNotSettleable,
        /// <summary>Tel değeri <c>delivery_trip_other_city</c>.</summary>
        DeliveryTripOtherCity,
        /// <summary>Tel değeri <c>delivery_deadline_expired</c>.</summary>
        DeliveryDeadlineExpired,
        /// <summary>Tel değeri <c>delivery_timing_missing</c>.</summary>
        DeliveryTimingMissing,
        /// <summary>Tel değeri <c>delivery_duration_invalid</c>.</summary>
        DeliveryDurationInvalid,
        /// <summary>Tel değeri <c>delivery_payout_invalid</c>.</summary>
        DeliveryPayoutInvalid,
        /// <summary>Tel değeri <c>completion_policy_incomplete</c>.</summary>
        CompletionPolicyIncomplete,
        /// <summary>Tel değeri <c>offer_vehicle_not_driven</c>.</summary>
        OfferVehicleNotDriven,
        /// <summary>Tel değeri <c>fallback_route_unavailable</c>.</summary>
        FallbackRouteUnavailable,
        /// <summary>Tel değeri <c>mission_not_complete</c>.</summary>
        MissionNotComplete,
        /// <summary>Tel değeri <c>mission_day_expired</c>.</summary>
        MissionDayExpired,
        /// <summary>Tel değeri <c>progression_delivery_count_capped</c>.</summary>
        ProgressionDeliveryCountCapped,
        /// <summary>Tel değeri <c>progression_earnings_capped</c>.</summary>
        ProgressionEarningsCapped,
        /// <summary>Tel değeri <c>movement_proof_source_unknown</c>.</summary>
        MovementProofSourceUnknown,
        /// <summary>Tel değeri <c>movement_proof_rejected</c>.</summary>
        MovementProofRejected,
        /// <summary>Tel değeri <c>realtime_proof_state_missing</c>.</summary>
        RealtimeProofStateMissing,
        /// <summary>Tel değeri <c>realtime_proof_state_invalid</c>.</summary>
        RealtimeProofStateInvalid,
        /// <summary>Tel değeri <c>realtime_proof_unbound</c>.</summary>
        RealtimeProofUnbound,
        /// <summary>Tel değeri <c>police_capture_state_missing</c>.</summary>
        PoliceCaptureStateMissing,
        /// <summary>Tel değeri <c>police_capture_unbound</c>.</summary>
        PoliceCaptureUnbound,
        /// <summary>Tel değeri <c>police_capture_already_fined</c>.</summary>
        PoliceCaptureAlreadyFined,
        /// <summary>Tel değeri <c>pedestrian_impact_settled_by_street</c>.</summary>
        PedestrianImpactSettledByStreet,
        /// <summary>Tel değeri <c>pedestrian_knocks_nothing_to_score</c>.</summary>
        PedestrianKnocksNothingToScore,
        /// <summary>Tel değeri <c>street_state_foreign_player</c>.</summary>
        StreetStateForeignPlayer,
        /// <summary>Tel değeri <c>street_state_missing</c>.</summary>
        StreetStateMissing,
        /// <summary>Tel değeri <c>street_state_invalid</c>.</summary>
        StreetStateInvalid,
        /// <summary>Tel değeri <c>street_context_missing</c>.</summary>
        StreetContextMissing,
        /// <summary>Tel değeri <c>street_context_invalid</c>.</summary>
        StreetContextInvalid,
        /// <summary>Tel değeri <c>street_binding_invalid</c>.</summary>
        StreetBindingInvalid,
        /// <summary>Tel değeri <c>street_binding_mismatch</c>.</summary>
        StreetBindingMismatch,
        /// <summary>Tel değeri <c>street_time_out_of_bounds</c>.</summary>
        StreetTimeOutOfBounds,
        /// <summary>Tel değeri <c>street_traffic_evaluation_failed</c>.</summary>
        StreetTrafficEvaluationFailed,
        /// <summary>Tel değeri <c>street_police_reduction_failed</c>.</summary>
        StreetPoliceReductionFailed,
        /// <summary>Tel değeri <c>street_session_required</c>.</summary>
        StreetSessionRequired,
        /// <summary>Tel değeri <c>scene_not_driven_city</c>.</summary>
        SceneNotDrivenCity,
        /// <summary>Tel değeri <c>street_city_switch_requires_road_reset</c>.</summary>
        StreetCitySwitchRequiresRoadReset,
        /// <summary>Tel değeri <c>street_city_switch_requires_capture_reset</c>.</summary>
        StreetCitySwitchRequiresCaptureReset,
        /// <summary>Tel değeri <c>street_spawn_reset_requires_capture_reset</c>.</summary>
        StreetSpawnResetRequiresCaptureReset,
        /// <summary>Tel değeri <c>street_recovery_requests_exclusive</c>.</summary>
        StreetRecoveryRequestsExclusive,
        /// <summary>Tel değeri <c>street_reset_requires_busted</c>.</summary>
        StreetResetRequiresBusted,
        /// <summary>Tel değeri <c>input_tick_exhausted</c>.</summary>
        InputTickExhausted,
        /// <summary>Tel değeri <c>sequence_binding_mismatch</c>.</summary>
        SequenceBindingMismatch,
        /// <summary>Tel değeri <c>route_binding_mismatch</c>.</summary>
        RouteBindingMismatch,
        /// <summary>Tel değeri <c>input_replay_fingerprint_mismatch</c>.</summary>
        InputReplayFingerprintMismatch,
        /// <summary>Tel değeri <c>input_sequence_mismatch</c>.</summary>
        InputSequenceMismatch,
        /// <summary>Tel değeri <c>session_epoch_stale</c>.</summary>
        SessionEpochStale,
        /// <summary>Tel değeri <c>movement_trip_invalid</c>.</summary>
        MovementTripInvalid,
        /// <summary>Tel değeri <c>movement_binding_invalid</c>.</summary>
        MovementBindingInvalid,
        /// <summary>Tel değeri <c>movement_state_invalid</c>.</summary>
        MovementStateInvalid,
        /// <summary>Tel değeri <c>movement_not_arrived</c>.</summary>
        MovementNotArrived,
        /// <summary>Tel değeri <c>movement_proof_already_ready</c>.</summary>
        MovementProofAlreadyReady,
        /// <summary>Tel değeri <c>billboard_slot_unknown</c>.</summary>
        BillboardSlotUnknown,
        /// <summary>Tel değeri <c>billboard_creative_not_found</c>.</summary>
        BillboardCreativeNotFound,
        /// <summary>Tel değeri <c>billboard_creative_archived</c>.</summary>
        BillboardCreativeArchived,
        /// <summary>Tel değeri <c>billboard_placement_not_found</c>.</summary>
        BillboardPlacementNotFound,
        /// <summary>Tel değeri <c>billboard_asset_missing</c>.</summary>
        BillboardAssetMissing,
        /// <summary>Tel değeri <c>billboard_kind_unsupported</c>.</summary>
        BillboardKindUnsupported,
        /// <summary>Tel değeri <c>billboard_text_missing</c>.</summary>
        BillboardTextMissing,
        /// <summary>Tel değeri <c>billboard_advertiser_invalid</c>.</summary>
        BillboardAdvertiserInvalid,
        /// <summary>Tel değeri <c>billboard_name_invalid</c>.</summary>
        BillboardNameInvalid,
        /// <summary>Tel değeri <c>billboard_weight_invalid</c>.</summary>
        BillboardWeightInvalid,
        /// <summary>Tel değeri <c>billboard_time_invalid</c>.</summary>
        BillboardTimeInvalid,
        /// <summary>Tel değeri <c>billboard_inventory_full</c>.</summary>
        BillboardInventoryFull,
        /// <summary>Tel değeri <c>billboard_placement_removed</c>.</summary>
        BillboardPlacementRemoved,
        /// <summary>Tel değeri <c>billboard_placement_ended</c>.</summary>
        BillboardPlacementEnded,
        /// <summary>Tel değeri <c>billboard_placement_scheduled</c>.</summary>
        BillboardPlacementScheduled,
        /// <summary>Tel değeri <c>billboard_creative_does_not_fit</c>.</summary>
        BillboardCreativeDoesNotFit,
        /// <summary>Tel değeri <c>billboard_stats_range_invalid</c>.</summary>
        BillboardStatsRangeInvalid,
        /// <summary>Tel değeri <c>street_pull_over_not_offered</c>.</summary>
        StreetPullOverNotOffered,
        /// <summary>Tel değeri <c>street_pull_over_response_exclusive</c>.</summary>
        StreetPullOverResponseExclusive,
        /// <summary>Tel değeri <c>police_pull_over_unbound</c>.</summary>
        PolicePullOverUnbound,
        /// <summary>Tel değeri <c>police_pull_over_already_fined</c>.</summary>
        PolicePullOverAlreadyFined,
        /// <summary>Tel değeri <c>race_wager_not_found</c>.</summary>
        RaceWagerNotFound,
        /// <summary>Tel değeri <c>race_wager_stale</c>.</summary>
        RaceWagerStale,
        /// <summary>Tel değeri <c>race_wager_busy</c>.</summary>
        RaceWagerBusy,
        /// <summary>Tel değeri <c>race_wager_invalid</c>.</summary>
        RaceWagerInvalid,
        /// <summary>Tel değeri <c>race_wager_not_member</c>.</summary>
        RaceWagerNotMember,
        /// <summary>Tel değeri <c>race_wager_gate_out_of_order</c>.</summary>
        RaceWagerGateOutOfOrder,
        /// <summary>Tel değeri <c>race_wager_not_settleable</c>.</summary>
        RaceWagerNotSettleable,
        /// <summary>Tel değeri <c>race_wager_insufficient_funds</c>.</summary>
        RaceWagerInsufficientFunds,
        /// <summary>Tel değeri <c>race_wager_opponent_funds</c>.</summary>
        RaceWagerOpponentFunds,
        /// <summary>Tel değeri <c>race_wager_finish_too_fast</c>.</summary>
        RaceWagerFinishTooFast,
        /// <summary>Tel değeri <c>street_paused_exclusive</c>.</summary>
        StreetPausedExclusive,
        /// <summary>Tel değeri <c>leaderboard_day_rolled</c>.</summary>
        LeaderboardDayRolled,
        /// <summary>Tel değeri <c>offers_disabled</c>.</summary>
        OffersDisabled,
        /// <summary>Tel değeri <c>race_wagers_disabled</c>.</summary>
        RaceWagersDisabled,
        /// <summary>Tel değeri <c>billboard_color_invalid</c>.</summary>
        BillboardColorInvalid,
        /// <summary>Tel değeri <c>billboard_slots_invalid</c>.</summary>
        BillboardSlotsInvalid,
        /// <summary>Tel değeri <c>billboard_asset_in_use</c>.</summary>
        BillboardAssetInUse,
        /// <summary>Tel değeri <c>billboard_asset_not_found</c>.</summary>
        BillboardAssetNotFound,
        /// <summary>Tel değeri <c>street_reset_too_early</c>.</summary>
        StreetResetTooEarly,
        /// <summary>Tel değeri <c>race_wager_delivery_active</c>.</summary>
        RaceWagerDeliveryActive,
        /// <summary>Tel değeri <c>delivery_trip_race_active</c>.</summary>
        DeliveryTripRaceActive,
        /// <summary>Tel değeri <c>street_city_switch_during_delivery</c>.</summary>
        StreetCitySwitchDuringDelivery,
        /// <summary>Tel değeri <c>race_wager_gate_not_reached</c>.</summary>
        RaceWagerGateNotReached,
        /// <summary>Tel değeri <c>period_expired</c>.</summary>
        PeriodExpired,
        /// <summary>Tel değeri <c>sprint_run_missing</c>.</summary>
        SprintRunMissing,
        /// <summary>Tel değeri <c>sprint_run_incomplete</c>.</summary>
        SprintRunIncomplete,
        /// <summary>Tel değeri <c>sprint_run_expired</c>.</summary>
        SprintRunExpired,
        /// <summary>Tel değeri <c>sprint_delivery_active</c>.</summary>
        SprintDeliveryActive,
        /// <summary>Tel değeri <c>sprint_race_active</c>.</summary>
        SprintRaceActive,
        /// <summary>Tel değeri <c>garage_service_point_required</c>.</summary>
        GarageServicePointRequired,
        /// <summary>Tel değeri <c>billboard_passes_nothing_to_record</c>.</summary>
        BillboardPassesNothingToRecord,
    }

    /// <summary>`PackageRideRejectionCode` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PackageRideRejectionCodeWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PackageRideRejectionCode value)
        {
            switch (value)
            {
                case PackageRideRejectionCode.InsufficientBalance: return "insufficient_balance";
                case PackageRideRejectionCode.UnknownVehicle: return "unknown_vehicle";
                case PackageRideRejectionCode.VehicleNotOwned: return "vehicle_not_owned";
                case PackageRideRejectionCode.VehicleAlreadyOwned: return "vehicle_already_owned";
                case PackageRideRejectionCode.VehicleAlreadyActive: return "vehicle_already_active";
                case PackageRideRejectionCode.VehicleUnavailable: return "vehicle_unavailable";
                case PackageRideRejectionCode.DeliveryInProgress: return "delivery_in_progress";
                case PackageRideRejectionCode.StarterVehicleNotRevocable: return "starter_vehicle_not_revocable";
                case PackageRideRejectionCode.ActiveVehicleNotRevocable: return "active_vehicle_not_revocable";
                case PackageRideRejectionCode.VehicleServiceNotNeeded: return "vehicle_service_not_needed";
                case PackageRideRejectionCode.VehicleWearNothingToCheckpoint: return "vehicle_wear_nothing_to_checkpoint";
                case PackageRideRejectionCode.VehicleStatusSnapshotStale: return "vehicle_status_snapshot_stale";
                case PackageRideRejectionCode.FleetGarageSnapshotStale: return "fleet_garage_snapshot_stale";
                case PackageRideRejectionCode.FleetCapacityReached: return "fleet_capacity_reached";
                case PackageRideRejectionCode.FleetAssetNotIdle: return "fleet_asset_not_idle";
                case PackageRideRejectionCode.FleetAssetNoFuel: return "fleet_asset_no_fuel";
                case PackageRideRejectionCode.FleetAssetVehicleNotInCatalog: return "fleet_asset_vehicle_not_in_catalog";
                case PackageRideRejectionCode.ContractNotSupportedByVehicle: return "contract_not_supported_by_vehicle";
                case PackageRideRejectionCode.FleetAssetNotReady: return "fleet_asset_not_ready";
                case PackageRideRejectionCode.FleetAssetAtMaxLevel: return "fleet_asset_at_max_level";
                case PackageRideRejectionCode.FleetAssetNotCollected: return "fleet_asset_not_collected";
                case PackageRideRejectionCode.FleetNicknameInvalid: return "fleet_nickname_invalid";
                case PackageRideRejectionCode.GarageTuningAtMaxLevel: return "garage_tuning_at_max_level";
                case PackageRideRejectionCode.UnknownCity: return "unknown_city";
                case PackageRideRejectionCode.DeliverySnapshotStale: return "delivery_snapshot_stale";
                case PackageRideRejectionCode.DeliveryTripAlreadyActive: return "delivery_trip_already_active";
                case PackageRideRejectionCode.DeliveryOfferNotAcceptable: return "delivery_offer_not_acceptable";
                case PackageRideRejectionCode.DeliveryOfferExpired: return "delivery_offer_expired";
                case PackageRideRejectionCode.DeliveryTripNotAccepted: return "delivery_trip_not_accepted";
                case PackageRideRejectionCode.DeliveryTripNotActive: return "delivery_trip_not_active";
                case PackageRideRejectionCode.DeliveryTripNotReady: return "delivery_trip_not_ready";
                case PackageRideRejectionCode.DeliveryTripNotCancellable: return "delivery_trip_not_cancellable";
                case PackageRideRejectionCode.DeliveryTripNotPenalizable: return "delivery_trip_not_penalizable";
                case PackageRideRejectionCode.DeliveryTripNotSettleable: return "delivery_trip_not_settleable";
                case PackageRideRejectionCode.DeliveryTripOtherCity: return "delivery_trip_other_city";
                case PackageRideRejectionCode.DeliveryDeadlineExpired: return "delivery_deadline_expired";
                case PackageRideRejectionCode.DeliveryTimingMissing: return "delivery_timing_missing";
                case PackageRideRejectionCode.DeliveryDurationInvalid: return "delivery_duration_invalid";
                case PackageRideRejectionCode.DeliveryPayoutInvalid: return "delivery_payout_invalid";
                case PackageRideRejectionCode.CompletionPolicyIncomplete: return "completion_policy_incomplete";
                case PackageRideRejectionCode.OfferVehicleNotDriven: return "offer_vehicle_not_driven";
                case PackageRideRejectionCode.FallbackRouteUnavailable: return "fallback_route_unavailable";
                case PackageRideRejectionCode.MissionNotComplete: return "mission_not_complete";
                case PackageRideRejectionCode.MissionDayExpired: return "mission_day_expired";
                case PackageRideRejectionCode.ProgressionDeliveryCountCapped: return "progression_delivery_count_capped";
                case PackageRideRejectionCode.ProgressionEarningsCapped: return "progression_earnings_capped";
                case PackageRideRejectionCode.MovementProofSourceUnknown: return "movement_proof_source_unknown";
                case PackageRideRejectionCode.MovementProofRejected: return "movement_proof_rejected";
                case PackageRideRejectionCode.RealtimeProofStateMissing: return "realtime_proof_state_missing";
                case PackageRideRejectionCode.RealtimeProofStateInvalid: return "realtime_proof_state_invalid";
                case PackageRideRejectionCode.RealtimeProofUnbound: return "realtime_proof_unbound";
                case PackageRideRejectionCode.PoliceCaptureStateMissing: return "police_capture_state_missing";
                case PackageRideRejectionCode.PoliceCaptureUnbound: return "police_capture_unbound";
                case PackageRideRejectionCode.PoliceCaptureAlreadyFined: return "police_capture_already_fined";
                case PackageRideRejectionCode.PedestrianImpactSettledByStreet: return "pedestrian_impact_settled_by_street";
                case PackageRideRejectionCode.PedestrianKnocksNothingToScore: return "pedestrian_knocks_nothing_to_score";
                case PackageRideRejectionCode.StreetStateForeignPlayer: return "street_state_foreign_player";
                case PackageRideRejectionCode.StreetStateMissing: return "street_state_missing";
                case PackageRideRejectionCode.StreetStateInvalid: return "street_state_invalid";
                case PackageRideRejectionCode.StreetContextMissing: return "street_context_missing";
                case PackageRideRejectionCode.StreetContextInvalid: return "street_context_invalid";
                case PackageRideRejectionCode.StreetBindingInvalid: return "street_binding_invalid";
                case PackageRideRejectionCode.StreetBindingMismatch: return "street_binding_mismatch";
                case PackageRideRejectionCode.StreetTimeOutOfBounds: return "street_time_out_of_bounds";
                case PackageRideRejectionCode.StreetTrafficEvaluationFailed: return "street_traffic_evaluation_failed";
                case PackageRideRejectionCode.StreetPoliceReductionFailed: return "street_police_reduction_failed";
                case PackageRideRejectionCode.StreetSessionRequired: return "street_session_required";
                case PackageRideRejectionCode.SceneNotDrivenCity: return "scene_not_driven_city";
                case PackageRideRejectionCode.StreetCitySwitchRequiresRoadReset: return "street_city_switch_requires_road_reset";
                case PackageRideRejectionCode.StreetCitySwitchRequiresCaptureReset: return "street_city_switch_requires_capture_reset";
                case PackageRideRejectionCode.StreetSpawnResetRequiresCaptureReset: return "street_spawn_reset_requires_capture_reset";
                case PackageRideRejectionCode.StreetRecoveryRequestsExclusive: return "street_recovery_requests_exclusive";
                case PackageRideRejectionCode.StreetResetRequiresBusted: return "street_reset_requires_busted";
                case PackageRideRejectionCode.InputTickExhausted: return "input_tick_exhausted";
                case PackageRideRejectionCode.SequenceBindingMismatch: return "sequence_binding_mismatch";
                case PackageRideRejectionCode.RouteBindingMismatch: return "route_binding_mismatch";
                case PackageRideRejectionCode.InputReplayFingerprintMismatch: return "input_replay_fingerprint_mismatch";
                case PackageRideRejectionCode.InputSequenceMismatch: return "input_sequence_mismatch";
                case PackageRideRejectionCode.SessionEpochStale: return "session_epoch_stale";
                case PackageRideRejectionCode.MovementTripInvalid: return "movement_trip_invalid";
                case PackageRideRejectionCode.MovementBindingInvalid: return "movement_binding_invalid";
                case PackageRideRejectionCode.MovementStateInvalid: return "movement_state_invalid";
                case PackageRideRejectionCode.MovementNotArrived: return "movement_not_arrived";
                case PackageRideRejectionCode.MovementProofAlreadyReady: return "movement_proof_already_ready";
                case PackageRideRejectionCode.BillboardSlotUnknown: return "billboard_slot_unknown";
                case PackageRideRejectionCode.BillboardCreativeNotFound: return "billboard_creative_not_found";
                case PackageRideRejectionCode.BillboardCreativeArchived: return "billboard_creative_archived";
                case PackageRideRejectionCode.BillboardPlacementNotFound: return "billboard_placement_not_found";
                case PackageRideRejectionCode.BillboardAssetMissing: return "billboard_asset_missing";
                case PackageRideRejectionCode.BillboardKindUnsupported: return "billboard_kind_unsupported";
                case PackageRideRejectionCode.BillboardTextMissing: return "billboard_text_missing";
                case PackageRideRejectionCode.BillboardAdvertiserInvalid: return "billboard_advertiser_invalid";
                case PackageRideRejectionCode.BillboardNameInvalid: return "billboard_name_invalid";
                case PackageRideRejectionCode.BillboardWeightInvalid: return "billboard_weight_invalid";
                case PackageRideRejectionCode.BillboardTimeInvalid: return "billboard_time_invalid";
                case PackageRideRejectionCode.BillboardInventoryFull: return "billboard_inventory_full";
                case PackageRideRejectionCode.BillboardPlacementRemoved: return "billboard_placement_removed";
                case PackageRideRejectionCode.BillboardPlacementEnded: return "billboard_placement_ended";
                case PackageRideRejectionCode.BillboardPlacementScheduled: return "billboard_placement_scheduled";
                case PackageRideRejectionCode.BillboardCreativeDoesNotFit: return "billboard_creative_does_not_fit";
                case PackageRideRejectionCode.BillboardStatsRangeInvalid: return "billboard_stats_range_invalid";
                case PackageRideRejectionCode.StreetPullOverNotOffered: return "street_pull_over_not_offered";
                case PackageRideRejectionCode.StreetPullOverResponseExclusive: return "street_pull_over_response_exclusive";
                case PackageRideRejectionCode.PolicePullOverUnbound: return "police_pull_over_unbound";
                case PackageRideRejectionCode.PolicePullOverAlreadyFined: return "police_pull_over_already_fined";
                case PackageRideRejectionCode.RaceWagerNotFound: return "race_wager_not_found";
                case PackageRideRejectionCode.RaceWagerStale: return "race_wager_stale";
                case PackageRideRejectionCode.RaceWagerBusy: return "race_wager_busy";
                case PackageRideRejectionCode.RaceWagerInvalid: return "race_wager_invalid";
                case PackageRideRejectionCode.RaceWagerNotMember: return "race_wager_not_member";
                case PackageRideRejectionCode.RaceWagerGateOutOfOrder: return "race_wager_gate_out_of_order";
                case PackageRideRejectionCode.RaceWagerNotSettleable: return "race_wager_not_settleable";
                case PackageRideRejectionCode.RaceWagerInsufficientFunds: return "race_wager_insufficient_funds";
                case PackageRideRejectionCode.RaceWagerOpponentFunds: return "race_wager_opponent_funds";
                case PackageRideRejectionCode.RaceWagerFinishTooFast: return "race_wager_finish_too_fast";
                case PackageRideRejectionCode.StreetPausedExclusive: return "street_paused_exclusive";
                case PackageRideRejectionCode.LeaderboardDayRolled: return "leaderboard_day_rolled";
                case PackageRideRejectionCode.OffersDisabled: return "offers_disabled";
                case PackageRideRejectionCode.RaceWagersDisabled: return "race_wagers_disabled";
                case PackageRideRejectionCode.BillboardColorInvalid: return "billboard_color_invalid";
                case PackageRideRejectionCode.BillboardSlotsInvalid: return "billboard_slots_invalid";
                case PackageRideRejectionCode.BillboardAssetInUse: return "billboard_asset_in_use";
                case PackageRideRejectionCode.BillboardAssetNotFound: return "billboard_asset_not_found";
                case PackageRideRejectionCode.StreetResetTooEarly: return "street_reset_too_early";
                case PackageRideRejectionCode.RaceWagerDeliveryActive: return "race_wager_delivery_active";
                case PackageRideRejectionCode.DeliveryTripRaceActive: return "delivery_trip_race_active";
                case PackageRideRejectionCode.StreetCitySwitchDuringDelivery: return "street_city_switch_during_delivery";
                case PackageRideRejectionCode.RaceWagerGateNotReached: return "race_wager_gate_not_reached";
                case PackageRideRejectionCode.PeriodExpired: return "period_expired";
                case PackageRideRejectionCode.SprintRunMissing: return "sprint_run_missing";
                case PackageRideRejectionCode.SprintRunIncomplete: return "sprint_run_incomplete";
                case PackageRideRejectionCode.SprintRunExpired: return "sprint_run_expired";
                case PackageRideRejectionCode.SprintDeliveryActive: return "sprint_delivery_active";
                case PackageRideRejectionCode.SprintRaceActive: return "sprint_race_active";
                case PackageRideRejectionCode.GarageServicePointRequired: return "garage_service_point_required";
                case PackageRideRejectionCode.BillboardPassesNothingToRecord: return "billboard_passes_nothing_to_record";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PackageRideRejectionCode value)
        {
            switch (wire)
            {
                case "insufficient_balance": value = PackageRideRejectionCode.InsufficientBalance; return true;
                case "unknown_vehicle": value = PackageRideRejectionCode.UnknownVehicle; return true;
                case "vehicle_not_owned": value = PackageRideRejectionCode.VehicleNotOwned; return true;
                case "vehicle_already_owned": value = PackageRideRejectionCode.VehicleAlreadyOwned; return true;
                case "vehicle_already_active": value = PackageRideRejectionCode.VehicleAlreadyActive; return true;
                case "vehicle_unavailable": value = PackageRideRejectionCode.VehicleUnavailable; return true;
                case "delivery_in_progress": value = PackageRideRejectionCode.DeliveryInProgress; return true;
                case "starter_vehicle_not_revocable": value = PackageRideRejectionCode.StarterVehicleNotRevocable; return true;
                case "active_vehicle_not_revocable": value = PackageRideRejectionCode.ActiveVehicleNotRevocable; return true;
                case "vehicle_service_not_needed": value = PackageRideRejectionCode.VehicleServiceNotNeeded; return true;
                case "vehicle_wear_nothing_to_checkpoint": value = PackageRideRejectionCode.VehicleWearNothingToCheckpoint; return true;
                case "vehicle_status_snapshot_stale": value = PackageRideRejectionCode.VehicleStatusSnapshotStale; return true;
                case "fleet_garage_snapshot_stale": value = PackageRideRejectionCode.FleetGarageSnapshotStale; return true;
                case "fleet_capacity_reached": value = PackageRideRejectionCode.FleetCapacityReached; return true;
                case "fleet_asset_not_idle": value = PackageRideRejectionCode.FleetAssetNotIdle; return true;
                case "fleet_asset_no_fuel": value = PackageRideRejectionCode.FleetAssetNoFuel; return true;
                case "fleet_asset_vehicle_not_in_catalog": value = PackageRideRejectionCode.FleetAssetVehicleNotInCatalog; return true;
                case "contract_not_supported_by_vehicle": value = PackageRideRejectionCode.ContractNotSupportedByVehicle; return true;
                case "fleet_asset_not_ready": value = PackageRideRejectionCode.FleetAssetNotReady; return true;
                case "fleet_asset_at_max_level": value = PackageRideRejectionCode.FleetAssetAtMaxLevel; return true;
                case "fleet_asset_not_collected": value = PackageRideRejectionCode.FleetAssetNotCollected; return true;
                case "fleet_nickname_invalid": value = PackageRideRejectionCode.FleetNicknameInvalid; return true;
                case "garage_tuning_at_max_level": value = PackageRideRejectionCode.GarageTuningAtMaxLevel; return true;
                case "unknown_city": value = PackageRideRejectionCode.UnknownCity; return true;
                case "delivery_snapshot_stale": value = PackageRideRejectionCode.DeliverySnapshotStale; return true;
                case "delivery_trip_already_active": value = PackageRideRejectionCode.DeliveryTripAlreadyActive; return true;
                case "delivery_offer_not_acceptable": value = PackageRideRejectionCode.DeliveryOfferNotAcceptable; return true;
                case "delivery_offer_expired": value = PackageRideRejectionCode.DeliveryOfferExpired; return true;
                case "delivery_trip_not_accepted": value = PackageRideRejectionCode.DeliveryTripNotAccepted; return true;
                case "delivery_trip_not_active": value = PackageRideRejectionCode.DeliveryTripNotActive; return true;
                case "delivery_trip_not_ready": value = PackageRideRejectionCode.DeliveryTripNotReady; return true;
                case "delivery_trip_not_cancellable": value = PackageRideRejectionCode.DeliveryTripNotCancellable; return true;
                case "delivery_trip_not_penalizable": value = PackageRideRejectionCode.DeliveryTripNotPenalizable; return true;
                case "delivery_trip_not_settleable": value = PackageRideRejectionCode.DeliveryTripNotSettleable; return true;
                case "delivery_trip_other_city": value = PackageRideRejectionCode.DeliveryTripOtherCity; return true;
                case "delivery_deadline_expired": value = PackageRideRejectionCode.DeliveryDeadlineExpired; return true;
                case "delivery_timing_missing": value = PackageRideRejectionCode.DeliveryTimingMissing; return true;
                case "delivery_duration_invalid": value = PackageRideRejectionCode.DeliveryDurationInvalid; return true;
                case "delivery_payout_invalid": value = PackageRideRejectionCode.DeliveryPayoutInvalid; return true;
                case "completion_policy_incomplete": value = PackageRideRejectionCode.CompletionPolicyIncomplete; return true;
                case "offer_vehicle_not_driven": value = PackageRideRejectionCode.OfferVehicleNotDriven; return true;
                case "fallback_route_unavailable": value = PackageRideRejectionCode.FallbackRouteUnavailable; return true;
                case "mission_not_complete": value = PackageRideRejectionCode.MissionNotComplete; return true;
                case "mission_day_expired": value = PackageRideRejectionCode.MissionDayExpired; return true;
                case "progression_delivery_count_capped": value = PackageRideRejectionCode.ProgressionDeliveryCountCapped; return true;
                case "progression_earnings_capped": value = PackageRideRejectionCode.ProgressionEarningsCapped; return true;
                case "movement_proof_source_unknown": value = PackageRideRejectionCode.MovementProofSourceUnknown; return true;
                case "movement_proof_rejected": value = PackageRideRejectionCode.MovementProofRejected; return true;
                case "realtime_proof_state_missing": value = PackageRideRejectionCode.RealtimeProofStateMissing; return true;
                case "realtime_proof_state_invalid": value = PackageRideRejectionCode.RealtimeProofStateInvalid; return true;
                case "realtime_proof_unbound": value = PackageRideRejectionCode.RealtimeProofUnbound; return true;
                case "police_capture_state_missing": value = PackageRideRejectionCode.PoliceCaptureStateMissing; return true;
                case "police_capture_unbound": value = PackageRideRejectionCode.PoliceCaptureUnbound; return true;
                case "police_capture_already_fined": value = PackageRideRejectionCode.PoliceCaptureAlreadyFined; return true;
                case "pedestrian_impact_settled_by_street": value = PackageRideRejectionCode.PedestrianImpactSettledByStreet; return true;
                case "pedestrian_knocks_nothing_to_score": value = PackageRideRejectionCode.PedestrianKnocksNothingToScore; return true;
                case "street_state_foreign_player": value = PackageRideRejectionCode.StreetStateForeignPlayer; return true;
                case "street_state_missing": value = PackageRideRejectionCode.StreetStateMissing; return true;
                case "street_state_invalid": value = PackageRideRejectionCode.StreetStateInvalid; return true;
                case "street_context_missing": value = PackageRideRejectionCode.StreetContextMissing; return true;
                case "street_context_invalid": value = PackageRideRejectionCode.StreetContextInvalid; return true;
                case "street_binding_invalid": value = PackageRideRejectionCode.StreetBindingInvalid; return true;
                case "street_binding_mismatch": value = PackageRideRejectionCode.StreetBindingMismatch; return true;
                case "street_time_out_of_bounds": value = PackageRideRejectionCode.StreetTimeOutOfBounds; return true;
                case "street_traffic_evaluation_failed": value = PackageRideRejectionCode.StreetTrafficEvaluationFailed; return true;
                case "street_police_reduction_failed": value = PackageRideRejectionCode.StreetPoliceReductionFailed; return true;
                case "street_session_required": value = PackageRideRejectionCode.StreetSessionRequired; return true;
                case "scene_not_driven_city": value = PackageRideRejectionCode.SceneNotDrivenCity; return true;
                case "street_city_switch_requires_road_reset": value = PackageRideRejectionCode.StreetCitySwitchRequiresRoadReset; return true;
                case "street_city_switch_requires_capture_reset": value = PackageRideRejectionCode.StreetCitySwitchRequiresCaptureReset; return true;
                case "street_spawn_reset_requires_capture_reset": value = PackageRideRejectionCode.StreetSpawnResetRequiresCaptureReset; return true;
                case "street_recovery_requests_exclusive": value = PackageRideRejectionCode.StreetRecoveryRequestsExclusive; return true;
                case "street_reset_requires_busted": value = PackageRideRejectionCode.StreetResetRequiresBusted; return true;
                case "input_tick_exhausted": value = PackageRideRejectionCode.InputTickExhausted; return true;
                case "sequence_binding_mismatch": value = PackageRideRejectionCode.SequenceBindingMismatch; return true;
                case "route_binding_mismatch": value = PackageRideRejectionCode.RouteBindingMismatch; return true;
                case "input_replay_fingerprint_mismatch": value = PackageRideRejectionCode.InputReplayFingerprintMismatch; return true;
                case "input_sequence_mismatch": value = PackageRideRejectionCode.InputSequenceMismatch; return true;
                case "session_epoch_stale": value = PackageRideRejectionCode.SessionEpochStale; return true;
                case "movement_trip_invalid": value = PackageRideRejectionCode.MovementTripInvalid; return true;
                case "movement_binding_invalid": value = PackageRideRejectionCode.MovementBindingInvalid; return true;
                case "movement_state_invalid": value = PackageRideRejectionCode.MovementStateInvalid; return true;
                case "movement_not_arrived": value = PackageRideRejectionCode.MovementNotArrived; return true;
                case "movement_proof_already_ready": value = PackageRideRejectionCode.MovementProofAlreadyReady; return true;
                case "billboard_slot_unknown": value = PackageRideRejectionCode.BillboardSlotUnknown; return true;
                case "billboard_creative_not_found": value = PackageRideRejectionCode.BillboardCreativeNotFound; return true;
                case "billboard_creative_archived": value = PackageRideRejectionCode.BillboardCreativeArchived; return true;
                case "billboard_placement_not_found": value = PackageRideRejectionCode.BillboardPlacementNotFound; return true;
                case "billboard_asset_missing": value = PackageRideRejectionCode.BillboardAssetMissing; return true;
                case "billboard_kind_unsupported": value = PackageRideRejectionCode.BillboardKindUnsupported; return true;
                case "billboard_text_missing": value = PackageRideRejectionCode.BillboardTextMissing; return true;
                case "billboard_advertiser_invalid": value = PackageRideRejectionCode.BillboardAdvertiserInvalid; return true;
                case "billboard_name_invalid": value = PackageRideRejectionCode.BillboardNameInvalid; return true;
                case "billboard_weight_invalid": value = PackageRideRejectionCode.BillboardWeightInvalid; return true;
                case "billboard_time_invalid": value = PackageRideRejectionCode.BillboardTimeInvalid; return true;
                case "billboard_inventory_full": value = PackageRideRejectionCode.BillboardInventoryFull; return true;
                case "billboard_placement_removed": value = PackageRideRejectionCode.BillboardPlacementRemoved; return true;
                case "billboard_placement_ended": value = PackageRideRejectionCode.BillboardPlacementEnded; return true;
                case "billboard_placement_scheduled": value = PackageRideRejectionCode.BillboardPlacementScheduled; return true;
                case "billboard_creative_does_not_fit": value = PackageRideRejectionCode.BillboardCreativeDoesNotFit; return true;
                case "billboard_stats_range_invalid": value = PackageRideRejectionCode.BillboardStatsRangeInvalid; return true;
                case "street_pull_over_not_offered": value = PackageRideRejectionCode.StreetPullOverNotOffered; return true;
                case "street_pull_over_response_exclusive": value = PackageRideRejectionCode.StreetPullOverResponseExclusive; return true;
                case "police_pull_over_unbound": value = PackageRideRejectionCode.PolicePullOverUnbound; return true;
                case "police_pull_over_already_fined": value = PackageRideRejectionCode.PolicePullOverAlreadyFined; return true;
                case "race_wager_not_found": value = PackageRideRejectionCode.RaceWagerNotFound; return true;
                case "race_wager_stale": value = PackageRideRejectionCode.RaceWagerStale; return true;
                case "race_wager_busy": value = PackageRideRejectionCode.RaceWagerBusy; return true;
                case "race_wager_invalid": value = PackageRideRejectionCode.RaceWagerInvalid; return true;
                case "race_wager_not_member": value = PackageRideRejectionCode.RaceWagerNotMember; return true;
                case "race_wager_gate_out_of_order": value = PackageRideRejectionCode.RaceWagerGateOutOfOrder; return true;
                case "race_wager_not_settleable": value = PackageRideRejectionCode.RaceWagerNotSettleable; return true;
                case "race_wager_insufficient_funds": value = PackageRideRejectionCode.RaceWagerInsufficientFunds; return true;
                case "race_wager_opponent_funds": value = PackageRideRejectionCode.RaceWagerOpponentFunds; return true;
                case "race_wager_finish_too_fast": value = PackageRideRejectionCode.RaceWagerFinishTooFast; return true;
                case "street_paused_exclusive": value = PackageRideRejectionCode.StreetPausedExclusive; return true;
                case "leaderboard_day_rolled": value = PackageRideRejectionCode.LeaderboardDayRolled; return true;
                case "offers_disabled": value = PackageRideRejectionCode.OffersDisabled; return true;
                case "race_wagers_disabled": value = PackageRideRejectionCode.RaceWagersDisabled; return true;
                case "billboard_color_invalid": value = PackageRideRejectionCode.BillboardColorInvalid; return true;
                case "billboard_slots_invalid": value = PackageRideRejectionCode.BillboardSlotsInvalid; return true;
                case "billboard_asset_in_use": value = PackageRideRejectionCode.BillboardAssetInUse; return true;
                case "billboard_asset_not_found": value = PackageRideRejectionCode.BillboardAssetNotFound; return true;
                case "street_reset_too_early": value = PackageRideRejectionCode.StreetResetTooEarly; return true;
                case "race_wager_delivery_active": value = PackageRideRejectionCode.RaceWagerDeliveryActive; return true;
                case "delivery_trip_race_active": value = PackageRideRejectionCode.DeliveryTripRaceActive; return true;
                case "street_city_switch_during_delivery": value = PackageRideRejectionCode.StreetCitySwitchDuringDelivery; return true;
                case "race_wager_gate_not_reached": value = PackageRideRejectionCode.RaceWagerGateNotReached; return true;
                case "period_expired": value = PackageRideRejectionCode.PeriodExpired; return true;
                case "sprint_run_missing": value = PackageRideRejectionCode.SprintRunMissing; return true;
                case "sprint_run_incomplete": value = PackageRideRejectionCode.SprintRunIncomplete; return true;
                case "sprint_run_expired": value = PackageRideRejectionCode.SprintRunExpired; return true;
                case "sprint_delivery_active": value = PackageRideRejectionCode.SprintDeliveryActive; return true;
                case "sprint_race_active": value = PackageRideRejectionCode.SprintRaceActive; return true;
                case "garage_service_point_required": value = PackageRideRejectionCode.GarageServicePointRequired; return true;
                case "billboard_passes_nothing_to_record": value = PackageRideRejectionCode.BillboardPassesNothingToRecord; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PerfQualityRung` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PerfQualityRungWire) geçer.</summary>
    public enum PerfQualityRung
    {
        /// <summary>Tel değeri <c>full</c>.</summary>
        Full,
        /// <summary>Tel değeri <c>pr75</c>.</summary>
        Pr75,
        /// <summary>Tel değeri <c>pr65</c>.</summary>
        Pr65,
        /// <summary>Tel değeri <c>pr55</c>.</summary>
        Pr55,
        /// <summary>Tel değeri <c>pr50</c>.</summary>
        Pr50,
        /// <summary>Tel değeri <c>chain_lite</c>.</summary>
        ChainLite,
        /// <summary>Tel değeri <c>shadows_off</c>.</summary>
        ShadowsOff,
        /// <summary>Tel değeri <c>low_pr</c>.</summary>
        LowPr,
        /// <summary>Tel değeri <c>geo_lite</c>.</summary>
        GeoLite,
    }

    /// <summary>`PerfQualityRung` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PerfQualityRungWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PerfQualityRung value)
        {
            switch (value)
            {
                case PerfQualityRung.Full: return "full";
                case PerfQualityRung.Pr75: return "pr75";
                case PerfQualityRung.Pr65: return "pr65";
                case PerfQualityRung.Pr55: return "pr55";
                case PerfQualityRung.Pr50: return "pr50";
                case PerfQualityRung.ChainLite: return "chain_lite";
                case PerfQualityRung.ShadowsOff: return "shadows_off";
                case PerfQualityRung.LowPr: return "low_pr";
                case PerfQualityRung.GeoLite: return "geo_lite";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PerfQualityRung value)
        {
            switch (wire)
            {
                case "full": value = PerfQualityRung.Full; return true;
                case "pr75": value = PerfQualityRung.Pr75; return true;
                case "pr65": value = PerfQualityRung.Pr65; return true;
                case "pr55": value = PerfQualityRung.Pr55; return true;
                case "pr50": value = PerfQualityRung.Pr50; return true;
                case "chain_lite": value = PerfQualityRung.ChainLite; return true;
                case "shadows_off": value = PerfQualityRung.ShadowsOff; return true;
                case "low_pr": value = PerfQualityRung.LowPr; return true;
                case "geo_lite": value = PerfQualityRung.GeoLite; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PerfRefreshRate` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PerfRefreshRateWire) geçer.</summary>
    public enum PerfRefreshRate
    {
        /// <summary>Tel değeri <c>hz60</c>.</summary>
        Hz60,
        /// <summary>Tel değeri <c>hz75</c>.</summary>
        Hz75,
        /// <summary>Tel değeri <c>hz90</c>.</summary>
        Hz90,
        /// <summary>Tel değeri <c>hz120</c>.</summary>
        Hz120,
        /// <summary>Tel değeri <c>hz144</c>.</summary>
        Hz144,
        /// <summary>Tel değeri <c>hz165</c>.</summary>
        Hz165,
        /// <summary>Tel değeri <c>hz240</c>.</summary>
        Hz240,
    }

    /// <summary>`PerfRefreshRate` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PerfRefreshRateWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PerfRefreshRate value)
        {
            switch (value)
            {
                case PerfRefreshRate.Hz60: return "hz60";
                case PerfRefreshRate.Hz75: return "hz75";
                case PerfRefreshRate.Hz90: return "hz90";
                case PerfRefreshRate.Hz120: return "hz120";
                case PerfRefreshRate.Hz144: return "hz144";
                case PerfRefreshRate.Hz165: return "hz165";
                case PerfRefreshRate.Hz240: return "hz240";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PerfRefreshRate value)
        {
            switch (wire)
            {
                case "hz60": value = PerfRefreshRate.Hz60; return true;
                case "hz75": value = PerfRefreshRate.Hz75; return true;
                case "hz90": value = PerfRefreshRate.Hz90; return true;
                case "hz120": value = PerfRefreshRate.Hz120; return true;
                case "hz144": value = PerfRefreshRate.Hz144; return true;
                case "hz165": value = PerfRefreshRate.Hz165; return true;
                case "hz240": value = PerfRefreshRate.Hz240; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PoliceOutcomeKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PoliceOutcomeKindWire) geçer.</summary>
    public enum PoliceOutcomeKind
    {
        /// <summary>Tel değeri <c>busted</c>.</summary>
        Busted,
        /// <summary>Tel değeri <c>pulled_over</c>.</summary>
        PulledOver,
        /// <summary>Tel değeri <c>escaped</c>.</summary>
        Escaped,
        /// <summary>Tel değeri <c>called_off</c>.</summary>
        CalledOff,
    }

    /// <summary>`PoliceOutcomeKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PoliceOutcomeKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PoliceOutcomeKind value)
        {
            switch (value)
            {
                case PoliceOutcomeKind.Busted: return "busted";
                case PoliceOutcomeKind.PulledOver: return "pulled_over";
                case PoliceOutcomeKind.Escaped: return "escaped";
                case PoliceOutcomeKind.CalledOff: return "called_off";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PoliceOutcomeKind value)
        {
            switch (wire)
            {
                case "busted": value = PoliceOutcomeKind.Busted; return true;
                case "pulled_over": value = PoliceOutcomeKind.PulledOver; return true;
                case "escaped": value = PoliceOutcomeKind.Escaped; return true;
                case "called_off": value = PoliceOutcomeKind.CalledOff; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PoliceProjectionEventKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PoliceProjectionEventKindWire) geçer.</summary>
    public enum PoliceProjectionEventKind
    {
        /// <summary>Tel değeri <c>offense_detected</c>.</summary>
        OffenseDetected,
        /// <summary>Tel değeri <c>wanted_level_changed</c>.</summary>
        WantedLevelChanged,
        /// <summary>Tel değeri <c>pursuit_started</c>.</summary>
        PursuitStarted,
        /// <summary>Tel değeri <c>pursuit_lost</c>.</summary>
        PursuitLost,
        /// <summary>Tel değeri <c>busted</c>.</summary>
        Busted,
        /// <summary>Tel değeri <c>pulled_over</c>.</summary>
        PulledOver,
        /// <summary>Tel değeri <c>police_unit_hit</c>.</summary>
        PoliceUnitHit,
        /// <summary>Tel değeri <c>police_unit_wrecked</c>.</summary>
        PoliceUnitWrecked,
        /// <summary>Tel değeri <c>police_backup_dispatched</c>.</summary>
        PoliceBackupDispatched,
        /// <summary>Tel değeri <c>police_chase_called_off</c>.</summary>
        PoliceChaseCalledOff,
        /// <summary>Tel değeri <c>police_swat_called</c>.</summary>
        PoliceSwatCalled,
    }

    /// <summary>`PoliceProjectionEventKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PoliceProjectionEventKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PoliceProjectionEventKind value)
        {
            switch (value)
            {
                case PoliceProjectionEventKind.OffenseDetected: return "offense_detected";
                case PoliceProjectionEventKind.WantedLevelChanged: return "wanted_level_changed";
                case PoliceProjectionEventKind.PursuitStarted: return "pursuit_started";
                case PoliceProjectionEventKind.PursuitLost: return "pursuit_lost";
                case PoliceProjectionEventKind.Busted: return "busted";
                case PoliceProjectionEventKind.PulledOver: return "pulled_over";
                case PoliceProjectionEventKind.PoliceUnitHit: return "police_unit_hit";
                case PoliceProjectionEventKind.PoliceUnitWrecked: return "police_unit_wrecked";
                case PoliceProjectionEventKind.PoliceBackupDispatched: return "police_backup_dispatched";
                case PoliceProjectionEventKind.PoliceChaseCalledOff: return "police_chase_called_off";
                case PoliceProjectionEventKind.PoliceSwatCalled: return "police_swat_called";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PoliceProjectionEventKind value)
        {
            switch (wire)
            {
                case "offense_detected": value = PoliceProjectionEventKind.OffenseDetected; return true;
                case "wanted_level_changed": value = PoliceProjectionEventKind.WantedLevelChanged; return true;
                case "pursuit_started": value = PoliceProjectionEventKind.PursuitStarted; return true;
                case "pursuit_lost": value = PoliceProjectionEventKind.PursuitLost; return true;
                case "busted": value = PoliceProjectionEventKind.Busted; return true;
                case "pulled_over": value = PoliceProjectionEventKind.PulledOver; return true;
                case "police_unit_hit": value = PoliceProjectionEventKind.PoliceUnitHit; return true;
                case "police_unit_wrecked": value = PoliceProjectionEventKind.PoliceUnitWrecked; return true;
                case "police_backup_dispatched": value = PoliceProjectionEventKind.PoliceBackupDispatched; return true;
                case "police_chase_called_off": value = PoliceProjectionEventKind.PoliceChaseCalledOff; return true;
                case "police_swat_called": value = PoliceProjectionEventKind.PoliceSwatCalled; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PoliceShieldKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PoliceShieldKindWire) geçer.</summary>
    public enum PoliceShieldKind
    {
        /// <summary>Tel değeri <c>arrest</c>.</summary>
        Arrest,
        /// <summary>Tel değeri <c>escape</c>.</summary>
        Escape,
    }

    /// <summary>`PoliceShieldKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PoliceShieldKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PoliceShieldKind value)
        {
            switch (value)
            {
                case PoliceShieldKind.Arrest: return "arrest";
                case PoliceShieldKind.Escape: return "escape";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PoliceShieldKind value)
        {
            switch (wire)
            {
                case "arrest": value = PoliceShieldKind.Arrest; return true;
                case "escape": value = PoliceShieldKind.Escape; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PoliceUnit` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PoliceUnitWire) geçer.</summary>
    public enum PoliceUnit
    {
        /// <summary>Tel değeri <c>patrol</c>.</summary>
        Patrol,
        /// <summary>Tel değeri <c>swat</c>.</summary>
        Swat,
    }

    /// <summary>`PoliceUnit` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PoliceUnitWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PoliceUnit value)
        {
            switch (value)
            {
                case PoliceUnit.Patrol: return "patrol";
                case PoliceUnit.Swat: return "swat";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PoliceUnit value)
        {
            switch (wire)
            {
                case "patrol": value = PoliceUnit.Patrol; return true;
                case "swat": value = PoliceUnit.Swat; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PoliceUnitPhase` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PoliceUnitPhaseWire) geçer.</summary>
    public enum PoliceUnitPhase
    {
        /// <summary>Tel değeri <c>pursuing</c>.</summary>
        Pursuing,
        /// <summary>Tel değeri <c>ramming</c>.</summary>
        Ramming,
        /// <summary>Tel değeri <c>wrecked</c>.</summary>
        Wrecked,
        /// <summary>Tel değeri <c>backup_en_route</c>.</summary>
        BackupEnRoute,
    }

    /// <summary>`PoliceUnitPhase` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PoliceUnitPhaseWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PoliceUnitPhase value)
        {
            switch (value)
            {
                case PoliceUnitPhase.Pursuing: return "pursuing";
                case PoliceUnitPhase.Ramming: return "ramming";
                case PoliceUnitPhase.Wrecked: return "wrecked";
                case PoliceUnitPhase.BackupEnRoute: return "backup_en_route";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PoliceUnitPhase value)
        {
            switch (wire)
            {
                case "pursuing": value = PoliceUnitPhase.Pursuing; return true;
                case "ramming": value = PoliceUnitPhase.Ramming; return true;
                case "wrecked": value = PoliceUnitPhase.Wrecked; return true;
                case "backup_en_route": value = PoliceUnitPhase.BackupEnRoute; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PresenceStateCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PresenceStateCityIdWire) geçer.</summary>
    public enum PresenceStateCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`PresenceStateCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PresenceStateCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PresenceStateCityId value)
        {
            switch (value)
            {
                case PresenceStateCityId.Istanbul: return "istanbul";
                case PresenceStateCityId.Toronto: return "toronto";
                case PresenceStateCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PresenceStateCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = PresenceStateCityId.Istanbul; return true;
                case "toronto": value = PresenceStateCityId.Toronto; return true;
                case "newyork": value = PresenceStateCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PullOverResponse` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PullOverResponseWire) geçer.</summary>
    public enum PullOverResponse
    {
        /// <summary>Tel değeri <c>accept</c>.</summary>
        Accept,
        /// <summary>Tel değeri <c>decline</c>.</summary>
        Decline,
    }

    /// <summary>`PullOverResponse` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PullOverResponseWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PullOverResponse value)
        {
            switch (value)
            {
                case PullOverResponse.Accept: return "accept";
                case PullOverResponse.Decline: return "decline";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PullOverResponse value)
        {
            switch (wire)
            {
                case "accept": value = PullOverResponse.Accept; return true;
                case "decline": value = PullOverResponse.Decline; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`PursuitState` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (PursuitStateWire) geçer.</summary>
    public enum PursuitState
    {
        /// <summary>Tel değeri <c>idle</c>.</summary>
        Idle,
        /// <summary>Tel değeri <c>active</c>.</summary>
        Active,
        /// <summary>Tel değeri <c>busted</c>.</summary>
        Busted,
    }

    /// <summary>`PursuitState` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class PursuitStateWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(PursuitState value)
        {
            switch (value)
            {
                case PursuitState.Idle: return "idle";
                case PursuitState.Active: return "active";
                case PursuitState.Busted: return "busted";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out PursuitState value)
        {
            switch (wire)
            {
                case "idle": value = PursuitState.Idle; return true;
                case "active": value = PursuitState.Active; return true;
                case "busted": value = PursuitState.Busted; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`RaceWagerActionKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (RaceWagerActionKindWire) geçer.</summary>
    public enum RaceWagerActionKind
    {
        /// <summary>Tel değeri <c>invite</c>.</summary>
        Invite,
        /// <summary>Tel değeri <c>answer</c>.</summary>
        Answer,
        /// <summary>Tel değeri <c>gate</c>.</summary>
        Gate,
        /// <summary>Tel değeri <c>leave</c>.</summary>
        Leave,
        /// <summary>Tel değeri <c>settle</c>.</summary>
        Settle,
    }

    /// <summary>`RaceWagerActionKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class RaceWagerActionKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(RaceWagerActionKind value)
        {
            switch (value)
            {
                case RaceWagerActionKind.Invite: return "invite";
                case RaceWagerActionKind.Answer: return "answer";
                case RaceWagerActionKind.Gate: return "gate";
                case RaceWagerActionKind.Leave: return "leave";
                case RaceWagerActionKind.Settle: return "settle";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out RaceWagerActionKind value)
        {
            switch (wire)
            {
                case "invite": value = RaceWagerActionKind.Invite; return true;
                case "answer": value = RaceWagerActionKind.Answer; return true;
                case "gate": value = RaceWagerActionKind.Gate; return true;
                case "leave": value = RaceWagerActionKind.Leave; return true;
                case "settle": value = RaceWagerActionKind.Settle; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`RaceWagerCancelReason` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (RaceWagerCancelReasonWire) geçer.</summary>
    public enum RaceWagerCancelReason
    {
        /// <summary>Tel değeri <c>declined</c>.</summary>
        Declined,
        /// <summary>Tel değeri <c>expired</c>.</summary>
        Expired,
        /// <summary>Tel değeri <c>left</c>.</summary>
        Left,
        /// <summary>Tel değeri <c>funds</c>.</summary>
        Funds,
    }

    /// <summary>`RaceWagerCancelReason` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class RaceWagerCancelReasonWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(RaceWagerCancelReason value)
        {
            switch (value)
            {
                case RaceWagerCancelReason.Declined: return "declined";
                case RaceWagerCancelReason.Expired: return "expired";
                case RaceWagerCancelReason.Left: return "left";
                case RaceWagerCancelReason.Funds: return "funds";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out RaceWagerCancelReason value)
        {
            switch (wire)
            {
                case "declined": value = RaceWagerCancelReason.Declined; return true;
                case "expired": value = RaceWagerCancelReason.Expired; return true;
                case "left": value = RaceWagerCancelReason.Left; return true;
                case "funds": value = RaceWagerCancelReason.Funds; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`RaceWagerForfeitReason` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (RaceWagerForfeitReasonWire) geçer.</summary>
    public enum RaceWagerForfeitReason
    {
        /// <summary>Tel değeri <c>left</c>.</summary>
        Left,
        /// <summary>Tel değeri <c>absent</c>.</summary>
        Absent,
    }

    /// <summary>`RaceWagerForfeitReason` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class RaceWagerForfeitReasonWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(RaceWagerForfeitReason value)
        {
            switch (value)
            {
                case RaceWagerForfeitReason.Left: return "left";
                case RaceWagerForfeitReason.Absent: return "absent";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out RaceWagerForfeitReason value)
        {
            switch (wire)
            {
                case "left": value = RaceWagerForfeitReason.Left; return true;
                case "absent": value = RaceWagerForfeitReason.Absent; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`RaceWagerPhase` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (RaceWagerPhaseWire) geçer.</summary>
    public enum RaceWagerPhase
    {
        /// <summary>Tel değeri <c>invited</c>.</summary>
        Invited,
        /// <summary>Tel değeri <c>running</c>.</summary>
        Running,
        /// <summary>Tel değeri <c>settled</c>.</summary>
        Settled,
        /// <summary>Tel değeri <c>cancelled</c>.</summary>
        Cancelled,
    }

    /// <summary>`RaceWagerPhase` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class RaceWagerPhaseWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(RaceWagerPhase value)
        {
            switch (value)
            {
                case RaceWagerPhase.Invited: return "invited";
                case RaceWagerPhase.Running: return "running";
                case RaceWagerPhase.Settled: return "settled";
                case RaceWagerPhase.Cancelled: return "cancelled";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out RaceWagerPhase value)
        {
            switch (wire)
            {
                case "invited": value = RaceWagerPhase.Invited; return true;
                case "running": value = RaceWagerPhase.Running; return true;
                case "settled": value = RaceWagerPhase.Settled; return true;
                case "cancelled": value = RaceWagerPhase.Cancelled; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`RaceWagerSettlementKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (RaceWagerSettlementKindWire) geçer.</summary>
    public enum RaceWagerSettlementKind
    {
        /// <summary>Tel değeri <c>winner_paid</c>.</summary>
        WinnerPaid,
        /// <summary>Tel değeri <c>refunded</c>.</summary>
        Refunded,
        /// <summary>Tel değeri <c>free</c>.</summary>
        Free,
    }

    /// <summary>`RaceWagerSettlementKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class RaceWagerSettlementKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(RaceWagerSettlementKind value)
        {
            switch (value)
            {
                case RaceWagerSettlementKind.WinnerPaid: return "winner_paid";
                case RaceWagerSettlementKind.Refunded: return "refunded";
                case RaceWagerSettlementKind.Free: return "free";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out RaceWagerSettlementKind value)
        {
            switch (wire)
            {
                case "winner_paid": value = RaceWagerSettlementKind.WinnerPaid; return true;
                case "refunded": value = RaceWagerSettlementKind.Refunded; return true;
                case "free": value = RaceWagerSettlementKind.Free; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`RaceWagerStake` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (RaceWagerStakeWire) geçer.</summary>
    public enum RaceWagerStake
    {
        /// <summary>Tel değeri <c>free</c>.</summary>
        Free,
        /// <summary>Tel değeri <c>usd50</c>.</summary>
        Usd50,
        /// <summary>Tel değeri <c>usd100</c>.</summary>
        Usd100,
        /// <summary>Tel değeri <c>usd250</c>.</summary>
        Usd250,
        /// <summary>Tel değeri <c>usd500</c>.</summary>
        Usd500,
    }

    /// <summary>`RaceWagerStake` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class RaceWagerStakeWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(RaceWagerStake value)
        {
            switch (value)
            {
                case RaceWagerStake.Free: return "free";
                case RaceWagerStake.Usd50: return "usd50";
                case RaceWagerStake.Usd100: return "usd100";
                case RaceWagerStake.Usd250: return "usd250";
                case RaceWagerStake.Usd500: return "usd500";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out RaceWagerStake value)
        {
            switch (wire)
            {
                case "free": value = RaceWagerStake.Free; return true;
                case "usd50": value = RaceWagerStake.Usd50; return true;
                case "usd100": value = RaceWagerStake.Usd100; return true;
                case "usd250": value = RaceWagerStake.Usd250; return true;
                case "usd500": value = RaceWagerStake.Usd500; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`SocialSignalKind` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (SocialSignalKindWire) geçer.</summary>
    public enum SocialSignalKind
    {
        /// <summary>Tel değeri <c>room_join</c>.</summary>
        RoomJoin,
        /// <summary>Tel değeri <c>room_leave</c>.</summary>
        RoomLeave,
        /// <summary>Tel değeri <c>chat_message</c>.</summary>
        ChatMessage,
        /// <summary>Tel değeri <c>race_signal</c>.</summary>
        RaceSignal,
    }

    /// <summary>`SocialSignalKind` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class SocialSignalKindWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(SocialSignalKind value)
        {
            switch (value)
            {
                case SocialSignalKind.RoomJoin: return "room_join";
                case SocialSignalKind.RoomLeave: return "room_leave";
                case SocialSignalKind.ChatMessage: return "chat_message";
                case SocialSignalKind.RaceSignal: return "race_signal";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out SocialSignalKind value)
        {
            switch (wire)
            {
                case "room_join": value = SocialSignalKind.RoomJoin; return true;
                case "room_leave": value = SocialSignalKind.RoomLeave; return true;
                case "chat_message": value = SocialSignalKind.ChatMessage; return true;
                case "race_signal": value = SocialSignalKind.RaceSignal; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`SurgeZonesCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (SurgeZonesCityIdWire) geçer.</summary>
    public enum SurgeZonesCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`SurgeZonesCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class SurgeZonesCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(SurgeZonesCityId value)
        {
            switch (value)
            {
                case SurgeZonesCityId.Istanbul: return "istanbul";
                case SurgeZonesCityId.Toronto: return "toronto";
                case SurgeZonesCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out SurgeZonesCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = SurgeZonesCityId.Istanbul; return true;
                case "toronto": value = SurgeZonesCityId.Toronto; return true;
                case "newyork": value = SurgeZonesCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`SurgeZonesQueryInputCityId` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (SurgeZonesQueryInputCityIdWire) geçer.</summary>
    public enum SurgeZonesQueryInputCityId
    {
        /// <summary>Tel değeri <c>istanbul</c>.</summary>
        Istanbul,
        /// <summary>Tel değeri <c>toronto</c>.</summary>
        Toronto,
        /// <summary>Tel değeri <c>newyork</c>.</summary>
        Newyork,
    }

    /// <summary>`SurgeZonesQueryInputCityId` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class SurgeZonesQueryInputCityIdWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(SurgeZonesQueryInputCityId value)
        {
            switch (value)
            {
                case SurgeZonesQueryInputCityId.Istanbul: return "istanbul";
                case SurgeZonesQueryInputCityId.Toronto: return "toronto";
                case SurgeZonesQueryInputCityId.Newyork: return "newyork";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out SurgeZonesQueryInputCityId value)
        {
            switch (wire)
            {
                case "istanbul": value = SurgeZonesQueryInputCityId.Istanbul; return true;
                case "toronto": value = SurgeZonesQueryInputCityId.Toronto; return true;
                case "newyork": value = SurgeZonesQueryInputCityId.Newyork; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`TrafficViolation` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (TrafficViolationWire) geçer.</summary>
    public enum TrafficViolation
    {
        /// <summary>Tel değeri <c>speeding</c>.</summary>
        Speeding,
        /// <summary>Tel değeri <c>red_light</c>.</summary>
        RedLight,
        /// <summary>Tel değeri <c>wrong_side</c>.</summary>
        WrongSide,
        /// <summary>Tel değeri <c>accident</c>.</summary>
        Accident,
    }

    /// <summary>`TrafficViolation` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class TrafficViolationWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(TrafficViolation value)
        {
            switch (value)
            {
                case TrafficViolation.Speeding: return "speeding";
                case TrafficViolation.RedLight: return "red_light";
                case TrafficViolation.WrongSide: return "wrong_side";
                case TrafficViolation.Accident: return "accident";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out TrafficViolation value)
        {
            switch (wire)
            {
                case "speeding": value = TrafficViolation.Speeding; return true;
                case "red_light": value = TrafficViolation.RedLight; return true;
                case "wrong_side": value = TrafficViolation.WrongSide; return true;
                case "accident": value = TrafficViolation.Accident; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`VehicleStatusAction` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (VehicleStatusActionWire) geçer.</summary>
    public enum VehicleStatusAction
    {
        /// <summary>Tel değeri <c>checkpointWear</c>.</summary>
        CheckpointWear,
        /// <summary>Tel değeri <c>selectVehicle</c>.</summary>
        SelectVehicle,
    }

    /// <summary>`VehicleStatusAction` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class VehicleStatusActionWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(VehicleStatusAction value)
        {
            switch (value)
            {
                case VehicleStatusAction.CheckpointWear: return "checkpointWear";
                case VehicleStatusAction.SelectVehicle: return "selectVehicle";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out VehicleStatusAction value)
        {
            switch (wire)
            {
                case "checkpointWear": value = VehicleStatusAction.CheckpointWear; return true;
                case "selectVehicle": value = VehicleStatusAction.SelectVehicle; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`WantedCause` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (WantedCauseWire) geçer.</summary>
    public enum WantedCause
    {
        /// <summary>Tel değeri <c>heat_maxed</c>.</summary>
        HeatMaxed,
        /// <summary>Tel değeri <c>severe_speeding</c>.</summary>
        SevereSpeeding,
        /// <summary>Tel değeri <c>distance_decay</c>.</summary>
        DistanceDecay,
    }

    /// <summary>`WantedCause` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class WantedCauseWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(WantedCause value)
        {
            switch (value)
            {
                case WantedCause.HeatMaxed: return "heat_maxed";
                case WantedCause.SevereSpeeding: return "severe_speeding";
                case WantedCause.DistanceDecay: return "distance_decay";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out WantedCause value)
        {
            switch (wire)
            {
                case "heat_maxed": value = WantedCause.HeatMaxed; return true;
                case "severe_speeding": value = WantedCause.SevereSpeeding; return true;
                case "distance_decay": value = WantedCause.DistanceDecay; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`WantedLevel` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (WantedLevelWire) geçer.</summary>
    public enum WantedLevel
    {
        /// <summary>Tel değeri <c>none</c>.</summary>
        None,
        /// <summary>Tel değeri <c>one</c>.</summary>
        One,
        /// <summary>Tel değeri <c>two</c>.</summary>
        Two,
        /// <summary>Tel değeri <c>three</c>.</summary>
        Three,
    }

    /// <summary>`WantedLevel` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class WantedLevelWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(WantedLevel value)
        {
            switch (value)
            {
                case WantedLevel.None: return "none";
                case WantedLevel.One: return "one";
                case WantedLevel.Two: return "two";
                case WantedLevel.Three: return "three";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out WantedLevel value)
        {
            switch (wire)
            {
                case "none": value = WantedLevel.None; return true;
                case "one": value = WantedLevel.One; return true;
                case "two": value = WantedLevel.Two; return true;
                case "three": value = WantedLevel.Three; return true;
                default: value = default; return false;
            }
        }
    }

    /// <summary>`Weather` şemasının tipli karşılığı (üretilmiş): tel değerleri tek dönüştürücü kanaldan (WeatherWire) geçer.</summary>
    public enum Weather
    {
        /// <summary>Tel değeri <c>clear</c>.</summary>
        Clear,
        /// <summary>Tel değeri <c>cloudy</c>.</summary>
        Cloudy,
        /// <summary>Tel değeri <c>rain</c>.</summary>
        Rain,
        /// <summary>Tel değeri <c>storm</c>.</summary>
        Storm,
    }

    /// <summary>`Weather` için tek tel dönüştürücüsü: enum ile tel metni yalnız burada eşlenir (AGENTS §11).</summary>
    public static class WeatherWire
    {
        /// <summary>Enum değerini tel metnine çevirir.</summary>
        /// <param name="value">Enum değeri.</param>
        /// <returns>Tel metni.</returns>
        /// <exception cref="OpCore.OpenPlayException">Tanımsız enum değeri (<c>Contract</c>).</exception>
        public static string ToWire(Weather value)
        {
            switch (value)
            {
                case Weather.Clear: return "clear";
                case Weather.Cloudy: return "cloudy";
                case Weather.Rain: return "rain";
                case Weather.Storm: return "storm";
                default: throw PluginWire.Fail("plugin_enum_unknown", "package_ride.encode");
            }
        }

        /// <summary>Tel metnini enum değerine çevirir; bilinmeyen metin reddedilir.</summary>
        /// <param name="wire">Tel metni.</param>
        /// <param name="value">Çözülen enum değeri; başarısızsa varsayılan.</param>
        /// <returns>Metin bilinen bir değerse <c>true</c>.</returns>
        public static bool TryParse(string wire, out Weather value)
        {
            switch (wire)
            {
                case "clear": value = Weather.Clear; return true;
                case "cloudy": value = Weather.Cloudy; return true;
                case "rain": value = Weather.Rain; return true;
                case "storm": value = Weather.Storm; return true;
                default: value = default; return false;
            }
        }
    }
}
