using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using loaforcsSoundAPI.Core;
using loaforcsSoundAPI.Core.Data;
using Newtonsoft.Json;
using UnityEngine;

namespace loaforcsSoundAPI.SoundPacks.Data;

public class SourceOverrides : IValidatable {
    [JsonConstructor]
    internal SourceOverrides() { }

    public SourceOverrides(SoundReplacementGroup parent) {
        Parent = parent;
    }

    [field: NonSerialized]
    public SoundReplacementGroup Parent { get; internal set; }

    [CanBeNull]
    public float? Volume { get; private set; }
    static readonly RangeOperator<float> volumeRange = new RangeOperator<float>(0.0f, 1.0f);

    [CanBeNull]
    public float? Pitch { get; private set; }
    static readonly RangeOperator<float> pitchRange = new RangeOperator<float>(0.0f, float.MaxValue);

    public void ApplyOverrides(in AudioSourcePlayEvent @event) => ApplyOverrides(@event.Source, @event.Data, @event.IsOneShot);
    public void ApplyOverrides(AudioSource source, AudioSourceAdditionalData data, bool isOneShot = false) {
        if(Volume.HasValue) {
            source.volume = Volume.Value;
            if(isOneShot) {
                source.volume *= data.VolumeScale;
            }

            if(Debuggers.AudioSourceAdditionalData != null) {
                string volume = $"{source.volume}";
                if(source.volume != Volume.Value) {
                    volume += $" ({Volume.Value} * {data.VolumeScale})";
                }
                Debuggers.AudioSourceAdditionalData?.Log($"Changed {source} (gameobject: {source.name}) volume to: {volume}");
            }
        }
        if(Pitch.HasValue) {
            source.pitch = Pitch.Value;

            if(Debuggers.AudioSourceAdditionalData != null) {
                Debuggers.AudioSourceAdditionalData?.Log($"Changed {source} (gameobject: {source.name}) pitch to: {source.pitch}");
            }
        }
    }

    public List<IValidatable.ValidationResult> Validate() {
        List<IValidatable.ValidationResult> results = [];

        if(Volume.HasValue) {
            if(!volumeRange.EvaluateRange(Volume.Value)) {
                Volume = Math.Clamp(Volume.Value, 0.0f, 1.0f);
                results.Add(new IValidatable.ValidationResult(IValidatable.ResultType.WARN, $"Volume parameter is outside allowed bounds: '{volumeRange}'"));
            }
        }
        if(Pitch.HasValue) {
            if(!pitchRange.EvaluateRange(Pitch.Value)) {
                Pitch = Math.Min(0.0f, Pitch.Value);
                results.Add(new IValidatable.ValidationResult(IValidatable.ResultType.WARN, $"Pitch parameter is outside allowed bounds: '{pitchRange}'"));
            }
        }

        return results;
    }
}