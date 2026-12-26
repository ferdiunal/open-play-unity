// Otomatik üretilmiştir — scripts/generate_unity_sdk.py (SPEC-0198 S2.6); elle düzenlenmez.
using System;
using OpCore = global::OpenPlay;
using OpJson = global::OpenPlay.Json;
using System.Threading.Tasks;
using OpPlugins = global::OpenPlay.Plugins;
using OpRealtime = global::OpenPlay.Realtime;

namespace OpenPlay.PackageRide
{
    /// <summary>
    /// package-ride eklentisinin pinli bağlaması: pin, işlem tablosu ve modül tanımları artifact'tan üretilmiştir.
    /// Neden var: pin uyuşmazlığı (<c>UpgradeRequired</c>) ve yol/ileti türü hatası derleme zamanında kaynak yeniden üretilince görünür olsun.
    /// </summary>
    public static class PackageRideBinding
    {
        /// <summary>Eklenti kimliği.</summary>
        public const string PluginId = "package-ride";

        /// <summary>Artifact sürümü (exact pin).</summary>
        public const string Version = "1.44.0";

        /// <summary>Çözülmüş şema özeti (exact pin).</summary>
        public const string SchemaSha256 = "6228383c3948f44345e0ebde41c75d5d7b5bfeed0fea32f5a312f9d68a0d2ac3";

        /// <summary>Tel protokol sürümü (exact pin).</summary>
        public const int ProtocolVersion = 1;

        /// <summary>Exact pin (şema özeti + protokol + kodlama profili + sürüm).</summary>
        public static readonly OpPlugins.PluginPin Pin = new OpPlugins.PluginPin(PluginId, SchemaSha256, ProtocolVersion, OpPlugins.PluginCodecProfile.PluginV1DecimalInt64, Version);

