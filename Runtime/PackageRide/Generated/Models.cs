// Otomatik üretilmiştir — scripts/generate_unity_sdk.py (SPEC-0198 S2.6); elle düzenlenmez.
using System;
using OpCore = global::OpenPlay;
using OpJson = global::OpenPlay.Json;
using OpPlugins = global::OpenPlay.Plugins;

namespace OpenPlay.PackageRide
{
    /// <summary>`BillboardCreativeConfig` birleşiminin değişken türü (üretilmiş).</summary>
    public enum BillboardCreativeConfigKind
    {
        /// <summary>`BillboardImageConfig` değişkeni.</summary>
        BillboardImageConfig,
        /// <summary>`BillboardSlidesConfig` değişkeni.</summary>
        BillboardSlidesConfig,
        /// <summary>`BillboardTextConfig` değişkeni.</summary>
        BillboardTextConfig,
        /// <summary>`BillboardLedConfig` değişkeni.</summary>
        BillboardLedConfig,
    }

    /// <summary>`BillboardCreativeConfig` şemasının tipli karşılığı (üretilmiş): `oneOf` değişkenlerinden tam biri; tam bir değişken eşleşmelidir (sıfır ya da birden çok eşleşme Contract hatasıdır).</summary>
    public sealed class BillboardCreativeConfig : IPackageRideModel
    {
        private readonly object _value;

        private BillboardCreativeConfig(BillboardCreativeConfigKind kind, object value)
        {
            Kind = kind;
            _value = value;
        }

        /// <summary>Hangi değişkenin tutulduğu.</summary>
        public BillboardCreativeConfigKind Kind { get; }

        /// <summary>Tutulan değişken nesnesi.</summary>
        public object Value => _value;

