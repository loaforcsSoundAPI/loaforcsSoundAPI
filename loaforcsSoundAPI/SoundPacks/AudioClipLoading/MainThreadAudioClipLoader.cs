using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using loaforcsSoundAPI.Core;
using loaforcsSoundAPI.SoundPacks.Data;
using UnityEngine;
using UnityEngine.Networking;

namespace loaforcsSoundAPI.SoundPacks.AudioClipLoading;

class MainThreadAudioClipLoader : IBlockingAudioClipLoader {
	List<LoadSoundOperation> _webRequestOperations = [ ];
	List<Exception> _exceptions = [ ];

	bool _displayedHalfwayMessage;

	public int Count => _webRequestOperations.Count;

	public void LoadAllBlocking() {
		Stopwatch timer = Stopwatch.StartNew();
		int total = _webRequestOperations.Count;

		while(_webRequestOperations.Count > 0) {
			foreach(LoadSoundOperation operation in _webRequestOperations.Where(operation => operation.IsReady).ToList()) {
				ProcessOperation(operation);
				_webRequestOperations.Remove(operation);
			}

			if(!_displayedHalfwayMessage && _webRequestOperations.Count < total / 2) {
				_displayedHalfwayMessage = true;
				loaforcsSoundAPI.Logger.LogInfo("(Step 5) Processed half of the needed operations!");
			}

			Thread.Yield(); // this needs to be blocking
		}

		loaforcsSoundAPI.Logger.LogInfo($"(Step 6) Took {timer.ElapsedMilliseconds}ms to finish loading audio clips from files");
		if(_exceptions.Count != 0) {
			loaforcsSoundAPI.Logger.LogError($"(Step 6) {_exceptions.Count} internal error(s) happened while loading:");
			foreach(Exception exception in _exceptions) {
				loaforcsSoundAPI.Logger.LogError(exception.ToString());
			}
		}
	}

	void ProcessOperation(LoadSoundOperation operation) {
		try {
			AudioClip clip = DownloadHandlerAudioClip.GetContent(operation.WebRequest);
			operation.Sound.Clip = clip;
			operation.WebRequest.Dispose();
			Debuggers.SoundReplacementLoader?.Log("clip generated");

			operation.IsDone = true;
		} catch(Exception exception) {
			_exceptions.Add(exception);
		}
	}

	public void Queue(SoundInstance sound) {
		_webRequestOperations.Add(StartWebRequestOperation(sound));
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
