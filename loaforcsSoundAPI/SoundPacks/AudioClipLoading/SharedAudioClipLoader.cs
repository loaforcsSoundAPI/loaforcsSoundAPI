using System.Collections.Generic;
using loaforcsSoundAPI.SoundPacks.Data;

namespace loaforcsSoundAPI.SoundPacks.AudioClipLoading;

abstract class SharedAudioClipLoader : IAudioClipLoader {
    readonly Dictionary<string, SoundInstance> _uniqueSounds = []; // Sound replacements with unique audio clips.
    readonly HashSet<SoundInstance> _sharedSounds = []; // Sound replacements with already-loaded (duplicate) audio clips.

    public int UniqueCount => _uniqueSounds.Count;
    public int SharedCount => _sharedSounds.Count;
    public int RestoredCount => totalRestored;
    int totalRestored;

    public virtual void Queue(SoundInstance sound) {
        if(!_uniqueSounds.TryAdd(sound.FullPath, sound)) {
            _sharedSounds.Add(sound);
            return;
        }
        QueueUnique(sound);
    }

    public abstract void QueueUnique(SoundInstance uniqueSound);

    public virtual void RestoreAllSounds() {
        foreach(SoundInstance soundReplacement in _sharedSounds) {
            RestoreSound(soundReplacement);
        }
    }

    public virtual void RestoreSound(SoundInstance soundReplacement) {
        if(_uniqueSounds.TryGetValue(soundReplacement.FullPath, out SoundInstance sound) && sound.Clip != null) {
            soundReplacement.Clip = sound.Clip;
            totalRestored++;
        }
    }
}