        /// <summary>`BillboardImageConfig` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static BillboardCreativeConfig FromBillboardImageConfig(BillboardImageConfig value) => new BillboardCreativeConfig(BillboardCreativeConfigKind.BillboardImageConfig, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `BillboardImageConfig` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetBillboardImageConfig(out BillboardImageConfig value)
        {
            if (Kind == BillboardCreativeConfigKind.BillboardImageConfig) { value = (BillboardImageConfig)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`BillboardSlidesConfig` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static BillboardCreativeConfig FromBillboardSlidesConfig(BillboardSlidesConfig value) => new BillboardCreativeConfig(BillboardCreativeConfigKind.BillboardSlidesConfig, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `BillboardSlidesConfig` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetBillboardSlidesConfig(out BillboardSlidesConfig value)
        {
            if (Kind == BillboardCreativeConfigKind.BillboardSlidesConfig) { value = (BillboardSlidesConfig)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`BillboardTextConfig` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static BillboardCreativeConfig FromBillboardTextConfig(BillboardTextConfig value) => new BillboardCreativeConfig(BillboardCreativeConfigKind.BillboardTextConfig, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `BillboardTextConfig` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetBillboardTextConfig(out BillboardTextConfig value)
        {
            if (Kind == BillboardCreativeConfigKind.BillboardTextConfig) { value = (BillboardTextConfig)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`BillboardLedConfig` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static BillboardCreativeConfig FromBillboardLedConfig(BillboardLedConfig value) => new BillboardCreativeConfig(BillboardCreativeConfigKind.BillboardLedConfig, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `BillboardLedConfig` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetBillboardLedConfig(out BillboardLedConfig value)
        {
            if (Kind == BillboardCreativeConfigKind.BillboardLedConfig) { value = (BillboardLedConfig)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>Değişkeni tel JSON'una çevirir.</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Değişken boş ya da sözleşme dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            switch (Kind)
            {
                case BillboardCreativeConfigKind.BillboardImageConfig: return ((BillboardImageConfig)_value).ToJson(codec);
                case BillboardCreativeConfigKind.BillboardSlidesConfig: return ((BillboardSlidesConfig)_value).ToJson(codec);
                case BillboardCreativeConfigKind.BillboardTextConfig: return ((BillboardTextConfig)_value).ToJson(codec);
                case BillboardCreativeConfigKind.BillboardLedConfig: return ((BillboardLedConfig)_value).ToJson(codec);
                default: throw PluginWire.Fail("plugin_union_invalid", "package_ride.encode");
            }
        }

        /// <summary>Tel JSON'unu birleşime çözer.</summary>
        /// <param name="value">JSON değeri.</param>
        /// <returns>Birleşim.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: hiçbir (ya da birden çok) değişkene uymayan JSON.</exception>
        public static BillboardCreativeConfig FromJson(OpJson.JsonValue value)
        {
            BillboardCreativeConfig match = null;
            var count = 0;
            if (PluginWire.TryDecode<BillboardImageConfig>(value, BillboardImageConfig.FromJson, out var v0)) { match = FromBillboardImageConfig(v0); count++; }
            if (PluginWire.TryDecode<BillboardSlidesConfig>(value, BillboardSlidesConfig.FromJson, out var v1)) { match = FromBillboardSlidesConfig(v1); count++; }
            if (PluginWire.TryDecode<BillboardTextConfig>(value, BillboardTextConfig.FromJson, out var v2)) { match = FromBillboardTextConfig(v2); count++; }
            if (PluginWire.TryDecode<BillboardLedConfig>(value, BillboardLedConfig.FromJson, out var v3)) { match = FromBillboardLedConfig(v3); count++; }
            if (count != 1) throw PluginWire.Fail(count == 0 ? "plugin_union_unmatched" : "plugin_union_ambiguous", "package_ride.decode");
            return match;
        }
    }

    /// <summary>`BillboardFeed` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardFeed : IPackageRideModel
    {
        /// <summary>`at` alanı.</summary>
        public long At { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public BillboardCityId CityId { get; set; }

        /// <summary>`contact` alanı.</summary>
        public string Contact { get; set; }

        /// <summary>`dwell` alanı.</summary>
        public uint Dwell { get; set; }

        /// <summary>`slots` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyDictionary<string, global::System.Collections.Generic.IReadOnlyList<BillboardFeedItem>> Slots { get; set; }

        /// <summary>`viewerVersion` alanı.</summary>
        public long? ViewerVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("at", PluginWire.WriteInt64(codec, At, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<BillboardCityId>(codec, CityId, BillboardCityIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contact", PluginWire.WriteString(codec, Contact, 0, 60, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dwell", PluginWire.WriteUInt32(codec, Dwell, 0L, 3600L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("slots", PluginWire.WriteMap<global::System.Collections.Generic.IReadOnlyList<BillboardFeedItem>>(codec, Slots, e1 => PluginWire.WriteArray<BillboardFeedItem>(codec, e1, 0, 512, e2 => PluginWire.WriteModel(codec, e2)))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("viewerVersion", PluginWire.WriteNullableValue<long>(codec, ViewerVersion, e3 => PluginWire.WriteInt64(codec, e3, 0L, long.MaxValue))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardFeed FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_At = PluginWire.ReadInt64(reader.Require("at"), 0L, long.MaxValue);
            var f_CityId = PluginWire.ReadEnum<BillboardCityId>(reader.Require("cityId"), BillboardCityIdWire.TryParse);
            var f_Contact = PluginWire.ReadString(reader.Require("contact"), 0, 60, 0);
            var f_Dwell = PluginWire.ReadUInt32(reader.Require("dwell"), 0L, 3600L);
            var f_Slots = PluginWire.ReadMap<global::System.Collections.Generic.IReadOnlyList<BillboardFeedItem>>(reader.Require("slots"), e4 => PluginWire.ReadArray<BillboardFeedItem>(e4, 0, 512, e5 => BillboardFeedItem.FromJson(e5)));
            var f_ViewerVersion = PluginWire.ReadNullableValue<long>(reader.Require("viewerVersion"), e6 => PluginWire.ReadInt64(e6, 0L, long.MaxValue));
            reader.Finish();
            return new BillboardFeed
            {
                At = f_At,
                CityId = f_CityId,
                Contact = f_Contact,
                Dwell = f_Dwell,
                Slots = f_Slots,
                ViewerVersion = f_ViewerVersion,
            };
        }
    }

    /// <summary>`BillboardFeedAsset` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardFeedAsset : IPackageRideModel
    {
        /// <summary>`mime` alanı.</summary>
        public string Mime { get; set; }

        /// <summary>`url` alanı.</summary>
        public string Url { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("mime", PluginWire.WriteString(codec, Mime, 1, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("url", PluginWire.WriteString(codec, Url, 1, 512, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardFeedAsset FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Mime = PluginWire.ReadString(reader.Require("mime"), 1, 32, 0);
            var f_Url = PluginWire.ReadString(reader.Require("url"), 1, 512, 0);
            reader.Finish();
            return new BillboardFeedAsset
            {
                Mime = f_Mime,
                Url = f_Url,
            };
        }
    }

    /// <summary>`BillboardFeedInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardFeedInput : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public BillboardCityId CityId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<BillboardCityId>(codec, CityId, BillboardCityIdWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardFeedInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<BillboardCityId>(reader.Require("cityId"), BillboardCityIdWire.TryParse);
            reader.Finish();
            return new BillboardFeedInput
            {
                CityId = f_CityId,
            };
        }
    }

    /// <summary>`BillboardFeedItem` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardFeedItem : IPackageRideModel
    {
        /// <summary>`assets` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<BillboardFeedAsset> Assets { get; set; }

        /// <summary>`config` alanı.</summary>
        public BillboardCreativeConfig Config { get; set; }

        /// <summary>`kind` alanı.</summary>
        public BillboardCreativeKind Kind { get; set; }

        /// <summary>`p` alanı.</summary>
        public string P { get; set; }

        /// <summary>`w` alanı.</summary>
        public uint W { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("assets", PluginWire.WriteArray<BillboardFeedAsset>(codec, Assets, 0, 8, e7 => PluginWire.WriteModel(codec, e7))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("config", PluginWire.WriteModel(codec, Config)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<BillboardCreativeKind>(codec, Kind, BillboardCreativeKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("p", PluginWire.WriteString(codec, P, 1, 64, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("w", PluginWire.WriteUInt32(codec, W, 0L, 10L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardFeedItem FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Assets = PluginWire.ReadArray<BillboardFeedAsset>(reader.Require("assets"), 0, 8, e8 => BillboardFeedAsset.FromJson(e8));
            var f_Config = BillboardCreativeConfig.FromJson(reader.Require("config"));
            var f_Kind = PluginWire.ReadEnum<BillboardCreativeKind>(reader.Require("kind"), BillboardCreativeKindWire.TryParse);
            var f_P = PluginWire.ReadString(reader.Require("p"), 1, 64, 0);
            var f_W = PluginWire.ReadUInt32(reader.Require("w"), 0L, 10L);
            reader.Finish();
            return new BillboardFeedItem
            {
                Assets = f_Assets,
                Config = f_Config,
                Kind = f_Kind,
                P = f_P,
                W = f_W,
            };
        }
    }

    /// <summary>`BillboardImageConfig` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardImageConfig : IPackageRideModel
    {
        /// <summary>`asset` alanı.</summary>
        public string Asset { get; set; }

        /// <summary>`bg` alanı.</summary>
        public string Bg { get; set; }

        /// <summary>`fit` alanı.</summary>
        public BillboardFit Fit { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("asset", PluginWire.WriteString(codec, Asset, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bg", PluginWire.WriteString(codec, Bg, 7, 7, 2)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fit", PluginWire.WriteEnum<BillboardFit>(codec, Fit, BillboardFitWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardImageConfig FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Asset = PluginWire.ReadString(reader.Require("asset"), 64, 64, 1);
            var f_Bg = PluginWire.ReadString(reader.Require("bg"), 7, 7, 2);
            var f_Fit = PluginWire.ReadEnum<BillboardFit>(reader.Require("fit"), BillboardFitWire.TryParse);
            reader.Finish();
            return new BillboardImageConfig
            {
                Asset = f_Asset,
                Bg = f_Bg,
                Fit = f_Fit,
            };
        }
    }

    /// <summary>`BillboardImpressionItem` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardImpressionItem : IPackageRideModel
    {
        /// <summary>`deciseconds` alanı.</summary>
        public uint Deciseconds { get; set; }

        /// <summary>`placementId` alanı.</summary>
        public string PlacementId { get; set; }

        /// <summary>`views` alanı.</summary>
        public uint Views { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("deciseconds", PluginWire.WriteUInt32(codec, Deciseconds, 0L, 65535L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("placementId", PluginWire.WriteString(codec, PlacementId, 1, 64, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("views", PluginWire.WriteUInt32(codec, Views, 0L, 65535L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardImpressionItem FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Deciseconds = PluginWire.ReadUInt32(reader.Require("deciseconds"), 0L, 65535L);
            var f_PlacementId = PluginWire.ReadString(reader.Require("placementId"), 1, 64, 0);
            var f_Views = PluginWire.ReadUInt32(reader.Require("views"), 0L, 65535L);
            reader.Finish();
            return new BillboardImpressionItem
            {
                Deciseconds = f_Deciseconds,
                PlacementId = f_PlacementId,
                Views = f_Views,
            };
        }
    }

    /// <summary>`BillboardImpressionRejection` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardImpressionRejection : IPackageRideModel
    {
        /// <summary>`placementId` alanı.</summary>
        public string PlacementId { get; set; }

        /// <summary>`reason` alanı.</summary>
        public PackageRideRejectionCode Reason { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("placementId", PluginWire.WriteString(codec, PlacementId, 1, 64, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("reason", PluginWire.WriteEnum<PackageRideRejectionCode>(codec, Reason, PackageRideRejectionCodeWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardImpressionRejection FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_PlacementId = PluginWire.ReadString(reader.Require("placementId"), 1, 64, 0);
            var f_Reason = PluginWire.ReadEnum<PackageRideRejectionCode>(reader.Require("reason"), PackageRideRejectionCodeWire.TryParse);
            reader.Finish();
            return new BillboardImpressionRejection
            {
                PlacementId = f_PlacementId,
                Reason = f_Reason,
            };
        }
    }

    /// <summary>`BillboardImpressionsInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardImpressionsInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`items` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<BillboardImpressionItem> Items { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("items", PluginWire.WriteArray<BillboardImpressionItem>(codec, Items, 0, 40, e9 => PluginWire.WriteModel(codec, e9))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardImpressionsInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_Items = PluginWire.ReadArray<BillboardImpressionItem>(reader.Require("items"), 0, 40, e10 => BillboardImpressionItem.FromJson(e10));
            reader.Finish();
            return new BillboardImpressionsInput
            {
                ExpectedVersion = f_ExpectedVersion,
                Items = f_Items,
            };
        }
    }

    /// <summary>`BillboardImpressionsOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardImpressionsOutput : IPackageRideModel
    {
        /// <summary>`accepted` alanı.</summary>
        public uint Accepted { get; set; }

        /// <summary>`rejected` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<BillboardImpressionRejection> Rejected { get; set; }

        /// <summary>`skipped` alanı.</summary>
        public uint Skipped { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("accepted", PluginWire.WriteUInt32(codec, Accepted, 0L, 40L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rejected", PluginWire.WriteArray<BillboardImpressionRejection>(codec, Rejected, 0, 40, e11 => PluginWire.WriteModel(codec, e11))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("skipped", PluginWire.WriteUInt32(codec, Skipped, 0L, 40L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 1L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardImpressionsOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Accepted = PluginWire.ReadUInt32(reader.Require("accepted"), 0L, 40L);
            var f_Rejected = PluginWire.ReadArray<BillboardImpressionRejection>(reader.Require("rejected"), 0, 40, e12 => BillboardImpressionRejection.FromJson(e12));
            var f_Skipped = PluginWire.ReadUInt32(reader.Require("skipped"), 0L, 40L);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 1L, long.MaxValue);
            reader.Finish();
            return new BillboardImpressionsOutput
            {
                Accepted = f_Accepted,
                Rejected = f_Rejected,
                Skipped = f_Skipped,
                Version = f_Version,
            };
        }
    }

    /// <summary>`BillboardLedConfig` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardLedConfig : IPackageRideModel
    {
        /// <summary>`bg` alanı.</summary>
        public string Bg { get; set; }

        /// <summary>`color` alanı.</summary>
        public string Color { get; set; }

        /// <summary>`speed` alanı.</summary>
        public uint Speed { get; set; }

        /// <summary>`text` alanı.</summary>
        public string Text { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bg", PluginWire.WriteString(codec, Bg, 7, 7, 2)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("color", PluginWire.WriteString(codec, Color, 7, 7, 2)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("speed", PluginWire.WriteUInt32(codec, Speed, 0L, 200L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("text", PluginWire.WriteString(codec, Text, 1, 240, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardLedConfig FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Bg = PluginWire.ReadString(reader.Require("bg"), 7, 7, 2);
            var f_Color = PluginWire.ReadString(reader.Require("color"), 7, 7, 2);
            var f_Speed = PluginWire.ReadUInt32(reader.Require("speed"), 0L, 200L);
            var f_Text = PluginWire.ReadString(reader.Require("text"), 1, 240, 0);
            reader.Finish();
            return new BillboardLedConfig
            {
                Bg = f_Bg,
                Color = f_Color,
                Speed = f_Speed,
                Text = f_Text,
            };
        }
    }

    /// <summary>`BillboardPassesInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardPassesInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`shardHint` alanı.</summary>
        public uint ShardHint { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("shardHint", PluginWire.WriteUInt32(codec, ShardHint, 0L, 7L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardPassesInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_ShardHint = PluginWire.ReadUInt32(reader.Require("shardHint"), 0L, 7L);
            reader.Finish();
            return new BillboardPassesInput
            {
                ExpectedVersion = f_ExpectedVersion,
                ShardHint = f_ShardHint,
            };
        }
    }

    /// <summary>`BillboardPassesOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardPassesOutput : IPackageRideModel
    {
        /// <summary>`accepted` alanı.</summary>
        public uint Accepted { get; set; }

        /// <summary>`resultingVersion` alanı.</summary>
        public long ResultingVersion { get; set; }

        /// <summary>`uniqueNew` alanı.</summary>
        public uint UniqueNew { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("accepted", PluginWire.WriteUInt32(codec, Accepted, 0L, 32L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("resultingVersion", PluginWire.WriteInt64(codec, ResultingVersion, 1L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("uniqueNew", PluginWire.WriteUInt32(codec, UniqueNew, 0L, 32L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardPassesOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Accepted = PluginWire.ReadUInt32(reader.Require("accepted"), 0L, 32L);
            var f_ResultingVersion = PluginWire.ReadInt64(reader.Require("resultingVersion"), 1L, long.MaxValue);
            var f_UniqueNew = PluginWire.ReadUInt32(reader.Require("uniqueNew"), 0L, 32L);
            reader.Finish();
            return new BillboardPassesOutput
            {
                Accepted = f_Accepted,
                ResultingVersion = f_ResultingVersion,
                UniqueNew = f_UniqueNew,
            };
        }
    }

    /// <summary>`BillboardSlidesConfig` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardSlidesConfig : IPackageRideModel
    {
        /// <summary>`assets` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> Assets { get; set; }

        /// <summary>`bg` alanı.</summary>
        public string Bg { get; set; }

        /// <summary>`fit` alanı.</summary>
        public BillboardFit Fit { get; set; }

        /// <summary>`interval` alanı.</summary>
        public uint Interval { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("assets", PluginWire.WriteArray<string>(codec, Assets, 2, 8, e13 => PluginWire.WriteString(codec, e13, 64, 64, 1))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bg", PluginWire.WriteString(codec, Bg, 7, 7, 2)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fit", PluginWire.WriteEnum<BillboardFit>(codec, Fit, BillboardFitWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("interval", PluginWire.WriteUInt32(codec, Interval, 0L, 30L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardSlidesConfig FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Assets = PluginWire.ReadArray<string>(reader.Require("assets"), 2, 8, e14 => PluginWire.ReadString(e14, 64, 64, 1));
            var f_Bg = PluginWire.ReadString(reader.Require("bg"), 7, 7, 2);
            var f_Fit = PluginWire.ReadEnum<BillboardFit>(reader.Require("fit"), BillboardFitWire.TryParse);
            var f_Interval = PluginWire.ReadUInt32(reader.Require("interval"), 0L, 30L);
            reader.Finish();
            return new BillboardSlidesConfig
            {
                Assets = f_Assets,
                Bg = f_Bg,
                Fit = f_Fit,
                Interval = f_Interval,
            };
        }
    }

    /// <summary>`BillboardTextConfig` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BillboardTextConfig : IPackageRideModel
    {
        /// <summary>`accent` alanı.</summary>
        public string Accent { get; set; }

        /// <summary>`align` alanı.</summary>
        public BillboardTextAlign Align { get; set; }

        /// <summary>`bg` alanı.</summary>
        public string Bg { get; set; }

        /// <summary>`cta` alanı.</summary>
        public string Cta { get; set; }

        /// <summary>`fg` alanı.</summary>
        public string Fg { get; set; }

        /// <summary>`headline` alanı.</summary>
        public string Headline { get; set; }

        /// <summary>`logo` alanı (isteğe bağlı; null = yok).</summary>
        public string Logo { get; set; }

        /// <summary>`sub` alanı.</summary>
        public string Sub { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("accent", PluginWire.WriteString(codec, Accent, 7, 7, 2)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("align", PluginWire.WriteEnum<BillboardTextAlign>(codec, Align, BillboardTextAlignWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bg", PluginWire.WriteString(codec, Bg, 7, 7, 2)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cta", PluginWire.WriteString(codec, Cta, 0, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fg", PluginWire.WriteString(codec, Fg, 7, 7, 2)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("headline", PluginWire.WriteString(codec, Headline, 1, 40, 0)));
            if (Logo != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("logo", PluginWire.WriteString(codec, Logo, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("sub", PluginWire.WriteString(codec, Sub, 0, 90, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BillboardTextConfig FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Accent = PluginWire.ReadString(reader.Require("accent"), 7, 7, 2);
            var f_Align = PluginWire.ReadEnum<BillboardTextAlign>(reader.Require("align"), BillboardTextAlignWire.TryParse);
            var f_Bg = PluginWire.ReadString(reader.Require("bg"), 7, 7, 2);
            var f_Cta = PluginWire.ReadString(reader.Require("cta"), 0, 32, 0);
            var f_Fg = PluginWire.ReadString(reader.Require("fg"), 7, 7, 2);
            var f_Headline = PluginWire.ReadString(reader.Require("headline"), 1, 40, 0);
            string f_Logo = default;
            if (reader.TryTake("logo", out var e15)) f_Logo = PluginWire.ReadString(e15, 64, 64, 1);
            var f_Sub = PluginWire.ReadString(reader.Require("sub"), 0, 90, 0);
            reader.Finish();
            return new BillboardTextConfig
            {
                Accent = f_Accent,
                Align = f_Align,
                Bg = f_Bg,
                Cta = f_Cta,
                Fg = f_Fg,
                Headline = f_Headline,
                Logo = f_Logo,
                Sub = f_Sub,
            };
        }
    }

    /// <summary>`BrokenProp` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class BrokenProp : IPackageRideModel
    {
        /// <summary>`brokenAtMs` alanı.</summary>
        public long BrokenAtMs { get; set; }

        /// <summary>`id` alanı.</summary>
        public int Id { get; set; }

        /// <summary>`kind` alanı.</summary>
        public BreakableKind Kind { get; set; }

        /// <summary>`xMm` alanı.</summary>
        public int XMm { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public int ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("brokenAtMs", PluginWire.WriteInt64(codec, BrokenAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("id", PluginWire.WriteInt32(codec, Id, 0L, 65535L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<BreakableKind>(codec, Kind, BreakableKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt32(codec, XMm, -432200L, 432200L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt32(codec, ZMm, -432200L, 432200L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static BrokenProp FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BrokenAtMs = PluginWire.ReadInt64(reader.Require("brokenAtMs"), 0L, long.MaxValue);
            var f_Id = PluginWire.ReadInt32(reader.Require("id"), 0L, 65535L);
            var f_Kind = PluginWire.ReadEnum<BreakableKind>(reader.Require("kind"), BreakableKindWire.TryParse);
            var f_XMm = PluginWire.ReadInt32(reader.Require("xMm"), -432200L, 432200L);
            var f_ZMm = PluginWire.ReadInt32(reader.Require("zMm"), -432200L, 432200L);
            reader.Finish();
            return new BrokenProp
            {
                BrokenAtMs = f_BrokenAtMs,
                Id = f_Id,
                Kind = f_Kind,
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`CatalogCity` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CatalogCity : IPackageRideModel
    {
        /// <summary>`center` alanı.</summary>
        public string Center { get; set; }

        /// <summary>`districts` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> Districts { get; set; }

        /// <summary>`id` alanı.</summary>
        public string Id { get; set; }

        /// <summary>`items` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> Items { get; set; }

        /// <summary>`name` alanı.</summary>
        public string Name { get; set; }

        /// <summary>`quoteMultiplierBp` alanı.</summary>
        public int QuoteMultiplierBp { get; set; }

        /// <summary>`restaurants` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> Restaurants { get; set; }

        /// <summary>`roads` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> Roads { get; set; }

        /// <summary>`shortName` alanı.</summary>
        public string ShortName { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("center", PluginWire.WriteString(codec, Center, 0, 96, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("districts", PluginWire.WriteArray<string>(codec, Districts, 0, 16, e16 => PluginWire.WriteString(codec, e16, 0, 128, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("id", PluginWire.WriteString(codec, Id, 0, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("items", PluginWire.WriteArray<string>(codec, Items, 0, 24, e17 => PluginWire.WriteString(codec, e17, 0, 128, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("name", PluginWire.WriteString(codec, Name, 0, 96, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("quoteMultiplierBp", PluginWire.WriteInt32(codec, QuoteMultiplierBp, 0L, 50000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("restaurants", PluginWire.WriteArray<string>(codec, Restaurants, 0, 24, e18 => PluginWire.WriteString(codec, e18, 0, 128, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("roads", PluginWire.WriteArray<string>(codec, Roads, 0, 24, e19 => PluginWire.WriteString(codec, e19, 0, 128, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("shortName", PluginWire.WriteString(codec, ShortName, 0, 16, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CatalogCity FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Center = PluginWire.ReadString(reader.Require("center"), 0, 96, 0);
            var f_Districts = PluginWire.ReadArray<string>(reader.Require("districts"), 0, 16, e20 => PluginWire.ReadString(e20, 0, 128, 0));
            var f_Id = PluginWire.ReadString(reader.Require("id"), 0, 32, 0);
            var f_Items = PluginWire.ReadArray<string>(reader.Require("items"), 0, 24, e21 => PluginWire.ReadString(e21, 0, 128, 0));
            var f_Name = PluginWire.ReadString(reader.Require("name"), 0, 96, 0);
            var f_QuoteMultiplierBp = PluginWire.ReadInt32(reader.Require("quoteMultiplierBp"), 0L, 50000L);
            var f_Restaurants = PluginWire.ReadArray<string>(reader.Require("restaurants"), 0, 24, e22 => PluginWire.ReadString(e22, 0, 128, 0));
            var f_Roads = PluginWire.ReadArray<string>(reader.Require("roads"), 0, 24, e23 => PluginWire.ReadString(e23, 0, 128, 0));
            var f_ShortName = PluginWire.ReadString(reader.Require("shortName"), 0, 16, 0);
            reader.Finish();
            return new CatalogCity
            {
                Center = f_Center,
                Districts = f_Districts,
                Id = f_Id,
                Items = f_Items,
                Name = f_Name,
                QuoteMultiplierBp = f_QuoteMultiplierBp,
                Restaurants = f_Restaurants,
                Roads = f_Roads,
                ShortName = f_ShortName,
            };
        }
    }

    /// <summary>`CatalogQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CatalogQueryInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CatalogQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new CatalogQueryInput();
        }
    }

    /// <summary>`CatalogRoadArtifact` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CatalogRoadArtifact : IPackageRideModel
    {
        /// <summary>`available` alanı.</summary>
        public bool Available { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public string CityId { get; set; }

        /// <summary>`geometryPath` alanı.</summary>
        public string GeometryPath { get; set; }

        /// <summary>`hash` alanı.</summary>
        public string Hash { get; set; }

        /// <summary>`points` alanı.</summary>
        public int Points { get; set; }

        /// <summary>`schema` alanı.</summary>
        public int Schema { get; set; }

        /// <summary>`source` alanı.</summary>
        public string Source { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("available", PluginWire.WriteBool(codec, Available)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteString(codec, CityId, 0, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("geometryPath", PluginWire.WriteString(codec, GeometryPath, 0, 256, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("hash", PluginWire.WriteString(codec, Hash, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("points", PluginWire.WriteInt32(codec, Points, 0L, 1000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("schema", PluginWire.WriteInt32(codec, Schema, 1L, 100L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("source", PluginWire.WriteString(codec, Source, 0, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CatalogRoadArtifact FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Available = PluginWire.ReadBool(reader.Require("available"));
            var f_CityId = PluginWire.ReadString(reader.Require("cityId"), 0, 32, 0);
            var f_GeometryPath = PluginWire.ReadString(reader.Require("geometryPath"), 0, 256, 0);
            var f_Hash = PluginWire.ReadString(reader.Require("hash"), 64, 64, 1);
            var f_Points = PluginWire.ReadInt32(reader.Require("points"), 0L, 1000000L);
            var f_Schema = PluginWire.ReadInt32(reader.Require("schema"), 1L, 100L);
            var f_Source = PluginWire.ReadString(reader.Require("source"), 0, 32, 0);
            reader.Finish();
            return new CatalogRoadArtifact
            {
                Available = f_Available,
                CityId = f_CityId,
                GeometryPath = f_GeometryPath,
                Hash = f_Hash,
                Points = f_Points,
                Schema = f_Schema,
                Source = f_Source,
            };
        }
    }

    /// <summary>`CatalogVehicle` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CatalogVehicle : IPackageRideModel
    {
        /// <summary>`accelerationCenti` alanı.</summary>
        public int AccelerationCenti { get; set; }

        /// <summary>`cargoBp` alanı.</summary>
        public int CargoBp { get; set; }

        /// <summary>`color` alanı.</summary>
        public string Color { get; set; }

        /// <summary>`contract` alanı.</summary>
        public CatalogVehicleContract Contract { get; set; }

        /// <summary>`gripCenti` alanı.</summary>
        public int GripCenti { get; set; }

        /// <summary>`icon` alanı.</summary>
        public string Icon { get; set; }

        /// <summary>`id` alanı.</summary>
        public string Id { get; set; }

        /// <summary>`image` alanı (isteğe bağlı; null = yok).</summary>
        public string Image { get; set; }

        /// <summary>`model` alanı (isteğe bağlı; null = yok).</summary>
        public string Model { get; set; }

        /// <summary>`name` alanı.</summary>
        public string Name { get; set; }

        /// <summary>`note` alanı.</summary>
        public string Note { get; set; }

        /// <summary>`passengers` alanı.</summary>
        public bool Passengers { get; set; }

        /// <summary>`price` alanı.</summary>
        public int Price { get; set; }

        /// <summary>`steeringMilli` alanı.</summary>
        public int SteeringMilli { get; set; }

        /// <summary>`topCentiKph` alanı.</summary>
        public int TopCentiKph { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("accelerationCenti", PluginWire.WriteInt32(codec, AccelerationCenti, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cargoBp", PluginWire.WriteInt32(codec, CargoBp, 0L, 100000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("color", PluginWire.WriteString(codec, Color, 0, 16, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contract", PluginWire.WriteModel(codec, Contract)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("gripCenti", PluginWire.WriteInt32(codec, GripCenti, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("icon", PluginWire.WriteString(codec, Icon, 0, 8, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("id", PluginWire.WriteString(codec, Id, 0, 32, 0)));
            if (Image != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("image", PluginWire.WriteString(codec, Image, 0, 256, 0)));
            if (Model != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("model", PluginWire.WriteString(codec, Model, 0, 256, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("name", PluginWire.WriteString(codec, Name, 0, 96, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("note", PluginWire.WriteString(codec, Note, 0, 256, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("passengers", PluginWire.WriteBool(codec, Passengers)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("price", PluginWire.WriteInt32(codec, Price, 0L, 1000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("steeringMilli", PluginWire.WriteInt32(codec, SteeringMilli, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("topCentiKph", PluginWire.WriteInt32(codec, TopCentiKph, 0L, 10000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CatalogVehicle FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AccelerationCenti = PluginWire.ReadInt32(reader.Require("accelerationCenti"), 0L, 10000L);
            var f_CargoBp = PluginWire.ReadInt32(reader.Require("cargoBp"), 0L, 100000L);
            var f_Color = PluginWire.ReadString(reader.Require("color"), 0, 16, 0);
            var f_Contract = CatalogVehicleContract.FromJson(reader.Require("contract"));
            var f_GripCenti = PluginWire.ReadInt32(reader.Require("gripCenti"), 0L, 10000L);
            var f_Icon = PluginWire.ReadString(reader.Require("icon"), 0, 8, 0);
            var f_Id = PluginWire.ReadString(reader.Require("id"), 0, 32, 0);
            string f_Image = default;
            if (reader.TryTake("image", out var e24)) f_Image = PluginWire.ReadString(e24, 0, 256, 0);
            string f_Model = default;
            if (reader.TryTake("model", out var e25)) f_Model = PluginWire.ReadString(e25, 0, 256, 0);
            var f_Name = PluginWire.ReadString(reader.Require("name"), 0, 96, 0);
            var f_Note = PluginWire.ReadString(reader.Require("note"), 0, 256, 0);
            var f_Passengers = PluginWire.ReadBool(reader.Require("passengers"));
            var f_Price = PluginWire.ReadInt32(reader.Require("price"), 0L, 1000000L);
            var f_SteeringMilli = PluginWire.ReadInt32(reader.Require("steeringMilli"), 0L, 10000L);
            var f_TopCentiKph = PluginWire.ReadInt32(reader.Require("topCentiKph"), 0L, 10000L);
            reader.Finish();
            return new CatalogVehicle
            {
                AccelerationCenti = f_AccelerationCenti,
                CargoBp = f_CargoBp,
                Color = f_Color,
                Contract = f_Contract,
                GripCenti = f_GripCenti,
                Icon = f_Icon,
                Id = f_Id,
                Image = f_Image,
                Model = f_Model,
                Name = f_Name,
                Note = f_Note,
                Passengers = f_Passengers,
                Price = f_Price,
                SteeringMilli = f_SteeringMilli,
                TopCentiKph = f_TopCentiKph,
            };
        }
    }

    /// <summary>`CatalogVehicleContract` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CatalogVehicleContract : IPackageRideModel
    {
        /// <summary>`contracts` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> Contracts { get; set; }

        /// <summary>`durationMultiplierBp` alanı.</summary>
        public int DurationMultiplierBp { get; set; }

        /// <summary>`payoutMultiplierBp` alanı.</summary>
        public int PayoutMultiplierBp { get; set; }

        /// <summary>`price` alanı.</summary>
        public int Price { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contracts", PluginWire.WriteArray<string>(codec, Contracts, 0, 8, e26 => PluginWire.WriteString(codec, e26, 0, 32, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("durationMultiplierBp", PluginWire.WriteInt32(codec, DurationMultiplierBp, 0L, 100000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("payoutMultiplierBp", PluginWire.WriteInt32(codec, PayoutMultiplierBp, 0L, 100000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("price", PluginWire.WriteInt32(codec, Price, 0L, 1000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CatalogVehicleContract FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Contracts = PluginWire.ReadArray<string>(reader.Require("contracts"), 0, 8, e27 => PluginWire.ReadString(e27, 0, 32, 0));
            var f_DurationMultiplierBp = PluginWire.ReadInt32(reader.Require("durationMultiplierBp"), 0L, 100000L);
            var f_PayoutMultiplierBp = PluginWire.ReadInt32(reader.Require("payoutMultiplierBp"), 0L, 100000L);
            var f_Price = PluginWire.ReadInt32(reader.Require("price"), 0L, 1000000L);
            reader.Finish();
            return new CatalogVehicleContract
            {
                Contracts = f_Contracts,
                DurationMultiplierBp = f_DurationMultiplierBp,
                PayoutMultiplierBp = f_PayoutMultiplierBp,
                Price = f_Price,
            };
        }
    }

    /// <summary>`Challenge` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class Challenge : IPackageRideModel
    {
        /// <summary>`claimed` alanı.</summary>
        public bool Claimed { get; set; }

        /// <summary>`completed` alanı.</summary>
        public bool Completed { get; set; }

        /// <summary>`missionId` alanı.</summary>
        public MissionId MissionId { get; set; }

        /// <summary>`period` alanı.</summary>
        public MissionPeriod Period { get; set; }

        /// <summary>`periodEndsAtMs` alanı.</summary>
        public long PeriodEndsAtMs { get; set; }

        /// <summary>`periodStartDay` alanı.</summary>
        public long PeriodStartDay { get; set; }

        /// <summary>`progress` alanı.</summary>
        public long Progress { get; set; }

        /// <summary>`rewardMinor` alanı.</summary>
        public long RewardMinor { get; set; }

        /// <summary>`target` alanı.</summary>
        public long Target { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("claimed", PluginWire.WriteBool(codec, Claimed)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("completed", PluginWire.WriteBool(codec, Completed)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("missionId", PluginWire.WriteEnum<MissionId>(codec, MissionId, MissionIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("period", PluginWire.WriteEnum<MissionPeriod>(codec, Period, MissionPeriodWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("periodEndsAtMs", PluginWire.WriteInt64(codec, PeriodEndsAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("periodStartDay", PluginWire.WriteInt64(codec, PeriodStartDay, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("progress", PluginWire.WriteInt64(codec, Progress, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rewardMinor", PluginWire.WriteInt64(codec, RewardMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("target", PluginWire.WriteInt64(codec, Target, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static Challenge FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Claimed = PluginWire.ReadBool(reader.Require("claimed"));
            var f_Completed = PluginWire.ReadBool(reader.Require("completed"));
            var f_MissionId = PluginWire.ReadEnum<MissionId>(reader.Require("missionId"), MissionIdWire.TryParse);
            var f_Period = PluginWire.ReadEnum<MissionPeriod>(reader.Require("period"), MissionPeriodWire.TryParse);
            var f_PeriodEndsAtMs = PluginWire.ReadInt64(reader.Require("periodEndsAtMs"), 0L, long.MaxValue);
            var f_PeriodStartDay = PluginWire.ReadInt64(reader.Require("periodStartDay"), 0L, long.MaxValue);
            var f_Progress = PluginWire.ReadInt64(reader.Require("progress"), 0L, long.MaxValue);
            var f_RewardMinor = PluginWire.ReadInt64(reader.Require("rewardMinor"), 0L, long.MaxValue);
            var f_Target = PluginWire.ReadInt64(reader.Require("target"), 0L, long.MaxValue);
            reader.Finish();
            return new Challenge
            {
                Claimed = f_Claimed,
                Completed = f_Completed,
                MissionId = f_MissionId,
                Period = f_Period,
                PeriodEndsAtMs = f_PeriodEndsAtMs,
                PeriodStartDay = f_PeriodStartDay,
                Progress = f_Progress,
                RewardMinor = f_RewardMinor,
                Target = f_Target,
            };
        }
    }

    /// <summary>`ChallengeBoard` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class ChallengeBoard : IPackageRideModel
    {
        /// <summary>`challenges` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<Challenge> Challenges { get; set; }

        /// <summary>`serverNowMs` alanı.</summary>
        public long ServerNowMs { get; set; }

        /// <summary>`today` alanı.</summary>
        public ChallengeToday Today { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>`week` alanı.</summary>
        public ChallengeWeek Week { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("challenges", PluginWire.WriteArray<Challenge>(codec, Challenges, 4, 4, e28 => PluginWire.WriteModel(codec, e28))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seasonRevision", codec.String("package-ride.progression/v1")));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverNowMs", PluginWire.WriteInt64(codec, ServerNowMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("today", PluginWire.WriteModel(codec, Today)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("week", PluginWire.WriteModel(codec, Week)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static ChallengeBoard FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Challenges = PluginWire.ReadArray<Challenge>(reader.Require("challenges"), 4, 4, e29 => Challenge.FromJson(e29));
            reader.RequireTag("seasonRevision", "package-ride.progression/v1");
            var f_ServerNowMs = PluginWire.ReadInt64(reader.Require("serverNowMs"), 0L, long.MaxValue);
            var f_Today = ChallengeToday.FromJson(reader.Require("today"));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            var f_Week = ChallengeWeek.FromJson(reader.Require("week"));
            reader.Finish();
            return new ChallengeBoard
            {
                Challenges = f_Challenges,
                ServerNowMs = f_ServerNowMs,
                Today = f_Today,
                Version = f_Version,
                Week = f_Week,
            };
        }
    }

    /// <summary>`ChallengeBoardQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class ChallengeBoardQueryInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static ChallengeBoardQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new ChallengeBoardQueryInput();
        }
    }

    /// <summary>`ChallengeToday` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class ChallengeToday : IPackageRideModel
    {
        /// <summary>`day` alanı.</summary>
        public long Day { get; set; }

        /// <summary>`onTimeTrips` alanı.</summary>
        public long OnTimeTrips { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteInt64(codec, Day, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("onTimeTrips", PluginWire.WriteInt64(codec, OnTimeTrips, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static ChallengeToday FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Day = PluginWire.ReadInt64(reader.Require("day"), 0L, long.MaxValue);
            var f_OnTimeTrips = PluginWire.ReadInt64(reader.Require("onTimeTrips"), 0L, long.MaxValue);
            reader.Finish();
            return new ChallengeToday
            {
                Day = f_Day,
                OnTimeTrips = f_OnTimeTrips,
            };
        }
    }

    /// <summary>`ChallengeWeek` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class ChallengeWeek : IPackageRideModel
    {
        /// <summary>`bestStreak` alanı.</summary>
        public long BestStreak { get; set; }

        /// <summary>`earningsCents` alanı.</summary>
        public long EarningsCents { get; set; }

        /// <summary>`endsAtMs` alanı.</summary>
        public long EndsAtMs { get; set; }

        /// <summary>`onTimeTrips` alanı.</summary>
        public long OnTimeTrips { get; set; }

        /// <summary>`startDay` alanı.</summary>
        public long StartDay { get; set; }

        /// <summary>`trips` alanı.</summary>
        public long Trips { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bestStreak", PluginWire.WriteInt64(codec, BestStreak, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("earningsCents", PluginWire.WriteInt64(codec, EarningsCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("endsAtMs", PluginWire.WriteInt64(codec, EndsAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("onTimeTrips", PluginWire.WriteInt64(codec, OnTimeTrips, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("startDay", PluginWire.WriteInt64(codec, StartDay, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("trips", PluginWire.WriteInt64(codec, Trips, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static ChallengeWeek FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BestStreak = PluginWire.ReadInt64(reader.Require("bestStreak"), 0L, long.MaxValue);
            var f_EarningsCents = PluginWire.ReadInt64(reader.Require("earningsCents"), 0L, long.MaxValue);
            var f_EndsAtMs = PluginWire.ReadInt64(reader.Require("endsAtMs"), 0L, long.MaxValue);
            var f_OnTimeTrips = PluginWire.ReadInt64(reader.Require("onTimeTrips"), 0L, long.MaxValue);
            var f_StartDay = PluginWire.ReadInt64(reader.Require("startDay"), 0L, long.MaxValue);
            var f_Trips = PluginWire.ReadInt64(reader.Require("trips"), 0L, long.MaxValue);
            reader.Finish();
            return new ChallengeWeek
            {
                BestStreak = f_BestStreak,
                EarningsCents = f_EarningsCents,
                EndsAtMs = f_EndsAtMs,
                OnTimeTrips = f_OnTimeTrips,
                StartDay = f_StartDay,
                Trips = f_Trips,
            };
        }
    }

    /// <summary>`CityCensus` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityCensus : IPackageRideModel
    {
        /// <summary>`cities` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<CityCensusEntry> Cities { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cities", PluginWire.WriteArray<CityCensusEntry>(codec, Cities, 3, 3, e30 => PluginWire.WriteModel(codec, e30))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityCensus FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Cities = PluginWire.ReadArray<CityCensusEntry>(reader.Require("cities"), 3, 3, e31 => CityCensusEntry.FromJson(e31));
            reader.Finish();
            return new CityCensus
            {
                Cities = f_Cities,
            };
        }
    }

    /// <summary>`CityCensusEntry` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityCensusEntry : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public CityCensusEntryCityId CityId { get; set; }

        /// <summary>`population` alanı.</summary>
        public int Population { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<CityCensusEntryCityId>(codec, CityId, CityCensusEntryCityIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("population", PluginWire.WriteInt32(codec, Population, 0L, 10000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityCensusEntry FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<CityCensusEntryCityId>(reader.Require("cityId"), CityCensusEntryCityIdWire.TryParse);
            var f_Population = PluginWire.ReadInt32(reader.Require("population"), 0L, 10000L);
            reader.Finish();
            return new CityCensusEntry
            {
                CityId = f_CityId,
                Population = f_Population,
            };
        }
    }

    /// <summary>`CityCensusQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityCensusQueryInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityCensusQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new CityCensusQueryInput();
        }
    }

    /// <summary>`CityRoster` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityRoster : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public CityRosterCityId CityId { get; set; }

        /// <summary>`drivers` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<CityRosterDriver> Drivers { get; set; }

        /// <summary>`ready` alanı.</summary>
        public bool Ready { get; set; }

        /// <summary>`serverNowMs` alanı.</summary>
        public long ServerNowMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<CityRosterCityId>(codec, CityId, CityRosterCityIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("drivers", PluginWire.WriteArray<CityRosterDriver>(codec, Drivers, 0, 48, e32 => PluginWire.WriteModel(codec, e32))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ready", PluginWire.WriteBool(codec, Ready)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverNowMs", PluginWire.WriteInt64(codec, ServerNowMs, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityRoster FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<CityRosterCityId>(reader.Require("cityId"), CityRosterCityIdWire.TryParse);
            var f_Drivers = PluginWire.ReadArray<CityRosterDriver>(reader.Require("drivers"), 0, 48, e33 => CityRosterDriver.FromJson(e33));
            var f_Ready = PluginWire.ReadBool(reader.Require("ready"));
            var f_ServerNowMs = PluginWire.ReadInt64(reader.Require("serverNowMs"), 0L, long.MaxValue);
            reader.Finish();
            return new CityRoster
            {
                CityId = f_CityId,
                Drivers = f_Drivers,
                Ready = f_Ready,
                ServerNowMs = f_ServerNowMs,
            };
        }
    }

    /// <summary>`CityRosterDriver` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityRosterDriver : IPackageRideModel
    {
        /// <summary>`displayName` alanı.</summary>
        public string DisplayName { get; set; }

        /// <summary>`playerId` alanı.</summary>
        public global::System.Guid PlayerId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("displayName", PluginWire.WriteString(codec, DisplayName, 1, 24, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("playerId", PluginWire.WriteUuid(codec, PlayerId)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityRosterDriver FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_DisplayName = PluginWire.ReadString(reader.Require("displayName"), 1, 24, 0);
            var f_PlayerId = PluginWire.ReadUuid(reader.Require("playerId"));
            reader.Finish();
            return new CityRosterDriver
            {
                DisplayName = f_DisplayName,
                PlayerId = f_PlayerId,
            };
        }
    }

    /// <summary>`CityRosterQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityRosterQueryInput : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public CityRosterQueryInputCityId CityId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<CityRosterQueryInputCityId>(codec, CityId, CityRosterQueryInputCityIdWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityRosterQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<CityRosterQueryInputCityId>(reader.Require("cityId"), CityRosterQueryInputCityIdWire.TryParse);
            reader.Finish();
            return new CityRosterQueryInput
            {
                CityId = f_CityId,
            };
        }
    }

    /// <summary>`CityStandings` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityStandings : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public CityStandingsCityId CityId { get; set; }

        /// <summary>`day` alanı.</summary>
        public long Day { get; set; }

        /// <summary>`entries` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<StandingEntry> Entries { get; set; }

        /// <summary>`population` alanı.</summary>
        public int Population { get; set; }

        /// <summary>`truncated` alanı.</summary>
        public bool Truncated { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<CityStandingsCityId>(codec, CityId, CityStandingsCityIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteInt64(codec, Day, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("entries", PluginWire.WriteArray<StandingEntry>(codec, Entries, 0, 48, e34 => PluginWire.WriteModel(codec, e34))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("population", PluginWire.WriteInt32(codec, Population, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("truncated", PluginWire.WriteBool(codec, Truncated)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityStandings FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<CityStandingsCityId>(reader.Require("cityId"), CityStandingsCityIdWire.TryParse);
            var f_Day = PluginWire.ReadInt64(reader.Require("day"), 0L, long.MaxValue);
            var f_Entries = PluginWire.ReadArray<StandingEntry>(reader.Require("entries"), 0, 48, e35 => StandingEntry.FromJson(e35));
            var f_Population = PluginWire.ReadInt32(reader.Require("population"), 0L, 10000L);
            var f_Truncated = PluginWire.ReadBool(reader.Require("truncated"));
            reader.Finish();
            return new CityStandings
            {
                CityId = f_CityId,
                Day = f_Day,
                Entries = f_Entries,
                Population = f_Population,
                Truncated = f_Truncated,
            };
        }
    }

    /// <summary>`CityStandingsQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityStandingsQueryInput : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public CityStandingsQueryInputCityId CityId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<CityStandingsQueryInputCityId>(codec, CityId, CityStandingsQueryInputCityIdWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityStandingsQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<CityStandingsQueryInputCityId>(reader.Require("cityId"), CityStandingsQueryInputCityIdWire.TryParse);
            reader.Finish();
            return new CityStandingsQueryInput
            {
                CityId = f_CityId,
            };
        }
    }

    /// <summary>`CityWorld` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityWorld : IPackageRideModel
    {
        /// <summary>`chatSceneId` alanı.</summary>
        public global::System.Guid ChatSceneId { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public CityWorldCityId CityId { get; set; }

        /// <summary>`msUntilWeatherChange` alanı.</summary>
        public long MsUntilWeatherChange { get; set; }

        /// <summary>`presenceSceneId` alanı.</summary>
        public global::System.Guid PresenceSceneId { get; set; }

        /// <summary>`serverNowMs` alanı.</summary>
        public long ServerNowMs { get; set; }

        /// <summary>`trafficSha256` alanı.</summary>
        public string TrafficSha256 { get; set; }

        /// <summary>`walkerCount` alanı.</summary>
        public int WalkerCount { get; set; }

        /// <summary>`walkerScheduleRevision` alanı.</summary>
        public int WalkerScheduleRevision { get; set; }

        /// <summary>`weather` alanı.</summary>
        public Weather Weather { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("chatSceneId", PluginWire.WriteUuid(codec, ChatSceneId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<CityWorldCityId>(codec, CityId, CityWorldCityIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("msUntilWeatherChange", PluginWire.WriteInt64(codec, MsUntilWeatherChange, 1L, 150000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("presenceSceneId", PluginWire.WriteUuid(codec, PresenceSceneId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverNowMs", PluginWire.WriteInt64(codec, ServerNowMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("trafficSha256", PluginWire.WriteString(codec, TrafficSha256, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walkerCount", PluginWire.WriteInt32(codec, WalkerCount, 1L, 242L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walkerScheduleRevision", PluginWire.WriteInt32(codec, WalkerScheduleRevision, 1L, 4L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("weather", PluginWire.WriteEnum<Weather>(codec, Weather, WeatherWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityWorld FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ChatSceneId = PluginWire.ReadUuid(reader.Require("chatSceneId"));
            var f_CityId = PluginWire.ReadEnum<CityWorldCityId>(reader.Require("cityId"), CityWorldCityIdWire.TryParse);
            var f_MsUntilWeatherChange = PluginWire.ReadInt64(reader.Require("msUntilWeatherChange"), 1L, 150000L);
            var f_PresenceSceneId = PluginWire.ReadUuid(reader.Require("presenceSceneId"));
            var f_ServerNowMs = PluginWire.ReadInt64(reader.Require("serverNowMs"), 0L, long.MaxValue);
            var f_TrafficSha256 = PluginWire.ReadString(reader.Require("trafficSha256"), 64, 64, 1);
            var f_WalkerCount = PluginWire.ReadInt32(reader.Require("walkerCount"), 1L, 242L);
            var f_WalkerScheduleRevision = PluginWire.ReadInt32(reader.Require("walkerScheduleRevision"), 1L, 4L);
            var f_Weather = PluginWire.ReadEnum<Weather>(reader.Require("weather"), WeatherWire.TryParse);
            reader.Finish();
            return new CityWorld
            {
                ChatSceneId = f_ChatSceneId,
                CityId = f_CityId,
                MsUntilWeatherChange = f_MsUntilWeatherChange,
                PresenceSceneId = f_PresenceSceneId,
                ServerNowMs = f_ServerNowMs,
                TrafficSha256 = f_TrafficSha256,
                WalkerCount = f_WalkerCount,
                WalkerScheduleRevision = f_WalkerScheduleRevision,
                Weather = f_Weather,
            };
        }
    }

    /// <summary>`CityWorldQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class CityWorldQueryInput : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public CityWorldQueryInputCityId CityId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<CityWorldQueryInputCityId>(codec, CityId, CityWorldQueryInputCityIdWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static CityWorldQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<CityWorldQueryInputCityId>(reader.Require("cityId"), CityWorldQueryInputCityIdWire.TryParse);
            reader.Finish();
            return new CityWorldQueryInput
            {
                CityId = f_CityId,
            };
        }
    }

    /// <summary>`DailyBoard` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DailyBoard : IPackageRideModel
    {
        /// <summary>`day` alanı.</summary>
        public long Day { get; set; }

        /// <summary>`entries` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<StandingEntry> Entries { get; set; }

        /// <summary>`freshnessMs` alanı.</summary>
        public long FreshnessMs { get; set; }

        /// <summary>`nextAfterPlayerId` alanı.</summary>
        public global::System.Guid? NextAfterPlayerId { get; set; }

        /// <summary>`projectionRevision` alanı.</summary>
        public string ProjectionRevision { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteInt64(codec, Day, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("entries", PluginWire.WriteArray<StandingEntry>(codec, Entries, 0, 50, e36 => PluginWire.WriteModel(codec, e36))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("freshnessMs", PluginWire.WriteInt64(codec, FreshnessMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nextAfterPlayerId", PluginWire.WriteNullableValue<global::System.Guid>(codec, NextAfterPlayerId, e37 => PluginWire.WriteUuid(codec, e37))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("projectionRevision", PluginWire.WriteString(codec, ProjectionRevision, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DailyBoard FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Day = PluginWire.ReadInt64(reader.Require("day"), 0L, long.MaxValue);
            var f_Entries = PluginWire.ReadArray<StandingEntry>(reader.Require("entries"), 0, 50, e38 => StandingEntry.FromJson(e38));
            var f_FreshnessMs = PluginWire.ReadInt64(reader.Require("freshnessMs"), 0L, long.MaxValue);
            var f_NextAfterPlayerId = PluginWire.ReadNullableValue<global::System.Guid>(reader.Require("nextAfterPlayerId"), e39 => PluginWire.ReadUuid(e39));
            var f_ProjectionRevision = PluginWire.ReadString(reader.Require("projectionRevision"), 1, 128, 0);
            reader.Finish();
            return new DailyBoard
            {
                Day = f_Day,
                Entries = f_Entries,
                FreshnessMs = f_FreshnessMs,
                NextAfterPlayerId = f_NextAfterPlayerId,
                ProjectionRevision = f_ProjectionRevision,
            };
        }
    }

    /// <summary>`DailyBoardQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DailyBoardQueryInput : IPackageRideModel
    {
        /// <summary>`afterPlayerId` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Guid? AfterPlayerId { get; set; }

        /// <summary>`limit` alanı.</summary>
        public int Limit { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (AfterPlayerId.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("afterPlayerId", PluginWire.WriteUuid(codec, AfterPlayerId.Value)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("limit", PluginWire.WriteInt32(codec, Limit, 1L, 50L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DailyBoardQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            global::System.Guid? f_AfterPlayerId = default;
            if (reader.TryTake("afterPlayerId", out var e40)) f_AfterPlayerId = PluginWire.ReadNullableValue<global::System.Guid>(e40, e41 => PluginWire.ReadUuid(e41));
            var f_Limit = PluginWire.ReadInt32(reader.Require("limit"), 1L, 50L);
            reader.Finish();
            return new DailyBoardQueryInput
            {
                AfterPlayerId = f_AfterPlayerId,
                Limit = f_Limit,
            };
        }
    }

    /// <summary>`DailyStatsView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DailyStatsView : IPackageRideModel
    {
        /// <summary>`day` alanı.</summary>
        public long Day { get; set; }

        /// <summary>`earningsCents` alanı.</summary>
        public long EarningsCents { get; set; }

        /// <summary>`goalCents` alanı.</summary>
        public long GoalCents { get; set; }

        /// <summary>`tipsCents` alanı.</summary>
        public long TipsCents { get; set; }

        /// <summary>`trips` alanı.</summary>
        public long Trips { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteInt64(codec, Day, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("earningsCents", PluginWire.WriteInt64(codec, EarningsCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("goalCents", PluginWire.WriteInt64(codec, GoalCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tipsCents", PluginWire.WriteInt64(codec, TipsCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("trips", PluginWire.WriteInt64(codec, Trips, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DailyStatsView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Day = PluginWire.ReadInt64(reader.Require("day"), 0L, long.MaxValue);
            var f_EarningsCents = PluginWire.ReadInt64(reader.Require("earningsCents"), 0L, long.MaxValue);
            var f_GoalCents = PluginWire.ReadInt64(reader.Require("goalCents"), 0L, long.MaxValue);
            var f_TipsCents = PluginWire.ReadInt64(reader.Require("tipsCents"), 0L, long.MaxValue);
            var f_Trips = PluginWire.ReadInt64(reader.Require("trips"), 0L, long.MaxValue);
            reader.Finish();
            return new DailyStatsView
            {
                Day = f_Day,
                EarningsCents = f_EarningsCents,
                GoalCents = f_GoalCents,
                TipsCents = f_TipsCents,
                Trips = f_Trips,
            };
        }
    }

    /// <summary>`DeliveryAcceptInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryAcceptInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`tripId` alanı.</summary>
        public string TripId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripId", PluginWire.WriteString(codec, TripId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryAcceptInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_TripId = PluginWire.ReadString(reader.Require("tripId"), 1, 128, 0);
            reader.Finish();
            return new DeliveryAcceptInput
            {
                ExpectedVersion = f_ExpectedVersion,
                TripId = f_TripId,
            };
        }
    }

    /// <summary>`DeliveryCancelInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryCancelInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`tripId` alanı.</summary>
        public string TripId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripId", PluginWire.WriteString(codec, TripId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryCancelInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_TripId = PluginWire.ReadString(reader.Require("tripId"), 1, 128, 0);
            reader.Finish();
            return new DeliveryCancelInput
            {
                ExpectedVersion = f_ExpectedVersion,
                TripId = f_TripId,
            };
        }
    }

    /// <summary>`DeliveryCompleteInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryCompleteInput : IPackageRideModel
    {
        /// <summary>`arrivalXMm` alanı.</summary>
        public long ArrivalXMm { get; set; }

        /// <summary>`arrivalZMm` alanı.</summary>
        public long ArrivalZMm { get; set; }

        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`proofId` alanı.</summary>
        public global::System.Guid ProofId { get; set; }

        /// <summary>`tripId` alanı.</summary>
        public string TripId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("arrivalXMm", PluginWire.WriteInt64(codec, ArrivalXMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("arrivalZMm", PluginWire.WriteInt64(codec, ArrivalZMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("proofId", PluginWire.WriteUuid(codec, ProofId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripId", PluginWire.WriteString(codec, TripId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryCompleteInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ArrivalXMm = PluginWire.ReadInt64(reader.Require("arrivalXMm"), -1000000000L, 1000000000L);
            var f_ArrivalZMm = PluginWire.ReadInt64(reader.Require("arrivalZMm"), -1000000000L, 1000000000L);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_ProofId = PluginWire.ReadUuid(reader.Require("proofId"));
            var f_TripId = PluginWire.ReadString(reader.Require("tripId"), 1, 128, 0);
            reader.Finish();
            return new DeliveryCompleteInput
            {
                ArrivalXMm = f_ArrivalXMm,
                ArrivalZMm = f_ArrivalZMm,
                ExpectedVersion = f_ExpectedVersion,
                ProofId = f_ProofId,
                TripId = f_TripId,
            };
        }
    }

    /// <summary>`DeliveryOfferInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryOfferInput : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public string CityId { get; set; }

        /// <summary>`dropoffXMm` alanı (isteğe bağlı; null = yok).</summary>
        public long? DropoffXMm { get; set; }

        /// <summary>`dropoffZMm` alanı (isteğe bağlı; null = yok).</summary>
        public long? DropoffZMm { get; set; }

        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`originXMm` alanı.</summary>
        public long OriginXMm { get; set; }

        /// <summary>`originZMm` alanı.</summary>
        public long OriginZMm { get; set; }

        /// <summary>`pickupXMm` alanı (isteğe bağlı; null = yok).</summary>
        public long? PickupXMm { get; set; }

        /// <summary>`pickupZMm` alanı (isteğe bağlı; null = yok).</summary>
        public long? PickupZMm { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteString(codec, CityId, 1, 128, 0)));
            if (DropoffXMm.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dropoffXMm", PluginWire.WriteInt64(codec, DropoffXMm.Value, -1000000000L, 1000000000L)));
            if (DropoffZMm.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dropoffZMm", PluginWire.WriteInt64(codec, DropoffZMm.Value, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("originXMm", PluginWire.WriteInt64(codec, OriginXMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("originZMm", PluginWire.WriteInt64(codec, OriginZMm, -1000000000L, 1000000000L)));
            if (PickupXMm.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pickupXMm", PluginWire.WriteInt64(codec, PickupXMm.Value, -1000000000L, 1000000000L)));
            if (PickupZMm.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pickupZMm", PluginWire.WriteInt64(codec, PickupZMm.Value, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryOfferInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadString(reader.Require("cityId"), 1, 128, 0);
            long? f_DropoffXMm = default;
            if (reader.TryTake("dropoffXMm", out var e42)) f_DropoffXMm = PluginWire.ReadInt64(e42, -1000000000L, 1000000000L);
            long? f_DropoffZMm = default;
            if (reader.TryTake("dropoffZMm", out var e43)) f_DropoffZMm = PluginWire.ReadInt64(e43, -1000000000L, 1000000000L);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_OriginXMm = PluginWire.ReadInt64(reader.Require("originXMm"), -1000000000L, 1000000000L);
            var f_OriginZMm = PluginWire.ReadInt64(reader.Require("originZMm"), -1000000000L, 1000000000L);
            long? f_PickupXMm = default;
            if (reader.TryTake("pickupXMm", out var e44)) f_PickupXMm = PluginWire.ReadInt64(e44, -1000000000L, 1000000000L);
            long? f_PickupZMm = default;
            if (reader.TryTake("pickupZMm", out var e45)) f_PickupZMm = PluginWire.ReadInt64(e45, -1000000000L, 1000000000L);
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 1, 128, 0);
            reader.Finish();
            return new DeliveryOfferInput
            {
                CityId = f_CityId,
                DropoffXMm = f_DropoffXMm,
                DropoffZMm = f_DropoffZMm,
                ExpectedVersion = f_ExpectedVersion,
                OriginXMm = f_OriginXMm,
                OriginZMm = f_OriginZMm,
                PickupXMm = f_PickupXMm,
                PickupZMm = f_PickupZMm,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`DeliveryPenaltyInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryPenaltyInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`reason` alanı.</summary>
        public DeliveryPenaltyReason Reason { get; set; }

        /// <summary>`tripId` alanı.</summary>
        public string TripId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("reason", PluginWire.WriteEnum<DeliveryPenaltyReason>(codec, Reason, DeliveryPenaltyReasonWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripId", PluginWire.WriteString(codec, TripId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryPenaltyInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_Reason = PluginWire.ReadEnum<DeliveryPenaltyReason>(reader.Require("reason"), DeliveryPenaltyReasonWire.TryParse);
            var f_TripId = PluginWire.ReadString(reader.Require("tripId"), 1, 128, 0);
            reader.Finish();
            return new DeliveryPenaltyInput
            {
                ExpectedVersion = f_ExpectedVersion,
                Reason = f_Reason,
                TripId = f_TripId,
            };
        }
    }

    /// <summary>`DeliveryPoint` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryPoint : IPackageRideModel
    {
        /// <summary>`xMm` alanı.</summary>
        public long XMm { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public long ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm, -1000000000L, 1000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryPoint FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_XMm = PluginWire.ReadInt64(reader.Require("xMm"), -1000000000L, 1000000000L);
            var f_ZMm = PluginWire.ReadInt64(reader.Require("zMm"), -1000000000L, 1000000000L);
            reader.Finish();
            return new DeliveryPoint
            {
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`DeliveryRoute` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryRoute : IPackageRideModel
    {
        /// <summary>`distanceM` alanı.</summary>
        public long DistanceM { get; set; }

        /// <summary>`dropoff` alanı.</summary>
        public DeliveryPoint Dropoff { get; set; }

        /// <summary>`jobDistanceM` alanı.</summary>
        public long JobDistanceM { get; set; }

        /// <summary>`pickup` alanı.</summary>
        public DeliveryPoint Pickup { get; set; }

        /// <summary>`pickupDistanceM` alanı.</summary>
        public long PickupDistanceM { get; set; }

        /// <summary>`routeHash` alanı.</summary>
        public string RouteHash { get; set; }

        /// <summary>`routeVersion` alanı.</summary>
        public int RouteVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("distanceM", PluginWire.WriteInt64(codec, DistanceM, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dropoff", PluginWire.WriteModel(codec, Dropoff)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("jobDistanceM", PluginWire.WriteInt64(codec, JobDistanceM, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pickup", PluginWire.WriteModel(codec, Pickup)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pickupDistanceM", PluginWire.WriteInt64(codec, PickupDistanceM, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("routeHash", PluginWire.WriteString(codec, RouteHash, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("routeVersion", PluginWire.WriteInt32(codec, RouteVersion, 1L, 1000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryRoute FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_DistanceM = PluginWire.ReadInt64(reader.Require("distanceM"), 0L, long.MaxValue);
            var f_Dropoff = DeliveryPoint.FromJson(reader.Require("dropoff"));
            var f_JobDistanceM = PluginWire.ReadInt64(reader.Require("jobDistanceM"), 0L, long.MaxValue);
            var f_Pickup = DeliveryPoint.FromJson(reader.Require("pickup"));
            var f_PickupDistanceM = PluginWire.ReadInt64(reader.Require("pickupDistanceM"), 0L, long.MaxValue);
            var f_RouteHash = PluginWire.ReadString(reader.Require("routeHash"), 64, 64, 1);
            var f_RouteVersion = PluginWire.ReadInt32(reader.Require("routeVersion"), 1L, 1000L);
            reader.Finish();
            return new DeliveryRoute
            {
                DistanceM = f_DistanceM,
                Dropoff = f_Dropoff,
                JobDistanceM = f_JobDistanceM,
                Pickup = f_Pickup,
                PickupDistanceM = f_PickupDistanceM,
                RouteHash = f_RouteHash,
                RouteVersion = f_RouteVersion,
            };
        }
    }

    /// <summary>`DeliverySettlement` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliverySettlement : IPackageRideModel
    {
        /// <summary>`cargoIntegrityBp` alanı.</summary>
        public long CargoIntegrityBp { get; set; }

        /// <summary>`distanceM` alanı.</summary>
        public long DistanceM { get; set; }

        /// <summary>`durationMs` alanı.</summary>
        public long DurationMs { get; set; }

        /// <summary>`ledgerCorrelationId` alanı.</summary>
        public string LedgerCorrelationId { get; set; }

        /// <summary>`onTime` alanı.</summary>
        public bool OnTime { get; set; }

        /// <summary>`payoutMinor` alanı.</summary>
        public long PayoutMinor { get; set; }

        /// <summary>`policyRevision` alanı.</summary>
        public string PolicyRevision { get; set; }

        /// <summary>`qualityBp` alanı.</summary>
        public long QualityBp { get; set; }

        /// <summary>`routeHash` alanı.</summary>
        public string RouteHash { get; set; }

        /// <summary>`settlementEventId` alanı.</summary>
        public string SettlementEventId { get; set; }

        /// <summary>`tipMinor` alanı.</summary>
        public long TipMinor { get; set; }

        /// <summary>`walletTransactionId` alanı.</summary>
        public string WalletTransactionId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cargoIntegrityBp", PluginWire.WriteInt64(codec, CargoIntegrityBp, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("distanceM", PluginWire.WriteInt64(codec, DistanceM, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("durationMs", PluginWire.WriteInt64(codec, DurationMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ledgerCorrelationId", PluginWire.WriteString(codec, LedgerCorrelationId, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("onTime", PluginWire.WriteBool(codec, OnTime)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("payoutMinor", PluginWire.WriteInt64(codec, PayoutMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("policyRevision", PluginWire.WriteString(codec, PolicyRevision, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("qualityBp", PluginWire.WriteInt64(codec, QualityBp, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("routeHash", PluginWire.WriteString(codec, RouteHash, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("settlementEventId", PluginWire.WriteString(codec, SettlementEventId, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tipMinor", PluginWire.WriteInt64(codec, TipMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletTransactionId", PluginWire.WriteString(codec, WalletTransactionId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliverySettlement FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CargoIntegrityBp = PluginWire.ReadInt64(reader.Require("cargoIntegrityBp"), 0L, long.MaxValue);
            var f_DistanceM = PluginWire.ReadInt64(reader.Require("distanceM"), 0L, long.MaxValue);
            var f_DurationMs = PluginWire.ReadInt64(reader.Require("durationMs"), 0L, long.MaxValue);
            var f_LedgerCorrelationId = PluginWire.ReadString(reader.Require("ledgerCorrelationId"), 1, 128, 0);
            var f_OnTime = PluginWire.ReadBool(reader.Require("onTime"));
            var f_PayoutMinor = PluginWire.ReadInt64(reader.Require("payoutMinor"), 0L, long.MaxValue);
            var f_PolicyRevision = PluginWire.ReadString(reader.Require("policyRevision"), 1, 128, 0);
            var f_QualityBp = PluginWire.ReadInt64(reader.Require("qualityBp"), 0L, long.MaxValue);
            var f_RouteHash = PluginWire.ReadString(reader.Require("routeHash"), 64, 64, 1);
            var f_SettlementEventId = PluginWire.ReadString(reader.Require("settlementEventId"), 1, 128, 0);
            var f_TipMinor = PluginWire.ReadInt64(reader.Require("tipMinor"), 0L, long.MaxValue);
            var f_WalletTransactionId = PluginWire.ReadString(reader.Require("walletTransactionId"), 1, 128, 0);
            reader.Finish();
            return new DeliverySettlement
            {
                CargoIntegrityBp = f_CargoIntegrityBp,
                DistanceM = f_DistanceM,
                DurationMs = f_DurationMs,
                LedgerCorrelationId = f_LedgerCorrelationId,
                OnTime = f_OnTime,
                PayoutMinor = f_PayoutMinor,
                PolicyRevision = f_PolicyRevision,
                QualityBp = f_QualityBp,
                RouteHash = f_RouteHash,
                SettlementEventId = f_SettlementEventId,
                TipMinor = f_TipMinor,
                WalletTransactionId = f_WalletTransactionId,
            };
        }
    }

    /// <summary>`DeliveryStartInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryStartInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`tripId` alanı.</summary>
        public string TripId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripId", PluginWire.WriteString(codec, TripId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryStartInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_TripId = PluginWire.ReadString(reader.Require("tripId"), 1, 128, 0);
            reader.Finish();
            return new DeliveryStartInput
            {
                ExpectedVersion = f_ExpectedVersion,
                TripId = f_TripId,
            };
        }
    }

    /// <summary>`DeliveryTripMutationOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryTripMutationOutput : IPackageRideModel
    {
        /// <summary>`nextOfferReadyMs` alanı.</summary>
        public long? NextOfferReadyMs { get; set; }

        /// <summary>`penaltyPoints` alanı.</summary>
        public long? PenaltyPoints { get; set; }

        /// <summary>`settlement` alanı.</summary>
        public DeliverySettlement Settlement { get; set; }

        /// <summary>`status` alanı.</summary>
        public DeliveryTripStatus Status { get; set; }

        /// <summary>`trip` alanı.</summary>
        public DeliveryTripView Trip { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nextOfferReadyMs", PluginWire.WriteNullableValue<long>(codec, NextOfferReadyMs, e46 => PluginWire.WriteInt64(codec, e46, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("penaltyPoints", PluginWire.WriteNullableValue<long>(codec, PenaltyPoints, e47 => PluginWire.WriteInt64(codec, e47, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("settlement", PluginWire.WriteNullableRef<DeliverySettlement>(codec, Settlement, e48 => PluginWire.WriteModel(codec, e48))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("status", PluginWire.WriteEnum<DeliveryTripStatus>(codec, Status, DeliveryTripStatusWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("trip", PluginWire.WriteModel(codec, Trip)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryTripMutationOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_NextOfferReadyMs = PluginWire.ReadNullableValue<long>(reader.Require("nextOfferReadyMs"), e49 => PluginWire.ReadInt64(e49, long.MinValue, long.MaxValue));
            var f_PenaltyPoints = PluginWire.ReadNullableValue<long>(reader.Require("penaltyPoints"), e50 => PluginWire.ReadInt64(e50, long.MinValue, long.MaxValue));
            var f_Settlement = PluginWire.ReadNullableRef<DeliverySettlement>(reader.Require("settlement"), e51 => DeliverySettlement.FromJson(e51));
            var f_Status = PluginWire.ReadEnum<DeliveryTripStatus>(reader.Require("status"), DeliveryTripStatusWire.TryParse);
            var f_Trip = DeliveryTripView.FromJson(reader.Require("trip"));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new DeliveryTripMutationOutput
            {
                NextOfferReadyMs = f_NextOfferReadyMs,
                PenaltyPoints = f_PenaltyPoints,
                Settlement = f_Settlement,
                Status = f_Status,
                Trip = f_Trip,
                Version = f_Version,
            };
        }
    }

    /// <summary>`DeliveryTripQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryTripQueryInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryTripQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new DeliveryTripQueryInput();
        }
    }

    /// <summary>`DeliveryTripQueryOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryTripQueryOutput : IPackageRideModel
    {
        /// <summary>`active` alanı.</summary>
        public DeliveryTripView Active { get; set; }

        /// <summary>`serverNowMs` alanı.</summary>
        public long ServerNowMs { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("active", PluginWire.WriteNullableRef<DeliveryTripView>(codec, Active, e52 => PluginWire.WriteModel(codec, e52))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverNowMs", PluginWire.WriteInt64(codec, ServerNowMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryTripQueryOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Active = PluginWire.ReadNullableRef<DeliveryTripView>(reader.Require("active"), e53 => DeliveryTripView.FromJson(e53));
            var f_ServerNowMs = PluginWire.ReadInt64(reader.Require("serverNowMs"), 0L, long.MaxValue);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new DeliveryTripQueryOutput
            {
                Active = f_Active,
                ServerNowMs = f_ServerNowMs,
                Version = f_Version,
            };
        }
    }

    /// <summary>`DeliveryTripView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class DeliveryTripView : IPackageRideModel
    {
        /// <summary>`acceptedAtMs` alanı.</summary>
        public long? AcceptedAtMs { get; set; }

        /// <summary>`cargoIntegrityBp` alanı.</summary>
        public long? CargoIntegrityBp { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public string CityId { get; set; }

        /// <summary>`completionReadyAtMs` alanı.</summary>
        public long? CompletionReadyAtMs { get; set; }

        /// <summary>`deadlineAtMs` alanı.</summary>
        public long? DeadlineAtMs { get; set; }

        /// <summary>`durationMs` alanı.</summary>
        public long? DurationMs { get; set; }

        /// <summary>`expiresAtMs` alanı.</summary>
        public long ExpiresAtMs { get; set; }

        /// <summary>`item` alanı.</summary>
        public string Item { get; set; }

        /// <summary>`kind` alanı.</summary>
        public DeliveryKind Kind { get; set; }

        /// <summary>`offerId` alanı.</summary>
        public string OfferId { get; set; }

        /// <summary>`offeredAtMs` alanı.</summary>
        public long OfferedAtMs { get; set; }

        /// <summary>`penaltyPoints` alanı.</summary>
        public long? PenaltyPoints { get; set; }

        /// <summary>`qualityBp` alanı.</summary>
        public long? QualityBp { get; set; }

        /// <summary>`quoteCents` alanı.</summary>
        public long QuoteCents { get; set; }

        /// <summary>`route` alanı.</summary>
        public DeliveryRoute Route { get; set; }

        /// <summary>`startedAtMs` alanı.</summary>
        public long? StartedAtMs { get; set; }

        /// <summary>`status` alanı.</summary>
        public DeliveryTripStatus Status { get; set; }

        /// <summary>`surgeBp` alanı.</summary>
        public long? SurgeBp { get; set; }

        /// <summary>`timeEvent` alanı.</summary>
        public DeliveryTimeEvent? TimeEvent { get; set; }

        /// <summary>`tripId` alanı.</summary>
        public string TripId { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>`venue` alanı.</summary>
        public string Venue { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("acceptedAtMs", PluginWire.WriteNullableValue<long>(codec, AcceptedAtMs, e54 => PluginWire.WriteInt64(codec, e54, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cargoIntegrityBp", PluginWire.WriteNullableValue<long>(codec, CargoIntegrityBp, e55 => PluginWire.WriteInt64(codec, e55, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteString(codec, CityId, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("completionReadyAtMs", PluginWire.WriteNullableValue<long>(codec, CompletionReadyAtMs, e56 => PluginWire.WriteInt64(codec, e56, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("deadlineAtMs", PluginWire.WriteNullableValue<long>(codec, DeadlineAtMs, e57 => PluginWire.WriteInt64(codec, e57, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("durationMs", PluginWire.WriteNullableValue<long>(codec, DurationMs, e58 => PluginWire.WriteInt64(codec, e58, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expiresAtMs", PluginWire.WriteInt64(codec, ExpiresAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("item", PluginWire.WriteString(codec, Item, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<DeliveryKind>(codec, Kind, DeliveryKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("offerId", PluginWire.WriteString(codec, OfferId, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("offeredAtMs", PluginWire.WriteInt64(codec, OfferedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("penaltyPoints", PluginWire.WriteNullableValue<long>(codec, PenaltyPoints, e59 => PluginWire.WriteInt64(codec, e59, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("qualityBp", PluginWire.WriteNullableValue<long>(codec, QualityBp, e60 => PluginWire.WriteInt64(codec, e60, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("quoteCents", PluginWire.WriteInt64(codec, QuoteCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("route", PluginWire.WriteModel(codec, Route)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("startedAtMs", PluginWire.WriteNullableValue<long>(codec, StartedAtMs, e61 => PluginWire.WriteInt64(codec, e61, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("status", PluginWire.WriteEnum<DeliveryTripStatus>(codec, Status, DeliveryTripStatusWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("surgeBp", PluginWire.WriteNullableValue<long>(codec, SurgeBp, e62 => PluginWire.WriteInt64(codec, e62, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("timeEvent", PluginWire.WriteNullableValue<DeliveryTimeEvent>(codec, TimeEvent, e63 => PluginWire.WriteEnum<DeliveryTimeEvent>(codec, e63, DeliveryTimeEventWire.ToWire))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripId", PluginWire.WriteString(codec, TripId, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("venue", PluginWire.WriteString(codec, Venue, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static DeliveryTripView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AcceptedAtMs = PluginWire.ReadNullableValue<long>(reader.Require("acceptedAtMs"), e64 => PluginWire.ReadInt64(e64, long.MinValue, long.MaxValue));
            var f_CargoIntegrityBp = PluginWire.ReadNullableValue<long>(reader.Require("cargoIntegrityBp"), e65 => PluginWire.ReadInt64(e65, long.MinValue, long.MaxValue));
            var f_CityId = PluginWire.ReadString(reader.Require("cityId"), 1, 128, 0);
            var f_CompletionReadyAtMs = PluginWire.ReadNullableValue<long>(reader.Require("completionReadyAtMs"), e66 => PluginWire.ReadInt64(e66, long.MinValue, long.MaxValue));
            var f_DeadlineAtMs = PluginWire.ReadNullableValue<long>(reader.Require("deadlineAtMs"), e67 => PluginWire.ReadInt64(e67, long.MinValue, long.MaxValue));
            var f_DurationMs = PluginWire.ReadNullableValue<long>(reader.Require("durationMs"), e68 => PluginWire.ReadInt64(e68, long.MinValue, long.MaxValue));
            var f_ExpiresAtMs = PluginWire.ReadInt64(reader.Require("expiresAtMs"), 0L, long.MaxValue);
            var f_Item = PluginWire.ReadString(reader.Require("item"), 1, 128, 0);
            var f_Kind = PluginWire.ReadEnum<DeliveryKind>(reader.Require("kind"), DeliveryKindWire.TryParse);
            var f_OfferId = PluginWire.ReadString(reader.Require("offerId"), 1, 128, 0);
            var f_OfferedAtMs = PluginWire.ReadInt64(reader.Require("offeredAtMs"), 0L, long.MaxValue);
            var f_PenaltyPoints = PluginWire.ReadNullableValue<long>(reader.Require("penaltyPoints"), e69 => PluginWire.ReadInt64(e69, long.MinValue, long.MaxValue));
            var f_QualityBp = PluginWire.ReadNullableValue<long>(reader.Require("qualityBp"), e70 => PluginWire.ReadInt64(e70, long.MinValue, long.MaxValue));
            var f_QuoteCents = PluginWire.ReadInt64(reader.Require("quoteCents"), 0L, long.MaxValue);
            var f_Route = DeliveryRoute.FromJson(reader.Require("route"));
            var f_StartedAtMs = PluginWire.ReadNullableValue<long>(reader.Require("startedAtMs"), e71 => PluginWire.ReadInt64(e71, long.MinValue, long.MaxValue));
            var f_Status = PluginWire.ReadEnum<DeliveryTripStatus>(reader.Require("status"), DeliveryTripStatusWire.TryParse);
            var f_SurgeBp = PluginWire.ReadNullableValue<long>(reader.Require("surgeBp"), e72 => PluginWire.ReadInt64(e72, long.MinValue, long.MaxValue));
            var f_TimeEvent = PluginWire.ReadNullableValue<DeliveryTimeEvent>(reader.Require("timeEvent"), e73 => PluginWire.ReadEnum<DeliveryTimeEvent>(e73, DeliveryTimeEventWire.TryParse));
            var f_TripId = PluginWire.ReadString(reader.Require("tripId"), 1, 128, 0);
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 1, 128, 0);
            var f_Venue = PluginWire.ReadString(reader.Require("venue"), 1, 128, 0);
            reader.Finish();
            return new DeliveryTripView
            {
                AcceptedAtMs = f_AcceptedAtMs,
                CargoIntegrityBp = f_CargoIntegrityBp,
                CityId = f_CityId,
                CompletionReadyAtMs = f_CompletionReadyAtMs,
                DeadlineAtMs = f_DeadlineAtMs,
                DurationMs = f_DurationMs,
                ExpiresAtMs = f_ExpiresAtMs,
                Item = f_Item,
                Kind = f_Kind,
                OfferId = f_OfferId,
                OfferedAtMs = f_OfferedAtMs,
                PenaltyPoints = f_PenaltyPoints,
                QualityBp = f_QualityBp,
                QuoteCents = f_QuoteCents,
                Route = f_Route,
                StartedAtMs = f_StartedAtMs,
                Status = f_Status,
                SurgeBp = f_SurgeBp,
                TimeEvent = f_TimeEvent,
                TripId = f_TripId,
                VehicleId = f_VehicleId,
                Venue = f_Venue,
            };
        }
    }

    /// <summary>`EarningsDayView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class EarningsDayView : IPackageRideModel
    {
        /// <summary>`cents` alanı.</summary>
        public long Cents { get; set; }

        /// <summary>`day` alanı.</summary>
        public long Day { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cents", PluginWire.WriteInt64(codec, Cents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteInt64(codec, Day, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static EarningsDayView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Cents = PluginWire.ReadInt64(reader.Require("cents"), 0L, long.MaxValue);
            var f_Day = PluginWire.ReadInt64(reader.Require("day"), 0L, long.MaxValue);
            reader.Finish();
            return new EarningsDayView
            {
                Cents = f_Cents,
                Day = f_Day,
            };
        }
    }

    /// <summary>`FleetGarageAssetView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class FleetGarageAssetView : IPackageRideModel
    {
        /// <summary>`assetId` alanı.</summary>
        public string AssetId { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public string CityId { get; set; }

        /// <summary>`contractId` alanı.</summary>
        public string ContractId { get; set; }

        /// <summary>`fuel` alanı.</summary>
        public long Fuel { get; set; }

        /// <summary>`level` alanı.</summary>
        public long Level { get; set; }

        /// <summary>`nextUpgradePriceMinor` alanı.</summary>
        public long? NextUpgradePriceMinor { get; set; }

        /// <summary>`nickname` alanı.</summary>
        public string Nickname { get; set; }

        /// <summary>`operatingCostMinor` alanı.</summary>
        public long OperatingCostMinor { get; set; }

        /// <summary>`payoutMinor` alanı.</summary>
        public long PayoutMinor { get; set; }

        /// <summary>`readyAtMs` alanı.</summary>
        public long? ReadyAtMs { get; set; }

        /// <summary>`resaleValueMinor` alanı.</summary>
        public long ResaleValueMinor { get; set; }

        /// <summary>`startedAtMs` alanı.</summary>
        public long? StartedAtMs { get; set; }

        /// <summary>`status` alanı.</summary>
        public FleetGarageAssetStatus Status { get; set; }

        /// <summary>`totalEarnedMinor` alanı.</summary>
        public long TotalEarnedMinor { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("assetId", PluginWire.WriteString(codec, AssetId, 0, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteString(codec, CityId, 0, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contractId", PluginWire.WriteNullableRef<string>(codec, ContractId, e74 => PluginWire.WriteString(codec, e74, 0, 32, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fuel", PluginWire.WriteInt64(codec, Fuel, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("level", PluginWire.WriteInt64(codec, Level, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nextUpgradePriceMinor", PluginWire.WriteNullableValue<long>(codec, NextUpgradePriceMinor, e75 => PluginWire.WriteInt64(codec, e75, 0L, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nickname", PluginWire.WriteString(codec, Nickname, 1, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("operatingCostMinor", PluginWire.WriteInt64(codec, OperatingCostMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("payoutMinor", PluginWire.WriteInt64(codec, PayoutMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("readyAtMs", PluginWire.WriteNullableValue<long>(codec, ReadyAtMs, e76 => PluginWire.WriteInt64(codec, e76, 0L, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("resaleValueMinor", PluginWire.WriteInt64(codec, ResaleValueMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("startedAtMs", PluginWire.WriteNullableValue<long>(codec, StartedAtMs, e77 => PluginWire.WriteInt64(codec, e77, 0L, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("status", PluginWire.WriteEnum<FleetGarageAssetStatus>(codec, Status, FleetGarageAssetStatusWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("totalEarnedMinor", PluginWire.WriteInt64(codec, TotalEarnedMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 0, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static FleetGarageAssetView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AssetId = PluginWire.ReadString(reader.Require("assetId"), 0, 128, 0);
            var f_CityId = PluginWire.ReadString(reader.Require("cityId"), 0, 32, 0);
            var f_ContractId = PluginWire.ReadNullableRef<string>(reader.Require("contractId"), e78 => PluginWire.ReadString(e78, 0, 32, 0));
            var f_Fuel = PluginWire.ReadInt64(reader.Require("fuel"), 0L, long.MaxValue);
            var f_Level = PluginWire.ReadInt64(reader.Require("level"), 0L, long.MaxValue);
            var f_NextUpgradePriceMinor = PluginWire.ReadNullableValue<long>(reader.Require("nextUpgradePriceMinor"), e79 => PluginWire.ReadInt64(e79, 0L, long.MaxValue));
            var f_Nickname = PluginWire.ReadString(reader.Require("nickname"), 1, 32, 0);
            var f_OperatingCostMinor = PluginWire.ReadInt64(reader.Require("operatingCostMinor"), 0L, long.MaxValue);
            var f_PayoutMinor = PluginWire.ReadInt64(reader.Require("payoutMinor"), 0L, long.MaxValue);
            var f_ReadyAtMs = PluginWire.ReadNullableValue<long>(reader.Require("readyAtMs"), e80 => PluginWire.ReadInt64(e80, 0L, long.MaxValue));
            var f_ResaleValueMinor = PluginWire.ReadInt64(reader.Require("resaleValueMinor"), 0L, long.MaxValue);
            var f_StartedAtMs = PluginWire.ReadNullableValue<long>(reader.Require("startedAtMs"), e81 => PluginWire.ReadInt64(e81, 0L, long.MaxValue));
            var f_Status = PluginWire.ReadEnum<FleetGarageAssetStatus>(reader.Require("status"), FleetGarageAssetStatusWire.TryParse);
            var f_TotalEarnedMinor = PluginWire.ReadInt64(reader.Require("totalEarnedMinor"), 0L, long.MaxValue);
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 0, 32, 0);
            reader.Finish();
            return new FleetGarageAssetView
            {
                AssetId = f_AssetId,
                CityId = f_CityId,
                ContractId = f_ContractId,
                Fuel = f_Fuel,
                Level = f_Level,
                NextUpgradePriceMinor = f_NextUpgradePriceMinor,
                Nickname = f_Nickname,
                OperatingCostMinor = f_OperatingCostMinor,
                PayoutMinor = f_PayoutMinor,
                ReadyAtMs = f_ReadyAtMs,
                ResaleValueMinor = f_ResaleValueMinor,
                StartedAtMs = f_StartedAtMs,
                Status = f_Status,
                TotalEarnedMinor = f_TotalEarnedMinor,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`FleetGarageContractView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class FleetGarageContractView : IPackageRideModel
    {
        /// <summary>`contractId` alanı.</summary>
        public string ContractId { get; set; }

        /// <summary>`durationMs` alanı.</summary>
        public long DurationMs { get; set; }

        /// <summary>`operatingCostMinor` alanı.</summary>
        public long OperatingCostMinor { get; set; }

        /// <summary>`payoutMinor` alanı.</summary>
        public long PayoutMinor { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contractId", PluginWire.WriteString(codec, ContractId, 0, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("durationMs", PluginWire.WriteInt64(codec, DurationMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("operatingCostMinor", PluginWire.WriteInt64(codec, OperatingCostMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("payoutMinor", PluginWire.WriteInt64(codec, PayoutMinor, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static FleetGarageContractView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ContractId = PluginWire.ReadString(reader.Require("contractId"), 0, 32, 0);
            var f_DurationMs = PluginWire.ReadInt64(reader.Require("durationMs"), 0L, long.MaxValue);
            var f_OperatingCostMinor = PluginWire.ReadInt64(reader.Require("operatingCostMinor"), 0L, long.MaxValue);
            var f_PayoutMinor = PluginWire.ReadInt64(reader.Require("payoutMinor"), 0L, long.MaxValue);
            reader.Finish();
            return new FleetGarageContractView
            {
                ContractId = f_ContractId,
                DurationMs = f_DurationMs,
                OperatingCostMinor = f_OperatingCostMinor,
                PayoutMinor = f_PayoutMinor,
            };
        }
    }

    /// <summary>`FleetGarageMutationInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class FleetGarageMutationInput : IPackageRideModel
    {
        /// <summary>`action` alanı.</summary>
        public FleetGarageAction Action { get; set; }

        /// <summary>`assetId` alanı (isteğe bağlı; null = yok).</summary>
        public string AssetId { get; set; }

        /// <summary>`cityId` alanı (isteğe bağlı; null = yok).</summary>
        public string CityId { get; set; }

        /// <summary>`contractId` alanı (isteğe bağlı; null = yok).</summary>
        public string ContractId { get; set; }

        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`horn` alanı (isteğe bağlı; null = yok).</summary>
        public FleetGarageHorn? Horn { get; set; }

        /// <summary>`nickname` alanı (isteğe bağlı; null = yok).</summary>
        public string Nickname { get; set; }

        /// <summary>`paint` alanı (isteğe bağlı; null = yok).</summary>
        public FleetGaragePaint? Paint { get; set; }

        /// <summary>`service` alanı (isteğe bağlı; null = yok).</summary>
        public GarageService? Service { get; set; }

        /// <summary>`upgradeId` alanı (isteğe bağlı; null = yok).</summary>
        public GarageUpgrade? UpgradeId { get; set; }

        /// <summary>`vehicleId` alanı (isteğe bağlı; null = yok).</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("action", PluginWire.WriteEnum<FleetGarageAction>(codec, Action, FleetGarageActionWire.ToWire)));
            if (AssetId != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("assetId", PluginWire.WriteString(codec, AssetId, 0, 128, 0)));
            if (CityId != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteString(codec, CityId, 0, 32, 0)));
            if (ContractId != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contractId", PluginWire.WriteString(codec, ContractId, 0, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            if (Horn.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("horn", PluginWire.WriteEnum<FleetGarageHorn>(codec, Horn.Value, FleetGarageHornWire.ToWire)));
            if (Nickname != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nickname", PluginWire.WriteString(codec, Nickname, 1, 32, 0)));
            if (Paint.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paint", PluginWire.WriteEnum<FleetGaragePaint>(codec, Paint.Value, FleetGaragePaintWire.ToWire)));
            if (Service.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("service", PluginWire.WriteEnum<GarageService>(codec, Service.Value, GarageServiceWire.ToWire)));
            if (UpgradeId.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("upgradeId", PluginWire.WriteEnum<GarageUpgrade>(codec, UpgradeId.Value, GarageUpgradeWire.ToWire)));
            if (VehicleId != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 0, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static FleetGarageMutationInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Action = PluginWire.ReadEnum<FleetGarageAction>(reader.Require("action"), FleetGarageActionWire.TryParse);
            string f_AssetId = default;
            if (reader.TryTake("assetId", out var e82)) f_AssetId = PluginWire.ReadNullableRef<string>(e82, e83 => PluginWire.ReadString(e83, 0, 128, 0));
            string f_CityId = default;
            if (reader.TryTake("cityId", out var e84)) f_CityId = PluginWire.ReadNullableRef<string>(e84, e85 => PluginWire.ReadString(e85, 0, 32, 0));
            string f_ContractId = default;
            if (reader.TryTake("contractId", out var e86)) f_ContractId = PluginWire.ReadNullableRef<string>(e86, e87 => PluginWire.ReadString(e87, 0, 32, 0));
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            FleetGarageHorn? f_Horn = default;
            if (reader.TryTake("horn", out var e88)) f_Horn = PluginWire.ReadNullableValue<FleetGarageHorn>(e88, e89 => PluginWire.ReadEnum<FleetGarageHorn>(e89, FleetGarageHornWire.TryParse));
            string f_Nickname = default;
            if (reader.TryTake("nickname", out var e90)) f_Nickname = PluginWire.ReadNullableRef<string>(e90, e91 => PluginWire.ReadString(e91, 1, 32, 0));
            FleetGaragePaint? f_Paint = default;
            if (reader.TryTake("paint", out var e92)) f_Paint = PluginWire.ReadNullableValue<FleetGaragePaint>(e92, e93 => PluginWire.ReadEnum<FleetGaragePaint>(e93, FleetGaragePaintWire.TryParse));
            GarageService? f_Service = default;
            if (reader.TryTake("service", out var e94)) f_Service = PluginWire.ReadNullableValue<GarageService>(e94, e95 => PluginWire.ReadEnum<GarageService>(e95, GarageServiceWire.TryParse));
            GarageUpgrade? f_UpgradeId = default;
            if (reader.TryTake("upgradeId", out var e96)) f_UpgradeId = PluginWire.ReadNullableValue<GarageUpgrade>(e96, e97 => PluginWire.ReadEnum<GarageUpgrade>(e97, GarageUpgradeWire.TryParse));
            string f_VehicleId = default;
            if (reader.TryTake("vehicleId", out var e98)) f_VehicleId = PluginWire.ReadNullableRef<string>(e98, e99 => PluginWire.ReadString(e99, 0, 32, 0));
            reader.Finish();
            return new FleetGarageMutationInput
            {
                Action = f_Action,
                AssetId = f_AssetId,
                CityId = f_CityId,
                ContractId = f_ContractId,
                ExpectedVersion = f_ExpectedVersion,
                Horn = f_Horn,
                Nickname = f_Nickname,
                Paint = f_Paint,
                Service = f_Service,
                UpgradeId = f_UpgradeId,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`FleetGarageMutationOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class FleetGarageMutationOutput : IPackageRideModel
    {
        /// <summary>`action` alanı.</summary>
        public FleetGarageAction Action { get; set; }

        /// <summary>`assetId` alanı.</summary>
        public string AssetId { get; set; }

        /// <summary>`snapshot` alanı.</summary>
        public FleetGarageSnapshot Snapshot { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>`walletBalanceMinor` alanı.</summary>
        public long WalletBalanceMinor { get; set; }

        /// <summary>`walletDeltaMinor` alanı.</summary>
        public long WalletDeltaMinor { get; set; }

        /// <summary>`walletVersion` alanı.</summary>
        public long WalletVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("action", PluginWire.WriteEnum<FleetGarageAction>(codec, Action, FleetGarageActionWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("assetId", PluginWire.WriteNullableRef<string>(codec, AssetId, e100 => PluginWire.WriteString(codec, e100, 0, 128, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("snapshot", PluginWire.WriteModel(codec, Snapshot)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletBalanceMinor", PluginWire.WriteInt64(codec, WalletBalanceMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletDeltaMinor", PluginWire.WriteInt64(codec, WalletDeltaMinor, long.MinValue, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletVersion", PluginWire.WriteInt64(codec, WalletVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static FleetGarageMutationOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Action = PluginWire.ReadEnum<FleetGarageAction>(reader.Require("action"), FleetGarageActionWire.TryParse);
            var f_AssetId = PluginWire.ReadNullableRef<string>(reader.Require("assetId"), e101 => PluginWire.ReadString(e101, 0, 128, 0));
            var f_Snapshot = FleetGarageSnapshot.FromJson(reader.Require("snapshot"));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            var f_WalletBalanceMinor = PluginWire.ReadInt64(reader.Require("walletBalanceMinor"), 0L, long.MaxValue);
            var f_WalletDeltaMinor = PluginWire.ReadInt64(reader.Require("walletDeltaMinor"), long.MinValue, long.MaxValue);
            var f_WalletVersion = PluginWire.ReadInt64(reader.Require("walletVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new FleetGarageMutationOutput
            {
                Action = f_Action,
                AssetId = f_AssetId,
                Snapshot = f_Snapshot,
                Version = f_Version,
                WalletBalanceMinor = f_WalletBalanceMinor,
                WalletDeltaMinor = f_WalletDeltaMinor,
                WalletVersion = f_WalletVersion,
            };
        }
    }

    /// <summary>`FleetGarageQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class FleetGarageQueryInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static FleetGarageQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new FleetGarageQueryInput();
        }
    }

    /// <summary>`FleetGarageSnapshot` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class FleetGarageSnapshot : IPackageRideModel
    {
        /// <summary>`assets` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<FleetGarageAssetView> Assets { get; set; }

        /// <summary>`capacity` alanı.</summary>
        public long Capacity { get; set; }

        /// <summary>`contracts` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<FleetGarageContractView> Contracts { get; set; }

        /// <summary>`horn` alanı.</summary>
        public FleetGarageHorn Horn { get; set; }

        /// <summary>`ownedVehicleIds` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> OwnedVehicleIds { get; set; }

        /// <summary>`paint` alanı.</summary>
        public FleetGaragePaint Paint { get; set; }

        /// <summary>`serverNowMs` alanı.</summary>
        public long ServerNowMs { get; set; }

        /// <summary>`tuning` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<GarageTuningView> Tuning { get; set; }

        /// <summary>`vehicleStatus` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<GarageVehicleStatusView> VehicleStatus { get; set; }

        /// <summary>`vehicles` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<FleetGarageVehicleView> Vehicles { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>`walletBalanceMinor` alanı.</summary>
        public long WalletBalanceMinor { get; set; }

        /// <summary>`walletVersion` alanı.</summary>
        public long WalletVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("assets", PluginWire.WriteArray<FleetGarageAssetView>(codec, Assets, 0, int.MaxValue, e102 => PluginWire.WriteModel(codec, e102))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("capacity", PluginWire.WriteInt64(codec, Capacity, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contracts", PluginWire.WriteArray<FleetGarageContractView>(codec, Contracts, 0, int.MaxValue, e103 => PluginWire.WriteModel(codec, e103))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("horn", PluginWire.WriteEnum<FleetGarageHorn>(codec, Horn, FleetGarageHornWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ownedVehicleIds", PluginWire.WriteArray<string>(codec, OwnedVehicleIds, 0, int.MaxValue, e104 => PluginWire.WriteString(codec, e104, 0, 32, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paint", PluginWire.WriteEnum<FleetGaragePaint>(codec, Paint, FleetGaragePaintWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverNowMs", PluginWire.WriteInt64(codec, ServerNowMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tuning", PluginWire.WriteArray<GarageTuningView>(codec, Tuning, 0, int.MaxValue, e105 => PluginWire.WriteModel(codec, e105))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleStatus", PluginWire.WriteArray<GarageVehicleStatusView>(codec, VehicleStatus, 0, int.MaxValue, e106 => PluginWire.WriteModel(codec, e106))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicles", PluginWire.WriteArray<FleetGarageVehicleView>(codec, Vehicles, 0, int.MaxValue, e107 => PluginWire.WriteModel(codec, e107))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletBalanceMinor", PluginWire.WriteInt64(codec, WalletBalanceMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletVersion", PluginWire.WriteInt64(codec, WalletVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static FleetGarageSnapshot FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Assets = PluginWire.ReadArray<FleetGarageAssetView>(reader.Require("assets"), 0, int.MaxValue, e108 => FleetGarageAssetView.FromJson(e108));
            var f_Capacity = PluginWire.ReadInt64(reader.Require("capacity"), 0L, long.MaxValue);
            var f_Contracts = PluginWire.ReadArray<FleetGarageContractView>(reader.Require("contracts"), 0, int.MaxValue, e109 => FleetGarageContractView.FromJson(e109));
            var f_Horn = PluginWire.ReadEnum<FleetGarageHorn>(reader.Require("horn"), FleetGarageHornWire.TryParse);
            var f_OwnedVehicleIds = PluginWire.ReadArray<string>(reader.Require("ownedVehicleIds"), 0, int.MaxValue, e110 => PluginWire.ReadString(e110, 0, 32, 0));
            var f_Paint = PluginWire.ReadEnum<FleetGaragePaint>(reader.Require("paint"), FleetGaragePaintWire.TryParse);
            var f_ServerNowMs = PluginWire.ReadInt64(reader.Require("serverNowMs"), 0L, long.MaxValue);
            var f_Tuning = PluginWire.ReadArray<GarageTuningView>(reader.Require("tuning"), 0, int.MaxValue, e111 => GarageTuningView.FromJson(e111));
            var f_VehicleStatus = PluginWire.ReadArray<GarageVehicleStatusView>(reader.Require("vehicleStatus"), 0, int.MaxValue, e112 => GarageVehicleStatusView.FromJson(e112));
            var f_Vehicles = PluginWire.ReadArray<FleetGarageVehicleView>(reader.Require("vehicles"), 0, int.MaxValue, e113 => FleetGarageVehicleView.FromJson(e113));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            var f_WalletBalanceMinor = PluginWire.ReadInt64(reader.Require("walletBalanceMinor"), 0L, long.MaxValue);
            var f_WalletVersion = PluginWire.ReadInt64(reader.Require("walletVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new FleetGarageSnapshot
            {
                Assets = f_Assets,
                Capacity = f_Capacity,
                Contracts = f_Contracts,
                Horn = f_Horn,
                OwnedVehicleIds = f_OwnedVehicleIds,
                Paint = f_Paint,
                ServerNowMs = f_ServerNowMs,
                Tuning = f_Tuning,
                VehicleStatus = f_VehicleStatus,
                Vehicles = f_Vehicles,
                Version = f_Version,
                WalletBalanceMinor = f_WalletBalanceMinor,
                WalletVersion = f_WalletVersion,
            };
        }
    }

    /// <summary>`FleetGarageVehicleView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class FleetGarageVehicleView : IPackageRideModel
    {
        /// <summary>`contractIds` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<string> ContractIds { get; set; }

        /// <summary>`contractPriceMinor` alanı.</summary>
        public long ContractPriceMinor { get; set; }

        /// <summary>`durationMultiplierBp` alanı.</summary>
        public int DurationMultiplierBp { get; set; }

        /// <summary>`payoutMultiplierBp` alanı.</summary>
        public int PayoutMultiplierBp { get; set; }

        /// <summary>`priceMinor` alanı.</summary>
        public long PriceMinor { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contractIds", PluginWire.WriteArray<string>(codec, ContractIds, 0, int.MaxValue, e114 => PluginWire.WriteString(codec, e114, 0, 32, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("contractPriceMinor", PluginWire.WriteInt64(codec, ContractPriceMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("durationMultiplierBp", PluginWire.WriteInt32(codec, DurationMultiplierBp, 0L, 100000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("payoutMultiplierBp", PluginWire.WriteInt32(codec, PayoutMultiplierBp, 0L, 100000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("priceMinor", PluginWire.WriteInt64(codec, PriceMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 0, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static FleetGarageVehicleView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ContractIds = PluginWire.ReadArray<string>(reader.Require("contractIds"), 0, int.MaxValue, e115 => PluginWire.ReadString(e115, 0, 32, 0));
            var f_ContractPriceMinor = PluginWire.ReadInt64(reader.Require("contractPriceMinor"), 0L, long.MaxValue);
            var f_DurationMultiplierBp = PluginWire.ReadInt32(reader.Require("durationMultiplierBp"), 0L, 100000L);
            var f_PayoutMultiplierBp = PluginWire.ReadInt32(reader.Require("payoutMultiplierBp"), 0L, 100000L);
            var f_PriceMinor = PluginWire.ReadInt64(reader.Require("priceMinor"), 0L, long.MaxValue);
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 0, 32, 0);
            reader.Finish();
            return new FleetGarageVehicleView
            {
                ContractIds = f_ContractIds,
                ContractPriceMinor = f_ContractPriceMinor,
                DurationMultiplierBp = f_DurationMultiplierBp,
                PayoutMultiplierBp = f_PayoutMultiplierBp,
                PriceMinor = f_PriceMinor,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`GameRulesGet` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class GameRulesGet : IPackageRideModel
    {
        /// <summary>`helicopterStayMs` alanı.</summary>
        public int HelicopterStayMs { get; set; }

        /// <summary>`swatTriggerDamageBp` alanı.</summary>
        public int SwatTriggerDamageBp { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("helicopterStayMs", PluginWire.WriteInt32(codec, HelicopterStayMs, 15000L, 90000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("swatTriggerDamageBp", PluginWire.WriteInt32(codec, SwatTriggerDamageBp, 3000L, 8000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static GameRulesGet FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_HelicopterStayMs = PluginWire.ReadInt32(reader.Require("helicopterStayMs"), 15000L, 90000L);
            var f_SwatTriggerDamageBp = PluginWire.ReadInt32(reader.Require("swatTriggerDamageBp"), 3000L, 8000L);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new GameRulesGet
            {
                HelicopterStayMs = f_HelicopterStayMs,
                SwatTriggerDamageBp = f_SwatTriggerDamageBp,
                Version = f_Version,
            };
        }
    }

    /// <summary>`GameRulesGetInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class GameRulesGetInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static GameRulesGetInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new GameRulesGetInput();
        }
    }

    /// <summary>`GarageServiceQuote` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class GarageServiceQuote : IPackageRideModel
    {
        /// <summary>`fuelMinor` alanı.</summary>
        public long FuelMinor { get; set; }

        /// <summary>`repairMinor` alanı.</summary>
        public long RepairMinor { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fuelMinor", PluginWire.WriteInt64(codec, FuelMinor, 0L, 6000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("repairMinor", PluginWire.WriteInt64(codec, RepairMinor, 0L, 19000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static GarageServiceQuote FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FuelMinor = PluginWire.ReadInt64(reader.Require("fuelMinor"), 0L, 6000L);
            var f_RepairMinor = PluginWire.ReadInt64(reader.Require("repairMinor"), 0L, 19000L);
            reader.Finish();
            return new GarageServiceQuote
            {
                FuelMinor = f_FuelMinor,
                RepairMinor = f_RepairMinor,
            };
        }
    }

    /// <summary>`GarageTuningView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class GarageTuningView : IPackageRideModel
    {
        /// <summary>`brakes` alanı.</summary>
        public long Brakes { get; set; }

        /// <summary>`engine` alanı.</summary>
        public long Engine { get; set; }

        /// <summary>`tires` alanı.</summary>
        public long Tires { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("brakes", PluginWire.WriteInt64(codec, Brakes, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("engine", PluginWire.WriteInt64(codec, Engine, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tires", PluginWire.WriteInt64(codec, Tires, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 0, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static GarageTuningView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Brakes = PluginWire.ReadInt64(reader.Require("brakes"), 0L, long.MaxValue);
            var f_Engine = PluginWire.ReadInt64(reader.Require("engine"), 0L, long.MaxValue);
            var f_Tires = PluginWire.ReadInt64(reader.Require("tires"), 0L, long.MaxValue);
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 0, 32, 0);
            reader.Finish();
            return new GarageTuningView
            {
                Brakes = f_Brakes,
                Engine = f_Engine,
                Tires = f_Tires,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`GarageVehicleStatusView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class GarageVehicleStatusView : IPackageRideModel
    {
        /// <summary>`condition` alanı.</summary>
        public long Condition { get; set; }

        /// <summary>`fuel` alanı.</summary>
        public long Fuel { get; set; }

        /// <summary>`serviceQuote` alanı.</summary>
        public GarageServiceQuote ServiceQuote { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("condition", PluginWire.WriteInt64(codec, Condition, 0L, 100L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fuel", PluginWire.WriteInt64(codec, Fuel, 0L, 100L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serviceQuote", PluginWire.WriteModel(codec, ServiceQuote)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 0, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static GarageVehicleStatusView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Condition = PluginWire.ReadInt64(reader.Require("condition"), 0L, 100L);
            var f_Fuel = PluginWire.ReadInt64(reader.Require("fuel"), 0L, 100L);
            var f_ServiceQuote = GarageServiceQuote.FromJson(reader.Require("serviceQuote"));
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 0, 32, 0);
            reader.Finish();
            return new GarageVehicleStatusView
            {
                Condition = f_Condition,
                Fuel = f_Fuel,
                ServiceQuote = f_ServiceQuote,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`KnockedWalker` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class KnockedWalker : IPackageRideModel
    {
        /// <summary>`knockedAtMs` alanı.</summary>
        public long KnockedAtMs { get; set; }

        /// <summary>`walkerId` alanı.</summary>
        public int WalkerId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("knockedAtMs", PluginWire.WriteInt64(codec, KnockedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walkerId", PluginWire.WriteInt32(codec, WalkerId, 1L, 242L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static KnockedWalker FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_KnockedAtMs = PluginWire.ReadInt64(reader.Require("knockedAtMs"), 0L, long.MaxValue);
            var f_WalkerId = PluginWire.ReadInt32(reader.Require("walkerId"), 1L, 242L);
            reader.Finish();
            return new KnockedWalker
            {
                KnockedAtMs = f_KnockedAtMs,
                WalkerId = f_WalkerId,
            };
        }
    }

    /// <summary>`LastImpact` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class LastImpact : IPackageRideModel
    {
        /// <summary>`atMs` alanı.</summary>
        public long AtMs { get; set; }

        /// <summary>`deltaVMmPerSecond` alanı (isteğe bağlı; null = yok).</summary>
        public int? DeltaVMmPerSecond { get; set; }

        /// <summary>`kind` alanı.</summary>
        public ImpactKind Kind { get; set; }

        /// <summary>`normalXMicro` alanı (isteğe bağlı; null = yok).</summary>
        public int? NormalXMicro { get; set; }

        /// <summary>`normalZMicro` alanı (isteğe bağlı; null = yok).</summary>
        public int? NormalZMicro { get; set; }

        /// <summary>`peerPlayerId` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Guid? PeerPlayerId { get; set; }

        /// <summary>`powerMmPerSecond` alanı.</summary>
        public long PowerMmPerSecond { get; set; }

        /// <summary>`received` alanı (isteğe bağlı; null = yok).</summary>
        public bool? Received { get; set; }

        /// <summary>`seq` alanı.</summary>
        public long Seq { get; set; }

        /// <summary>`xMm` alanı.</summary>
        public long XMm { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public long ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("atMs", PluginWire.WriteInt64(codec, AtMs, 0L, long.MaxValue)));
            if (DeltaVMmPerSecond.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("deltaVMmPerSecond", PluginWire.WriteInt32(codec, DeltaVMmPerSecond.Value, 0L, 22000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<ImpactKind>(codec, Kind, ImpactKindWire.ToWire)));
            if (NormalXMicro.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("normalXMicro", PluginWire.WriteInt32(codec, NormalXMicro.Value, -1000000L, 1000000L)));
            if (NormalZMicro.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("normalZMicro", PluginWire.WriteInt32(codec, NormalZMicro.Value, -1000000L, 1000000L)));
            if (PeerPlayerId.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("peerPlayerId", PluginWire.WriteUuid(codec, PeerPlayerId.Value)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("powerMmPerSecond", PluginWire.WriteInt64(codec, PowerMmPerSecond, 1L, long.MaxValue)));
            if (Received.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("received", PluginWire.WriteBool(codec, Received.Value)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seq", PluginWire.WriteInt64(codec, Seq, 1L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm, -1000000000L, 1000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static LastImpact FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AtMs = PluginWire.ReadInt64(reader.Require("atMs"), 0L, long.MaxValue);
            int? f_DeltaVMmPerSecond = default;
            if (reader.TryTake("deltaVMmPerSecond", out var e116)) f_DeltaVMmPerSecond = PluginWire.ReadInt32(e116, 0L, 22000L);
            var f_Kind = PluginWire.ReadEnum<ImpactKind>(reader.Require("kind"), ImpactKindWire.TryParse);
            int? f_NormalXMicro = default;
            if (reader.TryTake("normalXMicro", out var e117)) f_NormalXMicro = PluginWire.ReadInt32(e117, -1000000L, 1000000L);
            int? f_NormalZMicro = default;
            if (reader.TryTake("normalZMicro", out var e118)) f_NormalZMicro = PluginWire.ReadInt32(e118, -1000000L, 1000000L);
            global::System.Guid? f_PeerPlayerId = default;
            if (reader.TryTake("peerPlayerId", out var e119)) f_PeerPlayerId = PluginWire.ReadUuid(e119);
            var f_PowerMmPerSecond = PluginWire.ReadInt64(reader.Require("powerMmPerSecond"), 1L, long.MaxValue);
            bool? f_Received = default;
            if (reader.TryTake("received", out var e120)) f_Received = PluginWire.ReadBool(e120);
            var f_Seq = PluginWire.ReadInt64(reader.Require("seq"), 1L, long.MaxValue);
            var f_XMm = PluginWire.ReadInt64(reader.Require("xMm"), -1000000000L, 1000000000L);
            var f_ZMm = PluginWire.ReadInt64(reader.Require("zMm"), -1000000000L, 1000000000L);
            reader.Finish();
            return new LastImpact
            {
                AtMs = f_AtMs,
                DeltaVMmPerSecond = f_DeltaVMmPerSecond,
                Kind = f_Kind,
                NormalXMicro = f_NormalXMicro,
                NormalZMicro = f_NormalZMicro,
                PeerPlayerId = f_PeerPlayerId,
                PowerMmPerSecond = f_PowerMmPerSecond,
                Received = f_Received,
                Seq = f_Seq,
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`LastPoliceFine` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class LastPoliceFine : IPackageRideModel
    {
        /// <summary>`fineCents` alanı.</summary>
        public long FineCents { get; set; }

        /// <summary>`kind` alanı.</summary>
        public LastPoliceFineKind Kind { get; set; }

        /// <summary>`paidCents` alanı.</summary>
        public long PaidCents { get; set; }

        /// <summary>`protectedBalanceCents` alanı.</summary>
        public long ProtectedBalanceCents { get; set; }

        /// <summary>`settledAtMs` alanı.</summary>
        public long SettledAtMs { get; set; }

        /// <summary>`wanted` alanı.</summary>
        public long? Wanted { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fineCents", PluginWire.WriteInt64(codec, FineCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<LastPoliceFineKind>(codec, Kind, LastPoliceFineKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paidCents", PluginWire.WriteInt64(codec, PaidCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("protectedBalanceCents", PluginWire.WriteInt64(codec, ProtectedBalanceCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("settledAtMs", PluginWire.WriteInt64(codec, SettledAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("wanted", PluginWire.WriteNullableValue<long>(codec, Wanted, e121 => PluginWire.WriteInt64(codec, e121, 1L, 3L))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static LastPoliceFine FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FineCents = PluginWire.ReadInt64(reader.Require("fineCents"), 0L, long.MaxValue);
            var f_Kind = PluginWire.ReadEnum<LastPoliceFineKind>(reader.Require("kind"), LastPoliceFineKindWire.TryParse);
            var f_PaidCents = PluginWire.ReadInt64(reader.Require("paidCents"), 0L, long.MaxValue);
            var f_ProtectedBalanceCents = PluginWire.ReadInt64(reader.Require("protectedBalanceCents"), 0L, long.MaxValue);
            var f_SettledAtMs = PluginWire.ReadInt64(reader.Require("settledAtMs"), 0L, long.MaxValue);
            var f_Wanted = PluginWire.ReadNullableValue<long>(reader.Require("wanted"), e122 => PluginWire.ReadInt64(e122, 1L, 3L));
            reader.Finish();
            return new LastPoliceFine
            {
                FineCents = f_FineCents,
                Kind = f_Kind,
                PaidCents = f_PaidCents,
                ProtectedBalanceCents = f_ProtectedBalanceCents,
                SettledAtMs = f_SettledAtMs,
                Wanted = f_Wanted,
            };
        }
    }

    /// <summary>`Leaderboard` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class Leaderboard : IPackageRideModel
    {
        /// <summary>`entries` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<LeaderboardEntry> Entries { get; set; }

        /// <summary>`freshnessMs` alanı.</summary>
        public long FreshnessMs { get; set; }

        /// <summary>`nextAfterPlayerId` alanı.</summary>
        public global::System.Guid? NextAfterPlayerId { get; set; }

        /// <summary>`projectionRevision` alanı.</summary>
        public string ProjectionRevision { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("entries", PluginWire.WriteArray<LeaderboardEntry>(codec, Entries, 0, 50, e123 => PluginWire.WriteModel(codec, e123))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("freshnessMs", PluginWire.WriteInt64(codec, FreshnessMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nextAfterPlayerId", PluginWire.WriteNullableValue<global::System.Guid>(codec, NextAfterPlayerId, e124 => PluginWire.WriteUuid(codec, e124))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("projectionRevision", PluginWire.WriteString(codec, ProjectionRevision, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static Leaderboard FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Entries = PluginWire.ReadArray<LeaderboardEntry>(reader.Require("entries"), 0, 50, e125 => LeaderboardEntry.FromJson(e125));
            var f_FreshnessMs = PluginWire.ReadInt64(reader.Require("freshnessMs"), 0L, long.MaxValue);
            var f_NextAfterPlayerId = PluginWire.ReadNullableValue<global::System.Guid>(reader.Require("nextAfterPlayerId"), e126 => PluginWire.ReadUuid(e126));
            var f_ProjectionRevision = PluginWire.ReadString(reader.Require("projectionRevision"), 1, 128, 0);
            reader.Finish();
            return new Leaderboard
            {
                Entries = f_Entries,
                FreshnessMs = f_FreshnessMs,
                NextAfterPlayerId = f_NextAfterPlayerId,
                ProjectionRevision = f_ProjectionRevision,
            };
        }
    }

    /// <summary>`LeaderboardEntry` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class LeaderboardEntry : IPackageRideModel
    {
        /// <summary>`achievedAtMs` alanı.</summary>
        public long AchievedAtMs { get; set; }

        /// <summary>`playerId` alanı.</summary>
        public global::System.Guid PlayerId { get; set; }

        /// <summary>`rank` alanı.</summary>
        public long Rank { get; set; }

        /// <summary>`score` alanı.</summary>
        public long Score { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("achievedAtMs", PluginWire.WriteInt64(codec, AchievedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("playerId", PluginWire.WriteUuid(codec, PlayerId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rank", PluginWire.WriteInt64(codec, Rank, 1L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("score", PluginWire.WriteInt64(codec, Score, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static LeaderboardEntry FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AchievedAtMs = PluginWire.ReadInt64(reader.Require("achievedAtMs"), 0L, long.MaxValue);
            var f_PlayerId = PluginWire.ReadUuid(reader.Require("playerId"));
            var f_Rank = PluginWire.ReadInt64(reader.Require("rank"), 1L, long.MaxValue);
            var f_Score = PluginWire.ReadInt64(reader.Require("score"), 0L, long.MaxValue);
            reader.Finish();
            return new LeaderboardEntry
            {
                AchievedAtMs = f_AchievedAtMs,
                PlayerId = f_PlayerId,
                Rank = f_Rank,
                Score = f_Score,
            };
        }
    }

    /// <summary>`LeaderboardQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class LeaderboardQueryInput : IPackageRideModel
    {
        /// <summary>`afterPlayerId` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Guid? AfterPlayerId { get; set; }

        /// <summary>`limit` alanı.</summary>
        public int Limit { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (AfterPlayerId.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("afterPlayerId", PluginWire.WriteUuid(codec, AfterPlayerId.Value)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("limit", PluginWire.WriteInt32(codec, Limit, 1L, 50L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static LeaderboardQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            global::System.Guid? f_AfterPlayerId = default;
            if (reader.TryTake("afterPlayerId", out var e127)) f_AfterPlayerId = PluginWire.ReadNullableValue<global::System.Guid>(e127, e128 => PluginWire.ReadUuid(e128));
            var f_Limit = PluginWire.ReadInt32(reader.Require("limit"), 1L, 50L);
            reader.Finish();
            return new LeaderboardQueryInput
            {
                AfterPlayerId = f_AfterPlayerId,
                Limit = f_Limit,
            };
        }
    }

    /// <summary>`LoginBonusInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class LoginBonusInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static LoginBonusInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new LoginBonusInput
            {
                ExpectedVersion = f_ExpectedVersion,
            };
        }
    }

    /// <summary>`LoginBonusOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class LoginBonusOutput : IPackageRideModel
    {
        /// <summary>`claimEventId` alanı.</summary>
        public global::System.Guid ClaimEventId { get; set; }

        /// <summary>`day` alanı.</summary>
        public long Day { get; set; }

        /// <summary>`ledgerCorrelationId` alanı.</summary>
        public global::System.Guid LedgerCorrelationId { get; set; }

        /// <summary>`rewardMinor` alanı.</summary>
        public long RewardMinor { get; set; }

        /// <summary>`streak` alanı.</summary>
        public long Streak { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>`walletBalanceMinor` alanı.</summary>
        public long WalletBalanceMinor { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("claimEventId", PluginWire.WriteUuid(codec, ClaimEventId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteInt64(codec, Day, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ledgerCorrelationId", PluginWire.WriteUuid(codec, LedgerCorrelationId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rewardMinor", PluginWire.WriteInt64(codec, RewardMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("streak", PluginWire.WriteInt64(codec, Streak, 1L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletBalanceMinor", PluginWire.WriteInt64(codec, WalletBalanceMinor, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static LoginBonusOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ClaimEventId = PluginWire.ReadUuid(reader.Require("claimEventId"));
            var f_Day = PluginWire.ReadInt64(reader.Require("day"), 0L, long.MaxValue);
            var f_LedgerCorrelationId = PluginWire.ReadUuid(reader.Require("ledgerCorrelationId"));
            var f_RewardMinor = PluginWire.ReadInt64(reader.Require("rewardMinor"), 0L, long.MaxValue);
            var f_Streak = PluginWire.ReadInt64(reader.Require("streak"), 1L, long.MaxValue);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            var f_WalletBalanceMinor = PluginWire.ReadInt64(reader.Require("walletBalanceMinor"), 0L, long.MaxValue);
            reader.Finish();
            return new LoginBonusOutput
            {
                ClaimEventId = f_ClaimEventId,
                Day = f_Day,
                LedgerCorrelationId = f_LedgerCorrelationId,
                RewardMinor = f_RewardMinor,
                Streak = f_Streak,
                Version = f_Version,
                WalletBalanceMinor = f_WalletBalanceMinor,
            };
        }
    }

    /// <summary>`LoginBonusView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class LoginBonusView : IPackageRideModel
    {
        /// <summary>`claimedToday` alanı.</summary>
        public bool ClaimedToday { get; set; }

        /// <summary>`nextBonusMinor` alanı.</summary>
        public long NextBonusMinor { get; set; }

        /// <summary>`streak` alanı.</summary>
        public long Streak { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("claimedToday", PluginWire.WriteBool(codec, ClaimedToday)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nextBonusMinor", PluginWire.WriteInt64(codec, NextBonusMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("streak", PluginWire.WriteInt64(codec, Streak, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static LoginBonusView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ClaimedToday = PluginWire.ReadBool(reader.Require("claimedToday"));
            var f_NextBonusMinor = PluginWire.ReadInt64(reader.Require("nextBonusMinor"), 0L, long.MaxValue);
            var f_Streak = PluginWire.ReadInt64(reader.Require("streak"), 0L, long.MaxValue);
            reader.Finish();
            return new LoginBonusView
            {
                ClaimedToday = f_ClaimedToday,
                NextBonusMinor = f_NextBonusMinor,
                Streak = f_Streak,
            };
        }
    }

    /// <summary>`Mission` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class Mission : IPackageRideModel
    {
        /// <summary>`claimed` alanı.</summary>
        public bool Claimed { get; set; }

        /// <summary>`completed` alanı.</summary>
        public bool Completed { get; set; }

        /// <summary>`day` alanı.</summary>
        public long? Day { get; set; }

        /// <summary>`missionId` alanı.</summary>
        public MissionId MissionId { get; set; }

        /// <summary>`progress` alanı.</summary>
        public long Progress { get; set; }

        /// <summary>`rewardMinor` alanı.</summary>
        public long RewardMinor { get; set; }

        /// <summary>`target` alanı.</summary>
        public long Target { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("claimed", PluginWire.WriteBool(codec, Claimed)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("completed", PluginWire.WriteBool(codec, Completed)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteNullableValue<long>(codec, Day, e129 => PluginWire.WriteInt64(codec, e129, 0L, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("missionId", PluginWire.WriteEnum<MissionId>(codec, MissionId, MissionIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("progress", PluginWire.WriteInt64(codec, Progress, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rewardMinor", PluginWire.WriteInt64(codec, RewardMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("target", PluginWire.WriteInt64(codec, Target, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static Mission FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Claimed = PluginWire.ReadBool(reader.Require("claimed"));
            var f_Completed = PluginWire.ReadBool(reader.Require("completed"));
            var f_Day = PluginWire.ReadNullableValue<long>(reader.Require("day"), e130 => PluginWire.ReadInt64(e130, 0L, long.MaxValue));
            var f_MissionId = PluginWire.ReadEnum<MissionId>(reader.Require("missionId"), MissionIdWire.TryParse);
            var f_Progress = PluginWire.ReadInt64(reader.Require("progress"), 0L, long.MaxValue);
            var f_RewardMinor = PluginWire.ReadInt64(reader.Require("rewardMinor"), 0L, long.MaxValue);
            var f_Target = PluginWire.ReadInt64(reader.Require("target"), 0L, long.MaxValue);
            reader.Finish();
            return new Mission
            {
                Claimed = f_Claimed,
                Completed = f_Completed,
                Day = f_Day,
                MissionId = f_MissionId,
                Progress = f_Progress,
                RewardMinor = f_RewardMinor,
                Target = f_Target,
            };
        }
    }

    /// <summary>`MissionBoard` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class MissionBoard : IPackageRideModel
    {
        /// <summary>`missions` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<Mission> Missions { get; set; }

        /// <summary>`score` alanı.</summary>
        public long Score { get; set; }

        /// <summary>`serverNowMs` alanı.</summary>
        public long ServerNowMs { get; set; }

        /// <summary>`stats` alanı.</summary>
        public ProgressionStats Stats { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("missions", PluginWire.WriteArray<Mission>(codec, Missions, 8, 8, e131 => PluginWire.WriteModel(codec, e131))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("score", PluginWire.WriteInt64(codec, Score, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seasonRevision", codec.String("package-ride.progression/v1")));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverNowMs", PluginWire.WriteInt64(codec, ServerNowMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("stats", PluginWire.WriteModel(codec, Stats)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static MissionBoard FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Missions = PluginWire.ReadArray<Mission>(reader.Require("missions"), 8, 8, e132 => Mission.FromJson(e132));
            var f_Score = PluginWire.ReadInt64(reader.Require("score"), 0L, long.MaxValue);
            reader.RequireTag("seasonRevision", "package-ride.progression/v1");
            var f_ServerNowMs = PluginWire.ReadInt64(reader.Require("serverNowMs"), 0L, long.MaxValue);
            var f_Stats = ProgressionStats.FromJson(reader.Require("stats"));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new MissionBoard
            {
                Missions = f_Missions,
                Score = f_Score,
                ServerNowMs = f_ServerNowMs,
                Stats = f_Stats,
                Version = f_Version,
            };
        }
    }

    /// <summary>`MissionBoardQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class MissionBoardQueryInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static MissionBoardQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new MissionBoardQueryInput();
        }
    }

    /// <summary>`MissionClaimInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class MissionClaimInput : IPackageRideModel
    {
        /// <summary>`day` alanı (isteğe bağlı; null = yok).</summary>
        public long? Day { get; set; }

        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`missionId` alanı.</summary>
        public MissionId MissionId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (Day.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("day", PluginWire.WriteInt64(codec, Day.Value, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("missionId", PluginWire.WriteEnum<MissionId>(codec, MissionId, MissionIdWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static MissionClaimInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            long? f_Day = default;
            if (reader.TryTake("day", out var e133)) f_Day = PluginWire.ReadNullableValue<long>(e133, e134 => PluginWire.ReadInt64(e134, 0L, long.MaxValue));
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            var f_MissionId = PluginWire.ReadEnum<MissionId>(reader.Require("missionId"), MissionIdWire.TryParse);
            reader.Finish();
            return new MissionClaimInput
            {
                Day = f_Day,
                ExpectedVersion = f_ExpectedVersion,
                MissionId = f_MissionId,
            };
        }
    }

    /// <summary>`MissionClaimOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class MissionClaimOutput : IPackageRideModel
    {
        /// <summary>`claimEventId` alanı.</summary>
        public global::System.Guid ClaimEventId { get; set; }

        /// <summary>`ledgerCorrelationId` alanı.</summary>
        public global::System.Guid LedgerCorrelationId { get; set; }

        /// <summary>`missionId` alanı.</summary>
        public MissionId MissionId { get; set; }

        /// <summary>`rewardMinor` alanı.</summary>
        public long RewardMinor { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>`walletBalanceMinor` alanı.</summary>
        public long WalletBalanceMinor { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("claimEventId", PluginWire.WriteUuid(codec, ClaimEventId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ledgerCorrelationId", PluginWire.WriteUuid(codec, LedgerCorrelationId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("missionId", PluginWire.WriteEnum<MissionId>(codec, MissionId, MissionIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rewardMinor", PluginWire.WriteInt64(codec, RewardMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletBalanceMinor", PluginWire.WriteInt64(codec, WalletBalanceMinor, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static MissionClaimOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ClaimEventId = PluginWire.ReadUuid(reader.Require("claimEventId"));
            var f_LedgerCorrelationId = PluginWire.ReadUuid(reader.Require("ledgerCorrelationId"));
            var f_MissionId = PluginWire.ReadEnum<MissionId>(reader.Require("missionId"), MissionIdWire.TryParse);
            var f_RewardMinor = PluginWire.ReadInt64(reader.Require("rewardMinor"), 0L, long.MaxValue);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            var f_WalletBalanceMinor = PluginWire.ReadInt64(reader.Require("walletBalanceMinor"), 0L, long.MaxValue);
            reader.Finish();
            return new MissionClaimOutput
            {
                ClaimEventId = f_ClaimEventId,
                LedgerCorrelationId = f_LedgerCorrelationId,
                MissionId = f_MissionId,
                RewardMinor = f_RewardMinor,
                Version = f_Version,
                WalletBalanceMinor = f_WalletBalanceMinor,
            };
        }
    }

    /// <summary>`NpcOffset` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class NpcOffset : IPackageRideModel
    {
        /// <summary>`actorId` alanı.</summary>
        public int ActorId { get; set; }

        /// <summary>`dxMm` alanı.</summary>
        public int DxMm { get; set; }

        /// <summary>`dyawMicroRad` alanı.</summary>
        public int DyawMicroRad { get; set; }

        /// <summary>`dzMm` alanı.</summary>
        public int DzMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("actorId", PluginWire.WriteInt32(codec, ActorId, 1L, 2147483647L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dxMm", PluginWire.WriteInt32(codec, DxMm, -11000000L, 11000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dyawMicroRad", PluginWire.WriteInt32(codec, DyawMicroRad, -3141593L, 3141593L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dzMm", PluginWire.WriteInt32(codec, DzMm, -11000000L, 11000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static NpcOffset FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ActorId = PluginWire.ReadInt32(reader.Require("actorId"), 1L, 2147483647L);
            var f_DxMm = PluginWire.ReadInt32(reader.Require("dxMm"), -11000000L, 11000000L);
            var f_DyawMicroRad = PluginWire.ReadInt32(reader.Require("dyawMicroRad"), -3141593L, 3141593L);
            var f_DzMm = PluginWire.ReadInt32(reader.Require("dzMm"), -11000000L, 11000000L);
            reader.Finish();
            return new NpcOffset
            {
                ActorId = f_ActorId,
                DxMm = f_DxMm,
                DyawMicroRad = f_DyawMicroRad,
                DzMm = f_DzMm,
            };
        }
    }

    /// <summary>`PedestrianKnocksInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PedestrianKnocksInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PedestrianKnocksInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new PedestrianKnocksInput
            {
                ExpectedVersion = f_ExpectedVersion,
            };
        }
    }

    /// <summary>`PedestrianKnocksOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PedestrianKnocksOutput : IPackageRideModel
    {
        /// <summary>`ratingX100` alanı.</summary>
        public long RatingX100 { get; set; }

        /// <summary>`scored` alanı.</summary>
        public long Scored { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ratingX100", PluginWire.WriteInt64(codec, RatingX100, 300L, 500L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("scored", PluginWire.WriteInt64(codec, Scored, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PedestrianKnocksOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_RatingX100 = PluginWire.ReadInt64(reader.Require("ratingX100"), 300L, 500L);
            var f_Scored = PluginWire.ReadInt64(reader.Require("scored"), 0L, long.MaxValue);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new PedestrianKnocksOutput
            {
                RatingX100 = f_RatingX100,
                Scored = f_Scored,
                Version = f_Version,
            };
        }
    }

    /// <summary>`PerfReportInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PerfReportInput : IPackageRideModel
    {
        /// <summary>`fpsMin` alanı.</summary>
        public int FpsMin { get; set; }

        /// <summary>`fpsP5` alanı.</summary>
        public int FpsP5 { get; set; }

        /// <summary>`fpsP50` alanı.</summary>
        public int FpsP50 { get; set; }

        /// <summary>`refreshRate` alanı.</summary>
        public PerfRefreshRate RefreshRate { get; set; }

        /// <summary>`rung` alanı.</summary>
        public PerfQualityRung Rung { get; set; }

        /// <summary>`windowSeconds` alanı.</summary>
        public int WindowSeconds { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fpsMin", PluginWire.WriteInt32(codec, FpsMin, 0L, 360L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fpsP5", PluginWire.WriteInt32(codec, FpsP5, 0L, 360L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fpsP50", PluginWire.WriteInt32(codec, FpsP50, 0L, 360L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("refreshRate", PluginWire.WriteEnum<PerfRefreshRate>(codec, RefreshRate, PerfRefreshRateWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rung", PluginWire.WriteEnum<PerfQualityRung>(codec, Rung, PerfQualityRungWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("windowSeconds", PluginWire.WriteInt32(codec, WindowSeconds, 10L, 300L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PerfReportInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FpsMin = PluginWire.ReadInt32(reader.Require("fpsMin"), 0L, 360L);
            var f_FpsP5 = PluginWire.ReadInt32(reader.Require("fpsP5"), 0L, 360L);
            var f_FpsP50 = PluginWire.ReadInt32(reader.Require("fpsP50"), 0L, 360L);
            var f_RefreshRate = PluginWire.ReadEnum<PerfRefreshRate>(reader.Require("refreshRate"), PerfRefreshRateWire.TryParse);
            var f_Rung = PluginWire.ReadEnum<PerfQualityRung>(reader.Require("rung"), PerfQualityRungWire.TryParse);
            var f_WindowSeconds = PluginWire.ReadInt32(reader.Require("windowSeconds"), 10L, 300L);
            reader.Finish();
            return new PerfReportInput
            {
                FpsMin = f_FpsMin,
                FpsP5 = f_FpsP5,
                FpsP50 = f_FpsP50,
                RefreshRate = f_RefreshRate,
                Rung = f_Rung,
                WindowSeconds = f_WindowSeconds,
            };
        }
    }

    /// <summary>`PerfReportOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PerfReportOutput : IPackageRideModel
    {
        /// <summary>`recorded` alanı.</summary>
        public bool Recorded { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("recorded", PluginWire.WriteBool(codec, Recorded)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PerfReportOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Recorded = PluginWire.ReadBool(reader.Require("recorded"));
            reader.Finish();
            return new PerfReportOutput
            {
                Recorded = f_Recorded,
            };
        }
    }

    /// <summary>`PoliceCaptureInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceCaptureInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceCaptureInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new PoliceCaptureInput
            {
                ExpectedVersion = f_ExpectedVersion,
            };
        }
    }

    /// <summary>`PoliceCaptureOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceCaptureOutput : IPackageRideModel
    {
        /// <summary>`fine` alanı.</summary>
        public PoliceFine Fine { get; set; }

        /// <summary>`fineEventId` alanı.</summary>
        public global::System.Guid FineEventId { get; set; }

        /// <summary>`ledgerCorrelationId` alanı.</summary>
        public global::System.Guid? LedgerCorrelationId { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>`walletBalanceMinor` alanı.</summary>
        public long WalletBalanceMinor { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fine", PluginWire.WriteModel(codec, Fine)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fineEventId", PluginWire.WriteUuid(codec, FineEventId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ledgerCorrelationId", PluginWire.WriteNullableValue<global::System.Guid>(codec, LedgerCorrelationId, e135 => PluginWire.WriteUuid(codec, e135))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletBalanceMinor", PluginWire.WriteInt64(codec, WalletBalanceMinor, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceCaptureOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Fine = PoliceFine.FromJson(reader.Require("fine"));
            var f_FineEventId = PluginWire.ReadUuid(reader.Require("fineEventId"));
            var f_LedgerCorrelationId = PluginWire.ReadNullableValue<global::System.Guid>(reader.Require("ledgerCorrelationId"), e136 => PluginWire.ReadUuid(e136));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            var f_WalletBalanceMinor = PluginWire.ReadInt64(reader.Require("walletBalanceMinor"), 0L, long.MaxValue);
            reader.Finish();
            return new PoliceCaptureOutput
            {
                Fine = f_Fine,
                FineEventId = f_FineEventId,
                LedgerCorrelationId = f_LedgerCorrelationId,
                Version = f_Version,
                WalletBalanceMinor = f_WalletBalanceMinor,
            };
        }
    }

    /// <summary>`PoliceEscort` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceEscort : IPackageRideModel
    {
        /// <summary>`speedMmPerSecond` alanı.</summary>
        public int SpeedMmPerSecond { get; set; }

        /// <summary>`unitStatus` alanı.</summary>
        public PoliceUnitStatus UnitStatus { get; set; }

        /// <summary>`xMm` alanı.</summary>
        public long XMm { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public long ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("speedMmPerSecond", PluginWire.WriteInt32(codec, SpeedMmPerSecond, 0L, 100000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("unitStatus", PluginWire.WriteModel(codec, UnitStatus)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm, -1000000000L, 1000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceEscort FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_SpeedMmPerSecond = PluginWire.ReadInt32(reader.Require("speedMmPerSecond"), 0L, 100000L);
            var f_UnitStatus = PoliceUnitStatus.FromJson(reader.Require("unitStatus"));
            var f_XMm = PluginWire.ReadInt64(reader.Require("xMm"), -1000000000L, 1000000000L);
            var f_ZMm = PluginWire.ReadInt64(reader.Require("zMm"), -1000000000L, 1000000000L);
            reader.Finish();
            return new PoliceEscort
            {
                SpeedMmPerSecond = f_SpeedMmPerSecond,
                UnitStatus = f_UnitStatus,
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`PoliceFine` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceFine : IPackageRideModel
    {
        /// <summary>`fineCents` alanı.</summary>
        public long FineCents { get; set; }

        /// <summary>`paidCents` alanı.</summary>
        public long PaidCents { get; set; }

        /// <summary>`wanted` alanı.</summary>
        public long Wanted { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fineCents", PluginWire.WriteInt64(codec, FineCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paidCents", PluginWire.WriteInt64(codec, PaidCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("wanted", PluginWire.WriteInt64(codec, Wanted, 1L, 3L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceFine FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FineCents = PluginWire.ReadInt64(reader.Require("fineCents"), 0L, long.MaxValue);
            var f_PaidCents = PluginWire.ReadInt64(reader.Require("paidCents"), 0L, long.MaxValue);
            var f_Wanted = PluginWire.ReadInt64(reader.Require("wanted"), 1L, 3L);
            reader.Finish();
            return new PoliceFine
            {
                FineCents = f_FineCents,
                PaidCents = f_PaidCents,
                Wanted = f_Wanted,
            };
        }
    }

    /// <summary>`PoliceProjection` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjection : IPackageRideModel
    {
        /// <summary>`escort` alanı (isteğe bağlı; null = yok).</summary>
        public PoliceEscort Escort { get; set; }

        /// <summary>`events` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<PoliceProjectionEvent> Events { get; set; }

        /// <summary>`heatBp` alanı.</summary>
        public long HeatBp { get; set; }

        /// <summary>`helicopterRemainingMs` alanı.</summary>
        public long? HelicopterRemainingMs { get; set; }

        /// <summary>`policeSpeedMmPerSecond` alanı.</summary>
        public int? PoliceSpeedMmPerSecond { get; set; }

        /// <summary>`policeXMm` alanı.</summary>
        public long? PoliceXMm { get; set; }

        /// <summary>`policeZMm` alanı.</summary>
        public long? PoliceZMm { get; set; }

        /// <summary>`pullOverOffer` alanı.</summary>
        public PullOverOffer PullOverOffer { get; set; }

        /// <summary>`pursuitState` alanı.</summary>
        public PursuitState PursuitState { get; set; }

        /// <summary>`shield` alanı.</summary>
        public PoliceShield Shield { get; set; }

        /// <summary>`unit` alanı.</summary>
        public PoliceUnit? Unit { get; set; }

        /// <summary>`unitStatus` alanı.</summary>
        public PoliceUnitStatus UnitStatus { get; set; }

        /// <summary>`wantedLevel` alanı.</summary>
        public WantedLevel WantedLevel { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (Escort != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("escort", PluginWire.WriteModel(codec, Escort)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("events", PluginWire.WriteArray<PoliceProjectionEvent>(codec, Events, 0, 8, e137 => PluginWire.WriteModel(codec, e137))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("heatBp", PluginWire.WriteInt64(codec, HeatBp, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("helicopterRemainingMs", PluginWire.WriteNullableValue<long>(codec, HelicopterRemainingMs, e138 => PluginWire.WriteInt64(codec, e138, 0L, 90000L))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("policeSpeedMmPerSecond", PluginWire.WriteNullableValue<int>(codec, PoliceSpeedMmPerSecond, e139 => PluginWire.WriteInt32(codec, e139, 0L, 100000L))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("policeXMm", PluginWire.WriteNullableValue<long>(codec, PoliceXMm, e140 => PluginWire.WriteInt64(codec, e140, -1000000000L, 1000000000L))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("policeZMm", PluginWire.WriteNullableValue<long>(codec, PoliceZMm, e141 => PluginWire.WriteInt64(codec, e141, -1000000000L, 1000000000L))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pullOverOffer", PluginWire.WriteNullableRef<PullOverOffer>(codec, PullOverOffer, e142 => PluginWire.WriteModel(codec, e142))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pursuitState", PluginWire.WriteEnum<PursuitState>(codec, PursuitState, PursuitStateWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("shield", PluginWire.WriteNullableRef<PoliceShield>(codec, Shield, e143 => PluginWire.WriteModel(codec, e143))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("unit", PluginWire.WriteNullableValue<PoliceUnit>(codec, Unit, e144 => PluginWire.WriteEnum<PoliceUnit>(codec, e144, PoliceUnitWire.ToWire))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("unitStatus", PluginWire.WriteNullableRef<PoliceUnitStatus>(codec, UnitStatus, e145 => PluginWire.WriteModel(codec, e145))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("wantedLevel", PluginWire.WriteEnum<WantedLevel>(codec, WantedLevel, WantedLevelWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjection FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            PoliceEscort f_Escort = default;
            if (reader.TryTake("escort", out var e146)) f_Escort = PoliceEscort.FromJson(e146);
            var f_Events = PluginWire.ReadArray<PoliceProjectionEvent>(reader.Require("events"), 0, 8, e147 => PoliceProjectionEvent.FromJson(e147));
            var f_HeatBp = PluginWire.ReadInt64(reader.Require("heatBp"), 0L, 10000L);
            var f_HelicopterRemainingMs = PluginWire.ReadNullableValue<long>(reader.Require("helicopterRemainingMs"), e148 => PluginWire.ReadInt64(e148, 0L, 90000L));
            var f_PoliceSpeedMmPerSecond = PluginWire.ReadNullableValue<int>(reader.Require("policeSpeedMmPerSecond"), e149 => PluginWire.ReadInt32(e149, 0L, 100000L));
            var f_PoliceXMm = PluginWire.ReadNullableValue<long>(reader.Require("policeXMm"), e150 => PluginWire.ReadInt64(e150, -1000000000L, 1000000000L));
            var f_PoliceZMm = PluginWire.ReadNullableValue<long>(reader.Require("policeZMm"), e151 => PluginWire.ReadInt64(e151, -1000000000L, 1000000000L));
            var f_PullOverOffer = PluginWire.ReadNullableRef<PullOverOffer>(reader.Require("pullOverOffer"), e152 => PullOverOffer.FromJson(e152));
            var f_PursuitState = PluginWire.ReadEnum<PursuitState>(reader.Require("pursuitState"), PursuitStateWire.TryParse);
            var f_Shield = PluginWire.ReadNullableRef<PoliceShield>(reader.Require("shield"), e153 => PoliceShield.FromJson(e153));
            var f_Unit = PluginWire.ReadNullableValue<PoliceUnit>(reader.Require("unit"), e154 => PluginWire.ReadEnum<PoliceUnit>(e154, PoliceUnitWire.TryParse));
            var f_UnitStatus = PluginWire.ReadNullableRef<PoliceUnitStatus>(reader.Require("unitStatus"), e155 => PoliceUnitStatus.FromJson(e155));
            var f_WantedLevel = PluginWire.ReadEnum<WantedLevel>(reader.Require("wantedLevel"), WantedLevelWire.TryParse);
            reader.Finish();
            return new PoliceProjection
            {
                Escort = f_Escort,
                Events = f_Events,
                HeatBp = f_HeatBp,
                HelicopterRemainingMs = f_HelicopterRemainingMs,
                PoliceSpeedMmPerSecond = f_PoliceSpeedMmPerSecond,
                PoliceXMm = f_PoliceXMm,
                PoliceZMm = f_PoliceZMm,
                PullOverOffer = f_PullOverOffer,
                PursuitState = f_PursuitState,
                Shield = f_Shield,
                Unit = f_Unit,
                UnitStatus = f_UnitStatus,
                WantedLevel = f_WantedLevel,
            };
        }
    }

    /// <summary>`PoliceProjectionEvent` şemasının tipli karşılığı (üretilmiş): `oneOf` değişkenlerinden tam biri; etiket (`type`) ile seçilir.</summary>
    public sealed class PoliceProjectionEvent : IPackageRideModel
    {
        private readonly object _value;

        private PoliceProjectionEvent(PoliceProjectionEventKind kind, object value)
        {
            Kind = kind;
            _value = value;
        }

        /// <summary>Hangi değişkenin tutulduğu.</summary>
        public PoliceProjectionEventKind Kind { get; }

        /// <summary>Tutulan değişken nesnesi.</summary>
        public object Value => _value;

        /// <summary>`OffenseDetected` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromOffenseDetected(PoliceProjectionEventOffenseDetected value) => new PoliceProjectionEvent(PoliceProjectionEventKind.OffenseDetected, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `OffenseDetected` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetOffenseDetected(out PoliceProjectionEventOffenseDetected value)
        {
            if (Kind == PoliceProjectionEventKind.OffenseDetected) { value = (PoliceProjectionEventOffenseDetected)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`WantedLevelChanged` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromWantedLevelChanged(PoliceProjectionEventWantedLevelChanged value) => new PoliceProjectionEvent(PoliceProjectionEventKind.WantedLevelChanged, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `WantedLevelChanged` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetWantedLevelChanged(out PoliceProjectionEventWantedLevelChanged value)
        {
            if (Kind == PoliceProjectionEventKind.WantedLevelChanged) { value = (PoliceProjectionEventWantedLevelChanged)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PursuitStarted` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPursuitStarted(PoliceProjectionEventPursuitStarted value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PursuitStarted, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PursuitStarted` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPursuitStarted(out PoliceProjectionEventPursuitStarted value)
        {
            if (Kind == PoliceProjectionEventKind.PursuitStarted) { value = (PoliceProjectionEventPursuitStarted)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PursuitLost` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPursuitLost(PoliceProjectionEventPursuitLost value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PursuitLost, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PursuitLost` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPursuitLost(out PoliceProjectionEventPursuitLost value)
        {
            if (Kind == PoliceProjectionEventKind.PursuitLost) { value = (PoliceProjectionEventPursuitLost)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`Busted` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromBusted(PoliceProjectionEventBusted value) => new PoliceProjectionEvent(PoliceProjectionEventKind.Busted, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `Busted` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetBusted(out PoliceProjectionEventBusted value)
        {
            if (Kind == PoliceProjectionEventKind.Busted) { value = (PoliceProjectionEventBusted)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PulledOver` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPulledOver(PoliceProjectionEventPulledOver value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PulledOver, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PulledOver` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPulledOver(out PoliceProjectionEventPulledOver value)
        {
            if (Kind == PoliceProjectionEventKind.PulledOver) { value = (PoliceProjectionEventPulledOver)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PoliceUnitHit` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPoliceUnitHit(PoliceProjectionEventPoliceUnitHit value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PoliceUnitHit, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PoliceUnitHit` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPoliceUnitHit(out PoliceProjectionEventPoliceUnitHit value)
        {
            if (Kind == PoliceProjectionEventKind.PoliceUnitHit) { value = (PoliceProjectionEventPoliceUnitHit)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PoliceUnitWrecked` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPoliceUnitWrecked(PoliceProjectionEventPoliceUnitWrecked value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PoliceUnitWrecked, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PoliceUnitWrecked` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPoliceUnitWrecked(out PoliceProjectionEventPoliceUnitWrecked value)
        {
            if (Kind == PoliceProjectionEventKind.PoliceUnitWrecked) { value = (PoliceProjectionEventPoliceUnitWrecked)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PoliceBackupDispatched` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPoliceBackupDispatched(PoliceProjectionEventPoliceBackupDispatched value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PoliceBackupDispatched, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PoliceBackupDispatched` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPoliceBackupDispatched(out PoliceProjectionEventPoliceBackupDispatched value)
        {
            if (Kind == PoliceProjectionEventKind.PoliceBackupDispatched) { value = (PoliceProjectionEventPoliceBackupDispatched)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PoliceChaseCalledOff` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPoliceChaseCalledOff(PoliceProjectionEventPoliceChaseCalledOff value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PoliceChaseCalledOff, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PoliceChaseCalledOff` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPoliceChaseCalledOff(out PoliceProjectionEventPoliceChaseCalledOff value)
        {
            if (Kind == PoliceProjectionEventKind.PoliceChaseCalledOff) { value = (PoliceProjectionEventPoliceChaseCalledOff)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`PoliceSwatCalled` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static PoliceProjectionEvent FromPoliceSwatCalled(PoliceProjectionEventPoliceSwatCalled value) => new PoliceProjectionEvent(PoliceProjectionEventKind.PoliceSwatCalled, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `PoliceSwatCalled` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetPoliceSwatCalled(out PoliceProjectionEventPoliceSwatCalled value)
        {
            if (Kind == PoliceProjectionEventKind.PoliceSwatCalled) { value = (PoliceProjectionEventPoliceSwatCalled)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>Değişkeni tel JSON'una çevirir.</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Değişken boş ya da sözleşme dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            switch (Kind)
            {
                case PoliceProjectionEventKind.OffenseDetected: return ((PoliceProjectionEventOffenseDetected)_value).ToJson(codec);
                case PoliceProjectionEventKind.WantedLevelChanged: return ((PoliceProjectionEventWantedLevelChanged)_value).ToJson(codec);
                case PoliceProjectionEventKind.PursuitStarted: return ((PoliceProjectionEventPursuitStarted)_value).ToJson(codec);
                case PoliceProjectionEventKind.PursuitLost: return ((PoliceProjectionEventPursuitLost)_value).ToJson(codec);
                case PoliceProjectionEventKind.Busted: return ((PoliceProjectionEventBusted)_value).ToJson(codec);
                case PoliceProjectionEventKind.PulledOver: return ((PoliceProjectionEventPulledOver)_value).ToJson(codec);
                case PoliceProjectionEventKind.PoliceUnitHit: return ((PoliceProjectionEventPoliceUnitHit)_value).ToJson(codec);
                case PoliceProjectionEventKind.PoliceUnitWrecked: return ((PoliceProjectionEventPoliceUnitWrecked)_value).ToJson(codec);
                case PoliceProjectionEventKind.PoliceBackupDispatched: return ((PoliceProjectionEventPoliceBackupDispatched)_value).ToJson(codec);
                case PoliceProjectionEventKind.PoliceChaseCalledOff: return ((PoliceProjectionEventPoliceChaseCalledOff)_value).ToJson(codec);
                case PoliceProjectionEventKind.PoliceSwatCalled: return ((PoliceProjectionEventPoliceSwatCalled)_value).ToJson(codec);
                default: throw PluginWire.Fail("plugin_union_invalid", "package_ride.encode");
            }
        }

        /// <summary>Tel JSON'unu birleşime çözer.</summary>
        /// <param name="value">JSON değeri.</param>
        /// <returns>Birleşim.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: hiçbir (ya da birden çok) değişkene uymayan JSON.</exception>
        public static PoliceProjectionEvent FromJson(OpJson.JsonValue value)
        {
            var tag = PluginWire.PeekTag(value, "type");
            if (tag == null || !PoliceProjectionEventKindWire.TryParse(tag, out var kind)) throw PluginWire.Fail("plugin_union_unmatched", "package_ride.decode");
            switch (kind)
            {
                case PoliceProjectionEventKind.OffenseDetected: return FromOffenseDetected(PoliceProjectionEventOffenseDetected.FromJson(value));
                case PoliceProjectionEventKind.WantedLevelChanged: return FromWantedLevelChanged(PoliceProjectionEventWantedLevelChanged.FromJson(value));
                case PoliceProjectionEventKind.PursuitStarted: return FromPursuitStarted(PoliceProjectionEventPursuitStarted.FromJson(value));
                case PoliceProjectionEventKind.PursuitLost: return FromPursuitLost(PoliceProjectionEventPursuitLost.FromJson(value));
                case PoliceProjectionEventKind.Busted: return FromBusted(PoliceProjectionEventBusted.FromJson(value));
                case PoliceProjectionEventKind.PulledOver: return FromPulledOver(PoliceProjectionEventPulledOver.FromJson(value));
                case PoliceProjectionEventKind.PoliceUnitHit: return FromPoliceUnitHit(PoliceProjectionEventPoliceUnitHit.FromJson(value));
                case PoliceProjectionEventKind.PoliceUnitWrecked: return FromPoliceUnitWrecked(PoliceProjectionEventPoliceUnitWrecked.FromJson(value));
                case PoliceProjectionEventKind.PoliceBackupDispatched: return FromPoliceBackupDispatched(PoliceProjectionEventPoliceBackupDispatched.FromJson(value));
                case PoliceProjectionEventKind.PoliceChaseCalledOff: return FromPoliceChaseCalledOff(PoliceProjectionEventPoliceChaseCalledOff.FromJson(value));
                case PoliceProjectionEventKind.PoliceSwatCalled: return FromPoliceSwatCalled(PoliceProjectionEventPoliceSwatCalled.FromJson(value));
                default: throw PluginWire.Fail("plugin_union_unmatched", "package_ride.decode");
            }
        }
    }

    /// <summary>`PoliceProjectionEventBusted` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventBusted : IPackageRideModel
    {
        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("busted")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventBusted FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "busted");
            reader.Finish();
            return new PoliceProjectionEventBusted
            {
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventOffenseDetected` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventOffenseDetected : IPackageRideModel
    {
        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>`violation` alanı.</summary>
        public TrafficViolation Violation { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("offense_detected")));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("violation", PluginWire.WriteEnum<TrafficViolation>(codec, Violation, TrafficViolationWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventOffenseDetected FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "offense_detected");
            var f_Violation = PluginWire.ReadEnum<TrafficViolation>(reader.Require("violation"), TrafficViolationWire.TryParse);
            reader.Finish();
            return new PoliceProjectionEventOffenseDetected
            {
                ObservedAtMs = f_ObservedAtMs,
                Violation = f_Violation,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPoliceBackupDispatched` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPoliceBackupDispatched : IPackageRideModel
    {
        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("police_backup_dispatched")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPoliceBackupDispatched FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "police_backup_dispatched");
            reader.Finish();
            return new PoliceProjectionEventPoliceBackupDispatched
            {
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPoliceChaseCalledOff` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPoliceChaseCalledOff : IPackageRideModel
    {
        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("police_chase_called_off")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPoliceChaseCalledOff FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "police_chase_called_off");
            reader.Finish();
            return new PoliceProjectionEventPoliceChaseCalledOff
            {
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPoliceSwatCalled` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPoliceSwatCalled : IPackageRideModel
    {
        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("police_swat_called")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPoliceSwatCalled FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "police_swat_called");
            reader.Finish();
            return new PoliceProjectionEventPoliceSwatCalled
            {
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPoliceUnitHit` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPoliceUnitHit : IPackageRideModel
    {
        /// <summary>`hpMilli` alanı.</summary>
        public long HpMilli { get; set; }

        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("hpMilli", PluginWire.WriteInt64(codec, HpMilli, 0L, 220000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("police_unit_hit")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPoliceUnitHit FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_HpMilli = PluginWire.ReadInt64(reader.Require("hpMilli"), 0L, 220000L);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "police_unit_hit");
            reader.Finish();
            return new PoliceProjectionEventPoliceUnitHit
            {
                HpMilli = f_HpMilli,
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPoliceUnitWrecked` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPoliceUnitWrecked : IPackageRideModel
    {
        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("police_unit_wrecked")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPoliceUnitWrecked FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "police_unit_wrecked");
            reader.Finish();
            return new PoliceProjectionEventPoliceUnitWrecked
            {
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPulledOver` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPulledOver : IPackageRideModel
    {
        /// <summary>`fineCents` alanı.</summary>
        public long FineCents { get; set; }

        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fineCents", PluginWire.WriteInt64(codec, FineCents, 3500L, 3500L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("pulled_over")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPulledOver FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FineCents = PluginWire.ReadInt64(reader.Require("fineCents"), 3500L, 3500L);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "pulled_over");
            reader.Finish();
            return new PoliceProjectionEventPulledOver
            {
                FineCents = f_FineCents,
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPursuitLost` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPursuitLost : IPackageRideModel
    {
        /// <summary>`observedAtMs` alanı.</summary>
        public long ObservedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("observedAtMs", PluginWire.WriteInt64(codec, ObservedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("pursuit_lost")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPursuitLost FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ObservedAtMs = PluginWire.ReadInt64(reader.Require("observedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "pursuit_lost");
            reader.Finish();
            return new PoliceProjectionEventPursuitLost
            {
                ObservedAtMs = f_ObservedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventPursuitStarted` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventPursuitStarted : IPackageRideModel
    {
        /// <summary>`startedAtMs` alanı.</summary>
        public long StartedAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("startedAtMs", PluginWire.WriteInt64(codec, StartedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("pursuit_started")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventPursuitStarted FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_StartedAtMs = PluginWire.ReadInt64(reader.Require("startedAtMs"), 0L, long.MaxValue);
            reader.RequireTag("type", "pursuit_started");
            reader.Finish();
            return new PoliceProjectionEventPursuitStarted
            {
                StartedAtMs = f_StartedAtMs,
            };
        }
    }

    /// <summary>`PoliceProjectionEventWantedLevelChanged` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceProjectionEventWantedLevelChanged : IPackageRideModel
    {
        /// <summary>`cause` alanı.</summary>
        public WantedCause Cause { get; set; }

        /// <summary>`from` alanı.</summary>
        public WantedLevel From { get; set; }

        /// <summary>`to` alanı.</summary>
        public WantedLevel To { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cause", PluginWire.WriteEnum<WantedCause>(codec, Cause, WantedCauseWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("from", PluginWire.WriteEnum<WantedLevel>(codec, From, WantedLevelWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("to", PluginWire.WriteEnum<WantedLevel>(codec, To, WantedLevelWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("wanted_level_changed")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceProjectionEventWantedLevelChanged FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Cause = PluginWire.ReadEnum<WantedCause>(reader.Require("cause"), WantedCauseWire.TryParse);
            var f_From = PluginWire.ReadEnum<WantedLevel>(reader.Require("from"), WantedLevelWire.TryParse);
            var f_To = PluginWire.ReadEnum<WantedLevel>(reader.Require("to"), WantedLevelWire.TryParse);
            reader.RequireTag("type", "wanted_level_changed");
            reader.Finish();
            return new PoliceProjectionEventWantedLevelChanged
            {
                Cause = f_Cause,
                From = f_From,
                To = f_To,
            };
        }
    }

    /// <summary>`PolicePullOverInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PolicePullOverInput : IPackageRideModel
    {
        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PolicePullOverInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new PolicePullOverInput
            {
                ExpectedVersion = f_ExpectedVersion,
            };
        }
    }

    /// <summary>`PolicePullOverOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PolicePullOverOutput : IPackageRideModel
    {
        /// <summary>`fine` alanı.</summary>
        public PullOverFine Fine { get; set; }

        /// <summary>`fineEventId` alanı.</summary>
        public global::System.Guid FineEventId { get; set; }

        /// <summary>`ledgerCorrelationId` alanı.</summary>
        public global::System.Guid? LedgerCorrelationId { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>`walletBalanceMinor` alanı.</summary>
        public long WalletBalanceMinor { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fine", PluginWire.WriteModel(codec, Fine)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fineEventId", PluginWire.WriteUuid(codec, FineEventId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ledgerCorrelationId", PluginWire.WriteNullableValue<global::System.Guid>(codec, LedgerCorrelationId, e156 => PluginWire.WriteUuid(codec, e156))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletBalanceMinor", PluginWire.WriteInt64(codec, WalletBalanceMinor, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PolicePullOverOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Fine = PullOverFine.FromJson(reader.Require("fine"));
            var f_FineEventId = PluginWire.ReadUuid(reader.Require("fineEventId"));
            var f_LedgerCorrelationId = PluginWire.ReadNullableValue<global::System.Guid>(reader.Require("ledgerCorrelationId"), e157 => PluginWire.ReadUuid(e157));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            var f_WalletBalanceMinor = PluginWire.ReadInt64(reader.Require("walletBalanceMinor"), 0L, long.MaxValue);
            reader.Finish();
            return new PolicePullOverOutput
            {
                Fine = f_Fine,
                FineEventId = f_FineEventId,
                LedgerCorrelationId = f_LedgerCorrelationId,
                Version = f_Version,
                WalletBalanceMinor = f_WalletBalanceMinor,
            };
        }
    }

    /// <summary>`PoliceShield` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceShield : IPackageRideModel
    {
        /// <summary>`kind` alanı.</summary>
        public PoliceShieldKind Kind { get; set; }

        /// <summary>`remainingMs` alanı.</summary>
        public long RemainingMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<PoliceShieldKind>(codec, Kind, PoliceShieldKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("remainingMs", PluginWire.WriteInt64(codec, RemainingMs, 0L, 240000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceShield FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Kind = PluginWire.ReadEnum<PoliceShieldKind>(reader.Require("kind"), PoliceShieldKindWire.TryParse);
            var f_RemainingMs = PluginWire.ReadInt64(reader.Require("remainingMs"), 0L, 240000L);
            reader.Finish();
            return new PoliceShield
            {
                Kind = f_Kind,
                RemainingMs = f_RemainingMs,
            };
        }
    }

    /// <summary>`PoliceUnitStatus` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PoliceUnitStatus : IPackageRideModel
    {
        /// <summary>`backupsLeft` alanı.</summary>
        public long BackupsLeft { get; set; }

        /// <summary>`hpMilli` alanı.</summary>
        public long HpMilli { get; set; }

        /// <summary>`maxHpMilli` alanı.</summary>
        public long MaxHpMilli { get; set; }

        /// <summary>`phase` alanı.</summary>
        public PoliceUnitPhase Phase { get; set; }

        /// <summary>`phaseRemainingMs` alanı.</summary>
        public long? PhaseRemainingMs { get; set; }

        /// <summary>`yawMilliRad` alanı.</summary>
        public int YawMilliRad { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("backupsLeft", PluginWire.WriteInt64(codec, BackupsLeft, 0L, 2L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("hpMilli", PluginWire.WriteInt64(codec, HpMilli, 0L, 220000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("maxHpMilli", PluginWire.WriteInt64(codec, MaxHpMilli, 100000L, 220000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("phase", PluginWire.WriteEnum<PoliceUnitPhase>(codec, Phase, PoliceUnitPhaseWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("phaseRemainingMs", PluginWire.WriteNullableValue<long>(codec, PhaseRemainingMs, e158 => PluginWire.WriteInt64(codec, e158, 0L, 4500L))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("yawMilliRad", PluginWire.WriteInt32(codec, YawMilliRad, 0L, 6283184L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PoliceUnitStatus FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BackupsLeft = PluginWire.ReadInt64(reader.Require("backupsLeft"), 0L, 2L);
            var f_HpMilli = PluginWire.ReadInt64(reader.Require("hpMilli"), 0L, 220000L);
            var f_MaxHpMilli = PluginWire.ReadInt64(reader.Require("maxHpMilli"), 100000L, 220000L);
            var f_Phase = PluginWire.ReadEnum<PoliceUnitPhase>(reader.Require("phase"), PoliceUnitPhaseWire.TryParse);
            var f_PhaseRemainingMs = PluginWire.ReadNullableValue<long>(reader.Require("phaseRemainingMs"), e159 => PluginWire.ReadInt64(e159, 0L, 4500L));
            var f_YawMilliRad = PluginWire.ReadInt32(reader.Require("yawMilliRad"), 0L, 6283184L);
            reader.Finish();
            return new PoliceUnitStatus
            {
                BackupsLeft = f_BackupsLeft,
                HpMilli = f_HpMilli,
                MaxHpMilli = f_MaxHpMilli,
                Phase = f_Phase,
                PhaseRemainingMs = f_PhaseRemainingMs,
                YawMilliRad = f_YawMilliRad,
            };
        }
    }

    /// <summary>`PresenceEmote` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PresenceEmote : IPackageRideModel
    {
        /// <summary>`atMs` alanı.</summary>
        public long AtMs { get; set; }

        /// <summary>`id` alanı.</summary>
        public Emote Id { get; set; }

        /// <summary>`seq` alanı.</summary>
        public long Seq { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("atMs", PluginWire.WriteInt64(codec, AtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("id", PluginWire.WriteEnum<Emote>(codec, Id, EmoteWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seq", PluginWire.WriteInt64(codec, Seq, 1L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PresenceEmote FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AtMs = PluginWire.ReadInt64(reader.Require("atMs"), 0L, long.MaxValue);
            var f_Id = PluginWire.ReadEnum<Emote>(reader.Require("id"), EmoteWire.TryParse);
            var f_Seq = PluginWire.ReadInt64(reader.Require("seq"), 1L, long.MaxValue);
            reader.Finish();
            return new PresenceEmote
            {
                AtMs = f_AtMs,
                Id = f_Id,
                Seq = f_Seq,
            };
        }
    }

    /// <summary>`PresenceHorn` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PresenceHorn : IPackageRideModel
    {
        /// <summary>`atMs` alanı.</summary>
        public long AtMs { get; set; }

        /// <summary>`kind` alanı.</summary>
        public FleetGarageHorn Kind { get; set; }

        /// <summary>`seq` alanı.</summary>
        public long Seq { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("atMs", PluginWire.WriteInt64(codec, AtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<FleetGarageHorn>(codec, Kind, FleetGarageHornWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seq", PluginWire.WriteInt64(codec, Seq, 1L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PresenceHorn FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AtMs = PluginWire.ReadInt64(reader.Require("atMs"), 0L, long.MaxValue);
            var f_Kind = PluginWire.ReadEnum<FleetGarageHorn>(reader.Require("kind"), FleetGarageHornWire.TryParse);
            var f_Seq = PluginWire.ReadInt64(reader.Require("seq"), 1L, long.MaxValue);
            reader.Finish();
            return new PresenceHorn
            {
                AtMs = f_AtMs,
                Kind = f_Kind,
                Seq = f_Seq,
            };
        }
    }

    /// <summary>`PresenceInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PresenceInput : IPackageRideModel
    {
        /// <summary>`emote` alanı (isteğe bağlı; null = yok).</summary>
        public Emote? Emote { get; set; }

        /// <summary>`horn` alanı (isteğe bağlı; null = yok).</summary>
        public bool? Horn { get; set; }

        /// <summary>`lights` alanı (isteğe bağlı; null = yok).</summary>
        public HeadlightMode? Lights { get; set; }

        /// <summary>`tick` alanı.</summary>
        public long Tick { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (Emote.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("emote", PluginWire.WriteEnum<Emote>(codec, Emote.Value, EmoteWire.ToWire)));
            if (Horn.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("horn", PluginWire.WriteBool(codec, Horn.Value)));
            if (Lights.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lights", PluginWire.WriteEnum<HeadlightMode>(codec, Lights.Value, HeadlightModeWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tick", PluginWire.WriteInt64(codec, Tick, 0L, 9000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PresenceInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            Emote? f_Emote = default;
            if (reader.TryTake("emote", out var e160)) f_Emote = PluginWire.ReadEnum<Emote>(e160, EmoteWire.TryParse);
            bool? f_Horn = default;
            if (reader.TryTake("horn", out var e161)) f_Horn = PluginWire.ReadBool(e161);
            HeadlightMode? f_Lights = default;
            if (reader.TryTake("lights", out var e162)) f_Lights = PluginWire.ReadEnum<HeadlightMode>(e162, HeadlightModeWire.TryParse);
            var f_Tick = PluginWire.ReadInt64(reader.Require("tick"), 0L, 9000000000L);
            reader.Finish();
            return new PresenceInput
            {
                Emote = f_Emote,
                Horn = f_Horn,
                Lights = f_Lights,
                Tick = f_Tick,
            };
        }
    }

    /// <summary>`PresencePolice` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PresencePolice : IPackageRideModel
    {
        /// <summary>`escort` alanı (isteğe bağlı; null = yok).</summary>
        public PresencePoliceEscort Escort { get; set; }

        /// <summary>`headingMicroRad` alanı (isteğe bağlı; null = yok).</summary>
        public int? HeadingMicroRad { get; set; }

        /// <summary>`helicopter` alanı.</summary>
        public bool Helicopter { get; set; }

        /// <summary>`hp` alanı (isteğe bağlı; null = yok).</summary>
        public int? Hp { get; set; }

        /// <summary>`phase` alanı (isteğe bağlı; null = yok).</summary>
        public PoliceUnitPhase? Phase { get; set; }

        /// <summary>`speedMmPerSecond` alanı (isteğe bağlı; null = yok).</summary>
        public int? SpeedMmPerSecond { get; set; }

        /// <summary>`unit` alanı (isteğe bağlı; null = yok).</summary>
        public PoliceUnit? Unit { get; set; }

        /// <summary>`wantedLevel` alanı.</summary>
        public WantedLevel WantedLevel { get; set; }

        /// <summary>`xMm` alanı (isteğe bağlı; null = yok).</summary>
        public long? XMm { get; set; }

        /// <summary>`zMm` alanı (isteğe bağlı; null = yok).</summary>
        public long? ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (Escort != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("escort", PluginWire.WriteModel(codec, Escort)));
            if (HeadingMicroRad.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("headingMicroRad", PluginWire.WriteInt32(codec, HeadingMicroRad.Value, 0L, 6283185L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("helicopter", PluginWire.WriteBool(codec, Helicopter)));
            if (Hp.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("hp", PluginWire.WriteInt32(codec, Hp.Value, 0L, 220L)));
            if (Phase.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("phase", PluginWire.WriteEnum<PoliceUnitPhase>(codec, Phase.Value, PoliceUnitPhaseWire.ToWire)));
            if (SpeedMmPerSecond.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("speedMmPerSecond", PluginWire.WriteInt32(codec, SpeedMmPerSecond.Value, 0L, 100000L)));
            if (Unit.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("unit", PluginWire.WriteEnum<PoliceUnit>(codec, Unit.Value, PoliceUnitWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("wantedLevel", PluginWire.WriteEnum<WantedLevel>(codec, WantedLevel, WantedLevelWire.ToWire)));
            if (XMm.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm.Value, -1000000000L, 1000000000L)));
            if (ZMm.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm.Value, -1000000000L, 1000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PresencePolice FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            PresencePoliceEscort f_Escort = default;
            if (reader.TryTake("escort", out var e163)) f_Escort = PresencePoliceEscort.FromJson(e163);
            int? f_HeadingMicroRad = default;
            if (reader.TryTake("headingMicroRad", out var e164)) f_HeadingMicroRad = PluginWire.ReadInt32(e164, 0L, 6283185L);
            var f_Helicopter = PluginWire.ReadBool(reader.Require("helicopter"));
            int? f_Hp = default;
            if (reader.TryTake("hp", out var e165)) f_Hp = PluginWire.ReadInt32(e165, 0L, 220L);
            PoliceUnitPhase? f_Phase = default;
            if (reader.TryTake("phase", out var e166)) f_Phase = PluginWire.ReadEnum<PoliceUnitPhase>(e166, PoliceUnitPhaseWire.TryParse);
            int? f_SpeedMmPerSecond = default;
            if (reader.TryTake("speedMmPerSecond", out var e167)) f_SpeedMmPerSecond = PluginWire.ReadInt32(e167, 0L, 100000L);
            PoliceUnit? f_Unit = default;
            if (reader.TryTake("unit", out var e168)) f_Unit = PluginWire.ReadEnum<PoliceUnit>(e168, PoliceUnitWire.TryParse);
            var f_WantedLevel = PluginWire.ReadEnum<WantedLevel>(reader.Require("wantedLevel"), WantedLevelWire.TryParse);
            long? f_XMm = default;
            if (reader.TryTake("xMm", out var e169)) f_XMm = PluginWire.ReadInt64(e169, -1000000000L, 1000000000L);
            long? f_ZMm = default;
            if (reader.TryTake("zMm", out var e170)) f_ZMm = PluginWire.ReadInt64(e170, -1000000000L, 1000000000L);
            reader.Finish();
            return new PresencePolice
            {
                Escort = f_Escort,
                HeadingMicroRad = f_HeadingMicroRad,
                Helicopter = f_Helicopter,
                Hp = f_Hp,
                Phase = f_Phase,
                SpeedMmPerSecond = f_SpeedMmPerSecond,
                Unit = f_Unit,
                WantedLevel = f_WantedLevel,
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`PresencePoliceEscort` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PresencePoliceEscort : IPackageRideModel
    {
        /// <summary>`headingMicroRad` alanı.</summary>
        public int HeadingMicroRad { get; set; }

        /// <summary>`hp` alanı (isteğe bağlı; null = yok).</summary>
        public int? Hp { get; set; }

        /// <summary>`phase` alanı.</summary>
        public PoliceUnitPhase Phase { get; set; }

        /// <summary>`speedMmPerSecond` alanı.</summary>
        public int SpeedMmPerSecond { get; set; }

        /// <summary>`xMm` alanı.</summary>
        public long XMm { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public long ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("headingMicroRad", PluginWire.WriteInt32(codec, HeadingMicroRad, 0L, 6283185L)));
            if (Hp.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("hp", PluginWire.WriteInt32(codec, Hp.Value, 0L, 220L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("phase", PluginWire.WriteEnum<PoliceUnitPhase>(codec, Phase, PoliceUnitPhaseWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("speedMmPerSecond", PluginWire.WriteInt32(codec, SpeedMmPerSecond, 0L, 100000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm, -1000000000L, 1000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PresencePoliceEscort FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_HeadingMicroRad = PluginWire.ReadInt32(reader.Require("headingMicroRad"), 0L, 6283185L);
            int? f_Hp = default;
            if (reader.TryTake("hp", out var e171)) f_Hp = PluginWire.ReadInt32(e171, 0L, 220L);
            var f_Phase = PluginWire.ReadEnum<PoliceUnitPhase>(reader.Require("phase"), PoliceUnitPhaseWire.TryParse);
            var f_SpeedMmPerSecond = PluginWire.ReadInt32(reader.Require("speedMmPerSecond"), 0L, 100000L);
            var f_XMm = PluginWire.ReadInt64(reader.Require("xMm"), -1000000000L, 1000000000L);
            var f_ZMm = PluginWire.ReadInt64(reader.Require("zMm"), -1000000000L, 1000000000L);
            reader.Finish();
            return new PresencePoliceEscort
            {
                HeadingMicroRad = f_HeadingMicroRad,
                Hp = f_Hp,
                Phase = f_Phase,
                SpeedMmPerSecond = f_SpeedMmPerSecond,
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`PresencePoliceOutcome` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PresencePoliceOutcome : IPackageRideModel
    {
        /// <summary>`atMs` alanı.</summary>
        public long AtMs { get; set; }

        /// <summary>`kind` alanı.</summary>
        public PoliceOutcomeKind Kind { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("atMs", PluginWire.WriteInt64(codec, AtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<PoliceOutcomeKind>(codec, Kind, PoliceOutcomeKindWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PresencePoliceOutcome FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AtMs = PluginWire.ReadInt64(reader.Require("atMs"), 0L, long.MaxValue);
            var f_Kind = PluginWire.ReadEnum<PoliceOutcomeKind>(reader.Require("kind"), PoliceOutcomeKindWire.TryParse);
            reader.Finish();
            return new PresencePoliceOutcome
            {
                AtMs = f_AtMs,
                Kind = f_Kind,
            };
        }
    }

    /// <summary>`PresenceState` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PresenceState : IPackageRideModel
    {
        /// <summary>`brokenPropIds` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Collections.Generic.IReadOnlyList<int> BrokenPropIds { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public PresenceStateCityId CityId { get; set; }

        /// <summary>`conditionBp` alanı (isteğe bağlı; null = yok).</summary>
        public long? ConditionBp { get; set; }

        /// <summary>`controls` alanı (isteğe bağlı; null = yok).</summary>
        public int? Controls { get; set; }

        /// <summary>`displayName` alanı.</summary>
        public string DisplayName { get; set; }

        /// <summary>`emote` alanı (isteğe bağlı; null = yok).</summary>
        public PresenceEmote Emote { get; set; }

        /// <summary>`fuelEmpty` alanı (isteğe bağlı; null = yok).</summary>
        public bool? FuelEmpty { get; set; }

        /// <summary>`headingMicroRad` alanı.</summary>
        public int HeadingMicroRad { get; set; }

        /// <summary>`horn` alanı (isteğe bağlı; null = yok).</summary>
        public PresenceHorn Horn { get; set; }

        /// <summary>`knockedWalkers` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Collections.Generic.IReadOnlyList<KnockedWalker> KnockedWalkers { get; set; }

        /// <summary>`lastImpact` alanı (isteğe bağlı; null = yok).</summary>
        public LastImpact LastImpact { get; set; }

        /// <summary>`lateralSpeedMmPerSecond` alanı (isteğe bağlı; null = yok).</summary>
        public int? LateralSpeedMmPerSecond { get; set; }

        /// <summary>`npcOffsets` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Collections.Generic.IReadOnlyList<NpcOffset> NpcOffsets { get; set; }

        /// <summary>`paint` alanı.</summary>
        public FleetGaragePaint Paint { get; set; }

        /// <summary>`paused` alanı (isteğe bağlı; null = yok).</summary>
        public bool? Paused { get; set; }

        /// <summary>`police` alanı (isteğe bağlı; null = yok).</summary>
        public PresencePolice Police { get; set; }

        /// <summary>`policeOutcome` alanı (isteğe bağlı; null = yok).</summary>
        public PresencePoliceOutcome PoliceOutcome { get; set; }

        /// <summary>`sourceTick` alanı.</summary>
        public long SourceTick { get; set; }

        /// <summary>`speedMmPerSecond` alanı.</summary>
        public int SpeedMmPerSecond { get; set; }

        /// <summary>`spinMicroRadPerSecond` alanı (isteğe bağlı; null = yok).</summary>
        public int? SpinMicroRadPerSecond { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>`xMm` alanı.</summary>
        public long XMm { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public long ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (BrokenPropIds != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("brokenPropIds", PluginWire.WriteArray<int>(codec, BrokenPropIds, 0, 4, e172 => PluginWire.WriteInt32(codec, e172, 0L, 65535L))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<PresenceStateCityId>(codec, CityId, PresenceStateCityIdWire.ToWire)));
            if (ConditionBp.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("conditionBp", PluginWire.WriteInt64(codec, ConditionBp.Value, 0L, 10000L)));
            if (Controls.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("controls", PluginWire.WriteInt32(codec, Controls.Value, 1L, 255L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("displayName", PluginWire.WriteString(codec, DisplayName, 1, 24, 0)));
            if (Emote != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("emote", PluginWire.WriteModel(codec, Emote)));
            if (FuelEmpty.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fuelEmpty", PluginWire.WriteBool(codec, FuelEmpty.Value)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("headingMicroRad", PluginWire.WriteInt32(codec, HeadingMicroRad, 0L, 6283185L)));
            if (Horn != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("horn", PluginWire.WriteModel(codec, Horn)));
            if (KnockedWalkers != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("knockedWalkers", PluginWire.WriteArray<KnockedWalker>(codec, KnockedWalkers, 0, 4, e173 => PluginWire.WriteModel(codec, e173))));
            if (LastImpact != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lastImpact", PluginWire.WriteModel(codec, LastImpact)));
            if (LateralSpeedMmPerSecond.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lateralSpeedMmPerSecond", PluginWire.WriteInt32(codec, LateralSpeedMmPerSecond.Value, -90000L, 90000L)));
            if (NpcOffsets != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("npcOffsets", PluginWire.WriteArray<NpcOffset>(codec, NpcOffsets, 0, 4, e174 => PluginWire.WriteModel(codec, e174))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paint", PluginWire.WriteEnum<FleetGaragePaint>(codec, Paint, FleetGaragePaintWire.ToWire)));
            if (Paused.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paused", PluginWire.WriteBool(codec, Paused.Value)));
            if (Police != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("police", PluginWire.WriteModel(codec, Police)));
            if (PoliceOutcome != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("policeOutcome", PluginWire.WriteModel(codec, PoliceOutcome)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("sourceTick", PluginWire.WriteInt64(codec, SourceTick, 0L, 9000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("speedMmPerSecond", PluginWire.WriteInt32(codec, SpeedMmPerSecond, -90000L, 90000L)));
            if (SpinMicroRadPerSecond.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("spinMicroRadPerSecond", PluginWire.WriteInt32(codec, SpinMicroRadPerSecond.Value, -4500000L, 4500000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 1, 64, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm, -1000000000L, 1000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PresenceState FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            global::System.Collections.Generic.IReadOnlyList<int> f_BrokenPropIds = default;
            if (reader.TryTake("brokenPropIds", out var e175)) f_BrokenPropIds = PluginWire.ReadArray<int>(e175, 0, 4, e176 => PluginWire.ReadInt32(e176, 0L, 65535L));
            var f_CityId = PluginWire.ReadEnum<PresenceStateCityId>(reader.Require("cityId"), PresenceStateCityIdWire.TryParse);
            long? f_ConditionBp = default;
            if (reader.TryTake("conditionBp", out var e177)) f_ConditionBp = PluginWire.ReadInt64(e177, 0L, 10000L);
            int? f_Controls = default;
            if (reader.TryTake("controls", out var e178)) f_Controls = PluginWire.ReadInt32(e178, 1L, 255L);
            var f_DisplayName = PluginWire.ReadString(reader.Require("displayName"), 1, 24, 0);
            PresenceEmote f_Emote = default;
            if (reader.TryTake("emote", out var e179)) f_Emote = PresenceEmote.FromJson(e179);
            bool? f_FuelEmpty = default;
            if (reader.TryTake("fuelEmpty", out var e180)) f_FuelEmpty = PluginWire.ReadBool(e180);
            var f_HeadingMicroRad = PluginWire.ReadInt32(reader.Require("headingMicroRad"), 0L, 6283185L);
            PresenceHorn f_Horn = default;
            if (reader.TryTake("horn", out var e181)) f_Horn = PresenceHorn.FromJson(e181);
            global::System.Collections.Generic.IReadOnlyList<KnockedWalker> f_KnockedWalkers = default;
            if (reader.TryTake("knockedWalkers", out var e182)) f_KnockedWalkers = PluginWire.ReadArray<KnockedWalker>(e182, 0, 4, e183 => KnockedWalker.FromJson(e183));
            LastImpact f_LastImpact = default;
            if (reader.TryTake("lastImpact", out var e184)) f_LastImpact = LastImpact.FromJson(e184);
            int? f_LateralSpeedMmPerSecond = default;
            if (reader.TryTake("lateralSpeedMmPerSecond", out var e185)) f_LateralSpeedMmPerSecond = PluginWire.ReadInt32(e185, -90000L, 90000L);
            global::System.Collections.Generic.IReadOnlyList<NpcOffset> f_NpcOffsets = default;
            if (reader.TryTake("npcOffsets", out var e186)) f_NpcOffsets = PluginWire.ReadArray<NpcOffset>(e186, 0, 4, e187 => NpcOffset.FromJson(e187));
            var f_Paint = PluginWire.ReadEnum<FleetGaragePaint>(reader.Require("paint"), FleetGaragePaintWire.TryParse);
            bool? f_Paused = default;
            if (reader.TryTake("paused", out var e188)) f_Paused = PluginWire.ReadBool(e188);
            PresencePolice f_Police = default;
            if (reader.TryTake("police", out var e189)) f_Police = PresencePolice.FromJson(e189);
            PresencePoliceOutcome f_PoliceOutcome = default;
            if (reader.TryTake("policeOutcome", out var e190)) f_PoliceOutcome = PresencePoliceOutcome.FromJson(e190);
            var f_SourceTick = PluginWire.ReadInt64(reader.Require("sourceTick"), 0L, 9000000000L);
            var f_SpeedMmPerSecond = PluginWire.ReadInt32(reader.Require("speedMmPerSecond"), -90000L, 90000L);
            int? f_SpinMicroRadPerSecond = default;
            if (reader.TryTake("spinMicroRadPerSecond", out var e191)) f_SpinMicroRadPerSecond = PluginWire.ReadInt32(e191, -4500000L, 4500000L);
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 1, 64, 0);
            var f_XMm = PluginWire.ReadInt64(reader.Require("xMm"), -1000000000L, 1000000000L);
            var f_ZMm = PluginWire.ReadInt64(reader.Require("zMm"), -1000000000L, 1000000000L);
            reader.Finish();
            return new PresenceState
            {
                BrokenPropIds = f_BrokenPropIds,
                CityId = f_CityId,
                ConditionBp = f_ConditionBp,
                Controls = f_Controls,
                DisplayName = f_DisplayName,
                Emote = f_Emote,
                FuelEmpty = f_FuelEmpty,
                HeadingMicroRad = f_HeadingMicroRad,
                Horn = f_Horn,
                KnockedWalkers = f_KnockedWalkers,
                LastImpact = f_LastImpact,
                LateralSpeedMmPerSecond = f_LateralSpeedMmPerSecond,
                NpcOffsets = f_NpcOffsets,
                Paint = f_Paint,
                Paused = f_Paused,
                Police = f_Police,
                PoliceOutcome = f_PoliceOutcome,
                SourceTick = f_SourceTick,
                SpeedMmPerSecond = f_SpeedMmPerSecond,
                SpinMicroRadPerSecond = f_SpinMicroRadPerSecond,
                VehicleId = f_VehicleId,
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`ProgressionStats` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class ProgressionStats : IPackageRideModel
    {
        /// <summary>`bestRaceMs` alanı.</summary>
        public long? BestRaceMs { get; set; }

        /// <summary>`bestStreak` alanı.</summary>
        public long BestStreak { get; set; }

        /// <summary>`bestTipCents` alanı.</summary>
        public long BestTipCents { get; set; }

        /// <summary>`currentStreak` alanı.</summary>
        public long CurrentStreak { get; set; }

        /// <summary>`deliveries` alanı.</summary>
        public long Deliveries { get; set; }

        /// <summary>`earningsCents` alanı.</summary>
        public long EarningsCents { get; set; }

        /// <summary>`earningsHistory` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<EarningsDayView> EarningsHistory { get; set; }

        /// <summary>`lastPoliceFine` alanı.</summary>
        public LastPoliceFine LastPoliceFine { get; set; }

        /// <summary>`level` alanı.</summary>
        public long Level { get; set; }

        /// <summary>`loginBonus` alanı.</summary>
        public LoginBonusView LoginBonus { get; set; }

        /// <summary>`ratingX100` alanı.</summary>
        public long RatingX100 { get; set; }

        /// <summary>`tipsTotalCents` alanı.</summary>
        public long TipsTotalCents { get; set; }

        /// <summary>`today` alanı.</summary>
        public DailyStatsView Today { get; set; }

        /// <summary>`xp` alanı.</summary>
        public long Xp { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bestRaceMs", PluginWire.WriteNullableValue<long>(codec, BestRaceMs, e192 => PluginWire.WriteInt64(codec, e192, 0L, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bestStreak", PluginWire.WriteInt64(codec, BestStreak, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bestTipCents", PluginWire.WriteInt64(codec, BestTipCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("currentStreak", PluginWire.WriteInt64(codec, CurrentStreak, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("deliveries", PluginWire.WriteInt64(codec, Deliveries, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("earningsCents", PluginWire.WriteInt64(codec, EarningsCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("earningsHistory", PluginWire.WriteArray<EarningsDayView>(codec, EarningsHistory, 0, 14, e193 => PluginWire.WriteModel(codec, e193))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lastPoliceFine", PluginWire.WriteNullableRef<LastPoliceFine>(codec, LastPoliceFine, e194 => PluginWire.WriteModel(codec, e194))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("level", PluginWire.WriteInt64(codec, Level, 1L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("loginBonus", PluginWire.WriteModel(codec, LoginBonus)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ratingX100", PluginWire.WriteInt64(codec, RatingX100, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tipsTotalCents", PluginWire.WriteInt64(codec, TipsTotalCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("today", PluginWire.WriteModel(codec, Today)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xp", PluginWire.WriteInt64(codec, Xp, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static ProgressionStats FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BestRaceMs = PluginWire.ReadNullableValue<long>(reader.Require("bestRaceMs"), e195 => PluginWire.ReadInt64(e195, 0L, long.MaxValue));
            var f_BestStreak = PluginWire.ReadInt64(reader.Require("bestStreak"), 0L, long.MaxValue);
            var f_BestTipCents = PluginWire.ReadInt64(reader.Require("bestTipCents"), 0L, long.MaxValue);
            var f_CurrentStreak = PluginWire.ReadInt64(reader.Require("currentStreak"), 0L, long.MaxValue);
            var f_Deliveries = PluginWire.ReadInt64(reader.Require("deliveries"), 0L, long.MaxValue);
            var f_EarningsCents = PluginWire.ReadInt64(reader.Require("earningsCents"), 0L, long.MaxValue);
            var f_EarningsHistory = PluginWire.ReadArray<EarningsDayView>(reader.Require("earningsHistory"), 0, 14, e196 => EarningsDayView.FromJson(e196));
            var f_LastPoliceFine = PluginWire.ReadNullableRef<LastPoliceFine>(reader.Require("lastPoliceFine"), e197 => LastPoliceFine.FromJson(e197));
            var f_Level = PluginWire.ReadInt64(reader.Require("level"), 1L, long.MaxValue);
            var f_LoginBonus = LoginBonusView.FromJson(reader.Require("loginBonus"));
            var f_RatingX100 = PluginWire.ReadInt64(reader.Require("ratingX100"), 0L, long.MaxValue);
            var f_TipsTotalCents = PluginWire.ReadInt64(reader.Require("tipsTotalCents"), 0L, long.MaxValue);
            var f_Today = DailyStatsView.FromJson(reader.Require("today"));
            var f_Xp = PluginWire.ReadInt64(reader.Require("xp"), 0L, long.MaxValue);
            reader.Finish();
            return new ProgressionStats
            {
                BestRaceMs = f_BestRaceMs,
                BestStreak = f_BestStreak,
                BestTipCents = f_BestTipCents,
                CurrentStreak = f_CurrentStreak,
                Deliveries = f_Deliveries,
                EarningsCents = f_EarningsCents,
                EarningsHistory = f_EarningsHistory,
                LastPoliceFine = f_LastPoliceFine,
                Level = f_Level,
                LoginBonus = f_LoginBonus,
                RatingX100 = f_RatingX100,
                TipsTotalCents = f_TipsTotalCents,
                Today = f_Today,
                Xp = f_Xp,
            };
        }
    }

    /// <summary>`PullOverFine` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PullOverFine : IPackageRideModel
    {
        /// <summary>`fineCents` alanı.</summary>
        public long FineCents { get; set; }

        /// <summary>`paidCents` alanı.</summary>
        public long PaidCents { get; set; }

        /// <summary>`pulledOverAtMs` alanı.</summary>
        public long PulledOverAtMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fineCents", PluginWire.WriteInt64(codec, FineCents, 3500L, 3500L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paidCents", PluginWire.WriteInt64(codec, PaidCents, 0L, 3500L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pulledOverAtMs", PluginWire.WriteInt64(codec, PulledOverAtMs, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PullOverFine FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FineCents = PluginWire.ReadInt64(reader.Require("fineCents"), 3500L, 3500L);
            var f_PaidCents = PluginWire.ReadInt64(reader.Require("paidCents"), 0L, 3500L);
            var f_PulledOverAtMs = PluginWire.ReadInt64(reader.Require("pulledOverAtMs"), 0L, long.MaxValue);
            reader.Finish();
            return new PullOverFine
            {
                FineCents = f_FineCents,
                PaidCents = f_PaidCents,
                PulledOverAtMs = f_PulledOverAtMs,
            };
        }
    }

    /// <summary>`PullOverOffer` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class PullOverOffer : IPackageRideModel
    {
        /// <summary>`fineCents` alanı.</summary>
        public long FineCents { get; set; }

        /// <summary>`remainingMs` alanı.</summary>
        public long RemainingMs { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fineCents", PluginWire.WriteInt64(codec, FineCents, 3500L, 3500L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("remainingMs", PluginWire.WriteInt64(codec, RemainingMs, 1L, 10000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static PullOverOffer FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FineCents = PluginWire.ReadInt64(reader.Require("fineCents"), 3500L, 3500L);
            var f_RemainingMs = PluginWire.ReadInt64(reader.Require("remainingMs"), 1L, 10000L);
            reader.Finish();
            return new PullOverOffer
            {
                FineCents = f_FineCents,
                RemainingMs = f_RemainingMs,
            };
        }
    }

    /// <summary>`RaceWagerAction` şemasının tipli karşılığı (üretilmiş): `oneOf` değişkenlerinden tam biri; etiket (`type`) ile seçilir.</summary>
    public sealed class RaceWagerAction : IPackageRideModel
    {
        private readonly object _value;

        private RaceWagerAction(RaceWagerActionKind kind, object value)
        {
            Kind = kind;
            _value = value;
        }

        /// <summary>Hangi değişkenin tutulduğu.</summary>
        public RaceWagerActionKind Kind { get; }

        /// <summary>Tutulan değişken nesnesi.</summary>
        public object Value => _value;

        /// <summary>`Invite` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static RaceWagerAction FromInvite(RaceWagerActionInvite value) => new RaceWagerAction(RaceWagerActionKind.Invite, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `Invite` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetInvite(out RaceWagerActionInvite value)
        {
            if (Kind == RaceWagerActionKind.Invite) { value = (RaceWagerActionInvite)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`Answer` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static RaceWagerAction FromAnswer(RaceWagerActionAnswer value) => new RaceWagerAction(RaceWagerActionKind.Answer, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `Answer` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetAnswer(out RaceWagerActionAnswer value)
        {
            if (Kind == RaceWagerActionKind.Answer) { value = (RaceWagerActionAnswer)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`Gate` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static RaceWagerAction FromGate(RaceWagerActionGate value) => new RaceWagerAction(RaceWagerActionKind.Gate, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `Gate` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetGate(out RaceWagerActionGate value)
        {
            if (Kind == RaceWagerActionKind.Gate) { value = (RaceWagerActionGate)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`Leave` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static RaceWagerAction FromLeave(RaceWagerActionLeave value) => new RaceWagerAction(RaceWagerActionKind.Leave, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `Leave` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetLeave(out RaceWagerActionLeave value)
        {
            if (Kind == RaceWagerActionKind.Leave) { value = (RaceWagerActionLeave)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>`Settle` değişkeninden birleşim kurar.</summary>
        /// <param name="value">Değişken nesnesi.</param>
        /// <returns>Birleşim.</returns>
        public static RaceWagerAction FromSettle(RaceWagerActionSettle value) => new RaceWagerAction(RaceWagerActionKind.Settle, value ?? throw new global::System.ArgumentNullException(nameof(value)));

        /// <summary>Birleşim `Settle` değişkenini tutuyorsa onu döndürür.</summary>
        /// <param name="value">Değişken; tutmuyorsa <c>null</c>.</param>
        /// <returns>Tutuyorsa <c>true</c>.</returns>
        public bool TryGetSettle(out RaceWagerActionSettle value)
        {
            if (Kind == RaceWagerActionKind.Settle) { value = (RaceWagerActionSettle)_value; return true; }
            value = null;
            return false;
        }

        /// <summary>Değişkeni tel JSON'una çevirir.</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Değişken boş ya da sözleşme dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            switch (Kind)
            {
                case RaceWagerActionKind.Invite: return ((RaceWagerActionInvite)_value).ToJson(codec);
                case RaceWagerActionKind.Answer: return ((RaceWagerActionAnswer)_value).ToJson(codec);
                case RaceWagerActionKind.Gate: return ((RaceWagerActionGate)_value).ToJson(codec);
                case RaceWagerActionKind.Leave: return ((RaceWagerActionLeave)_value).ToJson(codec);
                case RaceWagerActionKind.Settle: return ((RaceWagerActionSettle)_value).ToJson(codec);
                default: throw PluginWire.Fail("plugin_union_invalid", "package_ride.encode");
            }
        }

        /// <summary>Tel JSON'unu birleşime çözer.</summary>
        /// <param name="value">JSON değeri.</param>
        /// <returns>Birleşim.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: hiçbir (ya da birden çok) değişkene uymayan JSON.</exception>
        public static RaceWagerAction FromJson(OpJson.JsonValue value)
        {
            var tag = PluginWire.PeekTag(value, "type");
            if (tag == null || !RaceWagerActionKindWire.TryParse(tag, out var kind)) throw PluginWire.Fail("plugin_union_unmatched", "package_ride.decode");
            switch (kind)
            {
                case RaceWagerActionKind.Invite: return FromInvite(RaceWagerActionInvite.FromJson(value));
                case RaceWagerActionKind.Answer: return FromAnswer(RaceWagerActionAnswer.FromJson(value));
                case RaceWagerActionKind.Gate: return FromGate(RaceWagerActionGate.FromJson(value));
                case RaceWagerActionKind.Leave: return FromLeave(RaceWagerActionLeave.FromJson(value));
                case RaceWagerActionKind.Settle: return FromSettle(RaceWagerActionSettle.FromJson(value));
                default: throw PluginWire.Fail("plugin_union_unmatched", "package_ride.decode");
            }
        }
    }

    /// <summary>`RaceWagerActionAnswer` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerActionAnswer : IPackageRideModel
    {
        /// <summary>`accept` alanı.</summary>
        public bool Accept { get; set; }

        /// <summary>`raceId` alanı.</summary>
        public global::System.Guid RaceId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("accept", PluginWire.WriteBool(codec, Accept)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteUuid(codec, RaceId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("answer")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerActionAnswer FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Accept = PluginWire.ReadBool(reader.Require("accept"));
            var f_RaceId = PluginWire.ReadUuid(reader.Require("raceId"));
            reader.RequireTag("type", "answer");
            reader.Finish();
            return new RaceWagerActionAnswer
            {
                Accept = f_Accept,
                RaceId = f_RaceId,
            };
        }
    }

    /// <summary>`RaceWagerActionGate` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerActionGate : IPackageRideModel
    {
        /// <summary>`gateIndex` alanı.</summary>
        public int GateIndex { get; set; }

        /// <summary>`raceId` alanı.</summary>
        public global::System.Guid RaceId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("gateIndex", PluginWire.WriteInt32(codec, GateIndex, 0L, 5L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteUuid(codec, RaceId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("gate")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerActionGate FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_GateIndex = PluginWire.ReadInt32(reader.Require("gateIndex"), 0L, 5L);
            var f_RaceId = PluginWire.ReadUuid(reader.Require("raceId"));
            reader.RequireTag("type", "gate");
            reader.Finish();
            return new RaceWagerActionGate
            {
                GateIndex = f_GateIndex,
                RaceId = f_RaceId,
            };
        }
    }

    /// <summary>`RaceWagerActionInvite` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerActionInvite : IPackageRideModel
    {
        /// <summary>`guestPlayerId` alanı.</summary>
        public global::System.Guid GuestPlayerId { get; set; }

        /// <summary>`raceId` alanı.</summary>
        public global::System.Guid RaceId { get; set; }

        /// <summary>`stake` alanı.</summary>
        public RaceWagerStake Stake { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("guestPlayerId", PluginWire.WriteUuid(codec, GuestPlayerId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteUuid(codec, RaceId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("stake", PluginWire.WriteEnum<RaceWagerStake>(codec, Stake, RaceWagerStakeWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("invite")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerActionInvite FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_GuestPlayerId = PluginWire.ReadUuid(reader.Require("guestPlayerId"));
            var f_RaceId = PluginWire.ReadUuid(reader.Require("raceId"));
            var f_Stake = PluginWire.ReadEnum<RaceWagerStake>(reader.Require("stake"), RaceWagerStakeWire.TryParse);
            reader.RequireTag("type", "invite");
            reader.Finish();
            return new RaceWagerActionInvite
            {
                GuestPlayerId = f_GuestPlayerId,
                RaceId = f_RaceId,
                Stake = f_Stake,
            };
        }
    }

    /// <summary>`RaceWagerActionLeave` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerActionLeave : IPackageRideModel
    {
        /// <summary>`raceId` alanı.</summary>
        public global::System.Guid RaceId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteUuid(codec, RaceId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("leave")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerActionLeave FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_RaceId = PluginWire.ReadUuid(reader.Require("raceId"));
            reader.RequireTag("type", "leave");
            reader.Finish();
            return new RaceWagerActionLeave
            {
                RaceId = f_RaceId,
            };
        }
    }

    /// <summary>`RaceWagerActionSettle` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerActionSettle : IPackageRideModel
    {
        /// <summary>`raceId` alanı.</summary>
        public global::System.Guid RaceId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteUuid(codec, RaceId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("type", codec.String("settle")));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerActionSettle FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_RaceId = PluginWire.ReadUuid(reader.Require("raceId"));
            reader.RequireTag("type", "settle");
            reader.Finish();
            return new RaceWagerActionSettle
            {
                RaceId = f_RaceId,
            };
        }
    }

    /// <summary>`RaceWagerCommandInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerCommandInput : IPackageRideModel
    {
        /// <summary>`action` alanı.</summary>
        public RaceWagerAction Action { get; set; }

        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("action", PluginWire.WriteModel(codec, Action)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerCommandInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Action = RaceWagerAction.FromJson(reader.Require("action"));
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new RaceWagerCommandInput
            {
                Action = f_Action,
                ExpectedVersion = f_ExpectedVersion,
            };
        }
    }

    /// <summary>`RaceWagerCommandOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerCommandOutput : IPackageRideModel
    {
        /// <summary>`race` alanı.</summary>
        public RaceWagerView Race { get; set; }

        /// <summary>`walletDeltaMinor` alanı.</summary>
        public long WalletDeltaMinor { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("race", PluginWire.WriteModel(codec, Race)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("walletDeltaMinor", PluginWire.WriteInt64(codec, WalletDeltaMinor, long.MinValue, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerCommandOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Race = RaceWagerView.FromJson(reader.Require("race"));
            var f_WalletDeltaMinor = PluginWire.ReadInt64(reader.Require("walletDeltaMinor"), long.MinValue, long.MaxValue);
            reader.Finish();
            return new RaceWagerCommandOutput
            {
                Race = f_Race,
                WalletDeltaMinor = f_WalletDeltaMinor,
            };
        }
    }

    /// <summary>`RaceWagerQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerQueryInput : IPackageRideModel
    {
        /// <summary>`raceId` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Guid? RaceId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            if (RaceId.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteUuid(codec, RaceId.Value)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            global::System.Guid? f_RaceId = default;
            if (reader.TryTake("raceId", out var e198)) f_RaceId = PluginWire.ReadNullableValue<global::System.Guid>(e198, e199 => PluginWire.ReadUuid(e199));
            reader.Finish();
            return new RaceWagerQueryInput
            {
                RaceId = f_RaceId,
            };
        }
    }

    /// <summary>`RaceWagerQueryOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerQueryOutput : IPackageRideModel
    {
        /// <summary>`race` alanı.</summary>
        public RaceWagerView Race { get; set; }

        /// <summary>`seatVersion` alanı.</summary>
        public long SeatVersion { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("race", PluginWire.WriteNullableRef<RaceWagerView>(codec, Race, e200 => PluginWire.WriteModel(codec, e200))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seatVersion", PluginWire.WriteInt64(codec, SeatVersion, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerQueryOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Race = PluginWire.ReadNullableRef<RaceWagerView>(reader.Require("race"), e201 => RaceWagerView.FromJson(e201));
            var f_SeatVersion = PluginWire.ReadInt64(reader.Require("seatVersion"), 0L, long.MaxValue);
            reader.Finish();
            return new RaceWagerQueryOutput
            {
                Race = f_Race,
                SeatVersion = f_SeatVersion,
            };
        }
    }

    /// <summary>`RaceWagerRacerView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerRacerView : IPackageRideModel
    {
        /// <summary>`finishMs` alanı.</summary>
        public long? FinishMs { get; set; }

        /// <summary>`nextGate` alanı.</summary>
        public int NextGate { get; set; }

        /// <summary>`playerId` alanı.</summary>
        public global::System.Guid PlayerId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("finishMs", PluginWire.WriteNullableValue<long>(codec, FinishMs, e202 => PluginWire.WriteInt64(codec, e202, 0L, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("nextGate", PluginWire.WriteInt32(codec, NextGate, 0L, 5L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("playerId", PluginWire.WriteUuid(codec, PlayerId)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerRacerView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_FinishMs = PluginWire.ReadNullableValue<long>(reader.Require("finishMs"), e203 => PluginWire.ReadInt64(e203, 0L, long.MaxValue));
            var f_NextGate = PluginWire.ReadInt32(reader.Require("nextGate"), 0L, 5L);
            var f_PlayerId = PluginWire.ReadUuid(reader.Require("playerId"));
            reader.Finish();
            return new RaceWagerRacerView
            {
                FinishMs = f_FinishMs,
                NextGate = f_NextGate,
                PlayerId = f_PlayerId,
            };
        }
    }

    /// <summary>`RaceWagerSettlementView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerSettlementView : IPackageRideModel
    {
        /// <summary>`bonusMinor` alanı.</summary>
        public long BonusMinor { get; set; }

        /// <summary>`forfeitPlayerId` alanı.</summary>
        public global::System.Guid? ForfeitPlayerId { get; set; }

        /// <summary>`forfeitReason` alanı.</summary>
        public RaceWagerForfeitReason? ForfeitReason { get; set; }

        /// <summary>`kind` alanı.</summary>
        public RaceWagerSettlementKind Kind { get; set; }

        /// <summary>`prizeMinor` alanı.</summary>
        public long PrizeMinor { get; set; }

        /// <summary>`winnerPlayerId` alanı.</summary>
        public global::System.Guid? WinnerPlayerId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bonusMinor", PluginWire.WriteInt64(codec, BonusMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("forfeitPlayerId", PluginWire.WriteNullableValue<global::System.Guid>(codec, ForfeitPlayerId, e204 => PluginWire.WriteUuid(codec, e204))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("forfeitReason", PluginWire.WriteNullableValue<RaceWagerForfeitReason>(codec, ForfeitReason, e205 => PluginWire.WriteEnum<RaceWagerForfeitReason>(codec, e205, RaceWagerForfeitReasonWire.ToWire))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<RaceWagerSettlementKind>(codec, Kind, RaceWagerSettlementKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("prizeMinor", PluginWire.WriteInt64(codec, PrizeMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("winnerPlayerId", PluginWire.WriteNullableValue<global::System.Guid>(codec, WinnerPlayerId, e206 => PluginWire.WriteUuid(codec, e206))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerSettlementView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BonusMinor = PluginWire.ReadInt64(reader.Require("bonusMinor"), 0L, long.MaxValue);
            var f_ForfeitPlayerId = PluginWire.ReadNullableValue<global::System.Guid>(reader.Require("forfeitPlayerId"), e207 => PluginWire.ReadUuid(e207));
            var f_ForfeitReason = PluginWire.ReadNullableValue<RaceWagerForfeitReason>(reader.Require("forfeitReason"), e208 => PluginWire.ReadEnum<RaceWagerForfeitReason>(e208, RaceWagerForfeitReasonWire.TryParse));
            var f_Kind = PluginWire.ReadEnum<RaceWagerSettlementKind>(reader.Require("kind"), RaceWagerSettlementKindWire.TryParse);
            var f_PrizeMinor = PluginWire.ReadInt64(reader.Require("prizeMinor"), 0L, long.MaxValue);
            var f_WinnerPlayerId = PluginWire.ReadNullableValue<global::System.Guid>(reader.Require("winnerPlayerId"), e209 => PluginWire.ReadUuid(e209));
            reader.Finish();
            return new RaceWagerSettlementView
            {
                BonusMinor = f_BonusMinor,
                ForfeitPlayerId = f_ForfeitPlayerId,
                ForfeitReason = f_ForfeitReason,
                Kind = f_Kind,
                PrizeMinor = f_PrizeMinor,
                WinnerPlayerId = f_WinnerPlayerId,
            };
        }
    }

    /// <summary>`RaceWagerView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class RaceWagerView : IPackageRideModel
    {
        /// <summary>`cancelReason` alanı.</summary>
        public RaceWagerCancelReason? CancelReason { get; set; }

        /// <summary>`deadlineMs` alanı.</summary>
        public long? DeadlineMs { get; set; }

        /// <summary>`expiresAtMs` alanı.</summary>
        public long ExpiresAtMs { get; set; }

        /// <summary>`gates` alanı.</summary>
        public int Gates { get; set; }

        /// <summary>`goAtMs` alanı.</summary>
        public long? GoAtMs { get; set; }

        /// <summary>`guest` alanı.</summary>
        public RaceWagerRacerView Guest { get; set; }

        /// <summary>`host` alanı.</summary>
        public RaceWagerRacerView Host { get; set; }

        /// <summary>`invitedAtMs` alanı.</summary>
        public long InvitedAtMs { get; set; }

        /// <summary>`minFinishMs` alanı.</summary>
        public long MinFinishMs { get; set; }

        /// <summary>`phase` alanı.</summary>
        public RaceWagerPhase Phase { get; set; }

        /// <summary>`potMinor` alanı.</summary>
        public long PotMinor { get; set; }

        /// <summary>`raceId` alanı.</summary>
        public global::System.Guid RaceId { get; set; }

        /// <summary>`seed` alanı.</summary>
        public long? Seed { get; set; }

        /// <summary>`settlement` alanı.</summary>
        public RaceWagerSettlementView Settlement { get; set; }

        /// <summary>`stake` alanı.</summary>
        public RaceWagerStake Stake { get; set; }

        /// <summary>`stakeMinor` alanı.</summary>
        public long StakeMinor { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cancelReason", PluginWire.WriteNullableValue<RaceWagerCancelReason>(codec, CancelReason, e210 => PluginWire.WriteEnum<RaceWagerCancelReason>(codec, e210, RaceWagerCancelReasonWire.ToWire))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("deadlineMs", PluginWire.WriteNullableValue<long>(codec, DeadlineMs, e211 => PluginWire.WriteInt64(codec, e211, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expiresAtMs", PluginWire.WriteInt64(codec, ExpiresAtMs, long.MinValue, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("gates", PluginWire.WriteInt32(codec, Gates, 1L, 5L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("goAtMs", PluginWire.WriteNullableValue<long>(codec, GoAtMs, e212 => PluginWire.WriteInt64(codec, e212, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("guest", PluginWire.WriteModel(codec, Guest)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("host", PluginWire.WriteModel(codec, Host)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("invitedAtMs", PluginWire.WriteInt64(codec, InvitedAtMs, long.MinValue, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("minFinishMs", PluginWire.WriteInt64(codec, MinFinishMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("phase", PluginWire.WriteEnum<RaceWagerPhase>(codec, Phase, RaceWagerPhaseWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("potMinor", PluginWire.WriteInt64(codec, PotMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteUuid(codec, RaceId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seed", PluginWire.WriteNullableValue<long>(codec, Seed, e213 => PluginWire.WriteInt64(codec, e213, 1L, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("settlement", PluginWire.WriteNullableRef<RaceWagerSettlementView>(codec, Settlement, e214 => PluginWire.WriteModel(codec, e214))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("stake", PluginWire.WriteEnum<RaceWagerStake>(codec, Stake, RaceWagerStakeWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("stakeMinor", PluginWire.WriteInt64(codec, StakeMinor, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static RaceWagerView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CancelReason = PluginWire.ReadNullableValue<RaceWagerCancelReason>(reader.Require("cancelReason"), e215 => PluginWire.ReadEnum<RaceWagerCancelReason>(e215, RaceWagerCancelReasonWire.TryParse));
            var f_DeadlineMs = PluginWire.ReadNullableValue<long>(reader.Require("deadlineMs"), e216 => PluginWire.ReadInt64(e216, long.MinValue, long.MaxValue));
            var f_ExpiresAtMs = PluginWire.ReadInt64(reader.Require("expiresAtMs"), long.MinValue, long.MaxValue);
            var f_Gates = PluginWire.ReadInt32(reader.Require("gates"), 1L, 5L);
            var f_GoAtMs = PluginWire.ReadNullableValue<long>(reader.Require("goAtMs"), e217 => PluginWire.ReadInt64(e217, long.MinValue, long.MaxValue));
            var f_Guest = RaceWagerRacerView.FromJson(reader.Require("guest"));
            var f_Host = RaceWagerRacerView.FromJson(reader.Require("host"));
            var f_InvitedAtMs = PluginWire.ReadInt64(reader.Require("invitedAtMs"), long.MinValue, long.MaxValue);
            var f_MinFinishMs = PluginWire.ReadInt64(reader.Require("minFinishMs"), 0L, long.MaxValue);
            var f_Phase = PluginWire.ReadEnum<RaceWagerPhase>(reader.Require("phase"), RaceWagerPhaseWire.TryParse);
            var f_PotMinor = PluginWire.ReadInt64(reader.Require("potMinor"), 0L, long.MaxValue);
            var f_RaceId = PluginWire.ReadUuid(reader.Require("raceId"));
            var f_Seed = PluginWire.ReadNullableValue<long>(reader.Require("seed"), e218 => PluginWire.ReadInt64(e218, 1L, long.MaxValue));
            var f_Settlement = PluginWire.ReadNullableRef<RaceWagerSettlementView>(reader.Require("settlement"), e219 => RaceWagerSettlementView.FromJson(e219));
            var f_Stake = PluginWire.ReadEnum<RaceWagerStake>(reader.Require("stake"), RaceWagerStakeWire.TryParse);
            var f_StakeMinor = PluginWire.ReadInt64(reader.Require("stakeMinor"), 0L, long.MaxValue);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new RaceWagerView
            {
                CancelReason = f_CancelReason,
                DeadlineMs = f_DeadlineMs,
                ExpiresAtMs = f_ExpiresAtMs,
                Gates = f_Gates,
                GoAtMs = f_GoAtMs,
                Guest = f_Guest,
                Host = f_Host,
                InvitedAtMs = f_InvitedAtMs,
                MinFinishMs = f_MinFinishMs,
                Phase = f_Phase,
                PotMinor = f_PotMinor,
                RaceId = f_RaceId,
                Seed = f_Seed,
                Settlement = f_Settlement,
                Stake = f_Stake,
                StakeMinor = f_StakeMinor,
                Version = f_Version,
            };
        }
    }

    /// <summary>`SocialSignalInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SocialSignalInput : IPackageRideModel
    {
        /// <summary>`clientSequence` alanı.</summary>
        public long ClientSequence { get; set; }

        /// <summary>`kind` alanı.</summary>
        public SocialSignalKind Kind { get; set; }

        /// <summary>`raceId` alanı.</summary>
        public string RaceId { get; set; }

        /// <summary>`roomId` alanı.</summary>
        public string RoomId { get; set; }

        /// <summary>`text` alanı.</summary>
        public string Text { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("clientSequence", PluginWire.WriteInt64(codec, ClientSequence, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<SocialSignalKind>(codec, Kind, SocialSignalKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteNullableRef<string>(codec, RaceId, e220 => PluginWire.WriteString(codec, e220, 1, 64, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("roomId", PluginWire.WriteString(codec, RoomId, 1, 64, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("text", PluginWire.WriteNullableRef<string>(codec, Text, e221 => PluginWire.WriteString(codec, e221, 0, 280, 0))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SocialSignalInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ClientSequence = PluginWire.ReadInt64(reader.Require("clientSequence"), 0L, long.MaxValue);
            var f_Kind = PluginWire.ReadEnum<SocialSignalKind>(reader.Require("kind"), SocialSignalKindWire.TryParse);
            var f_RaceId = PluginWire.ReadNullableRef<string>(reader.Require("raceId"), e222 => PluginWire.ReadString(e222, 1, 64, 0));
            var f_RoomId = PluginWire.ReadString(reader.Require("roomId"), 1, 64, 0);
            var f_Text = PluginWire.ReadNullableRef<string>(reader.Require("text"), e223 => PluginWire.ReadString(e223, 0, 280, 0));
            reader.Finish();
            return new SocialSignalInput
            {
                ClientSequence = f_ClientSequence,
                Kind = f_Kind,
                RaceId = f_RaceId,
                RoomId = f_RoomId,
                Text = f_Text,
            };
        }
    }

    /// <summary>`SocialSignalState` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SocialSignalState : IPackageRideModel
    {
        /// <summary>`accepted` alanı.</summary>
        public bool Accepted { get; set; }

        /// <summary>`authorName` alanı (isteğe bağlı; null = yok).</summary>
        public string AuthorName { get; set; }

        /// <summary>`clientSequence` alanı.</summary>
        public long ClientSequence { get; set; }

        /// <summary>`kind` alanı.</summary>
        public SocialSignalKind Kind { get; set; }

        /// <summary>`raceId` alanı.</summary>
        public string RaceId { get; set; }

        /// <summary>`roomId` alanı.</summary>
        public string RoomId { get; set; }

        /// <summary>`serverSequence` alanı.</summary>
        public long ServerSequence { get; set; }

        /// <summary>`text` alanı.</summary>
        public string Text { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("accepted", PluginWire.WriteBool(codec, Accepted)));
            if (AuthorName != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("authorName", PluginWire.WriteString(codec, AuthorName, 1, 24, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("clientSequence", PluginWire.WriteInt64(codec, ClientSequence, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("kind", PluginWire.WriteEnum<SocialSignalKind>(codec, Kind, SocialSignalKindWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceId", PluginWire.WriteNullableRef<string>(codec, RaceId, e224 => PluginWire.WriteString(codec, e224, 1, 64, 0))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("roomId", PluginWire.WriteString(codec, RoomId, 1, 64, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverSequence", PluginWire.WriteInt64(codec, ServerSequence, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("text", PluginWire.WriteNullableRef<string>(codec, Text, e225 => PluginWire.WriteString(codec, e225, 0, 120, 0))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SocialSignalState FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Accepted = PluginWire.ReadBool(reader.Require("accepted"));
            string f_AuthorName = default;
            if (reader.TryTake("authorName", out var e226)) f_AuthorName = PluginWire.ReadString(e226, 1, 24, 0);
            var f_ClientSequence = PluginWire.ReadInt64(reader.Require("clientSequence"), 0L, long.MaxValue);
            var f_Kind = PluginWire.ReadEnum<SocialSignalKind>(reader.Require("kind"), SocialSignalKindWire.TryParse);
            var f_RaceId = PluginWire.ReadNullableRef<string>(reader.Require("raceId"), e227 => PluginWire.ReadString(e227, 1, 64, 0));
            var f_RoomId = PluginWire.ReadString(reader.Require("roomId"), 1, 64, 0);
            var f_ServerSequence = PluginWire.ReadInt64(reader.Require("serverSequence"), 0L, long.MaxValue);
            var f_Text = PluginWire.ReadNullableRef<string>(reader.Require("text"), e228 => PluginWire.ReadString(e228, 0, 120, 0));
            reader.Finish();
            return new SocialSignalState
            {
                Accepted = f_Accepted,
                AuthorName = f_AuthorName,
                ClientSequence = f_ClientSequence,
                Kind = f_Kind,
                RaceId = f_RaceId,
                RoomId = f_RoomId,
                ServerSequence = f_ServerSequence,
                Text = f_Text,
            };
        }
    }

    /// <summary>`SprintInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SprintInput : IPackageRideModel
    {
        /// <summary>`elapsedMs` alanı.</summary>
        public long ElapsedMs { get; set; }

        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`runId` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Guid? RunId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("elapsedMs", PluginWire.WriteInt64(codec, ElapsedMs, 1000L, 3600000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            if (RunId.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("runId", PluginWire.WriteUuid(codec, RunId.Value)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SprintInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ElapsedMs = PluginWire.ReadInt64(reader.Require("elapsedMs"), 1000L, 3600000L);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            global::System.Guid? f_RunId = default;
            if (reader.TryTake("runId", out var e229)) f_RunId = PluginWire.ReadUuid(e229);
            reader.Finish();
            return new SprintInput
            {
                ElapsedMs = f_ElapsedMs,
                ExpectedVersion = f_ExpectedVersion,
                RunId = f_RunId,
            };
        }
    }

    /// <summary>`SprintOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SprintOutput : IPackageRideModel
    {
        /// <summary>`bestRaceMs` alanı.</summary>
        public long BestRaceMs { get; set; }

        /// <summary>`improved` alanı.</summary>
        public bool Improved { get; set; }

        /// <summary>`measuredMs` alanı (isteğe bağlı; null = yok).</summary>
        public long? MeasuredMs { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bestRaceMs", PluginWire.WriteInt64(codec, BestRaceMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("improved", PluginWire.WriteBool(codec, Improved)));
            if (MeasuredMs.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("measuredMs", PluginWire.WriteInt64(codec, MeasuredMs.Value, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SprintOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BestRaceMs = PluginWire.ReadInt64(reader.Require("bestRaceMs"), 0L, long.MaxValue);
            var f_Improved = PluginWire.ReadBool(reader.Require("improved"));
            long? f_MeasuredMs = default;
            if (reader.TryTake("measuredMs", out var e230)) f_MeasuredMs = PluginWire.ReadInt64(e230, 0L, long.MaxValue);
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new SprintOutput
            {
                BestRaceMs = f_BestRaceMs,
                Improved = f_Improved,
                MeasuredMs = f_MeasuredMs,
                Version = f_Version,
            };
        }
    }

    /// <summary>`SprintStartInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SprintStartInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SprintStartInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new SprintStartInput();
        }
    }

    /// <summary>`SprintStartOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SprintStartOutput : IPackageRideModel
    {
        /// <summary>`deadlineMs` alanı.</summary>
        public long DeadlineMs { get; set; }

        /// <summary>`goAtMs` alanı.</summary>
        public long GoAtMs { get; set; }

        /// <summary>`runId` alanı.</summary>
        public global::System.Guid RunId { get; set; }

        /// <summary>`seed` alanı.</summary>
        public long Seed { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("deadlineMs", PluginWire.WriteInt64(codec, DeadlineMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("goAtMs", PluginWire.WriteInt64(codec, GoAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("runId", PluginWire.WriteUuid(codec, RunId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("seed", PluginWire.WriteInt64(codec, Seed, 1L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SprintStartOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_DeadlineMs = PluginWire.ReadInt64(reader.Require("deadlineMs"), 0L, long.MaxValue);
            var f_GoAtMs = PluginWire.ReadInt64(reader.Require("goAtMs"), 0L, long.MaxValue);
            var f_RunId = PluginWire.ReadUuid(reader.Require("runId"));
            var f_Seed = PluginWire.ReadInt64(reader.Require("seed"), 1L, long.MaxValue);
            reader.Finish();
            return new SprintStartOutput
            {
                DeadlineMs = f_DeadlineMs,
                GoAtMs = f_GoAtMs,
                RunId = f_RunId,
                Seed = f_Seed,
            };
        }
    }

    /// <summary>`StandingEntry` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class StandingEntry : IPackageRideModel
    {
        /// <summary>`achievedAtMs` alanı.</summary>
        public long AchievedAtMs { get; set; }

        /// <summary>`displayName` alanı.</summary>
        public string DisplayName { get; set; }

        /// <summary>`earningsCents` alanı.</summary>
        public long EarningsCents { get; set; }

        /// <summary>`playerId` alanı.</summary>
        public global::System.Guid PlayerId { get; set; }

        /// <summary>`rank` alanı.</summary>
        public long Rank { get; set; }

        /// <summary>`ratingX100` alanı.</summary>
        public long RatingX100 { get; set; }

        /// <summary>`tripsToday` alanı.</summary>
        public long TripsToday { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("achievedAtMs", PluginWire.WriteInt64(codec, AchievedAtMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("displayName", PluginWire.WriteString(codec, DisplayName, 1, 24, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("earningsCents", PluginWire.WriteInt64(codec, EarningsCents, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("playerId", PluginWire.WriteUuid(codec, PlayerId)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("rank", PluginWire.WriteInt64(codec, Rank, 1L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("ratingX100", PluginWire.WriteInt64(codec, RatingX100, 300L, 500L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripsToday", PluginWire.WriteInt64(codec, TripsToday, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static StandingEntry FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AchievedAtMs = PluginWire.ReadInt64(reader.Require("achievedAtMs"), 0L, long.MaxValue);
            var f_DisplayName = PluginWire.ReadString(reader.Require("displayName"), 1, 24, 0);
            var f_EarningsCents = PluginWire.ReadInt64(reader.Require("earningsCents"), 0L, long.MaxValue);
            var f_PlayerId = PluginWire.ReadUuid(reader.Require("playerId"));
            var f_Rank = PluginWire.ReadInt64(reader.Require("rank"), 1L, long.MaxValue);
            var f_RatingX100 = PluginWire.ReadInt64(reader.Require("ratingX100"), 300L, 500L);
            var f_TripsToday = PluginWire.ReadInt64(reader.Require("tripsToday"), 0L, long.MaxValue);
            reader.Finish();
            return new StandingEntry
            {
                AchievedAtMs = f_AchievedAtMs,
                DisplayName = f_DisplayName,
                EarningsCents = f_EarningsCents,
                PlayerId = f_PlayerId,
                Rank = f_Rank,
                RatingX100 = f_RatingX100,
                TripsToday = f_TripsToday,
            };
        }
    }

    /// <summary>`StreetDelivery` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class StreetDelivery : IPackageRideModel
    {
        /// <summary>`arrivedAtMs` alanı.</summary>
        public long? ArrivedAtMs { get; set; }

        /// <summary>`cargoIntegrityBp` alanı.</summary>
        public long CargoIntegrityBp { get; set; }

        /// <summary>`dropoffVisited` alanı.</summary>
        public bool DropoffVisited { get; set; }

        /// <summary>`dropoffXMm` alanı.</summary>
        public long DropoffXMm { get; set; }

        /// <summary>`dropoffZMm` alanı.</summary>
        public long DropoffZMm { get; set; }

        /// <summary>`pickupVisited` alanı.</summary>
        public bool PickupVisited { get; set; }

        /// <summary>`pickupXMm` alanı.</summary>
        public long PickupXMm { get; set; }

        /// <summary>`pickupZMm` alanı.</summary>
        public long PickupZMm { get; set; }

        /// <summary>`proofId` alanı.</summary>
        public global::System.Guid? ProofId { get; set; }

        /// <summary>`tripId` alanı.</summary>
        public string TripId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("arrivedAtMs", PluginWire.WriteNullableValue<long>(codec, ArrivedAtMs, e231 => PluginWire.WriteInt64(codec, e231, long.MinValue, long.MaxValue))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cargoIntegrityBp", PluginWire.WriteInt64(codec, CargoIntegrityBp, 3000L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dropoffVisited", PluginWire.WriteBool(codec, DropoffVisited)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dropoffXMm", PluginWire.WriteInt64(codec, DropoffXMm, long.MinValue, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("dropoffZMm", PluginWire.WriteInt64(codec, DropoffZMm, long.MinValue, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pickupVisited", PluginWire.WriteBool(codec, PickupVisited)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pickupXMm", PluginWire.WriteInt64(codec, PickupXMm, long.MinValue, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("pickupZMm", PluginWire.WriteInt64(codec, PickupZMm, long.MinValue, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("proofId", PluginWire.WriteNullableValue<global::System.Guid>(codec, ProofId, e232 => PluginWire.WriteUuid(codec, e232))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tripId", PluginWire.WriteString(codec, TripId, 1, 128, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static StreetDelivery FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ArrivedAtMs = PluginWire.ReadNullableValue<long>(reader.Require("arrivedAtMs"), e233 => PluginWire.ReadInt64(e233, long.MinValue, long.MaxValue));
            var f_CargoIntegrityBp = PluginWire.ReadInt64(reader.Require("cargoIntegrityBp"), 3000L, 10000L);
            var f_DropoffVisited = PluginWire.ReadBool(reader.Require("dropoffVisited"));
            var f_DropoffXMm = PluginWire.ReadInt64(reader.Require("dropoffXMm"), long.MinValue, long.MaxValue);
            var f_DropoffZMm = PluginWire.ReadInt64(reader.Require("dropoffZMm"), long.MinValue, long.MaxValue);
            var f_PickupVisited = PluginWire.ReadBool(reader.Require("pickupVisited"));
            var f_PickupXMm = PluginWire.ReadInt64(reader.Require("pickupXMm"), long.MinValue, long.MaxValue);
            var f_PickupZMm = PluginWire.ReadInt64(reader.Require("pickupZMm"), long.MinValue, long.MaxValue);
            var f_ProofId = PluginWire.ReadNullableValue<global::System.Guid>(reader.Require("proofId"), e234 => PluginWire.ReadUuid(e234));
            var f_TripId = PluginWire.ReadString(reader.Require("tripId"), 1, 128, 0);
            reader.Finish();
            return new StreetDelivery
            {
                ArrivedAtMs = f_ArrivedAtMs,
                CargoIntegrityBp = f_CargoIntegrityBp,
                DropoffVisited = f_DropoffVisited,
                DropoffXMm = f_DropoffXMm,
                DropoffZMm = f_DropoffZMm,
                PickupVisited = f_PickupVisited,
                PickupXMm = f_PickupXMm,
                PickupZMm = f_PickupZMm,
                ProofId = f_ProofId,
                TripId = f_TripId,
            };
        }
    }

    /// <summary>`StreetInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class StreetInput : IPackageRideModel
    {
        /// <summary>`brakeBp` alanı.</summary>
        public int BrakeBp { get; set; }

        /// <summary>`catalogHash` alanı (isteğe bağlı; null = yok).</summary>
        public string CatalogHash { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public string CityId { get; set; }

        /// <summary>`paused` alanı (isteğe bağlı; null = yok).</summary>
        public bool? Paused { get; set; }

        /// <summary>`resetAfterCapture` alanı (isteğe bağlı; null = yok).</summary>
        public bool? ResetAfterCapture { get; set; }

        /// <summary>`resetToNearestRoad` alanı (isteğe bağlı; null = yok).</summary>
        public bool? ResetToNearestRoad { get; set; }

        /// <summary>`resetToSpawn` alanı (isteğe bağlı; null = yok).</summary>
        public bool? ResetToSpawn { get; set; }

        /// <summary>`respondPullOver` alanı (isteğe bağlı; null = yok).</summary>
        public PullOverResponse? RespondPullOver { get; set; }

        /// <summary>`steeringBp` alanı.</summary>
        public int SteeringBp { get; set; }

        /// <summary>`syncDelivery` alanı (isteğe bağlı; null = yok).</summary>
        public bool? SyncDelivery { get; set; }

        /// <summary>`syncVehicle` alanı (isteğe bağlı; null = yok).</summary>
        public bool? SyncVehicle { get; set; }

        /// <summary>`throttleBp` alanı.</summary>
        public int ThrottleBp { get; set; }

        /// <summary>`tick` alanı.</summary>
        public long Tick { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("brakeBp", PluginWire.WriteInt32(codec, BrakeBp, 0L, 10000L)));
            if (CatalogHash != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("catalogHash", PluginWire.WriteString(codec, CatalogHash, 1, 64, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteString(codec, CityId, 1, 64, 0)));
            if (Paused.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paused", PluginWire.WriteBool(codec, Paused.Value)));
            if (ResetAfterCapture.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("resetAfterCapture", PluginWire.WriteBool(codec, ResetAfterCapture.Value)));
            if (ResetToNearestRoad.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("resetToNearestRoad", PluginWire.WriteBool(codec, ResetToNearestRoad.Value)));
            if (ResetToSpawn.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("resetToSpawn", PluginWire.WriteBool(codec, ResetToSpawn.Value)));
            if (RespondPullOver.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("respondPullOver", PluginWire.WriteEnum<PullOverResponse>(codec, RespondPullOver.Value, PullOverResponseWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("steeringBp", PluginWire.WriteInt32(codec, SteeringBp, -10000L, 10000L)));
            if (SyncDelivery.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("syncDelivery", PluginWire.WriteBool(codec, SyncDelivery.Value)));
            if (SyncVehicle.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("syncVehicle", PluginWire.WriteBool(codec, SyncVehicle.Value)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("throttleBp", PluginWire.WriteInt32(codec, ThrottleBp, -10000L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tick", PluginWire.WriteInt64(codec, Tick, 0L, 9000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static StreetInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BrakeBp = PluginWire.ReadInt32(reader.Require("brakeBp"), 0L, 10000L);
            string f_CatalogHash = default;
            if (reader.TryTake("catalogHash", out var e235)) f_CatalogHash = PluginWire.ReadString(e235, 1, 64, 0);
            var f_CityId = PluginWire.ReadString(reader.Require("cityId"), 1, 64, 0);
            bool? f_Paused = default;
            if (reader.TryTake("paused", out var e236)) f_Paused = PluginWire.ReadBool(e236);
            bool? f_ResetAfterCapture = default;
            if (reader.TryTake("resetAfterCapture", out var e237)) f_ResetAfterCapture = PluginWire.ReadBool(e237);
            bool? f_ResetToNearestRoad = default;
            if (reader.TryTake("resetToNearestRoad", out var e238)) f_ResetToNearestRoad = PluginWire.ReadBool(e238);
            bool? f_ResetToSpawn = default;
            if (reader.TryTake("resetToSpawn", out var e239)) f_ResetToSpawn = PluginWire.ReadBool(e239);
            PullOverResponse? f_RespondPullOver = default;
            if (reader.TryTake("respondPullOver", out var e240)) f_RespondPullOver = PluginWire.ReadEnum<PullOverResponse>(e240, PullOverResponseWire.TryParse);
            var f_SteeringBp = PluginWire.ReadInt32(reader.Require("steeringBp"), -10000L, 10000L);
            bool? f_SyncDelivery = default;
            if (reader.TryTake("syncDelivery", out var e241)) f_SyncDelivery = PluginWire.ReadBool(e241);
            bool? f_SyncVehicle = default;
            if (reader.TryTake("syncVehicle", out var e242)) f_SyncVehicle = PluginWire.ReadBool(e242);
            var f_ThrottleBp = PluginWire.ReadInt32(reader.Require("throttleBp"), -10000L, 10000L);
            var f_Tick = PluginWire.ReadInt64(reader.Require("tick"), 0L, 9000000000L);
            reader.Finish();
            return new StreetInput
            {
                BrakeBp = f_BrakeBp,
                CatalogHash = f_CatalogHash,
                CityId = f_CityId,
                Paused = f_Paused,
                ResetAfterCapture = f_ResetAfterCapture,
                ResetToNearestRoad = f_ResetToNearestRoad,
                ResetToSpawn = f_ResetToSpawn,
                RespondPullOver = f_RespondPullOver,
                SteeringBp = f_SteeringBp,
                SyncDelivery = f_SyncDelivery,
                SyncVehicle = f_SyncVehicle,
                ThrottleBp = f_ThrottleBp,
                Tick = f_Tick,
            };
        }
    }

    /// <summary>`StreetState` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class StreetState : IPackageRideModel
    {
        /// <summary>`accountRevision` alanı.</summary>
        public long AccountRevision { get; set; }

        /// <summary>`brokenProps` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Collections.Generic.IReadOnlyList<BrokenProp> BrokenProps { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public string CityId { get; set; }

        /// <summary>`delivery` alanı (isteğe bağlı; null = yok).</summary>
        public StreetDelivery Delivery { get; set; }

        /// <summary>`graphHash` alanı.</summary>
        public string GraphHash { get; set; }

        /// <summary>`graphRevision` alanı.</summary>
        public int GraphRevision { get; set; }

        /// <summary>`knockedWalkers` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<KnockedWalker> KnockedWalkers { get; set; }

        /// <summary>`lastImpact` alanı (isteğe bağlı; null = yok).</summary>
        public LastImpact LastImpact { get; set; }

        /// <summary>`lastInputTick` alanı.</summary>
        public long LastInputTick { get; set; }

        /// <summary>`lastServerSequence` alanı.</summary>
        public long LastServerSequence { get; set; }

        /// <summary>`lateralSpeedMmPerSecond` alanı (isteğe bağlı; null = yok).</summary>
        public int? LateralSpeedMmPerSecond { get; set; }

        /// <summary>`npcOffsets` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Collections.Generic.IReadOnlyList<NpcOffset> NpcOffsets { get; set; }

        /// <summary>`paused` alanı (isteğe bağlı; null = yok).</summary>
        public bool? Paused { get; set; }

        /// <summary>`peerBrokenProps` alanı (isteğe bağlı; null = yok).</summary>
        public global::System.Collections.Generic.IReadOnlyList<BrokenProp> PeerBrokenProps { get; set; }

        /// <summary>`police` alanı.</summary>
        public PoliceProjection Police { get; set; }

        /// <summary>`raceWagerRevision` alanı.</summary>
        public long RaceWagerRevision { get; set; }

        /// <summary>`sessionId` alanı.</summary>
        public string SessionId { get; set; }

        /// <summary>`speedMmPerSecond` alanı.</summary>
        public int SpeedMmPerSecond { get; set; }

        /// <summary>`spinMicroRadPerSecond` alanı (isteğe bağlı; null = yok).</summary>
        public int? SpinMicroRadPerSecond { get; set; }

        /// <summary>`stepServerMs` alanı (isteğe bağlı; null = yok).</summary>
        public long? StepServerMs { get; set; }

        /// <summary>`vehicle` alanı.</summary>
        public VehicleProjection Vehicle { get; set; }

        /// <summary>`vehicleId` alanı (isteğe bağlı; null = yok).</summary>
        public string VehicleId { get; set; }

        /// <summary>`vehicleTuning` alanı (isteğe bağlı; null = yok).</summary>
        public StreetVehicleTuning VehicleTuning { get; set; }

        /// <summary>`xMm` alanı.</summary>
        public long XMm { get; set; }

        /// <summary>`yawMilliRad` alanı.</summary>
        public int YawMilliRad { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public long ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("accountRevision", PluginWire.WriteInt64(codec, AccountRevision, 0L, long.MaxValue)));
            if (BrokenProps != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("brokenProps", PluginWire.WriteArray<BrokenProp>(codec, BrokenProps, 0, 4, e243 => PluginWire.WriteModel(codec, e243))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteString(codec, CityId, 1, 64, 0)));
            if (Delivery != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("delivery", PluginWire.WriteModel(codec, Delivery)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("graphHash", PluginWire.WriteString(codec, GraphHash, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("graphRevision", PluginWire.WriteInt32(codec, GraphRevision, 1L, 1L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("knockedWalkers", PluginWire.WriteArray<KnockedWalker>(codec, KnockedWalkers, 0, 4, e244 => PluginWire.WriteModel(codec, e244))));
            if (LastImpact != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lastImpact", PluginWire.WriteModel(codec, LastImpact)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lastInputTick", PluginWire.WriteInt64(codec, LastInputTick, 0L, 9000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lastServerSequence", PluginWire.WriteInt64(codec, LastServerSequence, 0L, 9000000000L)));
            if (LateralSpeedMmPerSecond.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("lateralSpeedMmPerSecond", PluginWire.WriteInt32(codec, LateralSpeedMmPerSecond.Value, -90000L, 90000L)));
            if (NpcOffsets != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("npcOffsets", PluginWire.WriteArray<NpcOffset>(codec, NpcOffsets, 0, 4, e245 => PluginWire.WriteModel(codec, e245))));
            if (Paused.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("paused", PluginWire.WriteBool(codec, Paused.Value)));
            if (PeerBrokenProps != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("peerBrokenProps", PluginWire.WriteArray<BrokenProp>(codec, PeerBrokenProps, 0, 8, e246 => PluginWire.WriteModel(codec, e246))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("police", PluginWire.WriteModel(codec, Police)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("raceWagerRevision", PluginWire.WriteInt64(codec, RaceWagerRevision, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("sessionId", PluginWire.WriteString(codec, SessionId, 1, 128, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("speedMmPerSecond", PluginWire.WriteInt32(codec, SpeedMmPerSecond, -90000L, 90000L)));
            if (SpinMicroRadPerSecond.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("spinMicroRadPerSecond", PluginWire.WriteInt32(codec, SpinMicroRadPerSecond.Value, -4500000L, 4500000L)));
            if (StepServerMs.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("stepServerMs", PluginWire.WriteInt64(codec, StepServerMs.Value, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicle", PluginWire.WriteModel(codec, Vehicle)));
            if (VehicleId != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 0, 32, 0)));
            if (VehicleTuning != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleTuning", PluginWire.WriteModel(codec, VehicleTuning)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm, -1000000000L, 1000000000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("yawMilliRad", PluginWire.WriteInt32(codec, YawMilliRad, 0L, 6283185L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm, -1000000000L, 1000000000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static StreetState FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_AccountRevision = PluginWire.ReadInt64(reader.Require("accountRevision"), 0L, long.MaxValue);
            global::System.Collections.Generic.IReadOnlyList<BrokenProp> f_BrokenProps = default;
            if (reader.TryTake("brokenProps", out var e247)) f_BrokenProps = PluginWire.ReadArray<BrokenProp>(e247, 0, 4, e248 => BrokenProp.FromJson(e248));
            var f_CityId = PluginWire.ReadString(reader.Require("cityId"), 1, 64, 0);
            StreetDelivery f_Delivery = default;
            if (reader.TryTake("delivery", out var e249)) f_Delivery = StreetDelivery.FromJson(e249);
            var f_GraphHash = PluginWire.ReadString(reader.Require("graphHash"), 64, 64, 1);
            var f_GraphRevision = PluginWire.ReadInt32(reader.Require("graphRevision"), 1L, 1L);
            var f_KnockedWalkers = PluginWire.ReadArray<KnockedWalker>(reader.Require("knockedWalkers"), 0, 4, e250 => KnockedWalker.FromJson(e250));
            LastImpact f_LastImpact = default;
            if (reader.TryTake("lastImpact", out var e251)) f_LastImpact = LastImpact.FromJson(e251);
            var f_LastInputTick = PluginWire.ReadInt64(reader.Require("lastInputTick"), 0L, 9000000000L);
            var f_LastServerSequence = PluginWire.ReadInt64(reader.Require("lastServerSequence"), 0L, 9000000000L);
            int? f_LateralSpeedMmPerSecond = default;
            if (reader.TryTake("lateralSpeedMmPerSecond", out var e252)) f_LateralSpeedMmPerSecond = PluginWire.ReadInt32(e252, -90000L, 90000L);
            global::System.Collections.Generic.IReadOnlyList<NpcOffset> f_NpcOffsets = default;
            if (reader.TryTake("npcOffsets", out var e253)) f_NpcOffsets = PluginWire.ReadArray<NpcOffset>(e253, 0, 4, e254 => NpcOffset.FromJson(e254));
            bool? f_Paused = default;
            if (reader.TryTake("paused", out var e255)) f_Paused = PluginWire.ReadBool(e255);
            global::System.Collections.Generic.IReadOnlyList<BrokenProp> f_PeerBrokenProps = default;
            if (reader.TryTake("peerBrokenProps", out var e256)) f_PeerBrokenProps = PluginWire.ReadArray<BrokenProp>(e256, 0, 8, e257 => BrokenProp.FromJson(e257));
            var f_Police = PoliceProjection.FromJson(reader.Require("police"));
            var f_RaceWagerRevision = PluginWire.ReadInt64(reader.Require("raceWagerRevision"), 0L, long.MaxValue);
            var f_SessionId = PluginWire.ReadString(reader.Require("sessionId"), 1, 128, 0);
            var f_SpeedMmPerSecond = PluginWire.ReadInt32(reader.Require("speedMmPerSecond"), -90000L, 90000L);
            int? f_SpinMicroRadPerSecond = default;
            if (reader.TryTake("spinMicroRadPerSecond", out var e258)) f_SpinMicroRadPerSecond = PluginWire.ReadInt32(e258, -4500000L, 4500000L);
            long? f_StepServerMs = default;
            if (reader.TryTake("stepServerMs", out var e259)) f_StepServerMs = PluginWire.ReadInt64(e259, 0L, long.MaxValue);
            var f_Vehicle = VehicleProjection.FromJson(reader.Require("vehicle"));
            string f_VehicleId = default;
            if (reader.TryTake("vehicleId", out var e260)) f_VehicleId = PluginWire.ReadString(e260, 0, 32, 0);
            StreetVehicleTuning f_VehicleTuning = default;
            if (reader.TryTake("vehicleTuning", out var e261)) f_VehicleTuning = StreetVehicleTuning.FromJson(e261);
            var f_XMm = PluginWire.ReadInt64(reader.Require("xMm"), -1000000000L, 1000000000L);
            var f_YawMilliRad = PluginWire.ReadInt32(reader.Require("yawMilliRad"), 0L, 6283185L);
            var f_ZMm = PluginWire.ReadInt64(reader.Require("zMm"), -1000000000L, 1000000000L);
            reader.Finish();
            return new StreetState
            {
                AccountRevision = f_AccountRevision,
                BrokenProps = f_BrokenProps,
                CityId = f_CityId,
                Delivery = f_Delivery,
                GraphHash = f_GraphHash,
                GraphRevision = f_GraphRevision,
                KnockedWalkers = f_KnockedWalkers,
                LastImpact = f_LastImpact,
                LastInputTick = f_LastInputTick,
                LastServerSequence = f_LastServerSequence,
                LateralSpeedMmPerSecond = f_LateralSpeedMmPerSecond,
                NpcOffsets = f_NpcOffsets,
                Paused = f_Paused,
                PeerBrokenProps = f_PeerBrokenProps,
                Police = f_Police,
                RaceWagerRevision = f_RaceWagerRevision,
                SessionId = f_SessionId,
                SpeedMmPerSecond = f_SpeedMmPerSecond,
                SpinMicroRadPerSecond = f_SpinMicroRadPerSecond,
                StepServerMs = f_StepServerMs,
                Vehicle = f_Vehicle,
                VehicleId = f_VehicleId,
                VehicleTuning = f_VehicleTuning,
                XMm = f_XMm,
                YawMilliRad = f_YawMilliRad,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`StreetVehicleTuning` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class StreetVehicleTuning : IPackageRideModel
    {
        /// <summary>`brakes` alanı.</summary>
        public int Brakes { get; set; }

        /// <summary>`engine` alanı.</summary>
        public int Engine { get; set; }

        /// <summary>`tires` alanı.</summary>
        public int Tires { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("brakes", PluginWire.WriteInt32(codec, Brakes, 0L, 3L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("engine", PluginWire.WriteInt32(codec, Engine, 0L, 3L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("tires", PluginWire.WriteInt32(codec, Tires, 0L, 3L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static StreetVehicleTuning FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Brakes = PluginWire.ReadInt32(reader.Require("brakes"), 0L, 3L);
            var f_Engine = PluginWire.ReadInt32(reader.Require("engine"), 0L, 3L);
            var f_Tires = PluginWire.ReadInt32(reader.Require("tires"), 0L, 3L);
            reader.Finish();
            return new StreetVehicleTuning
            {
                Brakes = f_Brakes,
                Engine = f_Engine,
                Tires = f_Tires,
            };
        }
    }

    /// <summary>`SurgeZone` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SurgeZone : IPackageRideModel
    {
        /// <summary>`multiplierBp` alanı.</summary>
        public int MultiplierBp { get; set; }

        /// <summary>`radiusMm` alanı.</summary>
        public long RadiusMm { get; set; }

        /// <summary>`xMm` alanı.</summary>
        public long XMm { get; set; }

        /// <summary>`zMm` alanı.</summary>
        public long ZMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("multiplierBp", PluginWire.WriteInt32(codec, MultiplierBp, 12000L, 16000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("radiusMm", PluginWire.WriteInt64(codec, RadiusMm, 90000L, 120000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("xMm", PluginWire.WriteInt64(codec, XMm, -264000L, 264000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zMm", PluginWire.WriteInt64(codec, ZMm, -264000L, 264000L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SurgeZone FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_MultiplierBp = PluginWire.ReadInt32(reader.Require("multiplierBp"), 12000L, 16000L);
            var f_RadiusMm = PluginWire.ReadInt64(reader.Require("radiusMm"), 90000L, 120000L);
            var f_XMm = PluginWire.ReadInt64(reader.Require("xMm"), -264000L, 264000L);
            var f_ZMm = PluginWire.ReadInt64(reader.Require("zMm"), -264000L, 264000L);
            reader.Finish();
            return new SurgeZone
            {
                MultiplierBp = f_MultiplierBp,
                RadiusMm = f_RadiusMm,
                XMm = f_XMm,
                ZMm = f_ZMm,
            };
        }
    }

    /// <summary>`SurgeZones` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SurgeZones : IPackageRideModel
    {
        /// <summary>`bucketStartMs` alanı.</summary>
        public long BucketStartMs { get; set; }

        /// <summary>`cityId` alanı.</summary>
        public SurgeZonesCityId CityId { get; set; }

        /// <summary>`msUntilChange` alanı.</summary>
        public long MsUntilChange { get; set; }

        /// <summary>`serverNowMs` alanı.</summary>
        public long ServerNowMs { get; set; }

        /// <summary>`zones` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<SurgeZone> Zones { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("bucketStartMs", PluginWire.WriteInt64(codec, BucketStartMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<SurgeZonesCityId>(codec, CityId, SurgeZonesCityIdWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("msUntilChange", PluginWire.WriteInt64(codec, MsUntilChange, 1L, 3600000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("serverNowMs", PluginWire.WriteInt64(codec, ServerNowMs, 0L, long.MaxValue)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("zones", PluginWire.WriteArray<SurgeZone>(codec, Zones, 0, 3, e262 => PluginWire.WriteModel(codec, e262))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SurgeZones FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_BucketStartMs = PluginWire.ReadInt64(reader.Require("bucketStartMs"), 0L, long.MaxValue);
            var f_CityId = PluginWire.ReadEnum<SurgeZonesCityId>(reader.Require("cityId"), SurgeZonesCityIdWire.TryParse);
            var f_MsUntilChange = PluginWire.ReadInt64(reader.Require("msUntilChange"), 1L, 3600000L);
            var f_ServerNowMs = PluginWire.ReadInt64(reader.Require("serverNowMs"), 0L, long.MaxValue);
            var f_Zones = PluginWire.ReadArray<SurgeZone>(reader.Require("zones"), 0, 3, e263 => SurgeZone.FromJson(e263));
            reader.Finish();
            return new SurgeZones
            {
                BucketStartMs = f_BucketStartMs,
                CityId = f_CityId,
                MsUntilChange = f_MsUntilChange,
                ServerNowMs = f_ServerNowMs,
                Zones = f_Zones,
            };
        }
    }

    /// <summary>`SurgeZonesQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class SurgeZonesQueryInput : IPackageRideModel
    {
        /// <summary>`cityId` alanı.</summary>
        public SurgeZonesQueryInputCityId CityId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cityId", PluginWire.WriteEnum<SurgeZonesQueryInputCityId>(codec, CityId, SurgeZonesQueryInputCityIdWire.ToWire)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static SurgeZonesQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CityId = PluginWire.ReadEnum<SurgeZonesQueryInputCityId>(reader.Require("cityId"), SurgeZonesQueryInputCityIdWire.TryParse);
            reader.Finish();
            return new SurgeZonesQueryInput
            {
                CityId = f_CityId,
            };
        }
    }

    /// <summary>`VehicleProjection` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class VehicleProjection : IPackageRideModel
    {
        /// <summary>`conditionBp` alanı.</summary>
        public long ConditionBp { get; set; }

        /// <summary>`fuelBp` alanı.</summary>
        public long FuelBp { get; set; }

        /// <summary>`odometerMm` alanı (isteğe bağlı; null = yok).</summary>
        public long? OdometerMm { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("conditionBp", PluginWire.WriteInt64(codec, ConditionBp, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fuelBp", PluginWire.WriteInt64(codec, FuelBp, 0L, 10000L)));
            if (OdometerMm.HasValue) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("odometerMm", PluginWire.WriteInt64(codec, OdometerMm.Value, 0L, 999999999999L)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static VehicleProjection FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ConditionBp = PluginWire.ReadInt64(reader.Require("conditionBp"), 0L, 10000L);
            var f_FuelBp = PluginWire.ReadInt64(reader.Require("fuelBp"), 0L, 10000L);
            long? f_OdometerMm = default;
            if (reader.TryTake("odometerMm", out var e264)) f_OdometerMm = PluginWire.ReadInt64(e264, 0L, 999999999999L);
            reader.Finish();
            return new VehicleProjection
            {
                ConditionBp = f_ConditionBp,
                FuelBp = f_FuelBp,
                OdometerMm = f_OdometerMm,
            };
        }
    }

    /// <summary>`VehicleStatusMutationInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class VehicleStatusMutationInput : IPackageRideModel
    {
        /// <summary>`action` alanı.</summary>
        public VehicleStatusAction Action { get; set; }

        /// <summary>`expectedVersion` alanı.</summary>
        public long ExpectedVersion { get; set; }

        /// <summary>`vehicleId` alanı (isteğe bağlı; null = yok).</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("action", PluginWire.WriteEnum<VehicleStatusAction>(codec, Action, VehicleStatusActionWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("expectedVersion", PluginWire.WriteInt64(codec, ExpectedVersion, 0L, long.MaxValue)));
            if (VehicleId != null) fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 1, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static VehicleStatusMutationInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Action = PluginWire.ReadEnum<VehicleStatusAction>(reader.Require("action"), VehicleStatusActionWire.TryParse);
            var f_ExpectedVersion = PluginWire.ReadInt64(reader.Require("expectedVersion"), 0L, long.MaxValue);
            string f_VehicleId = default;
            if (reader.TryTake("vehicleId", out var e265)) f_VehicleId = PluginWire.ReadNullableRef<string>(e265, e266 => PluginWire.ReadString(e266, 1, 32, 0));
            reader.Finish();
            return new VehicleStatusMutationInput
            {
                Action = f_Action,
                ExpectedVersion = f_ExpectedVersion,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`VehicleStatusMutationOutput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class VehicleStatusMutationOutput : IPackageRideModel
    {
        /// <summary>`action` alanı.</summary>
        public VehicleStatusAction Action { get; set; }

        /// <summary>`snapshot` alanı.</summary>
        public VehicleStatusSnapshot Snapshot { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("action", PluginWire.WriteEnum<VehicleStatusAction>(codec, Action, VehicleStatusActionWire.ToWire)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("snapshot", PluginWire.WriteModel(codec, Snapshot)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static VehicleStatusMutationOutput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_Action = PluginWire.ReadEnum<VehicleStatusAction>(reader.Require("action"), VehicleStatusActionWire.TryParse);
            var f_Snapshot = VehicleStatusSnapshot.FromJson(reader.Require("snapshot"));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new VehicleStatusMutationOutput
            {
                Action = f_Action,
                Snapshot = f_Snapshot,
                Version = f_Version,
            };
        }
    }

    /// <summary>`VehicleStatusQueryInput` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class VehicleStatusQueryInput : IPackageRideModel
    {
        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static VehicleStatusQueryInput FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            reader.Finish();
            return new VehicleStatusQueryInput();
        }
    }

    /// <summary>`VehicleStatusSnapshot` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class VehicleStatusSnapshot : IPackageRideModel
    {
        /// <summary>`activeVehicleId` alanı.</summary>
        public string ActiveVehicleId { get; set; }

        /// <summary>`vehicles` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<VehicleWearView> Vehicles { get; set; }

        /// <summary>`version` alanı.</summary>
        public long Version { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("activeVehicleId", PluginWire.WriteString(codec, ActiveVehicleId, 1, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicles", PluginWire.WriteArray<VehicleWearView>(codec, Vehicles, 0, int.MaxValue, e267 => PluginWire.WriteModel(codec, e267))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("version", PluginWire.WriteInt64(codec, Version, 0L, long.MaxValue)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static VehicleStatusSnapshot FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ActiveVehicleId = PluginWire.ReadString(reader.Require("activeVehicleId"), 1, 32, 0);
            var f_Vehicles = PluginWire.ReadArray<VehicleWearView>(reader.Require("vehicles"), 0, int.MaxValue, e268 => VehicleWearView.FromJson(e268));
            var f_Version = PluginWire.ReadInt64(reader.Require("version"), 0L, long.MaxValue);
            reader.Finish();
            return new VehicleStatusSnapshot
            {
                ActiveVehicleId = f_ActiveVehicleId,
                Vehicles = f_Vehicles,
                Version = f_Version,
            };
        }
    }

    /// <summary>`VehicleWearView` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class VehicleWearView : IPackageRideModel
    {
        /// <summary>`conditionBp` alanı.</summary>
        public long ConditionBp { get; set; }

        /// <summary>`fuelBp` alanı.</summary>
        public long FuelBp { get; set; }

        /// <summary>`vehicleId` alanı.</summary>
        public string VehicleId { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("conditionBp", PluginWire.WriteInt64(codec, ConditionBp, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("fuelBp", PluginWire.WriteInt64(codec, FuelBp, 0L, 10000L)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicleId", PluginWire.WriteString(codec, VehicleId, 1, 32, 0)));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static VehicleWearView FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_ConditionBp = PluginWire.ReadInt64(reader.Require("conditionBp"), 0L, 10000L);
            var f_FuelBp = PluginWire.ReadInt64(reader.Require("fuelBp"), 0L, 10000L);
            var f_VehicleId = PluginWire.ReadString(reader.Require("vehicleId"), 1, 32, 0);
            reader.Finish();
            return new VehicleWearView
            {
                ConditionBp = f_ConditionBp,
                FuelBp = f_FuelBp,
                VehicleId = f_VehicleId,
            };
        }
    }

    /// <summary>`WorldCatalog` şemasının tipli karşılığı (üretilmiş): tel biçimi plugin-v1-decimal-int64; bilinmeyen alan, eksik zorunlu alan ve aralık dışı değer <c>Contract</c> hatasıdır.</summary>
    public sealed class WorldCatalog : IPackageRideModel
    {
        /// <summary>`catalogHash` alanı.</summary>
        public string CatalogHash { get; set; }

        /// <summary>`cities` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<CatalogCity> Cities { get; set; }

        /// <summary>`defaultCityId` alanı.</summary>
        public string DefaultCityId { get; set; }

        /// <summary>`roadArtifacts` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<CatalogRoadArtifact> RoadArtifacts { get; set; }

        /// <summary>`vehicles` alanı.</summary>
        public global::System.Collections.Generic.IReadOnlyList<CatalogVehicle> Vehicles { get; set; }

        /// <summary>Modeli tel JSON'una çevirir (anahtarlar sıralı; <c>int64</c> ondalık metin).</summary>
        /// <param name="codec">JSON kodlayıcı.</param>
        /// <returns>JSON nesnesi.</returns>
        /// <exception cref="OpCore.OpenPlayException">Zorunlu alan boş ya da değer aralık dışı (<c>Contract</c>).</exception>
        public OpJson.JsonValue ToJson(OpJson.IJsonCodec codec)
        {
            if (codec == null) throw new global::System.ArgumentNullException(nameof(codec));
            var fields = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>>();
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("catalogHash", PluginWire.WriteString(codec, CatalogHash, 64, 64, 1)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("catalogRevision", codec.String("package-ride.catalog/v2")));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("cities", PluginWire.WriteArray<CatalogCity>(codec, Cities, 1, 16, e269 => PluginWire.WriteModel(codec, e269))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("defaultCityId", PluginWire.WriteString(codec, DefaultCityId, 0, 32, 0)));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("roadArtifacts", PluginWire.WriteArray<CatalogRoadArtifact>(codec, RoadArtifacts, 0, 16, e270 => PluginWire.WriteModel(codec, e270))));
            fields.Add(new global::System.Collections.Generic.KeyValuePair<string, OpJson.JsonValue>("vehicles", PluginWire.WriteArray<CatalogVehicle>(codec, Vehicles, 1, 32, e271 => PluginWire.WriteModel(codec, e271))));
            return codec.Object(fields);
        }

        /// <summary>Tel JSON'unu modele çözer; bilinmeyen/eksik alan ve aralık dışı değer reddedilir.</summary>
        /// <param name="value">JSON nesnesi.</param>
        /// <returns>Çözülen model.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>Contract</c>: sözleşmeye uymayan JSON.</exception>
        public static WorldCatalog FromJson(OpJson.JsonValue value)
        {
            var reader = new PluginWire.ObjectReader(value);
            var f_CatalogHash = PluginWire.ReadString(reader.Require("catalogHash"), 64, 64, 1);
            reader.RequireTag("catalogRevision", "package-ride.catalog/v2");
            var f_Cities = PluginWire.ReadArray<CatalogCity>(reader.Require("cities"), 1, 16, e272 => CatalogCity.FromJson(e272));
            var f_DefaultCityId = PluginWire.ReadString(reader.Require("defaultCityId"), 0, 32, 0);
            var f_RoadArtifacts = PluginWire.ReadArray<CatalogRoadArtifact>(reader.Require("roadArtifacts"), 0, 16, e273 => CatalogRoadArtifact.FromJson(e273));
            var f_Vehicles = PluginWire.ReadArray<CatalogVehicle>(reader.Require("vehicles"), 1, 32, e274 => CatalogVehicle.FromJson(e274));
            reader.Finish();
            return new WorldCatalog
            {
                CatalogHash = f_CatalogHash,
                Cities = f_Cities,
                DefaultCityId = f_DefaultCityId,
                RoadArtifacts = f_RoadArtifacts,
                Vehicles = f_Vehicles,
            };
        }
    }
}
