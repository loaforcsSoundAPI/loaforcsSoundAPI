namespace loaforcsSoundAPI.SoundPacks.AudioClipLoading;

interface IBlockingAudioClipLoader : IAudioClipLoader {
	int Count { get; }

	void LoadAllBlocking();
}
