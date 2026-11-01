using System;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using OpenPlay.Native;
using OpenPlay.Transport;
using OpenPlay.Unity;
using UnityEngine;

namespace OpenPlay.Unity.Tests
{
    /// <summary>
    /// <c>OpenPlay.Unity</c> yapıştırıcısı EditMode sınamaları (NUnit; koordinatör Unity batchmode ile koşar).
    ///
    /// <para><b>Neden var:</b> çekirdek mantık (pompa, kuyruk, zamanlayıcı sıralaması) <c>dotnet test</c> ile sınanmıştır;
    /// burada yalnız Unity'ye bağlanan ince katman (PlayerPrefs, MonoBehaviour tekilliği, varsayılan taşıma, seçenek dolgusu) sınanır.</para>
    /// </summary>
    public class OpenPlayUnityGlueTests
    {
        private const string TestKey = "glue.test.key";

        [SetUp]
        public void SetUp() => PlayerPrefs.DeleteKey(PlayerPrefsSecretStore.PrefsKey(TestKey));

        [TearDown]
        public void TearDown()
        {
            PlayerPrefs.DeleteKey(PlayerPrefsSecretStore.PrefsKey(TestKey));
            foreach (var pump in UnityEngine.Object.FindObjectsByType<MainThreadPump>(FindObjectsSortMode.None))
            {
                UnityEngine.Object.DestroyImmediate(pump.gameObject);
            }
        }

        [Test]
        public async Task PlayerPrefsStore_RoundTrips_Set_Get_Clear_And_Prefix_Is_openplay()
        {
            var store = new PlayerPrefsSecretStore();
            Assert.That(PlayerPrefsSecretStore.KeyPrefix, Is.EqualTo("openplay."));
            Assert.That(await store.GetAsync(TestKey, CancellationToken.None), Is.Null);

            await store.SetAsync(TestKey, "deger", CancellationToken.None);
            Assert.That(PlayerPrefs.GetString("openplay." + TestKey), Is.EqualTo("deger"));
            Assert.That(await store.GetAsync(TestKey, CancellationToken.None), Is.EqualTo("deger"));

            await store.ClearAsync(TestKey, CancellationToken.None);
            Assert.That(PlayerPrefs.HasKey("openplay." + TestKey), Is.False);
            Assert.That(await store.GetAsync(TestKey, CancellationToken.None), Is.Null);
        }

        [Test]
        public void PlayerPrefsStore_Is_Labelled_Not_Secure_In_Type_Name_And_Docs()
        {
            // Tür adı "PlayerPrefs" der (güvenli/keychain demez); kaynak belgesi açıkça "GÜVENLİ DEPO DEĞİLDİR" yazar.
            var type = typeof(PlayerPrefsSecretStore);
            Assert.That(type.Name, Does.Contain("PlayerPrefs"));
            Assert.That(type.Name, Does.Not.Contain("Keychain").And.Not.Contain("Secure" + "Vault"));
            var info = UnityEditor.PackageManager.PackageInfo.FindForAssembly(type.Assembly);
            Assert.That(info, Is.Not.Null, "paket bilgisi bulunamadı");
            var source = System.IO.File.ReadAllText(System.IO.Path.Combine(info.resolvedPath, "Runtime", "Unity", "PlayerPrefsSecretStore.cs"));
            Assert.That(source, Does.Contain("GÜVENLİ DEPO DEĞİLDİR"));
        }

        [Test]
        public void UpdateScheduler_Fires_After_Pump_Of_Delay()
        {
            var scheduler = new UpdateScheduler();
            scheduler.Pump(1000);
            var fired = 0;
            scheduler.Schedule(TimeSpan.FromMilliseconds(250), () => fired++);

            scheduler.Pump(1100);
            Assert.That(fired, Is.EqualTo(0));
            scheduler.Pump(1250);
            Assert.That(fired, Is.EqualTo(1));
            scheduler.Pump(2000);
            Assert.That(fired, Is.EqualTo(1));
        }

        [Test]
        public void MainThreadPump_Is_Single_Instance()
        {
            var first = MainThreadPump.Instance;
            var second = MainThreadPump.Instance;
            Assert.That(second, Is.SameAs(first));

            var extra = new GameObject("duplicate").AddComponent<MainThreadPump>();
            Assert.That(MainThreadPump.Instance, Is.SameAs(first));
            Assert.That(UnityEngine.Object.FindObjectsByType<MainThreadPump>(FindObjectsSortMode.None).Length, Is.EqualTo(1));
            Assert.That(extra == null || extra.gameObject == null, Is.True);
        }

        [Test]
        public void MainThreadPump_Tick_Drains_The_Event_Context()
        {
            var pump = MainThreadPump.Instance;
            var ran = 0;
            pump.Context.Post(_ => ran++, null);
            Assert.That(ran, Is.EqualTo(0));
            pump.Tick();
            Assert.That(ran, Is.EqualTo(1));
        }

        [Test]
        public void DefaultTransport_On_Editor_Returns_Native_Set_Even_When_Active_Build_Target_Is_WebGL()
        {
            // P42: koruma `UNITY_WEBGL && !UNITY_EDITOR`; Editor'de aktif hedef WebGL olsa bile yerel küme döner ve atmaz.
            var set = OpenPlayUnity.DefaultTransport();
            Assert.That(set.Http, Is.InstanceOf<NativeHttpTransport>());
            Assert.That(set.CookieMode, Is.EqualTo(CookieMode.Manual));
            using (var socket = set.CreateSocket() as NativeRealtimeSocket)
            {
                Assert.That(socket, Is.Not.Null);
            }
        }

        [Test]
        public void Options_Fills_Transport_SecretStore_Scheduler_And_EventContext()
        {
            var envId = Guid.NewGuid();
            var options = OpenPlayUnity.Options(new Uri("https://api.example.test"), envId);
            Assert.That(options.BaseUrl, Is.EqualTo(new Uri("https://api.example.test")));
            Assert.That(options.EnvironmentId, Is.EqualTo(envId));
            Assert.That(options.Transport, Is.Not.Null);
            Assert.That(options.SecretStore, Is.InstanceOf<PlayerPrefsSecretStore>());
            Assert.That(options.Scheduler, Is.SameAs(MainThreadPump.Instance.Scheduler));
            Assert.That(options.EventContext, Is.SameAs(MainThreadPump.Instance.Context));
            Assert.That(options.AllowInsecureTransport, Is.False);
            Assert.DoesNotThrow(() => options.Validate());
        }

        [Test]
        public void Options_Fills_Manual_Cookie_Mode_On_Standalone()
        {
            var options = OpenPlayUnity.Options(new Uri("https://api.example.test"), Guid.NewGuid());
            Assert.That(options.Transport.CookieMode, Is.EqualTo(CookieMode.Manual));
            Assert.That(options.PageOrigin, Is.Null, "PageOrigin yalnız WebGL oynatıcısında doldurulur.");
            Assert.That(options.Scheduler, Is.SameAs(MainThreadPump.Instance.Scheduler));
        }
    }
}
