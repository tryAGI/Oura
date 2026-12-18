
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Oura
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<double?>? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.CreateWebhookSubscriptionRequest? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.WebhookOperation? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.ExtApiV2DataType? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.DailyResilienceModel? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.ResilienceContributors? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.LongTermResilienceLevel? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.EnhancedTagModel? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.HTTPValidationError? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.ValidationError>? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.ValidationError? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponseDict? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<object>? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponseDailyResilienceModel? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.DailyResilienceModel>? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponseEnhancedTagModel? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.EnhancedTagModel>? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicDailyActivity? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicDailyActivity>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicDailyActivity? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicDailyCardiovascularAge? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicDailyCardiovascularAge>? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicDailyCardiovascularAge? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicDailyReadiness? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicDailyReadiness>? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicDailyReadiness? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicDailySleep? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicDailySleep>? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicDailySleep? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicDailySpO2? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicDailySpO2>? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicDailySpO2? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicDailyStress? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicDailyStress>? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicDailyStress? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicModifiedSleepModel? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicModifiedSleepModel>? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicModifiedSleepModel? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicRestModePeriod? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicRestModePeriod>? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicRestModePeriod? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicRingConfiguration? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicRingConfiguration>? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicRingConfiguration? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicSession? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicSession>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSession? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicSleepTime? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicSleepTime>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepTime? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicVO2Max? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicVO2Max>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicVO2Max? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponsePublicWorkout? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicWorkout>? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicWorkout? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.MultiDocumentResponseTagModel? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.TagModel>? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.TagModel? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PersonalInfoResponse? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicActivityContributors? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicCardiovascularAgeVersion? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSample? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicReadinessContributors? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepContributors? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSpo2AggregatedValues? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicDailyStressSummary? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicHeartRateRow? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicHeartRateSource? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicReadiness? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepAlgorithmVersion? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepAnalysisReason? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepType? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicMomentMood? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicMomentType? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicRestModeEpisode? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicRestModeEpisode>? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicRingBatteryLevelRow? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicRingColor? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicRingDesign? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicRingHardwareType? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepTimeWindow? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepTimeRecommendation? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicSleepTimeStatus? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicWorkoutIntensity? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.PublicWorkoutSource? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.TimeSeriesResponseDict? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.TimeSeriesResponsePublicHeartRateRow? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicHeartRateRow>? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.TimeSeriesResponsePublicRingBatteryLevelRow? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.PublicRingBatteryLevelRow>? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.UpdateWebhookSubscriptionRequest? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.AnyOf<string, int?>>? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<string, int?>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.WebhookSubscriptionModel? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicDailyActivity, global::Oura.MultiDocumentResponseDict>? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicDailyCardiovascularAge, global::Oura.MultiDocumentResponseDict>? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicDailyReadiness, global::Oura.MultiDocumentResponseDict>? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponseDailyResilienceModel, global::Oura.MultiDocumentResponseDict>? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicDailySleep, global::Oura.MultiDocumentResponseDict>? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicDailySpO2, global::Oura.MultiDocumentResponseDict>? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicDailyStress, global::Oura.MultiDocumentResponseDict>? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponseEnhancedTagModel, global::Oura.MultiDocumentResponseDict>? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.TimeSeriesResponsePublicHeartRateRow, global::Oura.TimeSeriesResponseDict>? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicRestModePeriod, global::Oura.MultiDocumentResponseDict>? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.TimeSeriesResponsePublicRingBatteryLevelRow, global::Oura.TimeSeriesResponseDict>? Type113 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicRingConfiguration, global::Oura.MultiDocumentResponseDict>? Type114 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicSession, global::Oura.MultiDocumentResponseDict>? Type115 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicModifiedSleepModel, global::Oura.MultiDocumentResponseDict>? Type116 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicSleepTime, global::Oura.MultiDocumentResponseDict>? Type117 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponseTagModel, global::Oura.MultiDocumentResponseDict>? Type118 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicVO2Max, global::Oura.MultiDocumentResponseDict>? Type119 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Oura.AnyOf<global::Oura.MultiDocumentResponsePublicWorkout, global::Oura.MultiDocumentResponseDict>? Type120 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Oura.WebhookSubscriptionModel>? Type121 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<double?>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.ValidationError>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<object>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.DailyResilienceModel>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.EnhancedTagModel>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicDailyActivity>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicDailyCardiovascularAge>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicDailyReadiness>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicDailySleep>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicDailySpO2>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicDailyStress>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicModifiedSleepModel>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicRestModePeriod>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicRingConfiguration>? ListType13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicSession>? ListType14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicSleepTime>? ListType15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicVO2Max>? ListType16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicWorkout>? ListType17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.TagModel>? ListType18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicRestModeEpisode>? ListType20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicHeartRateRow>? ListType21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.PublicRingBatteryLevelRow>? ListType22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.AnyOf<string, int?>>? ListType23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Oura.WebhookSubscriptionModel>? ListType24 { get; set; }
    }
}