        /// <summary>Genel <see cref="OpPlugins.PluginClient"/> için bağlama.</summary>
        public static readonly OpPlugins.PluginBinding Instance = new OpPlugins.PluginBinding(Pin, new[]
        {
            new OpPlugins.OperationDescriptor("acceptDeliveryTrip", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.accept.input", "package-ride.delivery-trip.accept.input", "package-ride.delivery-trip.accept.output", 1, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.accept.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("cancelDeliveryTrip", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.cancel.input", "package-ride.delivery-trip.cancel.input", "package-ride.delivery-trip.cancel.output", 1, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.cancel.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("claimLoginBonus", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.progression-missions.login-bonus.input", "package-ride.progression-missions.login-bonus.input", "package-ride.progression-missions.login-bonus.output", 1, "/v1/plugins/package-ride/commands/package-ride.progression-missions.login-bonus.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("claimMission", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.progression-missions.claim.input", "package-ride.progression-missions.claim.input", "package-ride.progression-missions.claim.output", 1, "/v1/plugins/package-ride/commands/package-ride.progression-missions.claim.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("completeDeliveryTrip", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.complete.input", "package-ride.delivery-trip.complete.input", "package-ride.delivery-trip.complete.output", 2, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.complete.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("getActiveDeliveryTrip", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.delivery-trip.active.input", "package-ride.delivery-trip.active.input", "package-ride.delivery-trip.active.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getBillboardFeed", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.billboards.feed.input", "package-ride.billboards.feed.input", "package-ride.billboards.feed.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getCatalog", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.world-catalog.get.input", "package-ride.world-catalog.get.input", "package-ride.world-catalog.get.output", 1, null, 200, OpPlugins.OperationAccess.Public, false),
            new OpPlugins.OperationDescriptor("getChallengeBoard", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.progression-missions.challenge-board.input", "package-ride.progression-missions.challenge-board.input", "package-ride.progression-missions.challenge-board.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getCityCensus", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.social-race.city-census.input", "package-ride.social-race.city-census.input", "package-ride.social-race.city-census.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getCityRoster", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.city-roster.input", "package-ride.city-roster.input", "package-ride.city-roster.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getCityStandings", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.social-race.city-standings.input", "package-ride.social-race.city-standings.input", "package-ride.social-race.city-standings.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getCityWorld", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.city-world.input", "package-ride.city-world.input", "package-ride.city-world.output", 4, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getDailyBoard", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.social-race.daily-board.input", "package-ride.social-race.daily-board.input", "package-ride.social-race.daily-board.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getFleetGarage", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.fleet-garage.get.input", "package-ride.fleet-garage.get.input", "package-ride.fleet-garage.get.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getGameRules", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.game-rules.get.input", "package-ride.game-rules.get.input", "package-ride.game-rules.get.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getLeaderboard", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.social-race.leaderboard.input", "package-ride.social-race.leaderboard.input", "package-ride.social-race.leaderboard.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getMissionBoard", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.progression-missions.board.input", "package-ride.progression-missions.board.input", "package-ride.progression-missions.board.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getRaceWager", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.race-wager.query.input", "package-ride.race-wager.query.input", "package-ride.race-wager.query.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getSurgeZones", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.surge-zones.input", "package-ride.surge-zones.input", "package-ride.surge-zones.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("getVehicleStatus", OpPlugins.OperationKind.Query, OpPlugins.OperationMethod.Get, "/v1/plugins/package-ride/queries/package-ride.vehicle-status.get.input", "package-ride.vehicle-status.get.input", "package-ride.vehicle-status.get.output", 1, null, 200, OpPlugins.OperationAccess.Player, false),
            new OpPlugins.OperationDescriptor("mutateFleetGarage", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.fleet-garage.mutate.input", "package-ride.fleet-garage.mutate.input", "package-ride.fleet-garage.mutate.output", 1, "/v1/plugins/package-ride/commands/package-ride.fleet-garage.mutate.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("mutateRaceWager", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.race-wager.command.input", "package-ride.race-wager.command.input", "package-ride.race-wager.command.output", 1, "/v1/plugins/package-ride/commands/package-ride.race-wager.command.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("mutateVehicleStatus", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.vehicle-status.mutate.input", "package-ride.vehicle-status.mutate.input", "package-ride.vehicle-status.mutate.output", 1, "/v1/plugins/package-ride/commands/package-ride.vehicle-status.mutate.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("penalizeDeliveryTrip", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.penalty.input", "package-ride.delivery-trip.penalty.input", "package-ride.delivery-trip.penalty.output", 3, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.penalty.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("recordBillboardImpressions", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.billboard.impressions.input", "package-ride.billboard.impressions.input", "package-ride.billboard.impressions.output", 1, "/v1/plugins/package-ride/commands/package-ride.billboard.impressions.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("recordBillboardPasses", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.billboard.passes.input", "package-ride.billboard.passes.input", "package-ride.billboard.passes.output", 1, "/v1/plugins/package-ride/commands/package-ride.billboard.passes.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("recordSprint", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.progression-missions.sprint.input", "package-ride.progression-missions.sprint.input", "package-ride.progression-missions.sprint.output", 1, "/v1/plugins/package-ride/commands/package-ride.progression-missions.sprint.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("reportPerf", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.perf.report.input", "package-ride.perf.report.input", "package-ride.perf.report.output", 1, "/v1/plugins/package-ride/commands/package-ride.perf.report.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("reportPoliceCapture", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.progression-missions.police-capture.input", "package-ride.progression-missions.police-capture.input", "package-ride.progression-missions.police-capture.output", 1, "/v1/plugins/package-ride/commands/package-ride.progression-missions.police-capture.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("requestDeliveryOffer", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.offer.input", "package-ride.delivery-trip.offer.input", "package-ride.delivery-trip.offer.output", 1, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.offer.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("scorePedestrianKnocks", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.progression-missions.pedestrian-knocks.input", "package-ride.progression-missions.pedestrian-knocks.input", "package-ride.progression-missions.pedestrian-knocks.output", 1, "/v1/plugins/package-ride/commands/package-ride.progression-missions.pedestrian-knocks.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("settlePolicePullOver", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.progression-missions.police-pull-over.input", "package-ride.progression-missions.police-pull-over.input", "package-ride.progression-missions.police-pull-over.output", 1, "/v1/plugins/package-ride/commands/package-ride.progression-missions.police-pull-over.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("startDeliveryTrip", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.start.input", "package-ride.delivery-trip.start.input", "package-ride.delivery-trip.start.output", 1, "/v1/plugins/package-ride/commands/package-ride.delivery-trip.start.input/result", 200, OpPlugins.OperationAccess.Player, true),
            new OpPlugins.OperationDescriptor("startSprint", OpPlugins.OperationKind.Command, OpPlugins.OperationMethod.Post, "/v1/plugins/package-ride/commands/package-ride.sprint.start.input", "package-ride.sprint.start.input", "package-ride.sprint.start.output", 1, "/v1/plugins/package-ride/commands/package-ride.sprint.start.input/result", 200, OpPlugins.OperationAccess.Player, true),
        }, new[]
        {
            new OpPlugins.ModuleDescriptor("package-ride.presence", "Presence"),
            new OpPlugins.ModuleDescriptor("package-ride.social-race.signal", "SocialSignal"),
            new OpPlugins.ModuleDescriptor("package-ride.street", "Street"),
        });
    }

    /// <summary>package-ride tipli komut yüzü (üretilmiş): her işlem bir özelliktir.</summary>
    public sealed class PackageRideCommands
    {
        internal PackageRideCommands(OpPlugins.PluginClient client, OpJson.IJsonCodec codec)
        {
            AcceptDeliveryTrip = new TypedCommand<DeliveryAcceptInput, DeliveryTripMutationOutput>(client, codec, "acceptDeliveryTrip", (i, c) => i.ToJson(c), DeliveryTripMutationOutput.FromJson);
            CancelDeliveryTrip = new TypedCommand<DeliveryCancelInput, DeliveryTripMutationOutput>(client, codec, "cancelDeliveryTrip", (i, c) => i.ToJson(c), DeliveryTripMutationOutput.FromJson);
            ClaimLoginBonus = new TypedCommand<LoginBonusInput, LoginBonusOutput>(client, codec, "claimLoginBonus", (i, c) => i.ToJson(c), LoginBonusOutput.FromJson);
            ClaimMission = new TypedCommand<MissionClaimInput, MissionClaimOutput>(client, codec, "claimMission", (i, c) => i.ToJson(c), MissionClaimOutput.FromJson);
            CompleteDeliveryTrip = new TypedCommand<DeliveryCompleteInput, DeliveryTripMutationOutput>(client, codec, "completeDeliveryTrip", (i, c) => i.ToJson(c), DeliveryTripMutationOutput.FromJson);
            MutateFleetGarage = new TypedCommand<FleetGarageMutationInput, FleetGarageMutationOutput>(client, codec, "mutateFleetGarage", (i, c) => i.ToJson(c), FleetGarageMutationOutput.FromJson);
            MutateRaceWager = new TypedCommand<RaceWagerCommandInput, RaceWagerCommandOutput>(client, codec, "mutateRaceWager", (i, c) => i.ToJson(c), RaceWagerCommandOutput.FromJson);
            MutateVehicleStatus = new TypedCommand<VehicleStatusMutationInput, VehicleStatusMutationOutput>(client, codec, "mutateVehicleStatus", (i, c) => i.ToJson(c), VehicleStatusMutationOutput.FromJson);
            PenalizeDeliveryTrip = new TypedCommand<DeliveryPenaltyInput, DeliveryTripMutationOutput>(client, codec, "penalizeDeliveryTrip", (i, c) => i.ToJson(c), DeliveryTripMutationOutput.FromJson);
            RecordBillboardImpressions = new TypedCommand<BillboardImpressionsInput, BillboardImpressionsOutput>(client, codec, "recordBillboardImpressions", (i, c) => i.ToJson(c), BillboardImpressionsOutput.FromJson);
            RecordBillboardPasses = new TypedCommand<BillboardPassesInput, BillboardPassesOutput>(client, codec, "recordBillboardPasses", (i, c) => i.ToJson(c), BillboardPassesOutput.FromJson);
            RecordSprint = new TypedCommand<SprintInput, SprintOutput>(client, codec, "recordSprint", (i, c) => i.ToJson(c), SprintOutput.FromJson);
            ReportPerf = new TypedCommand<PerfReportInput, PerfReportOutput>(client, codec, "reportPerf", (i, c) => i.ToJson(c), PerfReportOutput.FromJson);
            ReportPoliceCapture = new TypedCommand<PoliceCaptureInput, PoliceCaptureOutput>(client, codec, "reportPoliceCapture", (i, c) => i.ToJson(c), PoliceCaptureOutput.FromJson);
            RequestDeliveryOffer = new TypedCommand<DeliveryOfferInput, DeliveryTripMutationOutput>(client, codec, "requestDeliveryOffer", (i, c) => i.ToJson(c), DeliveryTripMutationOutput.FromJson);
            ScorePedestrianKnocks = new TypedCommand<PedestrianKnocksInput, PedestrianKnocksOutput>(client, codec, "scorePedestrianKnocks", (i, c) => i.ToJson(c), PedestrianKnocksOutput.FromJson);
            SettlePolicePullOver = new TypedCommand<PolicePullOverInput, PolicePullOverOutput>(client, codec, "settlePolicePullOver", (i, c) => i.ToJson(c), PolicePullOverOutput.FromJson);
            StartDeliveryTrip = new TypedCommand<DeliveryStartInput, DeliveryTripMutationOutput>(client, codec, "startDeliveryTrip", (i, c) => i.ToJson(c), DeliveryTripMutationOutput.FromJson);
            StartSprint = new TypedCommand<SprintStartInput, SprintStartOutput>(client, codec, "startSprint", (i, c) => i.ToJson(c), SprintStartOutput.FromJson);
        }

        /// <summary>`acceptDeliveryTrip` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.delivery-trip.accept.input.</summary>
        public TypedCommand<DeliveryAcceptInput, DeliveryTripMutationOutput> AcceptDeliveryTrip { get; }

        /// <summary>`cancelDeliveryTrip` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.delivery-trip.cancel.input.</summary>
        public TypedCommand<DeliveryCancelInput, DeliveryTripMutationOutput> CancelDeliveryTrip { get; }

        /// <summary>`claimLoginBonus` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.progression-missions.login-bonus.input.</summary>
        public TypedCommand<LoginBonusInput, LoginBonusOutput> ClaimLoginBonus { get; }

        /// <summary>`claimMission` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.progression-missions.claim.input.</summary>
        public TypedCommand<MissionClaimInput, MissionClaimOutput> ClaimMission { get; }

        /// <summary>`completeDeliveryTrip` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.delivery-trip.complete.input.</summary>
        public TypedCommand<DeliveryCompleteInput, DeliveryTripMutationOutput> CompleteDeliveryTrip { get; }

        /// <summary>`mutateFleetGarage` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.fleet-garage.mutate.input.</summary>
        public TypedCommand<FleetGarageMutationInput, FleetGarageMutationOutput> MutateFleetGarage { get; }

        /// <summary>`mutateRaceWager` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.race-wager.command.input.</summary>
        public TypedCommand<RaceWagerCommandInput, RaceWagerCommandOutput> MutateRaceWager { get; }

        /// <summary>`mutateVehicleStatus` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.vehicle-status.mutate.input.</summary>
        public TypedCommand<VehicleStatusMutationInput, VehicleStatusMutationOutput> MutateVehicleStatus { get; }

        /// <summary>`penalizeDeliveryTrip` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.delivery-trip.penalty.input.</summary>
        public TypedCommand<DeliveryPenaltyInput, DeliveryTripMutationOutput> PenalizeDeliveryTrip { get; }

        /// <summary>`recordBillboardImpressions` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.billboard.impressions.input.</summary>
        public TypedCommand<BillboardImpressionsInput, BillboardImpressionsOutput> RecordBillboardImpressions { get; }

        /// <summary>`recordBillboardPasses` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.billboard.passes.input.</summary>
        public TypedCommand<BillboardPassesInput, BillboardPassesOutput> RecordBillboardPasses { get; }

        /// <summary>`recordSprint` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.progression-missions.sprint.input.</summary>
        public TypedCommand<SprintInput, SprintOutput> RecordSprint { get; }

        /// <summary>`reportPerf` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.perf.report.input.</summary>
        public TypedCommand<PerfReportInput, PerfReportOutput> ReportPerf { get; }

        /// <summary>`reportPoliceCapture` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.progression-missions.police-capture.input.</summary>
        public TypedCommand<PoliceCaptureInput, PoliceCaptureOutput> ReportPoliceCapture { get; }

        /// <summary>`requestDeliveryOffer` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.delivery-trip.offer.input.</summary>
        public TypedCommand<DeliveryOfferInput, DeliveryTripMutationOutput> RequestDeliveryOffer { get; }

        /// <summary>`scorePedestrianKnocks` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.progression-missions.pedestrian-knocks.input.</summary>
        public TypedCommand<PedestrianKnocksInput, PedestrianKnocksOutput> ScorePedestrianKnocks { get; }

        /// <summary>`settlePolicePullOver` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.progression-missions.police-pull-over.input.</summary>
        public TypedCommand<PolicePullOverInput, PolicePullOverOutput> SettlePolicePullOver { get; }

        /// <summary>`startDeliveryTrip` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.delivery-trip.start.input.</summary>
        public TypedCommand<DeliveryStartInput, DeliveryTripMutationOutput> StartDeliveryTrip { get; }

        /// <summary>`startSprint` (player) işlemi: /v1/plugins/package-ride/commands/package-ride.sprint.start.input.</summary>
        public TypedCommand<SprintStartInput, SprintStartOutput> StartSprint { get; }
    }

    /// <summary>package-ride tipli sorgu yüzü (üretilmiş): her işlem bir özelliktir.</summary>
    public sealed class PackageRideQueries
    {
        internal PackageRideQueries(OpPlugins.PluginClient client, OpJson.IJsonCodec codec)
        {
            GetActiveDeliveryTrip = new TypedQuery<DeliveryTripQueryInput, DeliveryTripQueryOutput>(client, codec, "getActiveDeliveryTrip", false, (i, c) => i.ToJson(c), DeliveryTripQueryOutput.FromJson);
            GetBillboardFeed = new TypedQuery<BillboardFeedInput, BillboardFeed>(client, codec, "getBillboardFeed", false, (i, c) => i.ToJson(c), BillboardFeed.FromJson);
            GetCatalog = new TypedQuery<CatalogQueryInput, WorldCatalog>(client, codec, "getCatalog", true, (i, c) => i.ToJson(c), WorldCatalog.FromJson);
            GetChallengeBoard = new TypedQuery<ChallengeBoardQueryInput, ChallengeBoard>(client, codec, "getChallengeBoard", false, (i, c) => i.ToJson(c), ChallengeBoard.FromJson);
            GetCityCensus = new TypedQuery<CityCensusQueryInput, CityCensus>(client, codec, "getCityCensus", false, (i, c) => i.ToJson(c), CityCensus.FromJson);
            GetCityRoster = new TypedQuery<CityRosterQueryInput, CityRoster>(client, codec, "getCityRoster", false, (i, c) => i.ToJson(c), CityRoster.FromJson);
            GetCityStandings = new TypedQuery<CityStandingsQueryInput, CityStandings>(client, codec, "getCityStandings", false, (i, c) => i.ToJson(c), CityStandings.FromJson);
            GetCityWorld = new TypedQuery<CityWorldQueryInput, CityWorld>(client, codec, "getCityWorld", false, (i, c) => i.ToJson(c), CityWorld.FromJson);
            GetDailyBoard = new TypedQuery<DailyBoardQueryInput, DailyBoard>(client, codec, "getDailyBoard", false, (i, c) => i.ToJson(c), DailyBoard.FromJson);
            GetFleetGarage = new TypedQuery<FleetGarageQueryInput, FleetGarageSnapshot>(client, codec, "getFleetGarage", false, (i, c) => i.ToJson(c), FleetGarageSnapshot.FromJson);
            GetGameRules = new TypedQuery<GameRulesGetInput, GameRulesGet>(client, codec, "getGameRules", false, (i, c) => i.ToJson(c), GameRulesGet.FromJson);
            GetLeaderboard = new TypedQuery<LeaderboardQueryInput, Leaderboard>(client, codec, "getLeaderboard", false, (i, c) => i.ToJson(c), Leaderboard.FromJson);
            GetMissionBoard = new TypedQuery<MissionBoardQueryInput, MissionBoard>(client, codec, "getMissionBoard", false, (i, c) => i.ToJson(c), MissionBoard.FromJson);
            GetRaceWager = new TypedQuery<RaceWagerQueryInput, RaceWagerQueryOutput>(client, codec, "getRaceWager", false, (i, c) => i.ToJson(c), RaceWagerQueryOutput.FromJson);
            GetSurgeZones = new TypedQuery<SurgeZonesQueryInput, SurgeZones>(client, codec, "getSurgeZones", false, (i, c) => i.ToJson(c), SurgeZones.FromJson);
            GetVehicleStatus = new TypedQuery<VehicleStatusQueryInput, VehicleStatusSnapshot>(client, codec, "getVehicleStatus", false, (i, c) => i.ToJson(c), VehicleStatusSnapshot.FromJson);
        }

        /// <summary>`getActiveDeliveryTrip` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.delivery-trip.active.input.</summary>
        public TypedQuery<DeliveryTripQueryInput, DeliveryTripQueryOutput> GetActiveDeliveryTrip { get; }

        /// <summary>`getBillboardFeed` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.billboards.feed.input.</summary>
        public TypedQuery<BillboardFeedInput, BillboardFeed> GetBillboardFeed { get; }

        /// <summary>`getCatalog` (public) işlemi: /v1/plugins/package-ride/queries/package-ride.world-catalog.get.input.</summary>
        public TypedQuery<CatalogQueryInput, WorldCatalog> GetCatalog { get; }

        /// <summary>`getChallengeBoard` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.progression-missions.challenge-board.input.</summary>
        public TypedQuery<ChallengeBoardQueryInput, ChallengeBoard> GetChallengeBoard { get; }

        /// <summary>`getCityCensus` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.social-race.city-census.input.</summary>
        public TypedQuery<CityCensusQueryInput, CityCensus> GetCityCensus { get; }

        /// <summary>`getCityRoster` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.city-roster.input.</summary>
        public TypedQuery<CityRosterQueryInput, CityRoster> GetCityRoster { get; }

        /// <summary>`getCityStandings` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.social-race.city-standings.input.</summary>
        public TypedQuery<CityStandingsQueryInput, CityStandings> GetCityStandings { get; }

        /// <summary>`getCityWorld` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.city-world.input.</summary>
        public TypedQuery<CityWorldQueryInput, CityWorld> GetCityWorld { get; }

        /// <summary>`getDailyBoard` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.social-race.daily-board.input.</summary>
        /// <remarks>Kullanımdan kalkıyor: 1.44.0 sürümünden beri (sunucu RFC 9745 <c>Deprecation</c> başlığı gönderir); yerine: core Leaderboard — Günlük kazanç.</remarks>
        public TypedQuery<DailyBoardQueryInput, DailyBoard> GetDailyBoard { get; }

        /// <summary>`getFleetGarage` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.fleet-garage.get.input.</summary>
        public TypedQuery<FleetGarageQueryInput, FleetGarageSnapshot> GetFleetGarage { get; }

        /// <summary>`getGameRules` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.game-rules.get.input.</summary>
        public TypedQuery<GameRulesGetInput, GameRulesGet> GetGameRules { get; }

        /// <summary>`getLeaderboard` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.social-race.leaderboard.input.</summary>
        /// <remarks>Kullanımdan kalkıyor: 1.44.0 sürümünden beri (sunucu RFC 9745 <c>Deprecation</c> başlığı gönderir); yerine: core Leaderboard — Günlük kazanç.</remarks>
        public TypedQuery<LeaderboardQueryInput, Leaderboard> GetLeaderboard { get; }

        /// <summary>`getMissionBoard` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.progression-missions.board.input.</summary>
        public TypedQuery<MissionBoardQueryInput, MissionBoard> GetMissionBoard { get; }

        /// <summary>`getRaceWager` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.race-wager.query.input.</summary>
        public TypedQuery<RaceWagerQueryInput, RaceWagerQueryOutput> GetRaceWager { get; }

        /// <summary>`getSurgeZones` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.surge-zones.input.</summary>
        public TypedQuery<SurgeZonesQueryInput, SurgeZones> GetSurgeZones { get; }

        /// <summary>`getVehicleStatus` (player) işlemi: /v1/plugins/package-ride/queries/package-ride.vehicle-status.get.input.</summary>
        public TypedQuery<VehicleStatusQueryInput, VehicleStatusSnapshot> GetVehicleStatus { get; }
    }

    /// <summary>package-ride modüllerinin tipli tanımları (üretilmiş): realtime <c>Join</c> ve girdi/durum kodlaması.</summary>
    public sealed class PackageRideModules
    {
        /// <summary>Tek örnek.</summary>
        public static readonly PackageRideModules Instance = new PackageRideModules();

        private PackageRideModules()
        {
            Presence = new TypedModule<PresenceInput, PresenceState>(new OpRealtime.RealtimeModuleDescriptor(PackageRideBinding.PluginId, "package-ride.presence", new OpRealtime.RealtimeInputSpec("package-ride.presence.input", 1, 2048, 8, 16), new OpRealtime.RealtimeStateSpec("package-ride.presence.state", 8, 2048)),
                ModuleInputDelivery.StrictInput, ModuleStateDelivery.LatestState, ModuleSequencePolicy.Latest,
                (x, c) => x.ToJson(c), PresenceState.FromJson);
            SocialSignal = new TypedModule<SocialSignalInput, SocialSignalState>(new OpRealtime.RealtimeModuleDescriptor(PackageRideBinding.PluginId, "package-ride.social-race.signal", new OpRealtime.RealtimeInputSpec("package-ride.social-race.signal.input", 1, 2048, 8, 16), new OpRealtime.RealtimeStateSpec("package-ride.social-race.signal.state", 1, 2048)),
                ModuleInputDelivery.StrictInput, ModuleStateDelivery.LatestState, ModuleSequencePolicy.Latest,
                (x, c) => x.ToJson(c), SocialSignalState.FromJson);
            Street = new TypedModule<StreetInput, StreetState>(new OpRealtime.RealtimeModuleDescriptor(PackageRideBinding.PluginId, "package-ride.street", new OpRealtime.RealtimeInputSpec("package-ride.street.input", 1, 6144, 20, 40), new OpRealtime.RealtimeStateSpec("package-ride.street.state", 11, 6144)),
                ModuleInputDelivery.StrictInput, ModuleStateDelivery.LatestState, ModuleSequencePolicy.Strict,
                (x, c) => x.ToJson(c), StreetState.FromJson);
        }

        /// <summary>`presence` modülü (package-ride.presence).</summary>
        public TypedModule<PresenceInput, PresenceState> Presence { get; }

        /// <summary>`socialSignal` modülü (package-ride.social-race.signal).</summary>
        public TypedModule<SocialSignalInput, SocialSignalState> SocialSignal { get; }

        /// <summary>`street` modülü (package-ride.street).</summary>
        public TypedModule<StreetInput, StreetState> Street { get; }
    }

    /// <summary>
    /// package-ride tipli istemcisi: komutlar, sorgular ve modüller tek giriş noktasından.
    /// </summary>
    public sealed class PackageRideClient
    {
        /// <summary>Genel plugin istemcisinden ve kullanılan JSON kodlayıcıdan tipli yüz kurar.</summary>
        /// <param name="plugin">Bu bağlamayla kurulmuş plugin istemcisi.</param>
        /// <param name="codec">Seçeneklerdeki JSON kodlayıcıyla aynı örnek.</param>
        public PackageRideClient(OpPlugins.PluginClient plugin, OpJson.IJsonCodec codec)
        {
            Plugin = plugin ?? throw new ArgumentNullException(nameof(plugin));
            Commands = new PackageRideCommands(plugin, codec ?? throw new ArgumentNullException(nameof(codec)));
            Queries = new PackageRideQueries(plugin, codec);
        }

        /// <summary>İstemciye pinli bağlamayı (exact pin denetimiyle) kaydeder ve tipli yüzü kurar.</summary>
        /// <param name="client">Açık <see cref="OpCore.OpenPlayClient"/>.</param>
        /// <returns>Tipli istemci.</returns>
        /// <exception cref="OpCore.OpenPlayException"><c>UpgradeRequired</c>: pin uyuşmazlığı; <c>Disposed</c>.</exception>
        public static PackageRideClient Create(OpCore.OpenPlayClient client)
        {
            if (client == null) throw new ArgumentNullException(nameof(client));
            return new PackageRideClient(client.Plugin(PackageRideBinding.Instance, PackageRideBinding.Pin), client.JsonCodec);
        }

        /// <summary>Altta yatan genel plugin istemcisi (sunucu şeması doğrulaması, ham işlemler).</summary>
        public OpPlugins.PluginClient Plugin { get; }

        /// <summary>Tipli komutlar.</summary>
        public PackageRideCommands Commands { get; }

        /// <summary>Tipli sorgular.</summary>
        public PackageRideQueries Queries { get; }

        /// <summary>Tipli modül tanımları.</summary>
        public PackageRideModules Modules => PackageRideModules.Instance;
    }
}
