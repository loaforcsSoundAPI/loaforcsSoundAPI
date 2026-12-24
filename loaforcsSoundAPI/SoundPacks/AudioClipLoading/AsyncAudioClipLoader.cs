using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using loaforcsSoundAPI.SoundPacks.Data;
using UnityEngine;
using UnityEngine.Networking;

namespace loaforcsSoundAPI.SoundPacks.AudioClipLoading;

class AsyncAudioClipLoader : SharedAudioClipLoader {
	readonly List<LoadSoundOperation> _webRequestOperations = [];

	public override void QueueUnique(SoundInstance sound) {
		_webRequestOperations.Add(StartWebRequestOperation(sound));
	}

	public async Task LoadAllAsync() {
		foreach(LoadSoundOperation operation in _webRequestOperations) {
			await operation.WaitUntilReadyAsync();
			AudioClip clip = DownloadHandlerAudioClip.GetContent(operation.WebRequest);
			operation.Sound.Clip = clip;
			operation.WebRequest.Dispose();
			operation.IsDone = true;
		}
	}

	LoadSoundOperation StartWebRequestOperation(SoundInstance sound) {
		string fullPath = Path.Combine(sound.Pack.PackFolder, "sounds", sound.Sound);

		UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(
			fullPath,
			IAudioClipLoader.audioExtensions[Path.GetExtension(sound.Sound)]
		);

		return new LoadSoundOperation(sound, www.SendWebRequest());
	}
}